// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Automatically close Bootstrap alerts after 5 seconds
document.addEventListener("DOMContentLoaded", function () {

    const alerts = document.querySelectorAll(".alert-dismissible");

    alerts.forEach(function (alert) {

        setTimeout(function () {

            const bootstrapAlert =
                bootstrap.Alert.getOrCreateInstance(alert);

            bootstrapAlert.close();

        }, 5000);

    });

});