import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Users, Plus, Search, Edit2, Trash2, Eye } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import Pagination from '../../components/common/Pagination';
import { installmentService } from '../../services/installmentService';
import toast from 'react-hot-toast';

const emptyForm = { fullName: '', nationalId: '', phone: '', email: '', address: '' };

export default function Clients() {
  const { t } = useTranslation();
  const [clients, setClients] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(emptyForm);

  const load = async () => {
    setLoading(true);
    try {
      const res = await installmentService.getClients({ pageNumber: page, pageSize: 15, searchTerm: search });
      setClients(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [page, search]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editing) {
        await installmentService.updateClient(editing, form);
        toast.success('Client updated');
      } else {
        await installmentService.createClient(form);
        toast.success('Client created');
      }
      setModalOpen(false); load();
    } catch {}
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this client?')) return;
    try { await installmentService.deleteClient(id); toast.success('Client deleted'); load(); } catch {}
  };

  const columns = [
    { header: 'Name', render: r => (
      <div className="flex items-center gap-2">
        <div className="w-8 h-8 bg-purple-100 dark:bg-purple-900/30 rounded-full flex items-center justify-center text-purple-700 dark:text-purple-400 text-xs font-bold">
          {r.fullName.charAt(0)}
        </div>
        <div>
          <div className="font-medium dark:text-white">{r.fullName}</div>
          <div className="text-xs text-gray-400">{r.nationalId}</div>
        </div>
      </div>
    )},
    { header: 'Phone', render: r => r.phone || <span className="text-gray-400">-</span> },
    { header: 'Email', render: r => r.email || <span className="text-gray-400">-</span> },
    { header: 'Apartments', render: r => <span className="badge-blue">{r.apartmentCount}</span> },
    { header: 'Status', render: r => r.isActive ? <span className="badge-green">Active</span> : <span className="badge-red">Inactive</span> },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => { setForm(r); setEditing(r.id); setModalOpen(true); }} className="p-1.5 rounded hover:bg-blue-50 dark:hover:bg-blue-900/20 text-blue-600"><Edit2 size={13} /></button>
        <button onClick={() => handleDelete(r.id)} className="p-1.5 rounded hover:bg-red-50 dark:hover:bg-red-900/20 text-red-500"><Trash2 size={13} /></button>
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Users size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('installments.clientsTitle')}</h1>
          <span className="badge-blue ml-1">{totalCount}</span>
        </div>
        <button onClick={() => { setForm(emptyForm); setEditing(null); setModalOpen(true); }} className="btn-primary flex items-center gap-2">
          <Plus size={16} /> Add Client
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} placeholder="Search clients..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={clients} loading={loading} />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={15} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title={editing ? 'Edit Client' : 'Add Client'} size="md">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div className="col-span-2">
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Full Name *</label>
              <input className="input-field" value={form.fullName} onChange={e => setForm({...form, fullName: e.target.value})} required />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">National ID</label>
              <input className="input-field" value={form.nationalId || ''} onChange={e => setForm({...form, nationalId: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Phone</label>
              <input className="input-field" value={form.phone || ''} onChange={e => setForm({...form, phone: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Email</label>
              <input type="email" className="input-field" value={form.email || ''} onChange={e => setForm({...form, email: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Address</label>
              <input className="input-field" value={form.address || ''} onChange={e => setForm({...form, address: e.target.value})} />
            </div>
          </div>
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">{editing ? 'Update' : 'Create'} Client</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
