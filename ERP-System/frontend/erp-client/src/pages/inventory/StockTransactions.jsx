import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { TruckIcon, Plus, ArrowDown, ArrowUp, Search } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import Pagination from '../../components/common/Pagination';
import { inventoryService } from '../../services/inventoryService';
import toast from 'react-hot-toast';

export default function StockTransactions() {
  const { t } = useTranslation();
  const [transactions, setTransactions] = useState([]);
  const [products, setProducts] = useState([]);
  const [warehouses, setWarehouses] = useState([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState('');
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState({ productId: '', warehouseId: '', type: 1, quantity: '', unitPrice: '', transactionDate: new Date().toISOString().split('T')[0], reference: '', notes: '' });

  const load = async () => {
    setLoading(true);
    try {
      const res = await inventoryService.getTransactions({ pageNumber: page, pageSize: 20 });
      setTransactions(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [page]);
  useEffect(() => {
    Promise.all([inventoryService.getProducts({ pageNumber: 1, pageSize: 200 }), inventoryService.getWarehouses()])
      .then(([p, w]) => { setProducts(p.data.data.items); setWarehouses(w.data.data); });
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await inventoryService.createTransaction({ ...form, productId: parseInt(form.productId), warehouseId: form.warehouseId ? parseInt(form.warehouseId) : null, type: parseInt(form.type), quantity: parseFloat(form.quantity), unitPrice: parseFloat(form.unitPrice) });
      toast.success('Stock transaction recorded');
      setModalOpen(false);
      setForm({ productId: '', warehouseId: '', type: 1, quantity: '', unitPrice: '', transactionDate: new Date().toISOString().split('T')[0], reference: '', notes: '' });
      load();
    } catch {}
  };

  const columns = [
    { header: 'Transaction #', render: r => <span className="font-mono text-xs text-primary-600 dark:text-primary-400">{r.transactionNumber}</span> },
    { header: 'Type', render: r => r.type === 'In'
      ? <span className="flex items-center gap-1 badge-green"><ArrowDown size={12} /> In</span>
      : <span className="flex items-center gap-1 badge-red"><ArrowUp size={12} /> Out</span>
    },
    { header: 'Product', render: r => <div><div className="font-medium dark:text-white">{r.productName}</div><div className="text-xs text-gray-400">{r.productCode}</div></div> },
    { header: 'Qty', render: r => <span className={`font-bold ${r.type === 'In' ? 'text-green-600' : 'text-red-500'}`}>{r.type === 'In' ? '+' : '-'}{r.quantity}</span> },
    { header: 'Unit Price', render: r => `${r.unitPrice?.toLocaleString()} EGP` },
    { header: 'Total', render: r => <span className="font-semibold">{r.totalPrice?.toLocaleString()} EGP</span> },
    { header: 'Stock After', render: r => <span className="badge-blue">{r.stockAfter}</span> },
    { header: 'Date', render: r => new Date(r.transactionDate).toLocaleDateString() },
    { header: 'Reference', render: r => r.reference || <span className="text-gray-400">-</span> },
  ];

  const filtered = transactions.filter(t =>
    t.productName?.toLowerCase().includes(search.toLowerCase()) ||
    t.transactionNumber?.includes(search)
  );

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <TruckIcon size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('inventory.transactionsTitle')}</h1>
        </div>
        <button onClick={() => setModalOpen(true)} className="btn-primary flex items-center gap-2">
          <Plus size={16} /> New Transaction
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Search transactions..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={filtered} loading={loading} />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={20} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title="New Stock Transaction" size="md">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div className="col-span-2">
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Product *</label>
              <select className="input-field" value={form.productId} onChange={e => setForm({...form, productId: e.target.value})} required>
                <option value="">Select product</option>
                {products.map(p => <option key={p.id} value={p.id}>{p.code} - {p.name} (Stock: {p.currentStock})</option>)}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Transaction Type *</label>
              <select className="input-field" value={form.type} onChange={e => setForm({...form, type: e.target.value})} required>
                <option value={1}>Stock In (Receive)</option>
                <option value={2}>Stock Out (Issue)</option>
                <option value={3}>Adjustment</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Warehouse</label>
              <select className="input-field" value={form.warehouseId} onChange={e => setForm({...form, warehouseId: e.target.value})}>
                <option value="">None</option>
                {warehouses.map(w => <option key={w.id} value={w.id}>{w.name}</option>)}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Quantity *</label>
              <input type="number" className="input-field" value={form.quantity} onChange={e => setForm({...form, quantity: e.target.value})} required min="0.001" step="0.001" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Unit Price *</label>
              <input type="number" className="input-field" value={form.unitPrice} onChange={e => setForm({...form, unitPrice: e.target.value})} required min="0" step="0.01" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Date *</label>
              <input type="date" className="input-field" value={form.transactionDate} onChange={e => setForm({...form, transactionDate: e.target.value})} required />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Reference</label>
              <input className="input-field" value={form.reference} onChange={e => setForm({...form, reference: e.target.value})} placeholder="PO #, Invoice #..." />
            </div>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Notes</label>
            <textarea className="input-field" rows={2} value={form.notes} onChange={e => setForm({...form, notes: e.target.value})} />
          </div>
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">Record Transaction</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
