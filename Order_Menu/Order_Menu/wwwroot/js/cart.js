// This file can be used for any JavaScript functionality you might need
// For example, quantity adjustments, item removal confirmations, etc.

document.addEventListener('DOMContentLoaded', function () {
    // Example: Confirm before removing items
    const removeLinks = document.querySelectorAll('.remove-link');
    removeLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            if (!confirm('Bạn có chắc muốn xóa món này?')) {
                e.preventDefault();
            }
        });
    });

    // Example: Confirm before clearing cart
    const clearCartLink = document.querySelector('.clear-cart');
    if (clearCartLink) {
        clearCartLink.addEventListener('click', function (e) {
            if (!confirm('Bạn có chắc muốn xóa tất cả món ăn?')) {
                e.preventDefault();
            }
        });
    }
});