// Shopping cart page logic

document.addEventListener('DOMContentLoaded', () => {
    displayCart();
    setupPromoCode();
});

function displayCart() {
    const cart = getCart();
    const emptyCart = document.getElementById('cart-empty');
    const cartContent = document.getElementById('cart-content');
    
    if (cart.length === 0) {
        emptyCart.style.display = 'block';
        cartContent.style.display = 'none';
        return;
    }
    
    emptyCart.style.display = 'none';
    cartContent.style.display = 'flex';
    
    const tbody = document.getElementById('cart-items-body');
    tbody.innerHTML = cart.map(item => `
        <tr data-item-id="${item.id}">
            <td>
                <div class="cart-item-info">
                    <span class="cart-item-image">${item.image || '📦'}</span>
                    <span>${item.name}</span>
                </div>
            </td>
            <td>$${item.price.toFixed(2)}</td>
            <td>
                <div class="quantity-controls">
                    <button class="qty-btn" data-action="decrease" data-id="${item.id}">-</button>
                    <input 
                        type="number" 
                        class="qty-input" 
                        value="${item.quantity}" 
                        min="1" 
                        data-id="${item.id}"
                        aria-label="Quantity">
                    <button class="qty-btn" data-action="increase" data-id="${item.id}">+</button>
                </div>
            </td>
            <td class="item-total">$${(item.price * item.quantity).toFixed(2)}</td>
            <td>
                <button class="btn-remove" data-id="${item.id}" aria-label="Remove item">🗑️</button>
            </td>
        </tr>
    `).join('');
    
    // Add event listeners
    document.querySelectorAll('.qty-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const id = parseInt(e.target.dataset.id);
            const action = e.target.dataset.action;
            updateQuantity(id, action);
        });
    });
    
    document.querySelectorAll('.qty-input').forEach(input => {
        input.addEventListener('change', (e) => {
            const id = parseInt(e.target.dataset.id);
            const quantity = parseInt(e.target.value);
            if (quantity > 0) {
                setQuantity(id, quantity);
            }
        });
    });
    
    document.querySelectorAll('.btn-remove').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const id = parseInt(e.target.dataset.id);
            removeFromCart(id);
        });
    });
    
    updateSummary();
}

function updateQuantity(id, action) {
    const cart = getCart();
    const item = cart.find(i => i.id === id);
    
    if (item) {
        if (action === 'increase') {
            item.quantity += 1;
        } else if (action === 'decrease' && item.quantity > 1) {
            item.quantity -= 1;
        }
        saveCart(cart);
        displayCart();
    }
}

function setQuantity(id, quantity) {
    const cart = getCart();
    const item = cart.find(i => i.id === id);
    
    if (item) {
        item.quantity = quantity;
        saveCart(cart);
        displayCart();
    }
}

function removeFromCart(id) {
    const cart = getCart();
    const updatedCart = cart.filter(item => item.id !== id);
    saveCart(updatedCart);
    displayCart();
}

function updateSummary() {
    const cart = getCart();
    const subtotal = cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    const shipping = subtotal > 50 ? 0 : 10;
    const tax = subtotal * 0.1;
    const total = subtotal + shipping + tax;
    
    document.getElementById('subtotal').textContent = `$${subtotal.toFixed(2)}`;
    document.getElementById('shipping').textContent = shipping === 0 ? 'FREE' : `$${shipping.toFixed(2)}`;
    document.getElementById('tax').textContent = `$${tax.toFixed(2)}`;
    document.getElementById('total').textContent = `$${total.toFixed(2)}`;
}

function setupPromoCode() {
    document.getElementById('apply-promo').addEventListener('click', () => {
        const promoInput = document.getElementById('promo-input');
        const promoCode = promoInput.value.trim().toUpperCase();
        const messageDiv = document.getElementById('promo-message');
        
        if (promoCode === 'SAVE10') {
            messageDiv.textContent = '✓ Promo code applied! 10% discount';
            messageDiv.className = 'message success';
            messageDiv.style.display = 'block';
        } else if (promoCode === 'FREESHIP') {
            messageDiv.textContent = '✓ Promo code applied! Free shipping';
            messageDiv.className = 'message success';
            messageDiv.style.display = 'block';
        } else if (promoCode) {
            messageDiv.textContent = '✗ Invalid promo code';
            messageDiv.className = 'message error';
            messageDiv.style.display = 'block';
        }
        
        setTimeout(() => {
            messageDiv.style.display = 'none';
        }, 3000);
    });
}
