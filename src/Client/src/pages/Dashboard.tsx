import { useQuery } from '@tanstack/react-query';
import { analyticsApi } from '@/features/analytics/api/analyticsApi';
import { incidentsApi } from '@/features/incidents/api/incidentsApi';
import type { DashboardStats, IncidentsByStatus, IncidentsByCategory, IncidentsBySeverity, IncidentTrend, Incident } from '@/features/incidents/types/incidents.types';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Line, Area, AreaChart
} from 'recharts';
import { format, subDays } from 'date-fns';
import { Link } from 'react-router-dom';
import { AlertTriangle, TrendingUp, Clock, CheckCircle, ArrowRight, Plus } from 'lucide-react';

export default function Dashboard() {
  const { data: stats, isLoading: statsLoading } = useQuery<DashboardStats>({
    queryKey: ['dashboard-stats'],
    queryFn: analyticsApi.getDashboardStats,
  });

  const { data: byStatus } = useQuery<IncidentsByStatus>({
    queryKey: ['incidents-by-status'],
    queryFn: analyticsApi.getByStatus,
  });

  const { data: byCategory } = useQuery<IncidentsByCategory>({
    queryKey: ['incidents-by-category'],
    queryFn: analyticsApi.getByCategory,
  });

  const { data: bySeverity } = useQuery<IncidentsBySeverity>({
    queryKey: ['incidents-by-severity'],
    queryFn: analyticsApi.getBySeverity,
  });

  const { data: trend } = useQuery<IncidentTrend>({
    queryKey: ['incident-trend'],
    queryFn: () => analyticsApi.getTrend(
      format(subDays(new Date(), 30), 'yyyy-MM-dd'),
      format(new Date(), 'yyyy-MM-dd')
    ),
  });

  const { data: recentIncidents } = useQuery<Incident[]>({
    queryKey: ['recent-incidents'],
    queryFn: () => incidentsApi.getRecent(5),
  });

  if (statsLoading) {
    return (
      <div className="flex items-center justify-center h-96">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-4 border-blue-600 border-t-transparent mx-auto mb-4"></div>
          <p className="text-gray-500">Loading dashboard...</p>
        </div>
      </div>
    );
  }

  const statCards = [
    {
      title: 'Total Incidents',
      value: stats?.totalIncidents ?? 0,
      icon: AlertTriangle,
      gradient: 'from-blue-500 to-blue-600',
      bgLight: 'bg-blue-50',
      textColor: 'text-blue-600',
      change: stats?.previousPeriodComparison?.totalIncidentsChange,
    },
    {
      title: 'This Month',
      value: stats?.incidentsThisMonth ?? 0,
      icon: TrendingUp,
      gradient: 'from-purple-500 to-purple-600',
      bgLight: 'bg-purple-50',
      textColor: 'text-purple-600',
    },
    {
      title: 'Open Incidents',
      value: stats?.openIncidents ?? 0,
      icon: Clock,
      gradient: 'from-amber-500 to-orange-500',
      bgLight: 'bg-amber-50',
      textColor: 'text-amber-600',
    },
    {
      title: 'Avg Resolution',
      value: `${stats?.averageResolutionDays ?? 0} days`,
      icon: CheckCircle,
      gradient: 'from-green-500 to-emerald-500',
      bgLight: 'bg-green-50',
      textColor: 'text-green-600',
    },
  ];

  const CustomTooltip = ({ active, payload, label }: { active?: boolean; payload?: Array<{ name: string; value: number; color: string }>; label?: string }) => {
    if (active && payload && payload.length) {
      return (
        <div className="bg-white px-4 py-3 rounded-lg shadow-lg border border-gray-100">
          <p className="text-sm font-medium text-gray-900 mb-1">{label}</p>
          {payload.map((entry, index) => (
            <p key={index} className="text-sm" style={{ color: entry.color }}>
              {entry.name}: {entry.value}
            </p>
          ))}
        </div>
      );
    }
    return null;
  };

  return (
    <div className="space-y-6 fade-in">
      {/* Header */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
          <p className="text-gray-500 mt-1">Near miss incident overview and analytics</p>
        </div>
        <Link to="/incidents/new" className="btn-primary inline-flex items-center gap-2">
          <Plus className="w-4 h-4" />
          Report Incident
        </Link>
      </div>

      {/* Stat Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {statCards.map((stat) => (
          <div key={stat.title} className="card group">
            <div className="flex items-start justify-between">
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-500">{stat.title}</p>
                <p className="text-3xl font-bold text-gray-900 mt-2">{stat.value}</p>
                {stat.change !== undefined && stat.change !== 0 && (
                  <p className={`text-sm mt-2 flex items-center gap-1 ${stat.change > 0 ? 'text-red-600' : 'text-green-600'}`}>
                    <TrendingUp className={`w-4 h-4 ${stat.change < 0 ? 'rotate-180' : ''}`} />
                    {Math.abs(stat.change)}% vs last period
                  </p>
                )}
              </div>
              <div className={`${stat.bgLight} p-3 rounded-xl group-hover:scale-110 transition-transform duration-200`}>
                <stat.icon className={`w-6 h-6 ${stat.textColor}`} />
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Charts Row */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Trend Chart */}
        <div className="card">
          <div className="flex items-center justify-between mb-4">
            <h3 className="text-lg font-semibold text-gray-900">Incident Trend</h3>
            <span className="text-sm text-gray-500">Last 30 days</span>
          </div>
          {trend && trend.dataPoints.length > 0 && (
            <ResponsiveContainer width="100%" height={280}>
              <AreaChart data={trend.dataPoints}>
                <defs>
                  <linearGradient id="colorCount" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#3b82f6" stopOpacity={0.2}/>
                    <stop offset="95%" stopColor="#3b82f6" stopOpacity={0}/>
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="#f1f5f9" />
                <XAxis dataKey="label" tick={{ fontSize: 11, fill: '#6b7280' }} tickLine={false} axisLine={false} />
                <YAxis tick={{ fontSize: 11, fill: '#6b7280' }} tickLine={false} axisLine={false} />
                <Tooltip content={<CustomTooltip />} />
                <Area type="monotone" dataKey="count" stroke="#3b82f6" strokeWidth={2} fillOpacity={1} fill="url(#colorCount)" name="Incidents" />
                <Line type="monotone" dataKey="movingAverage7" stroke="#10b981" strokeWidth={2} strokeDasharray="5 5" dot={false} name="7-Day Avg" />
              </AreaChart>
            </ResponsiveContainer>
          )}
        </div>

        {/* By Category */}
        <div className="card">
          <div className="flex items-center justify-between mb-4">
            <h3 className="text-lg font-semibold text-gray-900">By Category</h3>
            <Link to="/incidents" className="text-sm text-blue-600 hover:text-blue-700 flex items-center gap-1">
              View all <ArrowRight className="w-4 h-4" />
            </Link>
          </div>
          {byCategory && byCategory.items.length > 0 && (
            <ResponsiveContainer width="100%" height={280}>
              <BarChart data={byCategory.items.slice(0, 6)} layout="vertical" margin={{ left: 10 }}>
                <CartesianGrid strokeDasharray="3 3" stroke="#f1f5f9" horizontal={false} />
                <XAxis type="number" tick={{ fontSize: 11, fill: '#6b7280' }} tickLine={false} axisLine={false} />
                <YAxis dataKey="categoryName" type="category" width={100} tick={{ fontSize: 11, fill: '#6b7280' }} tickLine={false} axisLine={false} />
                <Tooltip content={<CustomTooltip />} cursor={{ fill: '#f9fafb' }} />
                <Bar dataKey="count" fill="#3b82f6" radius={[0, 4, 4, 0]} name="Incidents" />
              </BarChart>
            </ResponsiveContainer>
          )}
        </div>
      </div>

      {/* Second Row */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* By Status */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">By Status</h3>
          {byStatus && byStatus.items.length > 0 && (
            <div className="space-y-3">
              {byStatus.items.map((item) => (
                <div key={item.status} className="group">
                  <div className="flex items-center justify-between mb-1">
                    <span className="text-sm text-gray-600">{item.statusLabel}</span>
                    <span className="text-sm font-semibold text-gray-900">{item.count}</span>
                  </div>
                  <div className="h-2 bg-gray-100 rounded-full overflow-hidden">
                    <div
                      className="h-full bg-gradient-to-r from-blue-500 to-blue-600 rounded-full transition-all duration-500 group-hover:opacity-80"
                      style={{ width: `${item.percentage}%` }}
                    />
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* By Severity */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">By Severity</h3>
          {bySeverity && bySeverity.items.length > 0 && (
            <ResponsiveContainer width="100%" height={200}>
              <PieChart>
                <Pie
                  data={bySeverity.items}
                  dataKey="count"
                  nameKey="severityLabel"
                  cx="50%"
                  cy="50%"
                  innerRadius={45}
                  outerRadius={75}
                  paddingAngle={2}
                  label={({ name, percent }) => `${name} ${((percent ?? 0) * 100).toFixed(0)}%`}
                  labelLine={false}
                >
                  {bySeverity.items.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.color} stroke="white" strokeWidth={2} />
                  ))}
                </Pie>
                <Tooltip content={<CustomTooltip />} />
              </PieChart>
            </ResponsiveContainer>
          )}
        </div>

        {/* Recent Incidents */}
        <div className="card">
          <div className="flex items-center justify-between mb-4">
            <h3 className="text-lg font-semibold text-gray-900">Recent Incidents</h3>
            <Link to="/incidents" className="text-sm text-blue-600 hover:text-blue-700 flex items-center gap-1">
              View all <ArrowRight className="w-4 h-4" />
            </Link>
          </div>
          <div className="space-y-2">
            {recentIncidents?.map((incident) => (
              <Link
                key={incident.id}
                to={`/incidents/${incident.id}`}
                className="block p-3 rounded-lg hover:bg-gray-50 border border-transparent hover:border-gray-100 transition-all duration-200"
              >
                <div className="flex items-start justify-between gap-3">
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium text-gray-900 truncate">{incident.title}</p>
                    <p className="text-xs text-gray-500 mt-0.5">{incident.location.site}</p>
                  </div>
                  <span
                    className="badge shrink-0"
                    style={{ backgroundColor: (incident.categoryColor ?? '#6b7280') + '15', color: incident.categoryColor ?? '#6b7280' }}
                  >
                    {incident.categoryName}
                  </span>
                </div>
              </Link>
            ))}
            {(!recentIncidents || recentIncidents.length === 0) && (
              <div className="text-center py-6">
                <p className="text-gray-500 text-sm">No recent incidents</p>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
