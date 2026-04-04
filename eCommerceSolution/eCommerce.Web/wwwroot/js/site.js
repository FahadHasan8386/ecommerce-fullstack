// Global AJAX setup
$.ajaxSetup({
    beforeSend: function () {
        showLoading();
    },
    complete: function () {
        hideLoading();
    },
    error: function (xhr, status, error) {
        showNotification('Error', 'An error occurred. Please try again.', 'error');
    }
});

// Loading spinner functions
function showLoading() {
    if ($('.spinner-overlay').length === 0) {
        $('body').append('<div class="spinner-overlay"><div class="spinner-border text-light" role="status"><span class="visually-hidden">Loading...</span></div></div>');
    }
    $('.spinner-overlay').addClass('active');
}

function hideLoading() {
    $('.spinner-overlay').removeClass('active');
}

// Notification functions
function showNotification(title, message, type = 'success') {
    const icon = type === 'success' ? '✅' : type === 'error' ? '❌' : 'ℹ️';
    const toast = $(`
        <div class="toast-notification alert alert-${type} alert-dismissible fade show" role="alert">
            <strong>${icon} ${title}</strong> ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `);

    $('body').append(toast);

    setTimeout(() => {
        toast.fadeOut(300, function () { $(this).remove(); });
    }, 3000);
}

// Cart management functions
function updateCartCount() {
    $.get('/Cart/GetCartCount', function (data) {
        $('#cartCount').text(data.count);
    });
}

function addToCart(productId, quantity = 1) {
    $.post('/Cart/AddToCart', { productId: productId, quantity: quantity }, function (response) {
        if (response.success) {
            showNotification('Success', 'Product added to cart!');
            updateCartCount();
        } else {
            showNotification('Error', response.message, 'error');
        }
    });
}

function updateCartItem(cartItemId, quantity) {
    $.post('/Cart/UpdateQuantity', { cartItemId: cartItemId, quantity: quantity }, function (response) {
        if (response.success) {
            location.reload();
        }
    });
}

function removeCartItem(cartItemId) {
    Swal.fire({
        title: 'Are you sure?',
        text: "Remove this item from cart?",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc3545',
        confirmButtonText: 'Yes, remove it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.post('/Cart/RemoveItem', { cartItemId: cartItemId }, function (response) {
                if (response.success) {
                    showNotification('Success', 'Item removed from cart');
                    location.reload();
                }
            });
        }
    });
}

// Product filtering
function filterProducts(categoryId) {
    if (categoryId) {
        window.location.href = `/Products?categoryId=${categoryId}`;
    } else {
        window.location.href = '/Products';
    }
}

// Initialize on page load
$(document).ready(function () {
    // Update cart count on all pages
    if ($('#cartCount').length) {
        updateCartCount();
    }

    // Add to cart button handlers
    $('.add-to-cart-btn').click(function (e) {
        e.preventDefault();
        const productId = $(this).data('product-id');
        addToCart(productId);
    });

    // Quantity input handlers
    $(document).on('change', '.quantity-input', function () {
        const cartItemId = $(this).data('cart-item-id');
        const quantity = parseInt($(this).val());
        if (quantity > 0) {
            updateCartItem(cartItemId, quantity);
        }
    });

    // Delete confirmation for admin actions
    $(document).on('click', '.delete-item', function (e) {
        e.preventDefault();
        const url = $(this).attr('href');
        Swal.fire({
            title: 'Are you sure?',
            text: "This action cannot be undone!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                window.location.href = url;
            }
        });
    });
});

// Form validation
(function () {
    'use strict';
    window.addEventListener('load', function () {
        var forms = document.getElementsByClassName('needs-validation');
        Array.prototype.filter.call(forms, function (form) {
            form.addEventListener('submit', function (event) {
                if (form.checkValidity() === false) {
                    event.preventDefault();
                    event.stopPropagation();
                }
                form.classList.add('was-validated');
            }, false);
        });
    }, false);
})();