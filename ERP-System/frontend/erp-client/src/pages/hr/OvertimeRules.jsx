import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Settings, Plus, Search } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import { hrService } from '../../services/hrService';
import toast from 'react-hot-toast';

export default function OvertimeRules() {
  const { t } = useTranslation();
  const [rules, setRules] = useState([]);
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);
  const [search, setSearch] = useState('');
  const [form, setForm] = useState({
    employeeId: '', hasOvertime: false, overtimeThresholdHours: 8,
    overtimeMultiplier: 1.5, overtimeType: 1, maxOvertimeHoursPerDay: 4, maxOvertimeHoursPerMonth: 60, notes: ''
  });

  const load = async () => {
    setLoading(true);
    try {
      const [rulesRes, empRes] = await Promise.all([
        hrService.getOvertimeRules(),
        hrService.getEmployees({ pageNumber: 1, pageSize: 100 })
      ]);
      setRules(rulesRes.data.data);
      setEmployees(empRes.data.data.items);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await hrService.createUpdateOvertimeRule({ ...form, employeeId: parseInt(form.employeeId) });
      toast.success('Overtime rule saved');
      setModalOpen(false);
      load();
    } catch {}
  };

  const columns = [
    { header: 'Employee', render: r => <span className="font-medium dark:text-white">{r.employeeName}</span> },
    { header: 'Overtime Enabled', render: r => r.hasOvertime ? <span className="badge-green">Yes</span> : <span className="badge-red">No</span> },
    { header: 'Threshold Hours', render: r => r.hasOvertime ? `${r.overtimeThresholdHours}h/day` : <span className="text-gray-400">-</span> },
    { header: 'Multiplier', render: r => r.hasOvertime ? <span className="font-bold text-orange-600">×{r.overtimeMultiplier}</span> : <span className="text-gray-400">-</span> },
    { header: 'Type', render: r => <span className="badge-blue">{r.overtimeType}</span> },
    { header: 'Max OT/Day', render: r => r.hasOvertime ? `${r.maxOvertimeHoursPerDay}h` : '-' },
    { header: 'Max OT/Month', render: r => r.hasOvertime ? `${r.maxOvertimeHoursPerMonth}h` : '-' },
    { header: 'Actions', render: r => (
      <button onClick={() => { setForm({ ...r, employeeId: r.employeeId }); setModalOpen(true); }}
        className="text-xs px-2 py-1 bg-blue-50 dark:bg-blue-900/20 text-blue-700 dark:text-blue-400 rounded hover:bg-blue-100">
        Edit
      </button>
    )}
  ];

  const filtered = rules.filter(r => r.employeeName?.toLowerCase().includes(search.toLowerCase()));

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Settings size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('hr.overtimeTitle')}</h1>
        </div>
        <button onClick={() => { setForm({ employeeId: '', hasOvertime: false, overtimeThresholdHours: 8, overtimeMultiplier: 1.5, overtimeType: 1, maxOvertimeHoursPerDay: 4, maxOvertimeHoursPerMonth: 60, notes: '' }); setModalOpen(true); }}
          className="btn-primary flex items-center gap-2">
          <Plus size={16} /> Add Rule
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Search employee..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={filtered} loading={loading} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title="Overtime Rule" size="md">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Employee *</label>
            <select className="input-field" value={form.employeeId} onChange={e => setForm({...form, employeeId: e.target.value})} required>
              <option value="">Select employee</option>
              {employees.map(e => <option key={e.id} value={e.id}>{e.fullName}</option>)}
            </select>
          </div>
          <label className="flex items-center gap-2 cursor-pointer">
            <input type="checkbox" className="w-4 h-4" checked={form.hasOvertime} onChange={e => setForm({...form, hasOvertime: e.target.checked})} />
            <span className="text-sm font-medium dark:text-gray-300">Enable Overtime for this employee</span>
          </label>
          {form.hasOvertime && (
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Threshold Hours/Day</label>
                <input type="number" className="input-field" value={form.overtimeThresholdHours} min="1" max="24" step="0.5"
                  onChange={e => setForm({...form, overtimeThresholdHours: parseFloat(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Multiplier</label>
                <input type="number" className="input-field" value={form.overtimeMultiplier} min="1" max="5" step="0.25"
                  onChange={e => setForm({...form, overtimeMultiplier: parseFloat(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Max OT Hours/Day</label>
                <input type="number" className="input-field" value={form.maxOvertimeHoursPerDay} min="0"
                  onChange={e => setForm({...form, maxOvertimeHoursPerDay: parseFloat(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Max OT Hours/Month</label>
                <input type="number" className="input-field" value={form.maxOvertimeHoursPerMonth} min="0"
                  onChange={e => setForm({...form, maxOvertimeHoursPerMonth: parseFloat(e.target.value)})} />
              </div>
            </div>
          )}
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">Save Rule</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
