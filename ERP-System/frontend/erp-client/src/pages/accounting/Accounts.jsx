import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { BookOpen, Plus, Search, ChevronRight, ChevronDown } from 'lucide-react';
import Modal from '../../components/common/Modal';
import { accountingService } from '../../services/accountingService';
import toast from 'react-hot-toast';

const accountTypeColors = {
  Asset: 'badge-blue', Liability: 'badge-red', Equity: 'badge-green', Revenue: 'badge-green', Expense: 'badge-yellow'
};

function AccountRow({ account, depth = 0, onEdit }) {
  const [expanded, setExpanded] = useState(depth === 0);
  const hasChildren = account.childAccounts?.length > 0;

  return (
    <>
      <tr className="hover:bg-gray-50 dark:hover:bg-gray-700/50 transition-colors">
        <td className="table-cell">
          <div className="flex items-center gap-1" style={{ paddingLeft: `${depth * 20}px` }}>
            {hasChildren ? (
              <button onClick={() => setExpanded(!expanded)} className="p-0.5 text-gray-400 hover:text-gray-600">
                {expanded ? <ChevronDown size={14} /> : <ChevronRight size={14} />}
              </button>
            ) : <span className="w-5" />}
            <span className="font-mono text-xs text-gray-500 dark:text-gray-400 w-16">{account.code}</span>
          </div>
        </td>
        <td className="table-cell">
          <span className={`font-medium ${depth === 0 ? 'text-gray-900 dark:text-white' : 'text-gray-700 dark:text-gray-300'}`}>
            {account.name}
          </span>
        </td>
        <td className="table-cell"><span className={accountTypeColors[account.accountType] || 'badge-blue'}>{account.accountType}</span></td>
        <td className="table-cell">{account.categoryName}</td>
        <td className="table-cell text-right">
          <span className={`font-semibold ${account.currentBalance >= 0 ? 'text-green-600' : 'text-red-500'}`}>
            {account.currentBalance?.toLocaleString()} EGP
          </span>
        </td>
        <td className="table-cell">{account.allowPosting ? <span className="badge-green text-xs">Posting</span> : <span className="badge-yellow text-xs">Header</span>}</td>
        <td className="table-cell">
          {account.isActive ? <span className="badge-green text-xs">Active</span> : <span className="badge-red text-xs">Inactive</span>}
        </td>
        <td className="table-cell">
          <button onClick={() => onEdit(account)} className="text-xs px-2 py-1 bg-blue-50 dark:bg-blue-900/20 text-blue-700 rounded hover:bg-blue-100">Edit</button>
        </td>
      </tr>
      {expanded && hasChildren && account.childAccounts.map(child => (
        <AccountRow key={child.id} account={child} depth={depth + 1} onEdit={onEdit} />
      ))}
    </>
  );
}

export default function Accounts() {
  const { t } = useTranslation();
  const [tree, setTree] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [searchResults, setSearchResults] = useState([]);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState({ code: '', name: '', nameAr: '', accountType: 1, allowPosting: true, description: '', categoryId: '', parentAccountId: '' });

  const load = async () => {
    setLoading(true);
    try {
      const [treeRes, catRes] = await Promise.all([accountingService.getAccountTree(), accountingService.getCategories()]);
      setTree(treeRes.data.data);
      setCategories(catRes.data.data);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, []);

  const handleSearch = async (term) => {
    setSearch(term);
    if (term.length >= 2) {
      const res = await accountingService.searchAccounts(term);
      setSearchResults(res.data.data);
    } else { setSearchResults([]); }
  };

  const openEdit = (account) => {
    setForm({ ...account, categoryId: account.categoryId, parentAccountId: account.parentAccountId || '' });
    setEditing(account.id); setModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editing) {
        await accountingService.updateAccount(editing, form);
        toast.success('Account updated');
      } else {
        await accountingService.createAccount({ ...form, categoryId: parseInt(form.categoryId), accountType: parseInt(form.accountType), parentAccountId: form.parentAccountId ? parseInt(form.parentAccountId) : null });
        toast.success('Account created');
      }
      setModalOpen(false); load();
    } catch {}
  };

  const displayData = search.length >= 2 ? searchResults : null;

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <BookOpen size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('accounting.accountsTitle')}</h1>
        </div>
        <button onClick={() => { setForm({ code: '', name: '', nameAr: '', accountType: 1, allowPosting: true, description: '', categoryId: '', parentAccountId: '' }); setEditing(null); setModalOpen(true); }}
          className="btn-primary flex items-center gap-2">
          <Plus size={16} /> New Account
        </button>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-72">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => handleSearch(e.target.value)} placeholder="Search accounts by name or code..." className="input-field pl-9" />
          </div>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr>
                {['Code', 'Account Name', 'Type', 'Category', 'Balance', 'Posting', 'Status', 'Actions'].map(h => (
                  <th key={h} className="table-header">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100 dark:divide-gray-700">
              {loading ? (
                <tr><td colSpan={8} className="text-center py-10 text-gray-400">Loading...</td></tr>
              ) : displayData ? (
                displayData.map(account => (
                  <tr key={account.id} className="hover:bg-gray-50 dark:hover:bg-gray-700/50">
                    <td className="table-cell font-mono text-xs">{account.code}</td>
                    <td className="table-cell font-medium dark:text-white">{account.name}</td>
                    <td className="table-cell"><span className={accountTypeColors[account.accountType] || 'badge-blue'}>{account.accountType}</span></td>
                    <td className="table-cell text-gray-500">-</td>
                    <td className="table-cell text-right font-semibold">{account.currentBalance?.toLocaleString()}</td>
                    <td className="table-cell">-</td>
                    <td className="table-cell">{account.isActive ? <span className="badge-green text-xs">Active</span> : <span className="badge-red text-xs">Inactive</span>}</td>
                    <td className="table-cell"><button onClick={() => openEdit(account)} className="text-xs px-2 py-1 bg-blue-50 text-blue-700 rounded">Edit</button></td>
                  </tr>
                ))
              ) : (
                tree.map(account => <AccountRow key={account.id} account={account} onEdit={openEdit} />)
              )}
            </tbody>
          </table>
        </div>
      </div>

      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title={editing ? 'Edit Account' : 'New Account'} size="md">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Account Code *</label>
              <input className="input-field" value={form.code} onChange={e => setForm({...form, code: e.target.value})} required disabled={!!editing} />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Account Name *</label>
              <input className="input-field" value={form.name} onChange={e => setForm({...form, name: e.target.value})} required />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Arabic Name</label>
              <input className="input-field" dir="rtl" value={form.nameAr || ''} onChange={e => setForm({...form, nameAr: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Account Type *</label>
              <select className="input-field" value={form.accountType} onChange={e => setForm({...form, accountType: parseInt(e.target.value)})} required>
                <option value={1}>Asset</option><option value={2}>Liability</option>
                <option value={3}>Equity</option><option value={4}>Revenue</option><option value={5}>Expense</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Category *</label>
              <select className="input-field" value={form.categoryId} onChange={e => setForm({...form, categoryId: e.target.value})} required>
                <option value="">Select category</option>
                {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
              </select>
            </div>
            <div className="flex items-end">
              <label className="flex items-center gap-2 cursor-pointer">
                <input type="checkbox" className="w-4 h-4" checked={form.allowPosting} onChange={e => setForm({...form, allowPosting: e.target.checked})} />
                <span className="text-sm dark:text-gray-300">Allow Posting</span>
              </label>
            </div>
          </div>
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" className="btn-primary">{editing ? 'Update' : 'Create'} Account</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
