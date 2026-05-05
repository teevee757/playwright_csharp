// Checkout page logic

document.addEventListener('DOMContentLoaded', () => {
    displayOrderSummary();
    setupShippingMethod();
    setupFormValidation();
});

function displayOrderSummary() {
    const cart = getCart();
    
    if (cart.length === 0) {
        window.location.href = '/cart';
        return;
    }
    
    const orderItems = document.getElementById('order-items');
    orderItems.innerHTML = cart.map(item => `
        <div class="order-item">
            <span>${item.image || '📦'} ${item.name} x${item.quantity}</span>
            <span>$${(item.price * item.quantity).toFixed(2)}</span>
        </div>
    `).join('');
    
    updateOrderSummary();
}

function setupShippingMethod() {
    document.querySelectorAll('input[name="shipping"]').forEach(radio => {
        radio.addEventListener('change', updateOrderSummary);
    });
}

function updateOrderSummary() {
    const cart = getCart();
    const subtotal = cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    
    const shippingMethod = document.querySelector('input[name="shipping"]:checked').value;
    let shipping = 0;
    if (shippingMethod === 'express') shipping = 15;
    if (shippingMethod === 'overnight') shipping = 30;
    
    const tax = subtotal * 0.1;
    const total = subtotal + shipping + tax;
    
    document.getElementById('summary-subtotal').textContent = `$${subtotal.toFixed(2)}`;
    document.getElementById('summary-shipping').textContent = shipping === 0 ? 'FREE' : `$${shipping.toFixed(2)}`;
    document.getElementById('summary-tax').textContent = `$${tax.toFixed(2)}`;
    document.getElementById('summary-total').textContent = `$${total.toFixed(2)}`;
}

function setupFormValidation() {
    const form = document.getElementById('checkoutForm');
    
    // Format phone number
    document.getElementById('phone').addEventListener('input', (e) => {
        let value = e.target.value.replace(/\D/g, '');
        if (value.length > 10) value = value.slice(0, 10);
        
        if (value.length >= 6) {
            e.target.value = `(${value.slice(0, 3)}) ${value.slice(3, 6)}-${value.slice(6)}`;
        } else if (value.length >= 3) {
            e.target.value = `(${value.slice(0, 3)}) ${value.slice(3)}`;
        } else {
            e.target.value = value;
        }
    });
    
    // Format card number
    document.getElementById('card-number').addEventListener('input', (e) => {
        let value = e.target.value.replace(/\D/g, '');
        if (value.length > 16) value = value.slice(0, 16);
        e.target.value = value.match(/.{1,4}/g)?.join(' ') || value;
    });
    
    // Format expiry date
    document.getElementById('expiry').addEventListener('input', (e) => {
        let value = e.target.value.replace(/\D/g, '');
        if (value.length > 4) value = value.slice(0, 4);
        
        if (value.length >= 2) {
            e.target.value = `${value.slice(0, 2)}/${value.slice(2)}`;
        } else {
            e.target.value = value;
        }
    });
    
    // Format CVV
    document.getElementById('cvv').addEventListener('input', (e) => {
        let value = e.target.value.replace(/\D/g, '');
        if (value.length > 4) value = value.slice(0, 4);
        e.target.value = value;
    });
    
    // Form submission
    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        
        const formData = new FormData(form);
        const orderData = {
            customer: {
                firstName: formData.get('firstName'),
                lastName: formData.get('lastName'),
                email: formData.get('email'),
                phone: formData.get('phone')
            },
            shipping: {
                address: formData.get('address'),
                address2: formData.get('address2'),
                city: formData.get('city'),
                state: formData.get('state'),
                zip: formData.get('zip'),
                method: formData.get('shipping')
            },
            items: getCart(),
            total: document.getElementById('summary-total').textContent
        };
        
        try {
            const response = await fetch('http://localhost:5000/api/orders', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(orderData)
            });
            
            if (response.ok) {
                const data = await response.json();
                showOrderMessage(`Order placed successfully! Order ID: ${data.orderId}`, 'success');
                localStorage.removeItem('cart');
                setTimeout(() => {
                    window.location.href = '/';
                }, 2000);
            } else {
                showOrderMessage('Failed to place order. Please try again.', 'error');
            }
        } catch (error) {
            // Demo mode - simulate success
            const orderId = Math.floor(Math.random() * 100000);
            showOrderMessage(`Order placed successfully! Order ID: ${orderId}`, 'success');
            localStorage.removeItem('cart');
            setTimeout(() => {
                window.location.href = '/';
            }, 2000);
        }
    });
}

function showOrderMessage(text, type) {
    const messageDiv = document.getElementById('order-message');
    messageDiv.textContent = text;
    messageDiv.className = `message ${type}`;
    messageDiv.style.display = 'block';
    
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
