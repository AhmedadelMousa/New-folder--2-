import api from './api';

export const hrService = {
  // Departments
  getDepartments: () => api.get('/hr/departments'),
  createDepartment: (data) => api.post('/hr/departments', data),

  // Employees
  getEmployees: (params) => api.get('/hr/employees', { params }),
  getEmployeeById: (id) => api.get(`/hr/employees/${id}`),
  searchEmployees: (term) => api.get('/hr/employees/search', { params: { term } }),
  createEmployee: (data) => api.post('/hr/employees', data),
  updateEmployee: (id, data) => api.put(`/hr/employees/${id}`, data),
  deleteEmployee: (id) => api.delete(`/hr/employees/${id}`),

  // Attendance
  getAttendance: (month, year, employeeId) => api.get('/hr/attendance', { params: { month, year, employeeId } }),
  getEmployeeAttendance: (id, month, year) => api.get(`/hr/attendance/employee/${id}`, { params: { month, year } }),
  getAttendanceSummary: (month, year) => api.get('/hr/attendance/summary', { params: { month, year } }),
  uploadAttendance: (formData) => api.post('/hr/attendance/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  }),
  exportAttendance: (month, year) => api.get('/hr/attendance/export', {
    params: { month, year, format: 'excel' },
    responseType: 'blob'
  }),

  // Overtime Rules
  getOvertimeRules: () => api.get('/hr/overtime-rules'),
  getOvertimeRuleByEmployee: (id) => api.get(`/hr/overtime-rules/employee/${id}`),
  createUpdateOvertimeRule: (data) => api.post('/hr/overtime-rules', data),

  // Salary
  getSalaries: (month, year) => api.get('/hr/salary', { params: { month, year } }),
  getEmployeeSalary: (id, month, year) => api.get(`/hr/salary/employee/${id}`, { params: { month, year } }),
  calculateSalaries: (month, year) => api.post('/hr/salary/calculate', { month, year }),
  adjustSalary: (data, month, year) => api.post('/hr/salary/adjust', data, { params: { month, year } }),
  markSalaryPaid: (id) => api.post(`/hr/salary/${id}/mark-paid`),
  exportSalary: (month, year) => api.get('/hr/salary/export', {
    params: { month, year, format: 'excel' },
    responseType: 'blob'
  }),
};
