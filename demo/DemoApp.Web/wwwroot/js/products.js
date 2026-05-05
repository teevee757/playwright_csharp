// Products page logic

let allProducts = [];
let filteredProducts = [];

document.addEventListener('DOMContentLoaded', async () => {
    await loadProducts();
    setupFilters();
    displayProducts();
});

async function loadProducts() {
    try {
        const response = await fetch('http://localhost:5000/api/products');
        allProducts = await response.json();
        filteredProducts = [...allProducts];
    } catch (error) {
        console.error('Failed to load products:', error);
        // Fallback to demo data
        allProducts = generateDemoProducts();
        filteredProducts = [...allProducts];
    }
}

function generateDemoProducts() {
    return [
        { id: 1, name: 'MacBook Pro 16"', price: 2499, category: 'laptops', brand: 'apple', inStock: true, image: '💻' },
        { id: 2, name: 'iPhone 15 Pro', price: 999, category: 'phones', brand: 'apple', inStock: true, image: '📱' },
        { id: 3, name: 'iPad Air', price: 599, category: 'tablets', brand: 'apple', inStock: true, image: '📱' },
        { id: 4, name: 'Samsung Galaxy S24', price: 899, category: 'phones', brand: 'samsung', inStock: true, image: '📱' },
        { id: 5, name: 'Dell XPS 15', price: 1799, category: 'laptops', brand: 'dell', inStock: true, image: '💻' },
        { id: 6, name: 'HP Spectre x360', price: 1499, category: 'laptops', brand: 'hp', inStock: false, image: '💻' },
        { id: 7, name: 'Samsung Galaxy Tab S9', price: 799, category: 'tablets', brand: 'samsung', inStock: true, image: '📱' },
        { id: 8, name: 'AirPods Pro', price: 249, category: 'accessories', brand: 'apple', inStock: true, image: '🎧' },
        { id: 9, name: 'Magic Mouse', price: 79, category: 'accessories', brand: 'apple', inStock: true, image: '🖱️' },
        { id: 10, name: 'Dell UltraSharp Monitor', price: 499, category: 'accessories', brand: 'dell', inStock: true, image: '🖥️' },
        { id: 11, name: 'HP Wireless Keyboard', price: 59, category: 'accessories', brand: 'hp', inStock: true, image: '⌨️' },
        { id: 12, name: 'Samsung Galaxy Buds', price: 149, category: 'accessories', brand: 'samsung', inStock: true, image: '🎧' }
    ];
}

function setupFilters() {
    // Search
    document.getElementById('search').addEventListener('input', applyFilters);
    
    // Dropdowns
    document.getElementById('category').addEventListener('change', applyFilters);
    document.getElementById('price-range').addEventListener('change', applyFilters);
    document.getElementById('sort').addEventListener('change', applyFilters);
    
    // Brand checkboxes
    document.querySelectorAll('[id^="brand-"]').forEach(checkbox => {
        checkbox.addEventListener('change', applyFilters);
    });
    
    // In stock checkbox
    document.getElementById('in-stock').addEventListener('change', applyFilters);
    
    // Clear filters
    document.getElementById('clear-filters').addEventListener('click', clearFilters);
    document.getElementById('reset-search')?.addEventListener('click', clearFilters);
}

function applyFilters() {
    const search = document.getElementById('search').value.toLowerCase();
    const category = document.getElementById('category').value;
    const priceRange = document.getElementById('price-range').value;
    const inStockOnly = document.getElementById('in-stock').checked;
    const sort = document.getElementById('sort').value;
    
    const selectedBrands = Array.from(document.querySelectorAll('[id^="brand-"]:checked'))
        .map(cb => cb.value);
    
    // Filter products
    filteredProducts = allProducts.filter(product => {
        if (search && !product.name.toLowerCase().includes(search)) return false;
        if (category && product.category !== category) return false;
        if (selectedBrands.length > 0 && !selectedBrands.includes(product.brand)) return false;
        if (inStockOnly && !product.inStock) return false;
        
        if (priceRange) {
            if (priceRange === '0-500' && product.price >= 500) return false;
            if (priceRange === '500-1000' && (product.price < 500 || product.price >= 1000)) return false;
            if (priceRange === '1000-2000' && (product.price < 1000 || product.price >= 2000)) return false;
            if (priceRange === '2000+' && product.price < 2000) return false;
        }
        
        return true;
    });
    
    // Sort products
    if (sort === 'price-low') {
        filteredProducts.sort((a, b) => a.price - b.price);
    } else if (sort === 'price-high') {
        filteredProducts.sort((a, b) => b.price - a.price);
    } else if (sort === 'name') {
        filteredProducts.sort((a, b) => a.name.localeCompare(b.name));
    }
    
    displayProducts();
}

function clearFilters() {
    document.getElementById('search').value = '';
    document.getElementById('category').value = '';
    document.getElementById('price-range').value = '';
    document.getElementById('sort').value = 'featured';
    document.getElementById('in-stock').checked = false;
    document.querySelectorAll('[id^="brand-"]').forEach(cb => cb.checked = false);
    
    filteredProducts = [...allProducts];
    displayProducts();
}

function displayProducts() {
    const grid = document.getElementById('products-grid');
    const noResults = document.getElementById('no-results');
    const resultsCount = document.getElementById('results-count');
    
    if (filteredProducts.length === 0) {
        grid.style.display = 'none';
        noResults.style.display = 'block';
        resultsCount.textContent = 'No products found';
        return;
    }
    
    grid.style.display = 'grid';
    noResults.style.display = 'none';
    resultsCount.textContent = `Showing ${filteredProducts.length} product${filteredProducts.length !== 1 ? 's' : ''}`;
    
    grid.innerHTML = filteredProducts.map(product => `
        <div class="product-card" data-product-id="${product.id}">
            <div class="product-image">${product.image}</div>
            <h3>${product.name}</h3>
            <p class="product-price">$${product.price.toFixed(2)}</p>
            <p class="product-stock ${product.inStock ? 'in-stock' : 'out-of-stock'}">
                ${product.inStock ? '✓ In Stock' : '✗ Out of Stock'}
            </p>
            <button 
                class="btn btn-primary btn-block add-to-cart-btn" 
                data-product='${JSON.stringify(product)}'
                ${!product.inStock ? 'disabled' : ''}>
                ${product.inStock ? 'Add to Cart' : 'Out of Stock'}
            </button>
        </div>
    `).join('');
    
    // Add event listeners to "Add to Cart" buttons
    document.querySelectorAll('.add-to-cart-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const product = JSON.parse(e.target.dataset.product);
            addToCart(product);
            
            // Visual feedback
            e.target.textContent = 'Added!';
            setTimeout(() => {
                e.target.textContent = 'Add to Cart';
            }, 1000);
        });
    });
}
