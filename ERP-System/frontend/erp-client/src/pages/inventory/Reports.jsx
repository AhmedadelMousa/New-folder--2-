import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { BarChart3, Download, Package, TrendingUp, TrendingDown, AlertTriangle } from 'lucide-react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';
import StatCard from '../../components/common/StatCard';
import { inventoryService } from '../../services/inventoryService';

export default function InventoryReports() {
  const { t } = useTranslation();
  const [summary, setSummary] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    inventoryService.getStockSummary().then(r => { setSummary(r.data.data); setLoading(false); });
  }, []);

  const handleExport = async () => {
    try {
      const res = await inventoryService.exportInventory();
      const url = URL.createObjectURL(res.data);
      const a = document.createElement('a'); a.href = url; a.download = 'Inventory_Report.xlsx'; a.click();
    } catch {}
  };

  const chartData = summary?.lowStockItems?.slice(0, 8).map(p => ({
    name: p.name.substring(0, 15),
    stock: p.currentStock,
    min: p.minStockLevel
  })) ?? [];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <BarChart3 size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('inventory.reportsTitle')}</h1>
        </div>
        <button onClick={handleExport} className="btn-secondary flex items-center gap-2">
          <Download size={15} /> Export Excel
        </button>
      </div>

      {loading ? <div className="text-center py-10 text-gray-400">Loading...</div> : summary && (
        <>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            <StatCard title="Total Products" value={summary.totalProducts} icon={Package} color="blue" />
            <StatCard title="Low Stock" value={summary.lowStockProducts} icon={AlertTriangle} color="orange" subtitle="Below minimum" />
            <StatCard title="Out of Stock" value={summary.outOfStockProducts} icon={AlertTriangle} color="red" />
            <StatCard title="Total Value" value={`${(summary.totalInventoryValue/1000).toFixed(1)}K EGP`} icon={TrendingUp} color="green" />
          </div>

          {summary.lowStockItems?.length > 0 && (
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
              <div className="card p-5">
                <h3 className="font-semibold text-gray-900 dark:text-white mb-4">Low Stock Products</h3>
                <ResponsiveContainer width="100%" height={240}>
                  <BarChart data={chartData}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Bar dataKey="stock" name="Current Stock" fill="#f97316" radius={[3,3,0,0]} />
                    <Bar dataKey="min" name="Min Level" fill="#94a3b8" radius={[3,3,0,0]} />
                  </BarChart>
                </ResponsiveContainer>
              </div>

              <div className="card p-5">
                <h3 className="font-semibold text-orange-600 dark:text-orange-400 mb-3 flex items-center gap-2">
                  <AlertTriangle size={16} /> Low Stock Alerts
                </h3>
                <div className="space-y-2 max-h-64 overflow-y-auto">
                  {summary.lowStockItems.map((p, i) => (
                    <div key={i} className="flex justify-between items-center p-2 bg-orange-50 dark:bg-orange-900/10 rounded-lg">
                      <div>
                        <div className="text-sm font-medium dark:text-white">{p.name}</div>
                        <div className="text-xs text-gray-500">{p.code} · {p.categoryName}</div>
                      </div>
                      <div className="text-right">
                        <div className="text-sm font-bold text-orange-600">{p.currentStock} left</div>
                        <div className="text-xs text-gray-400">Min: {p.minStockLevel}</div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}
