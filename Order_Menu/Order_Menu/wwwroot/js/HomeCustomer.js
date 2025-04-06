document.addEventListener("DOMContentLoaded", function () {
    // Cấu hình ảnh - Sử dụng đường dẫn tương đối thay vì đường dẫn tuyệt đối
    const images = [
        {
            src: "/images/28e7f897-be58-4e77-8a6a-1a16377c4b2c_thanh long.png", // Đường dẫn tương đối từ wwwroot
            alt: "Thanh Long",
            title: "Thanh Long",
            price: "19K",
        },
        {
            src: "/images/28e7f897-be58-4e77-8a6a-1a16377c4b2c_thanh long.png",
            alt: "Thanh Long 2",
            title: "Thanh Long 2",
            price: "89K",
        },
        {
            src: "/images/95acbf88-7381-4f69-b8dd-f01f2e8a8ac5_Nấm bào ngư.png",
            alt: "Nấm Bào Ngư",
            title: "Nấm Bào Ngư",
            price: "75K",
        },
    ];

    // Biến và hàm cho carousel
    let currentImageIndex = 0;
    let carouselInterval;
    const carouselContainer = document.getElementById("carousel-container");
    const carouselDots = document.getElementById("carousel-dots");

    // Biến và hàm cho modal
    const modalOverlay = document.getElementById("modal-overlay");
    const actionButtons = document.querySelectorAll(".action-button");
    const closeButtons = document.querySelectorAll(".close-button");
    const submitButtons = document.querySelectorAll(".submit-button");
    const stars = document.querySelectorAll(".star");

    // Khởi tạo carousel
    function initCarousel() {
        if (!carouselContainer || !carouselDots) {
            console.error("Carousel elements not found");
            return;
        }

        // Xóa nội dung hiện tại (tránh trùng lặp nếu hàm được gọi nhiều lần)
        carouselContainer.innerHTML = '';
        carouselDots.innerHTML = '';

        // Tạo các phần tử carousel
        images.forEach((image, index) => {
            // Tạo item
            const item = document.createElement("div");
            item.className = "carousel-item";

            // Tạo hình ảnh
            const img = document.createElement("img");
            img.src = image.src;
            img.alt = image.alt;
            img.className = "carousel-image";

            // Xử lý lỗi nếu ảnh không tải được
            img.onerror = function () {
                console.warn(`Image failed to load: ${image.src}`);
                this.src = "/images/placeholder.jpg"; // Ảnh dự phòng
            };

            // Tạo giá
            const price = document.createElement("div");
            price.className = "carousel-price";
            price.textContent = image.price;

            // Tạo tiêu đề
            const title = document.createElement("div");
            title.className = "carousel-title";
            const titleText = document.createElement("h2");
            titleText.textContent = image.title;
            title.appendChild(titleText);

            // Thêm vào item
            item.appendChild(img);
            item.appendChild(price);
            item.appendChild(title);

            // Thêm vào container
            carouselContainer.appendChild(item);

            // Tạo dot
            const dot = document.createElement("div");
            dot.className = "dot";
            if (index === 0) dot.classList.add("active");
            dot.addEventListener("click", () => {
                goToSlide(index);
            });
            carouselDots.appendChild(dot);
        });

        // Bắt đầu tự động chuyển đổi
        startCarouselInterval();
    }

    // Chuyển đến slide cụ thể
    function goToSlide(index) {
        if (!carouselContainer) return;

        // Cập nhật index hiện tại
        currentImageIndex = index;

        // Cập nhật vị trí carousel
        carouselContainer.style.transform = `translateX(-${currentImageIndex * 100}%)`;

        // Cập nhật dots
        const dots = carouselDots.querySelectorAll(".dot");
        dots.forEach((dot, i) => {
            if (i === currentImageIndex) {
                dot.classList.add("active");
            } else {
                dot.classList.remove("active");
            }
        });

        // Khởi động lại interval
        resetCarouselInterval();
    }

    // Chuyển đến slide tiếp theo
    function nextSlide() {
        if (!images.length) return;
        const newIndex = (currentImageIndex + 1) % images.length;
        goToSlide(newIndex);
    }

    // Bắt đầu tự động chuyển đổi
    function startCarouselInterval() {
        carouselInterval = setInterval(nextSlide, 5000);
    }

    // Đặt lại interval
    function resetCarouselInterval() {
        clearInterval(carouselInterval);
        startCarouselInterval();
    }

    // Xử lý khi nhấn vào nút hành động
    if (actionButtons) {
        actionButtons.forEach((button) => {
            button.addEventListener("click", () => {
                const action = button.getAttribute("data-action");
                if (action) openModal(action);
            });
        });
    }

    // Mở modal
    function openModal(action) {
        if (!modalOverlay) return;

        // Hiển thị overlay
        modalOverlay.classList.add("active");

        // Hiển thị modal tương ứng
        const modal = document.getElementById(`${action}-modal`);
        if (modal) modal.classList.add("active");
    }

    // Đóng modal
    function closeModal() {
        if (!modalOverlay) return;

        // Ẩn overlay
        modalOverlay.classList.remove("active");

        // Ẩn tất cả các modal
        const modals = document.querySelectorAll(".modal");
        modals.forEach((modal) => {
            modal.classList.remove("active");
        });
    }

    // Xử lý khi nhấn vào nút đóng
    if (closeButtons) {
        closeButtons.forEach((button) => {
            button.addEventListener("click", closeModal);
        });
    }

    // Xử lý khi nhấn vào nút gửi
    if (submitButtons) {
        submitButtons.forEach((button) => {
            button.addEventListener("click", () => {
                // Ở đây có thể thêm xử lý gửi dữ liệu
                closeModal();
            });
        });
    }

    // Xử lý khi nhấn vào overlay (bên ngoài modal)
    if (modalOverlay) {
        modalOverlay.addEventListener("click", (event) => {
            // Chỉ đóng khi nhấn trực tiếp vào overlay, không phải vào modal
            if (event.target === modalOverlay) {
                closeModal();
            }
        });
    }

    // Xử lý khi nhấn vào sao đánh giá
    if (stars) {
        stars.forEach((star, index) => {
            star.addEventListener("click", () => {
                // Đặt trạng thái active cho các sao
                stars.forEach((s, i) => {
                    if (i <= index) {
                        s.classList.add("active");
                    } else {
                        s.classList.remove("active");
                    }
                });
            });
        });
    }

    // Hàm cập nhật lời chào theo thời gian thực
    function updateGreeting() {
        const now = new Date();
        const hour = now.getHours();
        let greeting = "";

        // Xác định lời chào dựa trên giờ hiện tại
        if (hour >= 5 && hour < 12) {
            greeting = "Chào buổi sáng";
        } else if (hour >= 12 && hour < 14) {
            greeting = "Chào buổi trưa";
        } else if (hour >= 14 && hour < 18) {
            greeting = "Chào buổi chiều";
        } else {
            greeting = "Chào buổi tối";
        }

        // Cập nhật lời chào trên giao diện
        const greetingElement = document.getElementById('time-greeting');
        if (greetingElement) {
            greetingElement.textContent = greeting;
        }

        // Tính thời gian đến lần cập nhật tiếp theo
        const nextHour = getNextGreetingChangeHour(hour);
        const nextChange = new Date();
        nextChange.setHours(nextHour, 0, 0, 0);
        if (nextChange <= now) {
            nextChange.setDate(nextChange.getDate() + 1);
        }

        // Đặt hẹn giờ cho lần cập nhật tiếp theo
        const timeUntilNextChange = nextChange - now;
        setTimeout(updateGreeting, timeUntilNextChange);
    }

    // Hàm xác định giờ thay đổi lời chào tiếp theo
    function getNextGreetingChangeHour(currentHour) {
        if (currentHour < 5) return 5;      // Chuyển sang buổi sáng lúc 5h
        if (currentHour < 12) return 12;    // Chuyển sang buổi trưa lúc 12h
        if (currentHour < 14) return 14;    // Chuyển sang buổi chiều lúc 14h
        if (currentHour < 18) return 18;    // Chuyển sang buổi tối lúc 18h
        return 5;                           // Chuyển sang buổi sáng của ngày hôm sau
    }

    // Hàm hiển thị đồng hồ thời gian thực
    function startRealTimeClock() {
        function updateClock() {
            const now = new Date();
            const timeString = now.toLocaleTimeString('vi-VN', {
                hour: '2-digit',
                minute: '2-digit'
            });

            const clockElement = document.getElementById('current-time');
            if (clockElement) {
                clockElement.textContent = timeString;
            }

            // Cập nhật mỗi 60 giây thay vì mỗi giây để giảm tải
            setTimeout(updateClock, 60000);
        }

        updateClock();
    }

    // Khởi tạo tất cả các chức năng
    try {
        initCarousel();
        updateGreeting();
        startRealTimeClock();
    } catch (error) {
        console.error("Error initializing page:", error);
    }
});