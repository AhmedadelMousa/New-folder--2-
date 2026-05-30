import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Plus, Search, Edit2, Trash2, Users } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import Pagination from '../../components/common/Pagination';
import { hrService } from '../../services/hrService';
import toast from 'react-hot-toast';

const emptyForm = {
  employeeCode: '', fullName: '', email: '', phone: '', nationalId: '',
  hireDate: '', baseSalary: '', employmentType: 1, standardDailyHours: 8,
  departmentId: '', hasOvertime: false, overtimeThresholdHours: 8, overtimeMultiplier: 1.5
};

export default function Employees() {
  const { t } = useTranslation();
  const [employees, setEmployees] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(emptyForm);

  const loadEmployees = async () => {
    setLoading(true);
    try {
      const res = await hrService.getEmployees({ pageNumber: page, pageSize: 15, searchTerm: search });
      setEmployees(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { loadEmployees(); }, [page, search]);
  useEffect(() => { hrService.getDepartments().then(r => setDepartments(r.data.data)); }, []);

  const openCreate = () => { setForm(emptyForm); setEditing(null); setModalOpen(true); };
  const openEdit = (emp) => {
    setForm({ ...emp, hireDate: emp.hireDate?.split('T')[0] ?? '' });
    setEditing(emp.id);
    setModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editing) {
        await hrService.updateEmployee(editing, form);
        toast.success('Employee updated');
      } else {
        await hrService.createEmployee({ ...form, baseSalary: parseFloat(form.baseSalary), departmentId: parseInt(form.departmentId) });
        toast.success('Employee created');
      }
      setModalOpen(false);
      loadEmployees();
    } catch {}
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this employee?')) return;
    try { await hrService.deleteEmployee(id); toast.success('Employee deleted'); loadEmployees(); } catch {}
  };

  const columns = [
    { header: 'Code', key: 'employeeCode', render: r => <span className="font-mono font-medium text-primary-600 dark:text-primary-400">{r.employeeCode}</span> },
    { header: 'Name', key: 'fullName', render: r => (
      <div className="flex items-center gap-2">
        <div className="w-8 h-8 bg-primary-100 dark:bg-primary-900/30 rounded-full flex items-center justify-center text-primary-700 dark:text-primary-400 text-xs font-bold">
          {r.fullName.charAt(0)}
        </div>
        <div>
          <div className="font-medium dark:text-white">{r.fullName}</div>
          <div className="text-xs text-gray-400">{r.email}</div>
        </div>
      </div>
    )},
    { header: 'Department', render: r => <span className="badge-blue">{r.departmentName}</span> },
    { header: 'Type', render: r => <span className="badge-green">{r.employmentType}</span> },
    { header: 'Base Salary', render: r => <span className="font-semibold">{r.baseSalary?.toLocaleString()} EGP</span> },
    { header: 'Overtime', render: r => r.hasOvertime
      ? <span className="badge-green">Yes ×{r.overtimeMultiplier}</span>
      : <span className="badge-red">No</span>
    },
    { header: 'Status', render: r => r.isActive ? <span className="badge-green">Active</span> : <span className="badge-red">Inactive</span> },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => openEdit(r)} className="p-1.5 rounded-lg hover:bg-blue-50 dark:hover:bg-blue-900/20 text-blue-600"><Edit2 size={14} /></button>
        <button onClick={() => handleDelete(r.id)} className="p-1.5 rounded-lg hover:bg-red-50 dark:hover:bg-red-900/20 text-red-500"><Trash2 size={14} /></button>
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Users size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('hr.employeesTitle')}</h1>
          <span className="badge-blue ml-1">{totalCount}</span>
        </div>
        <button onClick={openCreate} className="btn-primary flex items-center gap-2">
          <Plus size={16} /> Add Employee
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={15} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }}
              placeholder="Search employees..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={employees} loading={loading} emptyMessage="No employees found" />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={15} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title={editing ? 'Edit Employee' : 'Add Employee'} size="lg">
        <form onSubmit={handleSubmit} className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Employee Code *</label>
            <input className="input-field" value={form.employeeCode} onChange={e => setForm({...form, employeeCode: e.target.value})} required disabled={!!editing} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Full Name *</label>
            <input className="input-field" value={form.fullName} onChange={e => setForm({...form, fullName: e.target.value})} required />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Email</label>
            <input type="email" className="input-field" value={form.email || ''} onChange={e => setForm({...form, email: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Phone</label>
            <input className="input-field" value={form.phone || ''} onChange={e => setForm({...form, phone: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">National ID</label>
            <input className="input-field" value={form.nationalId || ''} onChange={e => setForm({...form, nationalId: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Hire Date *</label>
            <input type="date" className="input-field" value={form.hireDate} onChange={e => setForm({...form, hireDate: e.target.value})} required />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Department *</label>
            <select className="input-field" value={form.departmentId} onChange={e => setForm({...form, departmentId: e.target.value})} required>
              <option value="">Select department</option>
              {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Base Salary (EGP) *</label>
            <input type="number" className="input-field" value={form.baseSalary} onChange={e => setForm({...form, baseSalary: e.target.value})} required min="0" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Employment Type</label>
            <select className="input-field" value={form.employmentType} onChange={e => setForm({...form, employmentType: parseInt(e.target.value)})}>
              <option value={1}>Full Time</option>
              <option value={2}>Part Time</option>
              <option value={3}>Contract</option>
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Daily Working Hours</label>
            <input type="number" className="input-field" value={form.standardDailyHours} onChange={e => setForm({...form, standardDailyHours: parseFloat(e.target.value)})} min="1" max="24" step="0.5" />
          </div>
          <div className="col-span-2 border-t border-gray-100 dark:border-gray-700 pt-4">
            <label className="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" className="w-4 h-4 rounded" checked={form.hasOvertime} onChange={e => setForm({...form, hasOvertime: e.target.checked})} />
              <span className="text-sm font-medium dark:text-gray-300">Enable Overtime</span>
            </label>
          </div>
          {form.hasOvertime && (
            <>
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">OT Threshold (hrs)</label>
                <input type="number" className="input-field" value={form.overtimeThresholdHours} onChange={e => setForm({...form, overtimeThresholdHours: parseFloat(e.target.value)})} min="1" max="24" step="0.5" />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">OT Multiplier</label>
                <input type="number" className="input-field" value={form.overtimeMultiplier} onChange={e => setForm({...form, overtimeMultiplier: parseFloat(e.target.value)})} min="1" max="5" step="0.25" />
              </div>
            </>
          )}
          <div className="col-span-2 flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">{editing ? 'Update' : 'Create'} Employee</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
