document.addEventListener('DOMContentLoaded', function () {
    // Lấy tất cả các liên kết danh mục
    const categoryLinks = document.querySelectorAll('.categories a');

    // Thêm sự kiện click cho mỗi liên kết
    categoryLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            e.preventDefault();

            // Xóa class active từ tất cả các liên kết
            categoryLinks.forEach(item => {
                item.parentElement.classList.remove('active');
            });

            // Thêm class active cho liên kết được nhấp
            this.parentElement.classList.add('active');

            // Lấy ID của danh mục từ href
            const categoryId = this.getAttribute('href').substring(1);

            // Tìm phần tử có id tương ứng với categoryId
            const categorySection = document.getElementById(categoryId);

            if (categorySection) {
                // Cuộn đến phần tử đó với hiệu ứng mượt
                categorySection.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
});
