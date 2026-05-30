import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { BarChart3, Download, TrendingUp, TrendingDown } from 'lucide-react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend } from 'recharts';
import { accountingService } from '../../services/accountingService';
import StatCard from '../../components/common/StatCard';
import toast from 'react-hot-toast';

export default function AccountingReports() {
  const { t } = useTranslation();
  const now = new Date();
  const [month, setMonth] = useState(now.getMonth() + 1);
  const [year, setYear] = useState(now.getFullYear());
  const [trialBalance, setTrialBalance] = useState([]);
  const [incomeStatement, setIncomeStatement] = useState(null);
  const [loading, setLoading] = useState(true);
  const [tab, setTab] = useState('income');

  const load = async () => {
    setLoading(true);
    try {
      const [tbRes, incRes] = await Promise.all([
        accountingService.getTrialBalance(month, year),
        accountingService.getIncomeStatement(month, year)
      ]);
      setTrialBalance(tbRes.data.data);
      setIncomeStatement(incRes.data.data);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [month, year]);

  const handleExportTB = async () => {
    try {
      const res = await accountingService.exportTrialBalance(month, year);
      const url = URL.createObjectURL(res.data);
      const a = document.createElement('a'); a.href = url; a.download = `TrialBalance_${month}_${year}.xlsx`; a.click();
    } catch {}
  };

  const chartData = trialBalance.slice(0, 10).map(t => ({
    name: t.accountName.substring(0, 15),
    debit: t.periodDebit,
    credit: t.periodCredit
  }));

  const formatCurrency = (v) => `${(v / 1000).toFixed(0)}K`;

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <BarChart3 size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('accounting.reportsTitle')}</h1>
        </div>
        <div className="flex items-center gap-2">
          <select className="input-field w-auto" value={month} onChange={e => setMonth(parseInt(e.target.value))}>
            {Array.from({length: 12}, (_, i) => (
              <option key={i+1} value={i+1}>{new Date(2024, i, 1).toLocaleString('default', {month: 'long'})}</option>
            ))}
          </select>
          <select className="input-field w-auto" value={year} onChange={e => setYear(parseInt(e.target.value))}>
            {[2024, 2025, 2026].map(y => <option key={y} value={y}>{y}</option>)}
          </select>
          <button onClick={handleExportTB} className="btn-secondary flex items-center gap-2"><Download size={15} /> Export Trial Balance</button>
        </div>
      </div>

      {/* Income Statement Summary */}
      {incomeStatement && (
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <StatCard title="Total Revenue" value={`${incomeStatement.totalRevenue?.toLocaleString()} EGP`} icon={TrendingUp} color="green" />
          <StatCard title="Total Expenses" value={`${incomeStatement.totalExpenses?.toLocaleString()} EGP`} icon={TrendingDown} color="red" />
          <StatCard title="Net Income" value={`${incomeStatement.netIncome?.toLocaleString()} EGP`}
            icon={incomeStatement.netIncome >= 0 ? TrendingUp : TrendingDown}
            color={incomeStatement.netIncome >= 0 ? 'green' : 'red'} />
        </div>
      )}

      {/* Tabs */}
      <div className="flex gap-2">
        {['income', 'trial'].map(t => (
          <button key={t} onClick={() => setTab(t)}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors capitalize
              ${tab === t ? 'bg-primary-600 text-white' : 'bg-gray-100 dark:bg-gray-700 text-gray-600 dark:text-gray-300'}`}>
            {t === 'income' ? 'Income Statement' : 'Trial Balance'}
          </button>
        ))}
      </div>

      {tab === 'income' && incomeStatement && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          {/* Revenue */}
          <div className="card p-5">
            <h3 className="font-semibold text-green-700 dark:text-green-400 mb-3">Revenue Accounts</h3>
            <div className="space-y-2">
              {incomeStatement.revenueAccounts?.map((a, i) => (
                <div key={i} className="flex justify-between items-center py-2 border-b border-gray-100 dark:border-gray-700">
                  <span className="text-sm dark:text-gray-300">{a.name}</span>
                  <span className="font-semibold text-green-600">{a.currentBalance?.toLocaleString()} EGP</span>
                </div>
              ))}
              <div className="flex justify-between font-bold text-green-700 dark:text-green-400 pt-2">
                <span>Total Revenue</span>
                <span>{incomeStatement.totalRevenue?.toLocaleString()} EGP</span>
              </div>
            </div>
          </div>
          {/* Expenses */}
          <div className="card p-5">
            <h3 className="font-semibold text-red-600 dark:text-red-400 mb-3">Expense Accounts</h3>
            <div className="space-y-2">
              {incomeStatement.expenseAccounts?.map((a, i) => (
                <div key={i} className="flex justify-between items-center py-2 border-b border-gray-100 dark:border-gray-700">
                  <span className="text-sm dark:text-gray-300">{a.name}</span>
                  <span className="font-semibold text-red-500">{a.currentBalance?.toLocaleString()} EGP</span>
                </div>
              ))}
              <div className="flex justify-between font-bold text-red-600 dark:text-red-400 pt-2">
                <span>Total Expenses</span>
                <span>{incomeStatement.totalExpenses?.toLocaleString()} EGP</span>
              </div>
            </div>
            <div className="mt-4 p-3 bg-gray-50 dark:bg-gray-700 rounded-lg flex justify-between font-bold">
              <span className="dark:text-white">Net Income</span>
              <span className={incomeStatement.netIncome >= 0 ? 'text-green-600' : 'text-red-500'}>
                {incomeStatement.netIncome?.toLocaleString()} EGP
              </span>
            </div>
          </div>
        </div>
      )}

      {tab === 'trial' && (
        <div className="card">
          <div className="p-4">
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead>
                  <tr>
                    {['Account Code', 'Account Name', 'Type', 'Period Debit', 'Period Credit', 'Closing Debit', 'Closing Credit'].map(h => (
                      <th key={h} className="table-header">{h}</th>
                    ))}
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100 dark:divide-gray-700">
                  {loading ? (
                    <tr><td colSpan={7} className="text-center py-8 text-gray-400">Loading...</td></tr>
                  ) : trialBalance.map((row, i) => (
                    <tr key={i} className="hover:bg-gray-50 dark:hover:bg-gray-700/50">
                      <td className="table-cell font-mono text-xs">{row.accountCode}</td>
                      <td className="table-cell font-medium dark:text-white">{row.accountName}</td>
                      <td className="table-cell"><span className="badge-blue text-xs">{row.accountType}</span></td>
                      <td className="table-cell text-right text-blue-600 font-medium">{row.periodDebit > 0 ? row.periodDebit.toLocaleString() : '-'}</td>
                      <td className="table-cell text-right text-green-600 font-medium">{row.periodCredit > 0 ? row.periodCredit.toLocaleString() : '-'}</td>
                      <td className="table-cell text-right font-semibold">{row.closingDebit > 0 ? row.closingDebit.toLocaleString() : '-'}</td>
                      <td className="table-cell text-right font-semibold">{row.closingCredit > 0 ? row.closingCredit.toLocaleString() : '-'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
