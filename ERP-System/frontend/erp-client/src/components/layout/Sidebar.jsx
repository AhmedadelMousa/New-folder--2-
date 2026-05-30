import { NavLink, useLocation } from 'react-router-dom';
import {
  LayoutDashboard, Users, Clock, DollarSign, BookOpen,
  BarChart3, Package, TruckIcon, Home, CreditCard,
  Settings, ChevronDown, ChevronRight, Building2
} from 'lucide-react';
import { useState } from 'react';
import { useTranslation } from 'react-i18next';

const buildModules = (t) => [
  {
    label: t('nav.dashboard'),
    icon: LayoutDashboard,
    path: '/',
    exact: true
  },
  {
    label: t('nav.hrPayroll'),
    icon: Users,
    color: 'text-blue-500',
    children: [
      { label: t('nav.employees'), path: '/hr/employees', icon: Users },
      { label: t('nav.attendance'), path: '/hr/attendance', icon: Clock },
      { label: t('nav.salary'), path: '/hr/salary', icon: DollarSign },
      { label: t('nav.overtimeRules'), path: '/hr/overtime-rules', icon: Settings },
    ]
  },
  {
    label: t('nav.accounting'),
    icon: BookOpen,
    color: 'text-green-500',
    children: [
      { label: t('nav.chartOfAccounts'), path: '/accounting/accounts', icon: BookOpen },
      { label: t('nav.journalEntries'), path: '/accounting/journal-entries', icon: BarChart3 },
      { label: t('nav.reports'), path: '/accounting/reports', icon: BarChart3 },
    ]
  },
  {
    label: t('nav.inventory'),
    icon: Package,
    color: 'text-orange-500',
    children: [
      { label: t('nav.products'), path: '/inventory/products', icon: Package },
      { label: t('nav.stockTransactions'), path: '/inventory/transactions', icon: TruckIcon },
      { label: t('nav.reports'), path: '/inventory/reports', icon: BarChart3 },
    ]
  },
  {
    label: t('nav.installments'),
    icon: Home,
    color: 'text-purple-500',
    children: [
      { label: t('nav.clients'), path: '/installments/clients', icon: Users },
      { label: t('nav.apartments'), path: '/installments/apartments', icon: Building2 },
      { label: t('nav.payments'), path: '/installments/payments', icon: CreditCard },
    ]
  },
];

function NavItem({ item, collapsed }) {
  const location = useLocation();
  const [open, setOpen] = useState(() =>
    item.children?.some(c => location.pathname.startsWith(c.path)) ?? false
  );

  if (item.children) {
    const isActive = item.children.some(c => location.pathname.startsWith(c.path));
    return (
      <div>
        <button
          onClick={() => setOpen(!open)}
          className={`w-full flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all
            ${isActive
              ? 'bg-primary-50 dark:bg-primary-900/20 text-primary-700 dark:text-primary-400'
              : 'text-gray-600 dark:text-gray-400 hover:bg-gray-100 dark:hover:bg-gray-700'
            }`}
        >
          <item.icon size={18} className={item.color} />
          {!collapsed && (
            <>
              <span className="flex-1 text-left">{item.label}</span>
              {open ? <ChevronDown size={14} /> : <ChevronRight size={14} />}
            </>
          )}
        </button>
        {open && !collapsed && (
          <div className="ml-6 mt-1 space-y-0.5 border-l-2 border-gray-200 dark:border-gray-700 pl-3">
            {item.children.map(child => (
              <NavLink
                key={child.path}
                to={child.path}
                className={({ isActive }) =>
                  `flex items-center gap-2 px-2 py-2 rounded-lg text-sm transition-all
                  ${isActive
                    ? 'text-primary-700 dark:text-primary-400 font-medium bg-primary-50 dark:bg-primary-900/20'
                    : 'text-gray-500 dark:text-gray-400 hover:text-gray-900 dark:hover:text-gray-200 hover:bg-gray-50 dark:hover:bg-gray-700'
                  }`
                }
              >
                <child.icon size={15} />
                {child.label}
              </NavLink>
            ))}
          </div>
        )}
      </div>
    );
  }

  return (
    <NavLink
      to={item.path}
      end={item.exact}
      className={({ isActive }) =>
        `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all
        ${isActive
          ? 'bg-primary-600 text-white shadow-sm'
          : 'text-gray-600 dark:text-gray-400 hover:bg-gray-100 dark:hover:bg-gray-700'
        }`
      }
    >
      <item.icon size={18} />
      {!collapsed && item.label}
    </NavLink>
  );
}

export default function Sidebar({ collapsed }) {
  const { t } = useTranslation();
  const modules = buildModules(t);
  return (
    <aside className={`${collapsed ? 'w-16' : 'w-64'} flex-shrink-0 flex flex-col bg-white dark:bg-gray-800 border-r border-gray-200 dark:border-gray-700 transition-all duration-300 min-h-screen`}>
      {/* Logo */}
      <div className="flex items-center gap-3 px-4 h-16 border-b border-gray-200 dark:border-gray-700">
        <div className="w-8 h-8 bg-primary-600 rounded-lg flex items-center justify-center flex-shrink-0">
          <Building2 size={18} className="text-white" />
        </div>
        {!collapsed && (
          <div>
            <div className="font-bold text-gray-900 dark:text-white text-sm">{t('common.appName')}</div>
            <div className="text-xs text-gray-500 dark:text-gray-400">{t('common.enterprise')}</div>
          </div>
        )}
      </div>

      {/* Navigation */}
      <nav className="flex-1 px-3 py-4 space-y-1 overflow-y-auto">
        {modules.map((item, i) => (
          <NavItem key={i} item={item} collapsed={collapsed} />
        ))}
      </nav>
    </aside>
  );
}
