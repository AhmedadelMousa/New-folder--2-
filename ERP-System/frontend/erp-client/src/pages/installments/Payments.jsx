import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { CreditCard, Plus, AlertTriangle, Calendar, CheckCircle } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import StatCard from '../../components/common/StatCard';
import { installmentService } from '../../services/installmentService';
import toast from 'react-hot-toast';

export default function InstallmentPayments() {
  const { t } = useTranslation();
  const [upcoming, setUpcoming] = useState([]);
  const [overdue, setOverdue] = useState([]);
  const [payments, setPayments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [payModal, setPayModal] = useState(null);
  const [form, setForm] = useState({ amount: '', paymentDate: new Date().toISOString().split('T')[0], paymentMethod: 'Cash', receiptNumber: '', notes: '' });
  const [activeTab, setActiveTab] = useState('upcoming');

  const load = async () => {
    setLoading(true);
    try {
      const [upRes, ovRes, paymentsRes] = await Promise.all([
        installmentService.getUpcoming(30),
        installmentService.getOverdue(),
        installmentService.getPayments({})
      ]);
      setUpcoming(upRes.data.data);
      setOverdue(ovRes.data.data);
      setPayments(paymentsRes.data.data);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, []);

  const openPayment = (installment) => {
    setPayModal(installment);
    setForm({ amount: installment.remainingAmount?.toString() ?? '', paymentDate: new Date().toISOString().split('T')[0], paymentMethod: 'Cash', receiptNumber: '', notes: '' });
  };

  const handlePayment = async (e) => {
    e.preventDefault();
    try {
      await installmentService.recordPayment({ installmentId: payModal.installmentId, amount: parseFloat(form.amount), paymentDate: form.paymentDate, paymentMethod: form.paymentMethod, receiptNumber: form.receiptNumber, notes: form.notes });
      toast.success('Payment recorded successfully');
      setPayModal(null); load();
    } catch {}
  };

  const upcomingCols = [
    { header: 'Client', render: r => <span className="font-medium dark:text-white">{r.clientName}</span> },
    { header: 'Apartment', render: r => <span className="badge-blue">{r.apartmentUnit}</span> },
    { header: 'Amount', render: r => <span className="font-semibold">{r.amount?.toLocaleString()} EGP</span> },
    { header: 'Remaining', render: r => <span className="text-red-500 font-medium">{r.remainingAmount?.toLocaleString()} EGP</span> },
    { header: 'Due Date', render: r => new Date(r.dueDate).toLocaleDateString() },
    { header: 'Days Until Due', render: r => {
      const d = r.daysUntilDue;
      if (d === 0) return <span className="badge-red">Today!</span>;
      if (d <= 7) return <span className="badge-yellow">{d} days</span>;
      return <span className="badge-green">{d} days</span>;
    }},
    { header: 'Actions', render: r => (
      <button onClick={() => openPayment(r)} className="btn-primary text-xs px-3 py-1.5">Record Payment</button>
    )}
  ];

  const overdueCols = [
    { header: 'Client', render: r => <span className="font-medium dark:text-white">{r.clientName}</span> },
    { header: 'Apartment', render: r => <span className="badge-blue">{r.apartmentUnit}</span> },
    { header: 'Overdue Amount', render: r => <span className="font-bold text-red-500">{r.remainingAmount?.toLocaleString()} EGP</span> },
    { header: 'Due Date', render: r => <span className="text-red-500">{new Date(r.dueDate).toLocaleDateString()}</span> },
    { header: 'Days Overdue', render: r => <span className="badge-red">{Math.abs(r.daysUntilDue)} days</span> },
    { header: 'Actions', render: r => (
      <button onClick={() => openPayment(r)} className="btn-danger text-xs px-3 py-1.5">Pay Now</button>
    )}
  ];

  const paymentCols = [
    { header: 'Client', render: r => <span className="font-medium dark:text-white">{r.clientName}</span> },
    { header: 'Apartment', render: r => <span className="badge-blue">{r.apartmentUnit}</span> },
    { header: 'Installment #', render: r => `#${r.installmentNumber}` },
    { header: 'Amount', render: r => <span className="font-semibold text-green-600">{r.amount?.toLocaleString()} EGP</span> },
    { header: 'Date', render: r => new Date(r.paymentDate).toLocaleDateString() },
    { header: 'Method', render: r => <span className="badge-blue">{r.paymentMethod}</span> },
    { header: 'Receipt #', render: r => r.receiptNumber || <span className="text-gray-400">-</span> },
  ];

  const totalUpcomingAmount = upcoming.reduce((s, r) => s + r.remainingAmount, 0);
  const totalOverdueAmount = overdue.reduce((s, r) => s + r.remainingAmount, 0);

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-2">
        <CreditCard size={22} className="text-primary-600" />
        <h1 className="text-xl font-bold dark:text-white">{t('installments.paymentsTitle')}</h1>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
        <StatCard title="Upcoming (30 days)" value={upcoming.length} icon={Calendar} color="blue" subtitle={`${totalUpcomingAmount?.toLocaleString()} EGP`} />
        <StatCard title="Overdue" value={overdue.length} icon={AlertTriangle} color="red" subtitle={`${totalOverdueAmount?.toLocaleString()} EGP`} />
        <StatCard title="Collected This Month" value={payments.filter(p => new Date(p.paymentDate).getMonth() === new Date().getMonth()).length} icon={CheckCircle} color="green" />
        <StatCard title="Total Collected" value={`${(payments.reduce((s,p) => s + p.amount, 0) / 1000).toFixed(0)}K EGP`} icon={CreditCard} color="purple" />
      </div>

      <div className="flex gap-2">
        {[{key: 'upcoming', label: `Upcoming (${upcoming.length})`, color: 'blue'}, {key: 'overdue', label: `Overdue (${overdue.length})`, color: 'red'}, {key: 'history', label: 'Payment History'}].map(t => (
          <button key={t.key} onClick={() => setActiveTab(t.key)}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors
              ${activeTab === t.key
                ? t.key === 'overdue' ? 'bg-red-600 text-white' : 'bg-primary-600 text-white'
                : 'bg-gray-100 dark:bg-gray-700 text-gray-600 dark:text-gray-300'
              }`}>
            {t.label}
          </button>
        ))}
      </div>

      <div className="card">
        {activeTab === 'upcoming' && <Table columns={upcomingCols} data={upcoming} loading={loading} emptyMessage="No upcoming installments in the next 30 days" />}
        {activeTab === 'overdue' && <Table columns={overdueCols} data={overdue} loading={loading} emptyMessage="No overdue installments" />}
        {activeTab === 'history' && <Table columns={paymentCols} data={payments} loading={loading} emptyMessage="No payment history" />}
      </div>

      <Modal isOpen={!!payModal} onClose={() => setPayModal(null)} title={`Record Payment — ${payModal?.clientName}`} size="sm">
        {payModal && (
          <form onSubmit={handlePayment} className="space-y-4">
            <div className="p-3 bg-gray-50 dark:bg-gray-700 rounded-lg text-sm space-y-1">
              <div className="flex justify-between"><span className="text-gray-500">Apartment:</span><span className="font-medium dark:text-white">{payModal.apartmentUnit}</span></div>
              <div className="flex justify-between"><span className="text-gray-500">Due Date:</span><span>{new Date(payModal.dueDate).toLocaleDateString()}</span></div>
              <div className="flex justify-between"><span className="text-gray-500">Remaining:</span><span className="font-bold text-red-500">{payModal.remainingAmount?.toLocaleString()} EGP</span></div>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Payment Amount (EGP) *</label>
              <input type="number" className="input-field" value={form.amount} onChange={e => setForm({...form, amount: e.target.value})} required min="1" max={payModal.remainingAmount} step="0.01" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Payment Date *</label>
              <input type="date" className="input-field" value={form.paymentDate} onChange={e => setForm({...form, paymentDate: e.target.value})} required />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Payment Method</label>
              <select className="input-field" value={form.paymentMethod} onChange={e => setForm({...form, paymentMethod: e.target.value})}>
                <option>Cash</option><option>Bank Transfer</option><option>Cheque</option><option>Credit Card</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Receipt Number</label>
              <input className="input-field" value={form.receiptNumber} onChange={e => setForm({...form, receiptNumber: e.target.value})} />
            </div>
            <div className="flex justify-end gap-3">
              <button type="button" onClick={() => setPayModal(null)} className="btn-secondary">Cancel</button>
              <button type="submit" className="btn-primary">Record Payment</button>
            </div>
          </form>
        )}
      </Modal>
    </div>
  );
}
