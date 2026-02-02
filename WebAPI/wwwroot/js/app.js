/**
 * LicenseHub Demo Application
 * Main application logic
 */

// Application State
const state = {
    currentPage: 'products',
    products: [],
    basket: { items: [], total: null },
    licenses: [],
    orders: [],
    currentOrderId: null
};

// Product icons based on name (for demo purposes)
// Using text/SVG based icons for better compatibility
const productIcons = {
    'windows': '\uD83E\uDE9F',
    'office': '\uD83D\uDCCA',
    'photoshop': '\uD83C\uDFA8',
    'visual studio': '\uD83D\uDCBB',
    'adobe': '\uD83C\uDFA8',
    'antivirus': '\uD83D\uDEE1',
    'game': '\uD83C\uDFAE',
    'default': '\uD83D\uDCE6'
};

function getProductIcon(name) {
    const lowerName = name.toLowerCase();
    for (const [key, icon] of Object.entries(productIcons)) {
  if (lowerName.includes(key)) return icon;
    }
  return productIcons.default;
}

// DOM Elements
const elements = {
    // Navigation
    navLinks: document.querySelectorAll('.nav-link'),
    navLicenses: document.getElementById('nav-licenses'),
    navOrders: document.getElementById('nav-orders'),
    
    // Auth
    authButtons: document.getElementById('auth-buttons'),
    userInfo: document.getElementById('user-info'),
    userEmail: document.getElementById('user-email'),
    loginBtn: document.getElementById('login-btn'),
    registerBtn: document.getElementById('register-btn'),
    logoutBtn: document.getElementById('logout-btn'),
    
    // Cart
    cartBtn: document.getElementById('cart-btn'),
  cartCount: document.getElementById('cart-count'),
  cartSidebar: document.getElementById('cart-sidebar'),
    cartItems: document.getElementById('cart-items'),
    cartTotal: document.getElementById('cart-total-amount'),
    closeCart: document.getElementById('close-cart'),
    checkoutBtn: document.getElementById('checkout-btn'),
    sidebarOverlay: document.getElementById('sidebar-overlay'),
    
    // Pages
    productsGrid: document.getElementById('products-grid'),
    licensesList: document.getElementById('licenses-list'),
    ordersList: document.getElementById('orders-list'),
    
    // Modals
    loginModal: document.getElementById('login-modal'),
    registerModal: document.getElementById('register-modal'),
    licenseModal: document.getElementById('license-modal'),
    orderModal: document.getElementById('order-modal'),

    // Forms
  loginForm: document.getElementById('login-form'),
    registerForm: document.getElementById('register-form'),
    loginError: document.getElementById('login-error'),
    registerError: document.getElementById('register-error'),
    
    // Order
    orderIdSpan: document.getElementById('order-id'),
    simulatePaymentBtn: document.getElementById('simulate-payment-btn')
};

// ========================================
// Toast Notifications
// ========================================

function showToast(message, type = 'info') {
    const container = document.getElementById('toast-container');
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    const icon = type === 'success' ? '\u2713' : type === 'error' ? '\u2717' : '\u2139';
    toast.innerHTML = `
        <span>${icon}</span>
        <span>${message}</span>
    `;
    container.appendChild(toast);
    
    setTimeout(() => {
        toast.style.animation = 'slideIn 0.3s ease reverse';
        setTimeout(() => toast.remove(), 300);
  }, 3000);
}

// ========================================
// Modal Management
// ========================================

function openModal(modal) {
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function closeModal(modal) {
    modal.classList.remove('active');
    document.body.style.overflow = '';
}

function closeAllModals() {
    document.querySelectorAll('.modal').forEach(modal => closeModal(modal));
}

// ========================================
// Page Navigation
// ========================================

function navigateTo(page) {
    state.currentPage = page;
    
    // Update nav links
    elements.navLinks.forEach(link => {
        link.classList.toggle('active', link.dataset.page === page);
    });
    
    // Show/hide pages
    document.querySelectorAll('.page').forEach(p => {
   p.classList.toggle('active', p.id === `page-${page}`);
    });
    
 // Load data for page
    switch (page) {
        case 'products':
            loadProducts();
  break;
        case 'licenses':
  loadLicenses();
 break;
 case 'orders':
            loadOrders();
            break;
    }
}

// ========================================
// Products
// ========================================

async function loadProducts() {
    try {
        elements.productsGrid.innerHTML = '<div class="loading">Loading products...</div>';
 const response = await ProductService.getAll();
        state.products = response.products || response || [];
        renderProducts();
    } catch (error) {
 console.error('Failed to load products:', error);
        elements.productsGrid.innerHTML = `
 <div class="empty-state">
                <span class="empty-icon">\u274C</span>
         <p>Failed to load products</p>
      <button class="btn btn-primary" onclick="loadProducts()">Retry</button>
      </div>
      `;
 }
}

function renderProducts() {
    if (state.products.length === 0) {
        elements.productsGrid.innerHTML = `
       <div class="empty-state">
    <span class="empty-icon">\uD83D\uDCE6</span>
    <p>No products available</p>
  <p style="margin-top: 1rem; font-size: 0.875rem;">
 Create products via the <a href="/swagger" target="_blank">API</a>
                </p>
            </div>
        `;
        return;
    }
  
    elements.productsGrid.innerHTML = state.products.map(product => `
     <div class="product-card" data-product-id="${product.id}">
     <div class="product-icon">${getProductIcon(product.name)}</div>
         <div class="product-name">${escapeHtml(product.name)}</div>
            <div class="product-description">${escapeHtml(product.description || 'Digital license')}</div>
          <div class="product-footer">
     <div class="product-price">${formatMoney(product.price)}</div>
      <button class="btn btn-primary add-to-cart-btn" data-product-id="${product.id}">
                Add to Cart
     </button>
            </div>
   </div>
    `).join('');
    
    // Add event listeners
    document.querySelectorAll('.add-to-cart-btn').forEach(btn => {
btn.addEventListener('click', () => addToCart(btn.dataset.productId));
    });
}

async function addToCart(productId) {
    try {
        const basketId = BasketService.getBasketId();
        await BasketService.addItem(basketId, productId, 1);
        await loadBasket();
        showToast('Product added to cart', 'success');
 } catch (error) {
        console.error('Failed to add to cart:', error);
        showToast('Failed to add product to cart', 'error');
    }
}

// ========================================
// Cart / Basket
// ========================================

async function loadBasket() {
    try {
    const basketId = BasketService.getBasketId();
        const basket = await BasketService.get(basketId);
    state.basket = basket;
        renderCart();
    } catch (error) {
   // Basket might not exist yet, that's okay
        state.basket = { items: [], total: null };
        renderCart();
 }
}

function renderCart() {
    const items = state.basket.items || [];
    elements.cartCount.textContent = items.reduce((sum, item) => sum + item.quantity, 0);
    
    if (items.length === 0) {
        elements.cartItems.innerHTML = `
        <div class="empty-state">
 <span class="empty-icon">\uD83D\uDED2</span>
    <p>Your cart is empty</p>
            </div>
        `;
  elements.cartTotal.textContent = '$0.00';
        elements.checkoutBtn.disabled = true;
        return;
    }
    
    elements.cartItems.innerHTML = items.map(item => `
      <div class="cart-item" data-product-id="${item.productId}">
            <div class="cart-item-info">
    <div class="cart-item-name">${escapeHtml(item.productName)}</div>
         <div class="cart-item-price">${formatMoney(item.unitPrice)}</div>
  </div>
   <div class="cart-item-quantity">
       <button class="quantity-btn decrease-qty" data-product-id="${item.productId}">\u2212</button>
          <span>${item.quantity}</span>
    <button class="quantity-btn increase-qty" data-product-id="${item.productId}">+</button>
          </div>
        </div>
    `).join('');
    
    elements.cartTotal.textContent = formatMoney(state.basket.total);
    elements.checkoutBtn.disabled = false;
    
    // Add event listeners for quantity buttons
    document.querySelectorAll('.decrease-qty').forEach(btn => {
    btn.addEventListener('click', () => updateCartItemQuantity(btn.dataset.productId, -1));
    });
    document.querySelectorAll('.increase-qty').forEach(btn => {
      btn.addEventListener('click', () => updateCartItemQuantity(btn.dataset.productId, 1));
 });
}

async function updateCartItemQuantity(productId, delta) {
    const item = state.basket.items.find(i => i.productId === productId);
    if (!item) return;
    
    const newQuantity = item.quantity + delta;
    const basketId = BasketService.getBasketId();
    
    try {
        if (newQuantity <= 0) {
            await BasketService.removeItem(basketId, productId);
 showToast('Item removed from cart', 'info');
        } else {
 await BasketService.updateQuantity(basketId, productId, newQuantity);
   }
        await loadBasket();
    } catch (error) {
 console.error('Failed to update quantity:', error);
        showToast('Failed to update quantity', 'error');
    }
}

function openCart() {
    elements.cartSidebar.classList.add('open');
    elements.sidebarOverlay.classList.add('active');
}

function closeCart() {
    elements.cartSidebar.classList.remove('open');
    elements.sidebarOverlay.classList.remove('active');
}

// ========================================
// Checkout & Orders
// ========================================

async function checkout() {
    if (!AuthService.isLoggedIn()) {
        showToast('Please login to checkout', 'info');
  openModal(elements.loginModal);
        return;
    }

    try {
        const basketId = BasketService.getBasketId();
        const orderId = await OrderService.place(basketId);
   state.currentOrderId = orderId;
 elements.orderIdSpan.textContent = orderId;
        
        closeCart();
      openModal(elements.orderModal);
        
        // Reset basket
        BasketService.resetBasket();
        state.basket = { items: [], total: null };
        renderCart();
        
        showToast('Order placed successfully!', 'success');
    } catch (error) {
        console.error('Failed to place order:', error);
 showToast('Failed to place order: ' + error.message, 'error');
    }
}

async function simulatePayment() {
    if (!state.currentOrderId) return;
    
    try {
        // Request payment session
        const session = await PaymentService.requestPayment(state.currentOrderId);
        
        // Simulate successful payment via webhook
        await PaymentService.webhook(session.sessionId, true);
        
     showToast('Payment successful! Licenses generated.', 'success');
  closeAllModals();
     
        // Navigate to licenses page
    navigateTo('licenses');
    } catch (error) {
        console.error('Failed to simulate payment:', error);
        showToast('Payment simulation failed: ' + error.message, 'error');
    }
}

async function loadOrders() {
    // Note: This would require an endpoint to get user's orders
    // For now, we'll show a placeholder
    elements.ordersList.innerHTML = `
        <div class="empty-state">
  <span class="empty-icon">\uD83D\uDCE6</span>
<p>Order history coming soon</p>
            <p style="margin-top: 0.5rem; font-size: 0.875rem;">
                View orders via the <a href="/swagger" target="_blank">API</a>
     </p>
        </div>
    `;
}

// ========================================
// Licenses
// ========================================

async function loadLicenses() {
    if (!AuthService.isLoggedIn()) {
  elements.licensesList.innerHTML = `
          <div class="empty-state">
     <span class="empty-icon">\uD83D\uDD10</span>
     <p>Please login to view your licenses</p>
         </div>
     `;
        return;
    }
    
    try {
        elements.licensesList.innerHTML = '<div class="loading">Loading licenses...</div>';
        const response = await LicenseService.getForCurrentUser();
        state.licenses = response.licenses || response || [];
    renderLicenses();
    } catch (error) {
     console.error('Failed to load licenses:', error);
        elements.licensesList.innerHTML = `
            <div class="empty-state">
    <span class="empty-icon">\u274C</span>
        <p>Failed to load licenses</p>
  <button class="btn btn-primary" onclick="loadLicenses()">Retry</button>
  </div>
 `;
    }
}

function renderLicenses() {
    if (state.licenses.length === 0) {
        elements.licensesList.innerHTML = `
       <div class="empty-state">
     <span class="empty-icon">\uD83D\uDD11</span>
         <p>No licenses yet</p>
         <p style="margin-top: 0.5rem; font-size: 0.875rem;">
   Purchase products to get your licenses
  </p>
        </div>
        `;
        return;
    }
    
    elements.licensesList.innerHTML = state.licenses.map(license => {
      const isExpired = new Date(license.validTo) < new Date();
        const status = isExpired ? 'expired' : 'active';
        
        return `
          <div class="license-card" data-license-id="${license.id}">
            <div class="license-info">
      <div class="license-name">${escapeHtml(license.name)}</div>
     <div class="license-dates">
               Valid: ${formatDate(license.validFrom)} - ${formatDate(license.validTo)}
           </div>
                </div>
                <span class="license-status ${status}">${status}</span>
      <div class="license-actions">
       <button class="btn btn-outline btn-sm view-license-btn" data-license-id="${license.id}">
    View Details
          </button>
     ${!isExpired ? `
    <button class="btn btn-primary btn-sm obtain-key-btn" data-license-id="${license.id}">
                Obtain Key
   </button>
        ` : `
        <button class="btn btn-success btn-sm renew-license-btn" data-license-id="${license.id}">
           Renew
      </button>
           `}
     </div>
 </div>
        `;
    }).join('');
    
    // Add event listeners
    document.querySelectorAll('.view-license-btn').forEach(btn => {
        btn.addEventListener('click', () => viewLicenseDetails(btn.dataset.licenseId));
  });
    document.querySelectorAll('.obtain-key-btn').forEach(btn => {
        btn.addEventListener('click', () => obtainKey(btn.dataset.licenseId));
    });
    document.querySelectorAll('.renew-license-btn').forEach(btn => {
        btn.addEventListener('click', () => renewLicense(btn.dataset.licenseId));
    });
}

async function viewLicenseDetails(licenseId) {
    try {
        const license = await LicenseService.getById(licenseId);
        console.log('License details:', license);
        console.log('License keys:', license.license.keys);
        const detailsContainer = document.getElementById('license-details');
        const isExpired = new Date(license.license.validTo) < new Date();

     detailsContainer.innerHTML = `
            <div class="license-detail-header">
              <h3>${escapeHtml(license.license.name)}</h3>
                <span class="license-status ${isExpired ? 'expired' : 'active'}">
 ${isExpired ? 'Expired' : 'Active'}
  </span>
            </div>
            <div class="detail-grid">
     <div class="detail-item">
   <label>Valid From</label>
      <span>${formatDate(license.license.validFrom)}</span>
             </div>
          <div class="detail-item">
       <label>Valid To</label>
   <span>${formatDate(license.license.validTo)}</span>
             </div>
            </div>
       <div class="license-keys">
     <h4>\uD83D\uDD11 License Keys (${license.license.keys?.length ?? 0})</h4>
${(license.license.keys ?? []).length > 0 ? 
         license.license.keys.map(key => `
      <div class="key-item">
             <span class="key-value">${escapeHtml(key.value || key)}</span>
           <button class="btn btn-outline copy-btn" onclick="copyToClipboard('${escapeHtml(key.value || key)}')">
                Copy
   </button>
       </div>
        `).join('') : 
                  '<p style="color: var(--text-muted);">No keys generated yet. Click "Obtain Key" to generate one.</p>'
      }
       </div>
   `;
        
        openModal(elements.licenseModal);
    } catch (error) {
        console.error('Failed to load license details:', error);
        showToast('Failed to load license details', 'error');
    }
}

async function obtainKey(licenseId) {
    try {
        await LicenseService.generateKey(licenseId);
        showToast('Key obtained successfully!', 'success');
        loadLicenses();
    } catch (error) {
        console.error('Failed to obtain key:', error);
showToast('Failed to obtain key: ' + error.message, 'error');
  }
}

async function renewLicense(licenseId) {
    try {
 await LicenseService.requestRenewal(licenseId);
      showToast('Renewal request submitted!', 'success');
  loadLicenses();
    } catch (error) {
        console.error('Failed to renew license:', error);
        showToast('Failed to renew license: ' + error.message, 'error');
    }
}

// ========================================
// Authentication
// ========================================

async function handleLogin(e) {
    e.preventDefault();
    
    const email = document.getElementById('login-email').value;
    const password = document.getElementById('login-password').value;
    
    try {
   elements.loginError.textContent = '';
        const response = await AuthService.login(email, password);
    
        localStorage.setItem('userEmail', email);
        updateAuthUI(true, email);
        closeModal(elements.loginModal);
   showToast('Welcome back!', 'success');
  
        // Refresh current page data
        navigateTo(state.currentPage);
    } catch (error) {
        console.error('Login failed:', error);
        elements.loginError.textContent = error.message || 'Login failed. Please check your credentials.';
    }
}

async function handleRegister(e) {
    e.preventDefault();
    
    const firstName = document.getElementById('register-firstname').value;
    const lastName = document.getElementById('register-lastname').value;
  const email = document.getElementById('register-email').value;
    const password = document.getElementById('register-password').value;
    
    try {
 elements.registerError.textContent = '';
        await AuthService.register(firstName, lastName, email, password);
        
        showToast('Account created! Please login.', 'success');
  closeModal(elements.registerModal);
        openModal(elements.loginModal);
        
        // Pre-fill login email
        document.getElementById('login-email').value = email;
    } catch (error) {
        console.error('Registration failed:', error);
        elements.registerError.textContent = error.message || 'Registration failed. Please try again.';
    }
}

function handleLogout() {
    AuthService.logout();
    updateAuthUI(false);
    showToast('Logged out successfully', 'info');
  navigateTo('products');
}

function updateAuthUI(isLoggedIn, email = '') {
  elements.authButtons.style.display = isLoggedIn ? 'none' : 'flex';
    elements.userInfo.style.display = isLoggedIn ? 'flex' : 'none';
    elements.userEmail.textContent = email;
    elements.navLicenses.style.display = isLoggedIn ? 'block' : 'none';
    elements.navOrders.style.display = isLoggedIn ? 'block' : 'none';
}

// ========================================
// Utility Functions
// ========================================

function formatMoney(money) {
    if (!money) return '$0.00';
const amount = typeof money === 'object' ? money.amount : money;
    const currency = typeof money === 'object' ? money.currency : 'USD';
    
    const symbol = currency === 'EUR' ? '\u20AC' : currency === 'GBP' ? '\u00A3' : '$';
    return `${symbol}${parseFloat(amount).toFixed(2)}`;
}

function formatDate(dateString) {
    if (!dateString) return 'N/A';
 return new Date(dateString).toLocaleDateString('en-US', {
     year: 'numeric',
month: 'short',
 day: 'numeric'
    });
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
div.textContent = text;
    return div.innerHTML;
}

function copyToClipboard(text) {
    navigator.clipboard.writeText(text).then(() => {
        showToast('Copied to clipboard!', 'success');
    }).catch(() => {
        showToast('Failed to copy', 'error');
    });
}

// ========================================
// Event Listeners
// ========================================

function initEventListeners() {
    // Navigation
    elements.navLinks.forEach(link => {
    link.addEventListener('click', (e) => {
  e.preventDefault();
            navigateTo(link.dataset.page);
        });
    });
    
    // Auth buttons
    elements.loginBtn.addEventListener('click', () => openModal(elements.loginModal));
    elements.registerBtn.addEventListener('click', () => openModal(elements.registerModal));
    elements.logoutBtn.addEventListener('click', handleLogout);
    
    // Modal switches
    document.getElementById('show-register').addEventListener('click', (e) => {
        e.preventDefault();
closeModal(elements.loginModal);
        openModal(elements.registerModal);
    });
    document.getElementById('show-login').addEventListener('click', (e) => {
      e.preventDefault();
        closeModal(elements.registerModal);
        openModal(elements.loginModal);
    });
    
    // Forms
    elements.loginForm.addEventListener('submit', handleLogin);
    elements.registerForm.addEventListener('submit', handleRegister);
    
    // Cart
    elements.cartBtn.addEventListener('click', openCart);
    elements.closeCart.addEventListener('click', closeCart);
    elements.sidebarOverlay.addEventListener('click', closeCart);
    elements.checkoutBtn.addEventListener('click', checkout);
 
    // Order modal
    elements.simulatePaymentBtn.addEventListener('click', simulatePayment);
    
    // Close modals
    document.querySelectorAll('.modal-close').forEach(btn => {
        btn.addEventListener('click', () => {
        const modal = btn.closest('.modal');
            if (modal) closeModal(modal);
  });
    });
    
// Close modal on overlay click
    document.querySelectorAll('.modal').forEach(modal => {
        modal.addEventListener('click', (e) => {
      if (e.target === modal) closeModal(modal);
        });
    });
    
// Keyboard shortcuts
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') {
            closeAllModals();
    closeCart();
        }
    });
}

// ========================================
// Initialization
// ========================================

async function init() {
    initEventListeners();
    
    // Check if user is already logged in
    if (AuthService.isLoggedIn()) {
        const email = localStorage.getItem('userEmail') || 'User';
        updateAuthUI(true, email);
    }
    
    // Load initial data
    await loadProducts();
    await loadBasket();
}

// Start the app
document.addEventListener('DOMContentLoaded', init);
