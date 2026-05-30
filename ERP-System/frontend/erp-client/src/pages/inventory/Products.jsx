import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Package, Plus, Search, AlertTriangle, Edit2, Trash2 } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import StatCard from '../../components/common/StatCard';
import Pagination from '../../components/common/Pagination';
import { inventoryService } from '../../services/inventoryService';
import toast from 'react-hot-toast';

const emptyForm = { code: '', name: '', description: '', barcode: '', unit: '', costPrice: '', salePrice: '', minStockLevel: 5, maxStockLevel: 100, categoryId: '', supplierId: '', warehouseId: '' };

export default function Products() {
  const { t } = useTranslation();
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [suppliers, setSuppliers] = useState([]);
  const [warehouses, setWarehouses] = useState([]);
  const [summary, setSummary] = useState(null);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(emptyForm);
  const [showLowStock, setShowLowStock] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const res = await inventoryService.getProducts({ pageNumber: page, pageSize: 15, searchTerm: search });
      setProducts(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [page, search]);
  useEffect(() => {
    Promise.all([
      inventoryService.getCategories(),
      inventoryService.getSuppliers(),
      inventoryService.getWarehouses(),
      inventoryService.getStockSummary()
    ]).then(([c, s, w, sum]) => {
      setCategories(c.data.data);
      setSuppliers(s.data.data);
      setWarehouses(w.data.data);
      setSummary(sum.data.data);
    });
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const payload = { ...form, costPrice: parseFloat(form.costPrice), salePrice: parseFloat(form.salePrice), categoryId: parseInt(form.categoryId), supplierId: form.supplierId ? parseInt(form.supplierId) : null, warehouseId: form.warehouseId ? parseInt(form.warehouseId) : null };
      if (editing) {
        await inventoryService.updateProduct(editing, payload);
        toast.success('Product updated');
      } else {
        await inventoryService.createProduct(payload);
        toast.success('Product created');
      }
      setModalOpen(false); load();
    } catch {}
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this product?')) return;
    try { await inventoryService.deleteProduct(id); toast.success('Product deleted'); load(); } catch {}
  };

  const columns = [
    { header: 'Code', render: r => <span className="font-mono text-xs text-primary-600 dark:text-primary-400">{r.code}</span> },
    { header: 'Product', render: r => (
      <div>
        <div className="font-medium dark:text-white flex items-center gap-2">
          {r.name}
          {r.isLowStock && <AlertTriangle size={13} className="text-orange-500" title="Low Stock" />}
        </div>
        <div className="text-xs text-gray-400">{r.categoryName}</div>
      </div>
    )},
    { header: 'Stock', render: r => (
      <div>
        <span className={`font-bold ${r.isLowStock ? 'text-orange-500' : 'text-gray-900 dark:text-white'}`}>{r.currentStock}</span>
        <span className="text-gray-400 text-xs"> / min {r.minStockLevel}</span>
      </div>
    )},
    { header: 'Unit', render: r => r.unit || <span className="text-gray-400">-</span> },
    { header: 'Cost Price', render: r => <span>{r.costPrice?.toLocaleString()} EGP</span> },
    { header: 'Sale Price', render: r => <span className="font-semibold text-green-600">{r.salePrice?.toLocaleString()} EGP</span> },
    { header: 'Supplier', render: r => r.supplierName || <span className="text-gray-400">-</span> },
    { header: 'Warehouse', render: r => r.warehouseName ? <span className="badge-blue">{r.warehouseName}</span> : <span className="text-gray-400">-</span> },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => { setForm({...r, supplierId: r.supplierId || '', warehouseId: r.warehouseId || ''}); setEditing(r.id); setModalOpen(true); }} className="p-1.5 rounded hover:bg-blue-50 dark:hover:bg-blue-900/20 text-blue-600"><Edit2 size={13} /></button>
        <button onClick={() => handleDelete(r.id)} className="p-1.5 rounded hover:bg-red-50 dark:hover:bg-red-900/20 text-red-500"><Trash2 size={13} /></button>
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Package size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('inventory.productsTitle')}</h1>
        </div>
        <button onClick={() => { setForm(emptyForm); setEditing(null); setModalOpen(true); }} className="btn-primary flex items-center gap-2">
          <Plus size={16} /> Add Product
        </button>
      </div>

      {summary && (
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
          <StatCard title="Total Products" value={summary.totalProducts} icon={Package} color="blue" />
          <StatCard title="Low Stock Alerts" value={summary.lowStockProducts} icon={AlertTriangle} color="orange" />
          <StatCard title="Out of Stock" value={summary.outOfStockProducts} icon={AlertTriangle} color="red" />
          <StatCard title="Inventory Value" value={`${(summary.totalInventoryValue/1000).toFixed(1)}K EGP`} icon={Package} color="green" />
        </div>
      )}

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700 flex items-center justify-between">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} placeholder="Search products..." className="input-field pl-9" />
          </div>
          <button onClick={() => setShowLowStock(!showLowStock)} className={`flex items-center gap-2 px-3 py-1.5 rounded-lg text-sm transition-colors ${showLowStock ? 'bg-orange-100 text-orange-700' : 'bg-gray-100 dark:bg-gray-700 text-gray-600 dark:text-gray-300'}`}>
            <AlertTriangle size={14} /> Low Stock Only
          </button>
        </div>
        <Table columns={columns} data={showLowStock ? products.filter(p => p.isLowStock) : products} loading={loading} />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={15} />
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title={editing ? 'Edit Product' : 'Add Product'} size="lg">
        <form onSubmit={handleSubmit} className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Code *</label>
            <input className="input-field" value={form.code} onChange={e => setForm({...form, code: e.target.value})} required disabled={!!editing} />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Name *</label>
            <input className="input-field" value={form.name} onChange={e => setForm({...form, name: e.target.value})} required />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Category *</label>
            <select className="input-field" value={form.categoryId} onChange={e => setForm({...form, categoryId: e.target.value})} required>
              <option value="">Select category</option>
              {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Unit</label>
            <input className="input-field" value={form.unit || ''} onChange={e => setForm({...form, unit: e.target.value})} placeholder="e.g. Piece, Kg, Box" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Cost Price *</label>
            <input type="number" className="input-field" value={form.costPrice} onChange={e => setForm({...form, costPrice: e.target.value})} required min="0" step="0.01" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Sale Price *</label>
            <input type="number" className="input-field" value={form.salePrice} onChange={e => setForm({...form, salePrice: e.target.value})} required min="0" step="0.01" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Min Stock Level</label>
            <input type="number" className="input-field" value={form.minStockLevel} onChange={e => setForm({...form, minStockLevel: parseFloat(e.target.value)})} min="0" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Max Stock Level</label>
            <input type="number" className="input-field" value={form.maxStockLevel} onChange={e => setForm({...form, maxStockLevel: parseFloat(e.target.value)})} min="0" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Supplier</label>
            <select className="input-field" value={form.supplierId || ''} onChange={e => setForm({...form, supplierId: e.target.value})}>
              <option value="">None</option>
              {suppliers.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Warehouse</label>
            <select className="input-field" value={form.warehouseId || ''} onChange={e => setForm({...form, warehouseId: e.target.value})}>
              <option value="">None</option>
              {warehouses.map(w => <option key={w.id} value={w.id}>{w.name}</option>)}
            </select>
          </div>
          <div className="col-span-2 flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">{editing ? 'Update' : 'Create'} Product</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
