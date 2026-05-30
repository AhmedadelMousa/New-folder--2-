import { Routes, Route, Navigate } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import { useAuthStore } from './store/authStore';
import DashboardLayout from './components/layout/DashboardLayout';
import Login from './pages/auth/Login';
import Dashboard from './pages/Dashboard';
import Employees from './pages/hr/Employees';
import Attendance from './pages/hr/Attendance';
import Salary from './pages/hr/Salary';
import OvertimeRules from './pages/hr/OvertimeRules';
import Accounts from './pages/accounting/Accounts';
import JournalEntries from './pages/accounting/JournalEntries';
import AccountingReports from './pages/accounting/Reports';
import Products from './pages/inventory/Products';
import StockTransactions from './pages/inventory/StockTransactions';
import InventoryReports from './pages/inventory/Reports';
import Clients from './pages/installments/Clients';
import Apartments from './pages/installments/Apartments';
import InstallmentPayments from './pages/installments/Payments';

function ProtectedRoute({ children }) {
  const { token } = useAuthStore();
  return token ? children : <Navigate to="/login" replace />;
}

export default function App() {
  const { darkMode } = useAuthStore();

  return (
    <div className={darkMode ? 'dark' : ''}>
      <Toaster position="top-right" toastOptions={{
        className: 'dark:bg-gray-800 dark:text-white',
        duration: 3000
      }} />
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="/" element={
          <ProtectedRoute>
            <DashboardLayout />
          </ProtectedRoute>
        }>
          <Route index element={<Dashboard />} />
          <Route path="hr">
            <Route path="employees" element={<Employees />} />
            <Route path="attendance" element={<Attendance />} />
            <Route path="salary" element={<Salary />} />
            <Route path="overtime-rules" element={<OvertimeRules />} />
          </Route>
          <Route path="accounting">
            <Route path="accounts" element={<Accounts />} />
            <Route path="journal-entries" element={<JournalEntries />} />
            <Route path="reports" element={<AccountingReports />} />
          </Route>
          <Route path="inventory">
            <Route path="products" element={<Products />} />
            <Route path="transactions" element={<StockTransactions />} />
            <Route path="reports" element={<InventoryReports />} />
          </Route>
          <Route path="installments">
            <Route path="clients" element={<Clients />} />
            <Route path="apartments" element={<Apartments />} />
            <Route path="payments" element={<InstallmentPayments />} />
          </Route>
        </Route>
      </Routes>
    </div>
  );
}
