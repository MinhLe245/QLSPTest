
    $(document).ready(function() {
        $('#createForm').submit(function (e) {
            e.preventDefault(); // ngăn reload trang
            var formData = new FormData(this);

            $.ajax({
                url: $(this).attr('action'),
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (res) {
                    if (res.success) {
                        // Đóng modal
                        $('#addModal').modal('hide');

                        // Hiển thị thông báo thành công
                        var toastHtml = `<div class="toast align-items-center text-bg-success border-0 position-fixed top-0 end-0 m-3" role="alert" aria-live="assertive" aria-atomic="true">
                                        <div class="d-flex">
                                            <div class="toast-body">Thêm sản phẩm thành công!</div>
                                            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
                                        </div>
                                     </div>`;
                        $('body').append(toastHtml);
                        var toastEl = $('.toast').last()[0];
                        var toast = new bootstrap.Toast(toastEl, { delay: 3000 });
                        toast.show();

                        // Load lại danh sách sản phẩm
                        $('#productList').load('/Product/LoadProduct');
                    }
                }
            });
        });
});
