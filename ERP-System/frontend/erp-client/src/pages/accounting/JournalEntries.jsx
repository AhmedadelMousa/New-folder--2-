import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { BookOpen, Plus, Check, RotateCcw, Trash2, Search } from 'lucide-react';
import Table from '../../components/common/Table';
import Modal from '../../components/common/Modal';
import Pagination from '../../components/common/Pagination';
import { accountingService } from '../../services/accountingService';
import toast from 'react-hot-toast';

const emptyLine = { accountId: '', debit: 0, credit: 0, description: '', costCenter: '' };

export default function JournalEntries() {
  const { t } = useTranslation();
  const now = new Date();
  const [entries, setEntries] = useState([]);
  const [accounts, setAccounts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [month, setMonth] = useState(now.getMonth() + 1);
  const [year, setYear] = useState(now.getFullYear());
  const [search, setSearch] = useState('');
  const [modalOpen, setModalOpen] = useState(false);
  const [detailModal, setDetailModal] = useState(null);
  const [form, setForm] = useState({ entryDate: new Date().toISOString().split('T')[0], description: '', reference: '', notes: '', lines: [{ ...emptyLine }, { ...emptyLine }] });

  const load = async () => {
    setLoading(true);
    try {
      const res = await accountingService.getJournalEntries({ pageNumber: page, pageSize: 15, searchTerm: search }, month, year);
      setEntries(res.data.data.items);
      setTotalCount(res.data.data.totalCount);
      setTotalPages(res.data.data.totalPages);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [page, month, year, search]);
  useEffect(() => {
    accountingService.getAccounts({ pageNumber: 1, pageSize: 200 }).then(r => setAccounts(r.data.data.items));
  }, []);

  const addLine = () => setForm({ ...form, lines: [...form.lines, { ...emptyLine }] });
  const removeLine = (i) => setForm({ ...form, lines: form.lines.filter((_, idx) => idx !== i) });
  const updateLine = (i, field, value) => {
    const lines = [...form.lines];
    lines[i] = { ...lines[i], [field]: field === 'debit' || field === 'credit' ? parseFloat(value) || 0 : value };
    setForm({ ...form, lines });
  };

  const totalDebit = form.lines.reduce((s, l) => s + (l.debit || 0), 0);
  const totalCredit = form.lines.reduce((s, l) => s + (l.credit || 0), 0);
  const isBalanced = Math.abs(totalDebit - totalCredit) < 0.01;

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!isBalanced) { toast.error('Journal entry must be balanced!'); return; }
    try {
      await accountingService.createJournalEntry({ ...form, lines: form.lines.filter(l => l.accountId && (l.debit > 0 || l.credit > 0)).map(l => ({ ...l, accountId: parseInt(l.accountId) })) });
      toast.success('Journal entry created');
      setModalOpen(false);
      setForm({ entryDate: new Date().toISOString().split('T')[0], description: '', reference: '', notes: '', lines: [{ ...emptyLine }, { ...emptyLine }] });
      load();
    } catch {}
  };

  const handlePost = async (id) => {
    try { await accountingService.postJournalEntry(id); toast.success('Entry posted'); load(); } catch {}
  };

  const handleReverse = async (id) => {
    if (!confirm('Reverse this journal entry?')) return;
    try { await accountingService.reverseJournalEntry(id); toast.success('Entry reversed'); load(); } catch {}
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this draft entry?')) return;
    try { await accountingService.deleteJournalEntry(id); toast.success('Entry deleted'); load(); } catch {}
  };

  const statusBadge = (status) => {
    const map = { Posted: 'badge-green', Draft: 'badge-yellow', Reversed: 'badge-red' };
    return <span className={map[status] || 'badge-blue'}>{status}</span>;
  };

  const columns = [
    { header: 'Entry #', render: r => <span className="font-mono text-xs font-medium text-primary-600 dark:text-primary-400">{r.entryNumber}</span> },
    { header: 'Date', render: r => new Date(r.entryDate).toLocaleDateString() },
    { header: 'Description', render: r => <span className="font-medium dark:text-white max-w-xs truncate">{r.description}</span> },
    { header: 'Reference', render: r => r.reference || <span className="text-gray-400">-</span> },
    { header: 'Debit', render: r => <span className="font-semibold text-blue-600">{r.totalDebit?.toLocaleString()}</span> },
    { header: 'Credit', render: r => <span className="font-semibold text-green-600">{r.totalCredit?.toLocaleString()}</span> },
    { header: 'Status', render: r => statusBadge(r.status) },
    { header: 'Actions', render: r => (
      <div className="flex gap-1">
        <button onClick={() => setDetailModal(r)} className="text-xs px-2 py-1 bg-gray-100 dark:bg-gray-700 rounded text-gray-600 dark:text-gray-300 hover:bg-gray-200">View</button>
        {r.status === 'Draft' && <button onClick={() => handlePost(r.id)} className="text-xs px-2 py-1 bg-green-100 text-green-700 rounded hover:bg-green-200"><Check size={12} /></button>}
        {r.status === 'Posted' && <button onClick={() => handleReverse(r.id)} className="text-xs px-2 py-1 bg-yellow-100 text-yellow-700 rounded hover:bg-yellow-200"><RotateCcw size={12} /></button>}
        {r.status === 'Draft' && <button onClick={() => handleDelete(r.id)} className="text-xs px-2 py-1 bg-red-100 text-red-600 rounded hover:bg-red-200"><Trash2 size={12} /></button>}
      </div>
    )}
  ];

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <BookOpen size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('accounting.journalTitle')}</h1>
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
          <button onClick={() => setModalOpen(true)} className="btn-primary flex items-center gap-2">
            <Plus size={16} /> New Entry
          </button>
        </div>
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700">
          <div className="relative w-64">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} placeholder="Search entries..." className="input-field pl-9" />
          </div>
        </div>
        <Table columns={columns} data={entries} loading={loading} />
        <Pagination currentPage={page} totalPages={totalPages} onPageChange={setPage} totalCount={totalCount} pageSize={15} />
      </div>

      {/* Create Modal */}
      <Modal isOpen={modalOpen} onClose={() => setModalOpen(false)} title="New Journal Entry" size="xl">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Date *</label>
              <input type="date" className="input-field" value={form.entryDate} onChange={e => setForm({...form, entryDate: e.target.value})} required />
            </div>
            <div className="col-span-2">
              <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Description *</label>
              <input className="input-field" value={form.description} onChange={e => setForm({...form, description: e.target.value})} required />
            </div>
          </div>
          <div>
            <div className="flex items-center justify-between mb-2">
              <label className="text-sm font-medium text-gray-700 dark:text-gray-300">Journal Lines</label>
              <button type="button" onClick={addLine} className="text-xs text-primary-600 hover:underline">+ Add Line</button>
            </div>
            <div className="border border-gray-200 dark:border-gray-700 rounded-lg overflow-hidden">
              <table className="w-full text-xs">
                <thead className="bg-gray-50 dark:bg-gray-700">
                  <tr>
                    <th className="px-3 py-2 text-left font-semibold text-gray-600 dark:text-gray-300">Account</th>
                    <th className="px-3 py-2 text-left font-semibold w-32">Debit</th>
                    <th className="px-3 py-2 text-left font-semibold w-32">Credit</th>
                    <th className="px-3 py-2 text-left font-semibold">Description</th>
                    <th className="px-3 py-2 w-8"></th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100 dark:divide-gray-700">
                  {form.lines.map((line, i) => (
                    <tr key={i}>
                      <td className="px-3 py-2">
                        <select className="input-field text-xs" value={line.accountId} onChange={e => updateLine(i, 'accountId', e.target.value)}>
                          <option value="">Select account</option>
                          {accounts.filter(a => a.isActive).map(a => <option key={a.id} value={a.id}>{a.code} - {a.name}</option>)}
                        </select>
                      </td>
                      <td className="px-3 py-2"><input type="number" className="input-field text-xs w-28" value={line.debit} min="0" step="0.01" onChange={e => updateLine(i, 'debit', e.target.value)} /></td>
                      <td className="px-3 py-2"><input type="number" className="input-field text-xs w-28" value={line.credit} min="0" step="0.01" onChange={e => updateLine(i, 'credit', e.target.value)} /></td>
                      <td className="px-3 py-2"><input className="input-field text-xs" value={line.description} onChange={e => updateLine(i, 'description', e.target.value)} /></td>
                      <td className="px-3 py-2"><button type="button" onClick={() => removeLine(i)} className="text-red-400 hover:text-red-600 font-bold">×</button></td>
                    </tr>
                  ))}
                </tbody>
                <tfoot className="bg-gray-50 dark:bg-gray-700">
                  <tr>
                    <td className="px-3 py-2 font-bold dark:text-white text-xs">Totals</td>
                    <td className="px-3 py-2 font-bold text-blue-600 text-xs">{totalDebit.toLocaleString()}</td>
                    <td className="px-3 py-2 font-bold text-green-600 text-xs">{totalCredit.toLocaleString()}</td>
                    <td colSpan={2} className="px-3 py-2 text-xs">
                      {isBalanced ? <span className="badge-green">Balanced ✓</span> : <span className="badge-red">Unbalanced! Diff: {Math.abs(totalDebit - totalCredit).toLocaleString()}</span>}
                    </td>
                  </tr>
                </tfoot>
              </table>
            </div>
          </div>
          <div className="flex justify-end gap-3">
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">Cancel</button>
            <button type="submit" disabled={!isBalanced} className="btn-primary disabled:opacity-50">Save as Draft</button>
          </div>
        </form>
      </Modal>

      {/* Detail Modal */}
      <Modal isOpen={!!detailModal} onClose={() => setDetailModal(null)} title={`Journal Entry: ${detailModal?.entryNumber}`} size="lg">
        {detailModal && (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-3 text-sm">
              <div><span className="text-gray-500">Date:</span> <span className="font-medium dark:text-white ml-2">{new Date(detailModal.entryDate).toLocaleDateString()}</span></div>
              <div><span className="text-gray-500">Status:</span> <span className="ml-2">{detailModal.status === 'Posted' ? <span className="badge-green">Posted</span> : <span className="badge-yellow">Draft</span>}</span></div>
              <div className="col-span-2"><span className="text-gray-500">Description:</span> <span className="font-medium dark:text-white ml-2">{detailModal.description}</span></div>
            </div>
            <table className="w-full text-sm border border-gray-200 dark:border-gray-700 rounded-lg overflow-hidden">
              <thead className="bg-gray-50 dark:bg-gray-700">
                <tr>
                  <th className="table-header">Account</th>
                  <th className="table-header text-right">Debit</th>
                  <th className="table-header text-right">Credit</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100 dark:divide-gray-700">
                {detailModal.lines?.map((line, i) => (
                  <tr key={i}>
                    <td className="table-cell">{line.accountCode} - {line.accountName}</td>
                    <td className="table-cell text-right font-medium">{line.debit > 0 ? line.debit.toLocaleString() : '-'}</td>
                    <td className="table-cell text-right font-medium">{line.credit > 0 ? line.credit.toLocaleString() : '-'}</td>
                  </tr>
                ))}
              </tbody>
              <tfoot className="bg-gray-50 dark:bg-gray-700 font-bold">
                <tr>
                  <td className="table-cell">Total</td>
                  <td className="table-cell text-right text-blue-600">{detailModal.totalDebit?.toLocaleString()}</td>
                  <td className="table-cell text-right text-green-600">{detailModal.totalCredit?.toLocaleString()}</td>
                </tr>
              </tfoot>
            </table>
          </div>
        )}
      </Modal>
    </div>
  );
}
