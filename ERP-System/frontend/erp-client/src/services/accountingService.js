import api from './api';

export const accountingService = {
  // Categories
  getCategories: () => api.get('/accounting/categories'),
  createCategory: (data) => api.post('/accounting/categories', data),

  // Accounts
  getAccountTree: () => api.get('/accounting/accounts/tree'),
  getAccounts: (params) => api.get('/accounting/accounts', { params }),
  getAccountById: (id) => api.get(`/accounting/accounts/${id}`),
  searchAccounts: (term) => api.get('/accounting/accounts/search', { params: { term } }),
  createAccount: (data) => api.post('/accounting/accounts', data),
  updateAccount: (id, data) => api.put(`/accounting/accounts/${id}`, data),
  deleteAccount: (id) => api.delete(`/accounting/accounts/${id}`),
  getAccountStatement: (id, from, to) => api.get(`/accounting/accounts/${id}/statement`, { params: { from, to } }),

  // Journal Entries
  getJournalEntries: (params) => api.get('/accounting/journalentries', { params }),
  getJournalEntryById: (id) => api.get(`/accounting/journalentries/${id}`),
  createJournalEntry: (data) => api.post('/accounting/journalentries', data),
  postJournalEntry: (id) => api.post(`/accounting/journalentries/${id}/post`),
  reverseJournalEntry: (id) => api.post(`/accounting/journalentries/${id}/reverse`),
  deleteJournalEntry: (id) => api.delete(`/accounting/journalentries/${id}`),

  // Fiscal Months
  getFiscalMonths: () => api.get('/accounting/fiscal-months'),
  createFiscalMonth: (data) => api.post('/accounting/fiscal-months', data),
  closeFiscalMonth: (id) => api.post(`/accounting/fiscal-months/${id}/close`),

  // Reports
  getTrialBalance: (month, year) => api.get('/accounting/reports/trial-balance', { params: { month, year } }),
  getIncomeStatement: (month, year) => api.get('/accounting/reports/income-statement', { params: { month, year } }),
  exportTrialBalance: (month, year) => api.get('/accounting/reports/trial-balance/export', {
    params: { month, year },
    responseType: 'blob'
  }),
};
