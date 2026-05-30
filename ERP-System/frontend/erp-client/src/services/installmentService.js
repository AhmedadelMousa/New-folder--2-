import api from './api';

export const installmentService = {
  getClients: (params) => api.get('/installments/clients', { params }),
  getClientById: (id) => api.get(`/installments/clients/${id}`),
  createClient: (data) => api.post('/installments/clients', data),
  updateClient: (id, data) => api.put(`/installments/clients/${id}`, data),
  deleteClient: (id) => api.delete(`/installments/clients/${id}`),

  getApartments: (params) => api.get('/installments/apartments', { params }),
  getApartmentById: (id) => api.get(`/installments/apartments/${id}`),
  createApartment: (data) => api.post('/installments/apartments', data),
  updateApartment: (id, data) => api.put(`/installments/apartments/${id}`, data),
  assignApartment: (apartmentId, clientId) => api.post(`/installments/apartments/${apartmentId}/assign/${clientId}`),

  getInstallmentPlan: (id) => api.get(`/installments/plans/${id}`),
  getApartmentPlan: (apartmentId) => api.get(`/installments/apartments/${apartmentId}/plan`),
  createInstallmentPlan: (data) => api.post('/installments/plans', data),
  getInstallments: (planId) => api.get(`/installments/plans/${planId}/installments`),
  getUpcoming: (days) => api.get('/installments/upcoming', { params: { days } }),
  getOverdue: () => api.get('/installments/overdue'),

  recordPayment: (data) => api.post('/installments/payments', data),
  getPayments: (params) => api.get('/installments/payments', { params }),
  getClientSummary: (clientId, apartmentId) => api.get(`/installments/clients/${clientId}/apartments/${apartmentId}/summary`),
  exportReport: (clientId) => api.get('/installments/export', { params: { clientId }, responseType: 'blob' }),
};
