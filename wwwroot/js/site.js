// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

    function showCartToast(product) {
        const toast = document.getElementById('cartToast');

        document.getElementById('cartToastName').textContent = product.name;
        document.getElementById('cartToastPrice').textContent = product.price;
        document.getElementById('cartToastImage').src = product.image;

        toast.classList.add('show');

            setTimeout(() => {
                toast.classList.remove('show');
            }, 2000);   
    }

    document.addEventListener("DOMContentLoaded", () => {
        document.querySelectorAll(".add-to-cart-btn").forEach(btn => {
            btn.addEventListener("click", function (e){
                e.preventDefault();
                const product = {
                    name: this.dataset.name,
                    price: this.dataset.price,
                    image: this.dataset.image,
                };

                showCartToast(product);
                setTimeout(() => {
                    window.location.href = this.href;
                }, 2000);
            });
        });
    });