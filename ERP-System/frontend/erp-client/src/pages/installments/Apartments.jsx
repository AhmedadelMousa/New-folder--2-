import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Building2, Plus, Search, Edit2, DollarSign } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import Pagination from '../../components/common/Pagination';
import { installmentService } from '../../services/installmentService';
import toast from 'react-hot-toast';

const statusColors = { Available: 'badge-green', Sold: 'badge-blue', Reserved: 'badge-yellow' };

export default function Apartments() {
  const { t } = useTranslation();
  const [apartments, setApartments] = useState([]);
  const [clients, setClients] = useState([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState('');
  const [modalOpen, setModalOpen] = useState(false);
  const [planModal, setPlanModal] = useState(null);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState({ unitNumber: '', building: '', floor: '', location: '', area: '', totalPrice: '', description: '' });
  const [planForm, setPlanForm] = useState({ apartmentId: '', downPayment: '', numberOfInstallments: 12, startDate: new Date().toISOString().split('T')[0], intervalDays: 30 });

  const load = async () => {
    setLoading(true);
    try {
      const res = await installmentService.getApartments({ pageNumber: page, pageSize: 15, searchTerm: search });
      setApartments(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [page, search]);
  useEffect(() => { installmentService.getClients({ pageNumber: 1, pageSize: 100 }).then(r => setClients(r.data.data.items)); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const payload = { ...form, area: parseFloat(form.area), totalPrice: parseFloat(form.totalPrice) };
      if (editing) {
        await installmentService.updateApartment(editing, payload);
        toast.success('Apartment updated');
      } else {
        await installmentService.createApartment(payload);
        toast.success('Apartment created');
      }
      setModalOpen(false); load();
    } catch {}
  };

  const handleCreatePlan = async (e) => {
    e.preventDefault();
    try {
      await installmentService.createInstallmentPlan({
        ...planForm, totalAmount: planModal.totalPrice,
        apartmentId: planModal.id,
        downPayment: parseFloat(planForm.downPayment),
        numberOfInstallments: parseInt(planForm.numberOfInstallments),
        intervalDays: parseInt(planForm.intervalDays)
      });
      toast.success('Installment plan created');
      setPlanModal(null); load();
    } catch {}
  };

  const columns = [
    { header: 'Unit', render: r => (
      <div>
        <div className="font-medium text-primary-600 dark:text-primary-400">{r.unitNumber}</div>
        <div className="text-xs text-gray-400">{r.building} · Floor {r.floor}</div>
      </div>
    )},
    { header: 'Location', render: r => r.location || <span className="text-gray-400">-</span> },
    { header: 'Area', render: r => `${r.area} m²` },
    { header: 'Total Price', render: r => <span className="font-semibold">{r.totalPrice?.toLocaleString()} EGP</span> },
    { header: 'Status', render: r => <span className={statusColors[r.status] || 'badge-blue'}>{r.status}</span> },
    { header: 'Client', render: r => r.clientName ? <span className="font-medium text-purple-600 dark:text-purple-400">{r.clientName}</span> : <span className="text-gray-400">Not assigned</span> },
    { header: 'Paid', render: r => r.totalPaid > 0 ? <span className="text-green-600 font-medium">{r.totalPaid?.toLocaleString()}</span> : <span className="text-gray-400">-</span> },
    { header: 'Remaining', render: r => r.totalRemaining > 0 ? <span className="text-red-500 font-medium">{r.totalRemaining?.toLocaleString()}</span> : <span className="badge-green">Paid Off</span> },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => { setForm({...r}); setEditing(r.id); setModalOpen(true); }} className="p-1.5 rounded hover:bg-blue-50 dark:hover:bg-blue-900/20 text-blue-600"><Edit2 size={13} /></button>
        {r.status === 'Sold' && !r.totalPaid && (
          <button onClick={() => setPlanModal(r)} className="text-xs px-2 py-1 bg-purple-100 text-purple-700 rounded hover:bg-purple-200 flex items-center gap-1">
            <DollarSign size={11} /> Plan
          </button>
        )}
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Building2 size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('installments.apartmentsTitle')}</h1>
        </div>
        <button onClick={() => { setForm({ unitNumber: '', building: '', floor: '', location: '', area: '', totalPrice: '', description: '' }); setEditing(null); setModalOpen(true); }} className="btn-primary flex items-center gap-2">
          <Plus size={16} /> Add Apartment
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} placeholder="Search apartments..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={apartments} loading={loading} />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={15} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title={editing ? 'Edit Apartment' : 'Add Apartment'} size="md">
        <form onSubmit={handleSubmit} className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Unit Number *</label>
            <input className="input-field" value={form.unitNumber} onChange={e => setForm({...form, unitNumber: e.target.value})} required />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Building</label>
            <input className="input-field" value={form.building || ''} onChange={e => setForm({...form, building: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Floor</label>
            <input className="input-field" value={form.floor || ''} onChange={e => setForm({...form, floor: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Location</label>
            <input className="input-field" value={form.location || ''} onChange={e => setForm({...form, location: e.target.value})} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Area (m²) *</label>
            <input type="number" className="input-field" value={form.area} onChange={e => setForm({...form, area: e.target.value})} required min="1" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Total Price (EGP) *</label>
            <input type="number" className="input-field" value={form.totalPrice} onChange={e => setForm({...form, totalPrice: e.target.value})} required min="1" />
          </div>
          <div className="col-span-2 flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">{editing ? 'Update' : 'Create'} Apartment</button>
          </div>
        </form>
      </Modal>

      <Modal isOpen={!!planModal} onClose={() => setPlanModal(null)} title={`Create Installment Plan — ${planModal?.unitNumber}`} size="sm">
        {planModal && (
          <form onSubmit={handleCreatePlan} className="space-y-4">
            <div className="p-3 bg-gray-50 dark:bg-gray-700 rounded-lg text-sm">
              <div className="flex justify-between"><span className="text-gray-500">Total Price:</span><span className="font-bold">{planModal.totalPrice?.toLocaleString()} EGP</span></div>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Down Payment (EGP) *</label>
              <input type="number" className="input-field" value={planForm.downPayment} onChange={e => setPlanForm({...planForm, downPayment: e.target.value})} required min="0" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Number of Installments *</label>
              <input type="number" className="input-field" value={planForm.numberOfInstallments} onChange={e => setPlanForm({...planForm, numberOfInstallments: e.target.value})} required min="1" max="360" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Start Date *</label>
              <input type="date" className="input-field" value={planForm.startDate} onChange={e => setPlanForm({...planForm, startDate: e.target.value})} required />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Payment Interval (days)</label>
              <select className="input-field" value={planForm.intervalDays} onChange={e => setPlanForm({...planForm, intervalDays: parseInt(e.target.value)})}>
                <option value={30}>Monthly (30 days)</option>
                <option value={90}>Quarterly (90 days)</option>
                <option value={180}>Semi-annual (180 days)</option>
                <option value={365}>Annual (365 days)</option>
              </select>
            </div>
            {planForm.downPayment && (
              <div className="p-3 bg-blue-50 dark:bg-blue-900/10 rounded-lg text-xs">
                <div>Remaining: <span className="font-bold">{(planModal.totalPrice - planForm.downPayment).toLocaleString()} EGP</span></div>
                <div>Each installment: <span className="font-bold">{Math.ceil((planModal.totalPrice - planForm.downPayment) / planForm.numberOfInstallments).toLocaleString()} EGP</span></div>
              </div>
            )}
            <div className="flex justify-end gap-3">
              <button type="button" onClick={() => setPlanModal(null)} className="btn-secondary">Cancel</button>
              <button type="submit" className="btn-primary">Create Plan</button>
            </div>
          </form>
        )}
      </Modal>
    </div>
  );
}
