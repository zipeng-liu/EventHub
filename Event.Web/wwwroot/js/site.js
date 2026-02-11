// Wait for the document to be fully loaded
document.addEventListener('DOMContentLoaded', function () {
    // Calculate total price when number of tickets changes
    const ticketInput = document.getElementById('ticketInput');
    const totalPrice = document.getElementById('totalPrice');
    const eventPrice = document.getElementById('eventPrice');

    if (ticketInput && totalPrice && eventPrice) {
        ticketInput.addEventListener('change', function () {
            const tickets = parseInt(ticketInput.value) || 0;
            const price = parseFloat(eventPrice.value) || 0;
            totalPrice.value = (tickets * price).toFixed(2);
        });
    }

    // Image preview for event creation/editing
    const imageUrl = document.getElementById('ImageUrl');
    const imagePreview = document.getElementById('imagePreview');

    if (imageUrl && imagePreview) {
        imageUrl.addEventListener('input', function () {
            const url = imageUrl.value;
            if (url) {
                imagePreview.src = url;
            } else {
                // Use the default image or current image if editing
                imagePreview.src = imagePreview.getAttribute('data-default') || 'https://via.placeholder.com/400x300?text=Event+Image';
            }
        });
    }

    // Auto-dismiss alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const closeButton = alert.querySelector('.btn-close');
            if (closeButton) {
                closeButton.click();
            }
        }, 5000);
    });
});