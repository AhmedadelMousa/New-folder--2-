import api from './api';

export const inventoryService = {
  getCategories: () => api.get('/inventory/categories'),
  createCategory: (data) => api.post('/inventory/categories', data),
  getSuppliers: () => api.get('/inventory/suppliers'),
  createSupplier: (data) => api.post('/inventory/suppliers', data),
  updateSupplier: (id, data) => api.put(`/inventory/suppliers/${id}`, data),
  getWarehouses: () => api.get('/inventory/warehouses'),
  createWarehouse: (data) => api.post('/inventory/warehouses', data),

  getProducts: (params) => api.get('/inventory/products', { params }),
  getProductById: (id) => api.get(`/inventory/products/${id}`),
  searchProducts: (term) => api.get('/inventory/products/search', { params: { term } }),
  getLowStockProducts: () => api.get('/inventory/products/low-stock'),
  getStockSummary: () => api.get('/inventory/products/summary'),
  createProduct: (data) => api.post('/inventory/products', data),
  updateProduct: (id, data) => api.put(`/inventory/products/${id}`, data),
  deleteProduct: (id) => api.delete(`/inventory/products/${id}`),

  getTransactions: (params) => api.get('/inventory/transactions', { params }),
  createTransaction: (data) => api.post('/inventory/transactions', data),
  exportInventory: () => api.get('/inventory/export', { responseType: 'blob' }),
};
