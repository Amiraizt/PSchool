window.alertService = {
    // Function that takes the title, message, and icon/type
    show: function (type, title, message) {
        Swal.fire({
            icon: type, // 'success', 'error', 'warning', 'info', 'question'
            title: title,
            html: message, // Use html to allow for multi-line or formatted errors
            showConfirmButton: true
        });
    },

    showConfirm: function (title, text, confirmButtonText) {
        return Swal.fire({
            title: title,
            text: text,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33', // Red color for delete
            cancelButtonColor: '#3085d6',
            confirmButtonText: confirmButtonText || 'Yes, delete it!'
        }).then((result) => {
            return result.isConfirmed; // Returns true if 'Yes' is clicked
        });
    }
};