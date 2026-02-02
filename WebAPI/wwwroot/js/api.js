/**
 * LicenseHub API Client
 * Handles all API calls to the backend
 */

const API_BASE = '/api';

class ApiClient {
    constructor() {
        this.token = localStorage.getItem('authToken');
    }

    setToken(token) {
        this.token = token;
    if (token) {
            localStorage.setItem('authToken', token);
    } else {
       localStorage.removeItem('authToken');
    }
    }

    getHeaders() {
        const headers = {
  'Content-Type': 'application/json',
    };
        if (this.token) {
            headers['Authorization'] = `Bearer ${this.token}`;
        }
        return headers;
    }

    async request(endpoint, options = {}) {
      const url = `${API_BASE}${endpoint}`;
        const config = {
      ...options,
    headers: {
      ...this.getHeaders(),
                ...options.headers,
            },
     };

    try {
            const response = await fetch(url, config);
            
         // Handle 204 No Content
            if (response.status === 204) {
          return { success: true };
            }

         const data = await response.json();

         if (!response.ok) {
        throw new ApiError(data.message || data.title || 'Request failed', response.status, data);
      }

         return data;
        } catch (error) {
            if (error instanceof ApiError) {
                throw error;
          }
      throw new ApiError(error.message || 'Network error', 0);
        }
    }

    async get(endpoint) {
    return this.request(endpoint, { method: 'GET' });
    }

    async post(endpoint, body) {
     return this.request(endpoint, {
    method: 'POST',
  body: JSON.stringify(body),
        });
    }

    async put(endpoint, body) {
     return this.request(endpoint, {
            method: 'PUT',
  body: JSON.stringify(body),
        });
  }

    async delete(endpoint) {
  return this.request(endpoint, { method: 'DELETE' });
    }
}

class ApiError extends Error {
    constructor(message, status, data = null) {
        super(message);
      this.name = 'ApiError';
        this.status = status;
        this.data = data;
    }
}

// API Service modules
const api = new ApiClient();

const AuthService = {
    async login(email, password) {
        const response = await api.post('/Auth/Login', { email, password });
      if (response.token) {
        api.setToken(response.token);
}
        return response;
    },

    async register(firstName, lastName, email, password) {
        return api.post('/Auth/Register', { firstName, lastName, email, password });
    },

    async getCurrentUserId() {
   return api.get('/Auth/GetCurrent_UserId');
    },

    logout() {
     api.setToken(null);
        localStorage.removeItem('userEmail');
    },

    isLoggedIn() {
        return !!api.token;
    }
};

const ProductService = {
    async getAll() {
        return api.get('/Products');
    },

    async getById(id) {
  return api.get(`/Product/${id}`);
    },

    async create(product) {
  return api.post('/Product', product);
    }
};

const BasketService = {
    getBasketId() {
        let basketId = localStorage.getItem('basketId');
        if (!basketId) {
            basketId = crypto.randomUUID();
            localStorage.setItem('basketId', basketId);
    }
     return basketId;
    },

    resetBasket() {
  const newId = crypto.randomUUID();
        localStorage.setItem('basketId', newId);
    return newId;
    },

    async get(basketId) {
        return api.get(`/Basket/${basketId}`);
    },

    async addItem(basketId, productId, quantity = 1) {
        return api.post(`/Basket/${basketId}/items`, { productId, quantity });
    },

    async updateQuantity(basketId, productId, quantity) {
        return api.put(`/Basket/${basketId}/items/${productId}`, { quantity });
    },

    async removeItem(basketId, productId) {
        return api.delete(`/Basket/${basketId}/items/${productId}`);
    }
};

const OrderService = {
    async place(basketId, paymentType = 'Card') {
        return api.post('/Order', { basketId, paymentType });
    },

    async get(orderId) {
 return api.get(`/Order/${orderId}`);
    },

    async markPaid(orderId) {
 return api.post(`/Order/${orderId}/mark-paid`);
    }
};

const PaymentService = {
    async requestPayment(orderId) {
   return api.post(`/Payment/${orderId}/request`);
    },

    async webhook(sessionId, success, reason = null) {
        return api.post('/Payment/webhook', { sessionId, success, reason });
    }
};

const LicenseService = {
    async getAll() {
        return api.get('/License/GetAllLicenses');
    },

    async getForCurrentUser() {
        return api.get('/License/GetAllLicensesForCurrentUser');
    },

    async getById(licenseId) {
  return api.get(`/License/GetLicenseById/${licenseId}`);
    },

    async activate(licenseId) {
        return api.post('/License/ActivateLicense', { licenseId });
    },

 async deactivate(licenseId) {
        return api.post('/License/DeactivateLicense', { licenseId });
    },

    async generateKey(licenseId) {
      return api.post('/License/GenerateKey', { licenseId });
    },

    async obtainKey(licenseId) {
        return api.post('/License/ObtainKey', { licenseId });
  },

    async checkExpiration(licenseId) {
        return api.get(`/License/CheckLicenseExpiration/${licenseId}`);
    },

    async requestRenewal(licenseId) {
        return api.post('/License/RequestLicenseRenewal', { licenseId });
    }
};

// Export for global use
window.api = api;
window.AuthService = AuthService;
window.ProductService = ProductService;
window.BasketService = BasketService;
window.OrderService = OrderService;
window.PaymentService = PaymentService;
window.LicenseService = LicenseService;
