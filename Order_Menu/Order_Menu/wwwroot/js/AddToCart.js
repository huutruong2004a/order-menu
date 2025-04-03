
document.addEventListener('DOMContentLoaded', function () {
    // Lắng nghe sự kiện submit form
    document.querySelectorAll('#add-to-cart-form').forEach(form => {
        form.addEventListener('submit', function (e) {
            e.preventDefault(); // Ngăn form submit mặc định

            const dishId = form.querySelector('input[name="dishId"]').value;
            const quantity = form.querySelector('input[name="quantity"]').value;

            // Gửi AJAX request đến controller
            fetch('/DishCart/AddToCart', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: new URLSearchParams({
                    'dishId': dishId,
                    'quantity': quantity
                }).toString()
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Network response was not ok');
                    }
                    return response.json();
                })
                .then(data => {
                    if (data.success) {
                        // Cập nhật số lượng món trong giỏ hàng trên giao diện
                        document.getElementById("cart-count").innerText = data.cartItemCount;

                        // Cập nhật số lượng món ăn cụ thể
                        const quantityDisplay = document.querySelector(`.dish-quantity[data-dish-id="${dishId}"]`);
                        if (quantityDisplay) {
                            quantityDisplay.innerText = data.dishQuantity;
                        }

                        // Hiển thị thông báo
                        const toast = document.getElementById("toast-notification");
                        const toastMessage = document.getElementById("toast-message");
                        toastMessage.innerText = `Đã thêm ${data.dishName} (Số lượng: ${data.dishQuantity}) vào giỏ hàng!`;
                        toast.style.display = "block";

                        // Ẩn thông báo sau 3 giây
                        setTimeout(() => {
                            toast.style.display = "none";
                        }, 3000);

                        console.log('Item added to cart:', data);
                    } else {
                        console.error('Error from server:', data.message);
                    }
                })
                .catch(error => {
                    console.error('Error adding item to cart:', error);
                });
        });
    });
});
