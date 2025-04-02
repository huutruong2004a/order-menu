@section Scripts {
    <script>
        document.addEventListener('DOMContentLoaded', function() {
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

                // Hiển thị sản phẩm theo danh mục (bạn cần thêm logic này)
                filterProductsByCategory(categoryId);
            });
            });

        // Hàm lọc sản phẩm theo danh mục
        function filterProductsByCategory(categoryId) {
                // Lấy tất cả các sản phẩm
                const products = document.querySelectorAll('.component__product-item-list');

        // Nếu categoryId là 'all', hiển thị tất cả sản phẩm
        if (categoryId === 'all') {
            products.forEach(product => {
                product.style.display = 'block';
            });
        return;
                }

                // Lọc sản phẩm theo danh mục
                products.forEach(product => {
                    // Lấy danh mục của sản phẩm (bạn cần thêm data-category vào mỗi sản phẩm)
                    const productCategory = product.getAttribute('data-category');

        if (productCategory === categoryId) {
            product.style.display = 'block';
                    } else {
            product.style.display = 'none';
                    }
                });
            }
        });
    </script>
}