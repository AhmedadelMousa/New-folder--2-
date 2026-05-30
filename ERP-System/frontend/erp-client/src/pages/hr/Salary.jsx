import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { DollarSign, Calculator, Download, CheckCircle, Search } from 'lucide-react';
import Table from '../../components/common/Table';
import StatCard from '../../components/common/StatCard';
import Modal from '../../components/common/Modal';
import { hrService } from '../../services/hrService';
import toast from 'react-hot-toast';

export default function Salary() {
  const { t } = useTranslation();
  const now = new Date();
  const [month, setMonth] = useState(now.getMonth() + 1);
  const [year, setYear] = useState(now.getFullYear());
  const [salaries, setSalaries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [calculating, setCalculating] = useState(false);
  const [search, setSearch] = useState('');
  const [adjustModal, setAdjustModal] = useState(false);
  const [adjustForm, setAdjustForm] = useState({ employeeId: '', deductions: 0, bonuses: 0, notes: '' });

  const load = async () => {
    setLoading(true);
    try {
      const res = await hrService.getSalaries(month, year);
      setSalaries(res.data.data);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [month, year]);

  const handleCalculate = async () => {
    if (!confirm(`Calculate salaries for ${month}/${year}? This will recalculate all employee salaries.`)) return;
    setCalculating(true);
    try {
      const res = await hrService.calculateSalaries(month, year);
      toast.success(`Calculated ${res.data.data.length} salary records`);
      load();
    } catch {}
    finally { setCalculating(false); }
  };

  const handleMarkPaid = async (id) => {
    try { await hrService.markSalaryPaid(id); toast.success('Salary marked as paid'); load(); } catch {}
  };

  const handleExport = async () => {
    try {
      const res = await hrService.exportSalary(month, year);
      const url = URL.createObjectURL(res.data);
      const a = document.createElement('a'); a.href = url;
      a.download = `Salary_${month}_${year}.xlsx`; a.click();
    } catch {}
  };

  const openAdjust = (salary) => {
    setAdjustForm({ employeeId: salary.employeeId, deductions: salary.deductions, bonuses: salary.bonuses, notes: '' });
    setAdjustModal(true);
  };

  const handleAdjust = async (e) => {
    e.preventDefault();
    try {
      await hrService.adjustSalary(adjustForm, month, year);
      toast.success('Salary adjusted'); setAdjustModal(false); load();
    } catch {}
  };

  const filtered = salaries.filter(s =>
    s.employeeName?.toLowerCase().includes(search.toLowerCase()) ||
    s.employeeCode?.toLowerCase().includes(search.toLowerCase())
  );

  const totalNet = salaries.reduce((s, r) => s + r.netSalary, 0);
  const totalOT = salaries.reduce((s, r) => s + r.overtimeAmount, 0);
  const paid = salaries.filter(s => s.isPaid).length;

  const columns = [
    { header: 'Code', render: r => <span className="font-mono text-xs text-gray-500">{r.employeeCode}</span> },
    { header: 'Employee', render: r => <div><div className="font-medium dark:text-white">{r.employeeName}</div><div className="text-xs text-gray-400">{r.departmentName}</div></div> },
    { header: 'Base Salary', render: r => <span>{r.baseSalary?.toLocaleString()} EGP</span> },
    { header: 'Worked Days', render: r => <span>{r.actualWorkingDays}/{r.totalWorkingDays}</span> },
    { header: 'OT Hours', render: r => r.overtimeHours > 0 ? <span className="badge-blue">{r.overtimeHours?.toFixed(1)}h</span> : <span className="text-gray-400">-</span> },
    { header: 'OT Amount', render: r => r.overtimeAmount > 0 ? <span className="text-green-600 font-medium">+{r.overtimeAmount?.toLocaleString()}</span> : <span className="text-gray-400">-</span> },
    { header: 'Deductions', render: r => r.deductions > 0 ? <span className="text-red-500">-{r.deductions?.toLocaleString()}</span> : <span className="text-gray-400">-</span> },
    { header: 'Bonuses', render: r => r.bonuses > 0 ? <span className="text-green-600">+{r.bonuses?.toLocaleString()}</span> : <span className="text-gray-400">-</span> },
    { header: 'Net Salary', render: r => <span className="font-bold text-primary-600 dark:text-primary-400">{r.netSalary?.toLocaleString()} EGP</span> },
    { header: 'Status', render: r => r.isPaid ? <span className="badge-green">Paid</span> : <span className="badge-yellow">Pending</span> },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => openAdjust(r)} className="text-xs px-2 py-1 bg-gray-100 dark:bg-gray-700 rounded hover:bg-gray-200 dark:text-gray-300">Adjust</button>
        {!r.isPaid && <button onClick={() => handleMarkPaid(r.id)} className="text-xs px-2 py-1 bg-green-100 text-green-700 rounded hover:bg-green-200">Mark Paid</button>}
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <DollarSign size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('hr.salaryTitle')}</h1>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <select className="input-field w-auto" value={month} onChange={e => setMonth(parseInt(e.target.value))}>
            {Array.from({length: 12}, (_, i) => (
              <option key={i+1} value={i+1}>{new Date(2024, i, 1).toLocaleString('default', {month: 'long'})}</option>
            ))}
          </select>
          <select className="input-field w-auto" value={year} onChange={e => setYear(parseInt(e.target.value))}>
            {[2024, 2025, 2026].map(y => <option key={y} value={y}>{y}</option>)}
          </select>
          <button onClick={handleCalculate} disabled={calculating} className="btn-primary flex items-center gap-2">
            <Calculator size={15} /> {calculating ? 'Calculating...' : 'Calculate Salaries'}
          </button>
          <button onClick={handleExport} className="btn-secondary flex items-center gap-2">
            <Download size={15} /> Export
          </button>
        </div>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
        <StatCard title="Total Payroll" value={`${(totalNet/1000).toFixed(1)}K EGP`} icon={DollarSign} color="blue" />
        <StatCard title="Total Overtime" value={`${(totalOT/1000).toFixed(1)}K EGP`} icon={DollarSign} color="orange" />
        <StatCard title="Paid" value={`${paid}/${salaries.length}`} icon={CheckCircle} color="green" />
        <StatCard title="Pending" value={salaries.length - paid} icon={DollarSign} color="red" />
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Search employee..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={filtered} loading={loading} emptyMessage="No salary records. Click 'Calculate Salaries' first." />
      </div>

      <Modal isOpen={adjustModal} onClose={() => setAdjustModal(false)} title="Adjust Salary" size="sm">
        <form onSubmit={handleAdjust} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Deductions (EGP)</label>
            <input type="number" className="input-field" value={adjustForm.deductions} min="0"
              onChange={e => setAdjustForm({...adjustForm, deductions: parseFloat(e.target.value)})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Bonuses (EGP)</label>
            <input type="number" className="input-field" value={adjustForm.bonuses} min="0"
              onChange={e => setAdjustForm({...adjustForm, bonuses: parseFloat(e.target.value)})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Notes</label>
            <textarea className="input-field" rows={2} value={adjustForm.notes}
              onChange={e => setAdjustForm({...adjustForm, notes: e.target.value})} />
          </div>
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setAdjustModal(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">Apply Adjustment</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
