import type { LucideIcon } from 'lucide-react';

export interface AdminKpi {
  label: string;
  value: number | string;
  icon: LucideIcon;
}

interface AdminKpiStripProps {
  items: AdminKpi[];
}

function AdminKpiStrip({ items }: AdminKpiStripProps) {
  return (
    <section
      aria-label="Chỉ số tổng quan"
      className="grid grid-cols-2 divide-y divide-slate-200 overflow-hidden rounded-md border border-slate-200 bg-white md:grid-cols-4 md:divide-x md:divide-y-0"
    >
      {items.map(({ label, value, icon: Icon }) => (
        <div key={label} className="flex items-center gap-3 p-3.5">
          <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-slate-100 text-slate-600">
            <Icon size={16} aria-hidden="true" />
          </span>
          <div className="min-w-0">
            <p className="truncate text-xs text-slate-500">{label}</p>
            <p className="text-base font-semibold text-slate-800">{value}</p>
          </div>
        </div>
      ))}
    </section>
  );
}

export default AdminKpiStrip;
