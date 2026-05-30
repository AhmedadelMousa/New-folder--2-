import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Upload, Download, Clock, Calendar, Search } from 'lucide-react';
import Table from '../../components/common/Table';
import StatCard from '../../components/common/StatCard';
import { hrService } from '../../services/hrService';
import toast from 'react-hot-toast';

export default function Attendance() {
  const { t } = useTranslation();
  const now = new Date();
  const [month, setMonth] = useState(now.getMonth() + 1);
  const [year, setYear] = useState(now.getFullYear());
  const [attendance, setAttendance] = useState([]);
  const [summary, setSummary] = useState([]);
  const [loading, setLoading] = useState(true);
  const [uploading, setUploading] = useState(false);
  const [search, setSearch] = useState('');
  const [viewMode, setViewMode] = useState('summary');

  const load = async () => {
    setLoading(true);
    try {
      const [attRes, sumRes] = await Promise.all([
        hrService.getAttendance(month, year),
        hrService.getAttendanceSummary(month, year)
      ]);
      setAttendance(attRes.data.data);
      setSummary(sumRes.data.data);
    } catch {}
    finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [month, year]);

  const handleUpload = async (e) => {
    const file = e.target.files[0];
    if (!file) return;
    setUploading(true);
    const formData = new FormData();
    formData.append('file', file);
    formData.append('month', month);
    formData.append('year', year);
    try {
      const res = await hrService.uploadAttendance(formData);
      toast.success(res.data.message);
      load();
    } catch {}
    finally { setUploading(false); e.target.value = ''; }
  };

  const handleExport = async () => {
    try {
      const res = await hrService.exportAttendance(month, year);
      const url = URL.createObjectURL(res.data);
      const a = document.createElement('a'); a.href = url;
      a.download = `Attendance_${month}_${year}.xlsx`; a.click();
    } catch {}
  };

  const summaryColumns = [
    { header: 'Code', render: r => <span className="font-mono text-xs text-gray-500">{r.employeeCode}</span> },
    { header: 'Employee', key: 'employeeName', render: r => <span className="font-medium dark:text-white">{r.employeeName}</span> },
    { header: 'Present Days', render: r => <span className="badge-green">{r.presentDays}</span> },
    { header: 'Absent Days', render: r => r.absentDays > 0 ? <span className="badge-red">{r.absentDays}</span> : <span className="text-gray-400">0</span> },
    { header: 'Total Hours', render: r => <span className="font-medium">{r.totalWorkingHours?.toFixed(1)}h</span> },
    { header: 'Overtime Hrs', render: r => r.totalOvertimeHours > 0
      ? <span className="badge-blue">+{r.totalOvertimeHours?.toFixed(1)}h</span>
      : <span className="text-gray-400">-</span>
    },
    { header: 'Net Salary', render: r => <span className="font-semibold text-green-600">{r.netSalary?.toLocaleString()} EGP</span> },
  ];

  const detailColumns = [
    { header: 'Employee', render: r => <span className="font-medium dark:text-white">{r.employeeName}</span> },
    { header: 'Date', render: r => new Date(r.attendanceDate).toLocaleDateString() },
    { header: 'Check In', render: r => r.checkIn || <span className="text-gray-400">-</span> },
    { header: 'Check Out', render: r => r.checkOut || <span className="text-gray-400">-</span> },
    { header: 'Working Hrs', render: r => r.isAbsent ? <span className="badge-red">Absent</span> : <span>{r.workingHours?.toFixed(1)}h</span> },
    { header: 'Overtime', render: r => r.overtimeHours > 0 ? <span className="badge-blue">+{r.overtimeHours?.toFixed(1)}h</span> : <span className="text-gray-400">-</span> },
    { header: 'Status', render: r => {
      if (r.isAbsent) return <span className="badge-red">Absent</span>;
      if (r.isHoliday) return <span className="badge-yellow">Holiday</span>;
      if (r.isWeekend) return <span className="badge-yellow">Weekend</span>;
      return <span className="badge-green">Present</span>;
    }},
  ];

  const filteredSummary = summary.filter(s =>
    s.employeeName?.toLowerCase().includes(search.toLowerCase()) ||
    s.employeeCode?.toLowerCase().includes(search.toLowerCase())
  );

  const totalPresent = summary.reduce((s, r) => s + r.presentDays, 0);
  const totalAbsent = summary.reduce((s, r) => s + r.absentDays, 0);
  const totalOT = summary.reduce((s, r) => s + r.totalOvertimeHours, 0);

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <Clock size={22} className="text-primary-600" />
          <h1 className="text-xl font-bold dark:text-white">{t('hr.attendanceTitle')}</h1>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <select className="input-field w-auto" value={month} onChange={e => setMonth(parseInt(e.target.value))}>
            {Array.from({length: 12}, (_, i) => (
              <option key={i+1} value={i+1}>{new Date(2024, i, 1).toLocaleString('default', {month: 'long'})}</option>
            ))}
          </select>
          <select className="input-field w-auto" value={year} onChange={e => setYear(parseInt(e.target.value))}>
            {[2023, 2024, 2025, 2026].map(y => <option key={y} value={y}>{y}</option>)}
          </select>
          <label className={`btn-primary flex items-center gap-2 cursor-pointer ${uploading ? 'opacity-60' : ''}`}>
            <Upload size={15} />
            {uploading ? 'Uploading...' : 'Upload Excel'}
            <input type="file" accept=".xlsx,.xls" className="hidden" onChange={handleUpload} disabled={uploading} />
          </label>
          <button onClick={handleExport} className="btn-secondary flex items-center gap-2">
            <Download size={15} /> Export
          </button>
        </div>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
        <StatCard title="Total Employees" value={summary.length} icon={Calendar} color="blue" />
        <StatCard title="Total Present Days" value={totalPresent} icon={Clock} color="green" />
        <StatCard title="Total Absent Days" value={totalAbsent} icon={Clock} color="red" />
        <StatCard title="Total Overtime Hrs" value={`${totalOT.toFixed(1)}h`} icon={Clock} color="orange" />
      </div>

      <div className="card">
        <div className="p-4 border-b border-gray-100 dark:border-gray-700 flex items-center justify-between">
          <div className="flex gap-2">
            {['summary', 'detail'].map(v => (
              <button key={v} onClick={() => setViewMode(v)}
                className={`px-4 py-1.5 rounded-lg text-sm font-medium transition-colors capitalize
                  ${viewMode === v ? 'bg-primary-600 text-white' : 'bg-gray-100 dark:bg-gray-700 text-gray-600 dark:text-gray-300'}`}>
                {v}
              </button>
            ))}
          </div>
          <div className="relative w-56">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Search..." className="input-field pl-9" />
          </div>
        </div>
        {viewMode === 'summary' ? (
          <Table columns={summaryColumns} data={filteredSummary} loading={loading} />
        ) : (
          <Table columns={detailColumns}
            data={attendance.filter(a => a.employeeName?.toLowerCase().includes(search.toLowerCase()))}
            loading={loading} />
        )}
      </div>

      {/* Excel Format Guide */}
      <div className="card p-4 bg-blue-50 dark:bg-blue-900/10 border-blue-200 dark:border-blue-800">
        <h3 className="text-sm font-semibold text-blue-800 dark:text-blue-300 mb-2">Excel File Format</h3>
        <p className="text-xs text-blue-700 dark:text-blue-400">Required columns in order: <span className="font-mono bg-blue-100 dark:bg-blue-800 px-1 rounded">A: Employee Code</span> <span className="font-mono bg-blue-100 dark:bg-blue-800 px-1 rounded">B: Date (YYYY-MM-DD)</span> <span className="font-mono bg-blue-100 dark:bg-blue-800 px-1 rounded">C: Check In (HH:MM)</span> <span className="font-mono bg-blue-100 dark:bg-blue-800 px-1 rounded">D: Check Out (HH:MM)</span></p>
      </div>
    </div>
  );
}
