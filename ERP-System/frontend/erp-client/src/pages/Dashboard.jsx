import { useEffect, useState } from 'react';
import { Users, Package, AlertTriangle, TrendingUp, DollarSign, Home, Calendar } from 'lucide-react';
import { BarChart, Bar, LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell, Legend } from 'recharts';
import StatCard from '../components/common/StatCard';
import { hrService } from '../services/hrService';
import { inventoryService } from '../services/inventoryService';
import { installmentService } from '../services/installmentService';
import { accountingService } from '../services/accountingService';
import { useAuthStore } from '../store/authStore';
import { useTranslation } from 'react-i18next';

const COLORS = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6'];

export default function Dashboard() {
  const { user } = useAuthStore();
  const { t, i18n } = useTranslation();
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const now = new Date();
  const month = now.getMonth() + 1;
  const year = now.getFullYear();

  useEffect(() => {
    const load = async () => {
      try {
        const [empRes, stockRes, overdueRes, incomeRes] = await Promise.allSettled([
          hrService.getEmployees({ pageNumber: 1, pageSize: 1 }),
          inventoryService.getStockSummary(),
          installmentService.getOverdue(),
          accountingService.getIncomeStatement(month, year)
        ]);

        setStats({
          employees: empRes.status === 'fulfilled' ? empRes.value.data.data.totalCount : 0,
          lowStock: stockRes.status === 'fulfilled' ? stockRes.value.data.data.lowStockProducts : 0,
          overdue: overdueRes.status === 'fulfilled' ? overdueRes.value.data.data.length : 0,
          revenue: incomeRes.status === 'fulfilled' ? incomeRes.value.data.data.totalRevenue : 0,
          expenses: incomeRes.status === 'fulfilled' ? incomeRes.value.data.data.totalExpenses : 0,
          netIncome: incomeRes.status === 'fulfilled' ? incomeRes.value.data.data.netIncome : 0,
          totalInventoryValue: stockRes.status === 'fulfilled' ? stockRes.value.data.data.totalInventoryValue : 0,
        });
      } catch {}
      finally { setLoading(false); }
    };
    load();
  }, []);

  const monthlyData = [
    { month: 'Jan', revenue: 85000, expenses: 62000 },
    { month: 'Feb', revenue: 92000, expenses: 68000 },
    { month: 'Mar', revenue: 78000, expenses: 71000 },
    { month: 'Apr', revenue: 95000, expenses: 65000 },
    { month: 'May', revenue: 110000, expenses: 72000 },
    { month: 'Jun', revenue: 98000, expenses: 69000 },
  ];

  const pieData = [
    { name: 'Salaries', value: 45 },
    { name: 'Rent', value: 20 },
    { name: 'Utilities', value: 10 },
    { name: 'Operations', value: 15 },
    { name: 'Other', value: 10 },
  ];

  const formatCurrency = (v) => new Intl.NumberFormat('en-EG', { style: 'currency', currency: 'EGP', maximumFractionDigits: 0 }).format(v);
  const hour = new Date().getHours();
  const greeting = hour < 12 ? t('dashboard.morning') : hour < 18 ? t('dashboard.afternoon') : t('dashboard.evening');
  const locale = i18n.language === 'ar' ? 'ar-EG' : 'en-US';

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900 dark:text-white">
            {greeting}، {user?.fullName?.split(' ')[0]}
          </h1>
          <p className="text-gray-500 dark:text-gray-400 text-sm mt-1">
            {new Date().toLocaleDateString(locale, { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })}
          </p>
        </div>
        <div className="flex items-center gap-2 px-4 py-2 bg-primary-50 dark:bg-primary-900/20 rounded-lg">
          <Calendar size={16} className="text-primary-600" />
          <span className="text-sm font-medium text-primary-700 dark:text-primary-400">
            {new Date().toLocaleString(locale, { month: 'long', year: 'numeric' })}
          </span>
        </div>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <StatCard title={t('dashboard.totalEmployees')} value={loading ? '...' : stats?.employees ?? 0} icon={Users} color="blue" subtitle={t('dashboard.activeEmployees')} />
        <StatCard title={t('dashboard.monthlyRevenue')} value={loading ? '...' : formatCurrency(stats?.revenue ?? 0)} icon={TrendingUp} color="green" trend={8.2} />
        <StatCard title={t('dashboard.lowStockAlerts')} value={loading ? '...' : stats?.lowStock ?? 0} icon={AlertTriangle} color="orange" subtitle={t('dashboard.productsBelowMin')} />
        <StatCard title={t('dashboard.overdueInstallments')} value={loading ? '...' : stats?.overdue ?? 0} icon={Home} color="red" subtitle={t('dashboard.requireAttention')} />
      </div>

      {/* Second row stats */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <StatCard title={t('dashboard.netIncome')} value={loading ? '...' : formatCurrency(stats?.netIncome ?? 0)} icon={DollarSign} color="green" />
        <StatCard title={t('dashboard.totalExpenses')} value={loading ? '...' : formatCurrency(stats?.expenses ?? 0)} icon={DollarSign} color="red" />
        <StatCard title={t('dashboard.inventoryValue')} value={loading ? '...' : formatCurrency(stats?.totalInventoryValue ?? 0)} icon={Package} color="blue" />
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Revenue vs Expenses */}
        <div className="lg:col-span-2 card p-5">
          <h3 className="font-semibold text-gray-900 dark:text-white mb-4">{t('dashboard.revenueVsExpenses')}</h3>
          <ResponsiveContainer width="100%" height={240}>
            <BarChart data={monthlyData} barGap={4}>
              <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" className="dark:stroke-gray-700" />
              <XAxis dataKey="month" tick={{ fontSize: 12 }} />
              <YAxis tick={{ fontSize: 12 }} tickFormatter={(v) => `${v/1000}K`} />
              <Tooltip formatter={(v) => formatCurrency(v)} />
              <Legend />
              <Bar dataKey="revenue" name={t('dashboard.revenue')} fill="#3b82f6" radius={[4,4,0,0]} />
              <Bar dataKey="expenses" name={t('dashboard.expenses')} fill="#f87171" radius={[4,4,0,0]} />
            </BarChart>
          </ResponsiveContainer>
        </div>

        {/* Expense Breakdown */}
        <div className="card p-5">
          <h3 className="font-semibold text-gray-900 dark:text-white mb-4">{t('dashboard.expenseBreakdown')}</h3>
          <ResponsiveContainer width="100%" height={240}>
            <PieChart>
              <Pie data={pieData} cx="50%" cy="50%" innerRadius={60} outerRadius={90} paddingAngle={3} dataKey="value">
                {pieData.map((_, i) => <Cell key={i} fill={COLORS[i % COLORS.length]} />)}
              </Pie>
              <Tooltip formatter={(v) => `${v}%`} />
              <Legend iconSize={10} wrapperStyle={{ fontSize: '11px' }} />
            </PieChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="card p-5">
        <h3 className="font-semibold text-gray-900 dark:text-white mb-4">{t('dashboard.quickActions')}</h3>
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
          {[
            { label: t('dashboard.uploadAttendance'), icon: Calendar, path: '/hr/attendance', color: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-400' },
            { label: t('dashboard.newJournalEntry'), icon: DollarSign, path: '/accounting/journal-entries', color: 'bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-400' },
            { label: t('dashboard.stockTransaction'), icon: Package, path: '/inventory/transactions', color: 'bg-orange-100 text-orange-700 dark:bg-orange-900/30 dark:text-orange-400' },
            { label: t('dashboard.recordPayment'), icon: Home, path: '/installments/payments', color: 'bg-purple-100 text-purple-700 dark:bg-purple-900/30 dark:text-purple-400' },
          ].map((action, i) => (
            <a key={i} href={action.path}
              className={`flex flex-col items-center gap-2 p-4 rounded-xl cursor-pointer hover:opacity-80 transition-opacity ${action.color}`}>
              <action.icon size={24} />
              <span className="text-sm font-medium text-center">{action.label}</span>
            </a>
          ))}
        </div>
      </div>
    </div>
  );
}
