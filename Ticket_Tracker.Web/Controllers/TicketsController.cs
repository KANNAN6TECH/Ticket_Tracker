using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Ticket_Tracker.Web.Models;

namespace Ticket_Tracker.Web.Controllers
{
    public class TicketsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public TicketsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetClient()
        {
            return _httpClientFactory.CreateClient("TicketAPI");
        }

        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = GetClient();

                var tickets = await client.GetFromJsonAsync<List<Tickets>>(
                    "api/TicketManage/AllTicket", JsonOptions);

                return View(tickets ?? new List<Tickets>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Unable to connect to Ticket API.";
                return View(new List<Tickets>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new UpdateTicketViewModel());
            }

            var client = GetClient();

            var ticket = await client.GetFromJsonAsync<Tickets>(
                $"api/TicketManage/TicketId/{id}", JsonOptions);

            if (ticket == null)
                return NotFound();

            var model = new UpdateTicketViewModel
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Email = ticket.Email,
                Priority = ticket.Priority,
                Status = ticket.Status
            };

            return View(model);
        }


        // POST: Create / Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UpdateTicketViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = GetClient();

            HttpResponseMessage response;

            if (model.Id == 0)
            {
                // Create Ticket
                response = await client.PostAsJsonAsync(
                    "api/TicketManage/CreateTicket", model, JsonOptions);
            }
            else
            {
                // Update Ticket
                response = await client.PutAsJsonAsync(
                    $"api/TicketManage/UpdateTicket", model, JsonOptions);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = model.Id == 0
                    ? "Ticket created successfully!"
                    : "Ticket updated successfully!";

                return RedirectToAction(nameof(Index));
            }

            var errorContent = await response.Content.ReadAsStringAsync();

            var errorMessage = "Something went wrong. Please try again.";

            try
            {
                using var document = JsonDocument.Parse(errorContent);

                var root = document.RootElement;

                if (root.TryGetProperty("errors", out var errors))
                {
                    var messages = errors.EnumerateObject()
                        .SelectMany(x => x.Value.EnumerateArray())
                        .Select(x => x.GetString())
                        .Where(x => !string.IsNullOrWhiteSpace(x));

                    errorMessage = string.Join(" ", messages);
                }
                else if (root.TryGetProperty("detail", out var detail))
                {
                    errorMessage = detail.GetString() ?? errorMessage;
                }
                else if (root.TryGetProperty("title", out var title))
                {
                    errorMessage = title.GetString() ?? errorMessage;
                }
            }
            catch (JsonException)
            {
                // Keep the default error message if response is not valid JSON
            }

            TempData["Error"] = errorMessage;

            return View(model);
        }

        // GET: Tickets/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClient();

            var ticket = await client.GetFromJsonAsync<Tickets>(
                $"api/TicketManage/TicketId/{id}", JsonOptions);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClient();

            var response = await client.DeleteAsync(
                $"api/TicketManage/{id}");

            if (response.IsSuccessStatusCode)
                TempData["Success"] = "Ticket deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
