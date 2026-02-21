import { useQuery, keepPreviousData } from '@tanstack/react-query';
import { motion, AnimatePresence } from 'framer-motion';
import { useMemo, useState } from 'react';
import {
  AlertTriangle,
  Calendar,
  CheckCircle,
  Clock,
  TrendingUp,
  BarChart3,
  PieChart,
  MapPin,
  Loader2,
} from 'lucide-react';
import {
  PieChart as RechartsPieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Line,
  Area,
  AreaChart,
} from 'recharts';
import { subDays, format } from 'date-fns';
import { StatsCard } from './StatsCard';
import { analyticsApi } from '../api/analyticsApi';
import { Card, CardHeader, CardTitle, CardContent } from '@/components/ui/Card';
import { SEVERITY_COLORS } from '@/features/incidents/types/incident.types';
import { ChartLoadingOverlay } from '@/components/ui/ChartLoadingOverlay';
import { DashboardSkeleton } from '@/components/ui/Skeleton';

const TIME_RANGE_OPTIONS = [
  { value: 30, label: 'Last 1 Month' },
  { value: 90, label: 'Last 3 Months' },
  { value: 180, label: 'Last 6 Months' },
  { value: 365, label: 'Last 12 Months' },
] as const;

type TimeRangeValue = typeof TIME_RANGE_OPTIONS[number]['value'];

export function Dashboard() {
  const [timeRange, setTimeRange] = useState<TimeRangeValue>(30);

  // Use useMemo to stabilize dates - recalculate when timeRange changes
  const dateRange = useMemo(() => {
    const endDate = new Date();
    const startDate = subDays(endDate, timeRange);
    return {
      startDateStr: format(startDate, 'yyyy-MM-dd'),
      endDateStr: format(endDate, 'yyyy-MM-dd'),
    };
  }, [timeRange]);

  // Pass date range to all queries for consistent filtering
  // Use placeholderData: keepPreviousData to prevent blinking when date range changes
  const { data: stats, isLoading: statsLoading, isFetching: statsFetching } = useQuery({
    queryKey: ['dashboard-stats', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getDashboardStats(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: bySeverity, isFetching: severityFetching } = useQuery({
    queryKey: ['by-severity', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getBySeverity(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: byCategory, isFetching: categoryFetching } = useQuery({
    queryKey: ['by-category', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getByCategory(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: byStatus, isFetching: statusFetching } = useQuery({
    queryKey: ['by-status', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getByStatus(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: trend, isFetching: trendFetching } = useQuery({
    queryKey: ['trend', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getTrend(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: timeHeatMap, isFetching: timeHeatMapFetching } = useQuery({
    queryKey: ['time-heatmap', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getTimeHeatMap(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  const { data: byLocation, isFetching: locationFetching } = useQuery({
    queryKey: ['by-location', dateRange.startDateStr, dateRange.endDateStr],
    queryFn: () => analyticsApi.getByLocation(dateRange.startDateStr, dateRange.endDateStr),
    staleTime: 60000,
    placeholderData: keepPreviousData,
  });

  // Show skeleton only on initial load (no data at all)
  if (statsLoading && !stats) {
    return <DashboardSkeleton />;
  }

  const severityData = bySeverity?.items.map(item => ({
    name: item.severityLabel,
    value: item.count,
    color: SEVERITY_COLORS[item.severityLabel as keyof typeof SEVERITY_COLORS] || '#6B7280',
  })) || [];

  const categoryData = byCategory?.items.slice(0, 8).map(item => ({
    name: item.categoryName,
    value: item.count,
    color: item.categoryColor,
  })) || [];

  const trendData = trend?.dataPoints.map(point => ({
    date: point.label,
    count: point.count,
    cumulative: point.cumulativeCount,
    average: point.movingAverage7,
  })) || [];

  const hourData = timeHeatMap?.byHour.slice(6, 22).map(item => ({
    hour: item.label,
    count: item.count,
  })) || [];

  const locationData = byLocation?.items.slice(0, 6) || [];

  const openStatuses = byStatus?.items
    .filter(s => !['Resolved', 'Closed'].includes(s.statusLabel))
    .reduce((sum, s) => sum + s.count, 0) || 0;

  // Transform trend data for StatsCard
  const trendForCard = stats?.previousPeriodComparison ? {
    value: stats.previousPeriodComparison.totalIncidentsChangePercent,
    direction: stats.previousPeriodComparison.trend,
  } : undefined;

  // Combine fetching states for header indicator
  const isAnyFetching = statsFetching || severityFetching || categoryFetching ||
    statusFetching || trendFetching || timeHeatMapFetching || locationFetching;

  return (
    <div className="space-y-6">
      {/* Header with Time Filter */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Safety Dashboard</h1>
          <p className="text-gray-500 mt-1">Near miss incident analytics and insights</p>
        </div>
        <div className="flex items-center gap-3">
          <AnimatePresence>
            {isAnyFetching && (
              <motion.div
                initial={{ opacity: 0, x: 10 }}
                animate={{ opacity: 1, x: 0 }}
                exit={{ opacity: 0, x: 10 }}
                className="flex items-center gap-2 text-sm text-gray-500"
              >
                <Loader2 className="w-4 h-4 animate-spin" />
                <span>Updating...</span>
              </motion.div>
            )}
          </AnimatePresence>
          <div className="flex items-center gap-2">
            <label className="text-sm text-gray-600">Time Range:</label>
            <select
              value={timeRange}
              onChange={(e) => setTimeRange(Number(e.target.value) as TimeRangeValue)}
              className="select w-auto"
            >
              {TIME_RANGE_OPTIONS.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
          </div>
        </div>
      </div>

      {/* Stats Cards */}
      <div className="relative">
        <AnimatePresence>
          {(statsFetching || statusFetching) && (
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              className="absolute inset-0 bg-white/50 backdrop-blur-[1px] z-10 rounded-xl flex items-center justify-center"
            >
              <Loader2 className="w-5 h-5 text-primary-600 animate-spin" />
            </motion.div>
          )}
        </AnimatePresence>
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <StatsCard
            title="Total Incidents"
            value={stats?.totalIncidents ?? 0}
            subtitle="All time"
            trend={trendForCard}
            icon={<AlertTriangle className="w-6 h-6" />}
            color="blue"
          />
          <StatsCard
            title="This Month"
            value={stats?.incidentsThisMonth ?? 0}
            subtitle="Current month"
            icon={<Calendar className="w-6 h-6" />}
            color="purple"
          />
          <StatsCard
            title="Open Incidents"
            value={openStatuses}
            subtitle="Requiring attention"
            icon={<Clock className="w-6 h-6" />}
            color="yellow"
          />
          <StatsCard
            title="Avg Resolution"
            value={`${stats?.averageResolutionDays ?? 0} days`}
            subtitle="Average time to resolve"
            icon={<CheckCircle className="w-6 h-6" />}
            color="green"
          />
        </div>
      </div>

      {/* Charts Row 1 */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Severity Distribution */}
        <Card className="relative">
          <ChartLoadingOverlay isLoading={severityFetching} />
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <PieChart className="w-5 h-5 text-gray-400" />
              Incidents by Severity
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div style={{ height: 256 }}>
              <ResponsiveContainer width="100%" height={256}>
                <RechartsPieChart>
                  <Pie
                    data={severityData}
                    cx="50%"
                    cy="50%"
                    innerRadius={60}
                    outerRadius={80}
                    paddingAngle={2}
                    dataKey="value"
                  >
                    {severityData.map((entry, index) => (
                      <Cell key={`cell-${index}`} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip />
                </RechartsPieChart>
              </ResponsiveContainer>
            </div>
            <div className="flex justify-center gap-4 mt-4">
              {severityData.map((item) => (
                <div key={item.name} className="flex items-center gap-2">
                  <div className="w-3 h-3 rounded-full" style={{ backgroundColor: item.color }} />
                  <span className="text-sm text-gray-600">{item.name}: {item.value}</span>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>

        {/* Category Distribution */}
        <Card className="relative">
          <ChartLoadingOverlay isLoading={categoryFetching} />
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <BarChart3 className="w-5 h-5 text-gray-400" />
              Incidents by Category
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div style={{ height: 256 }}>
              <ResponsiveContainer width="100%" height={256}>
                <BarChart data={categoryData} layout="vertical">
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis type="number" />
                  <YAxis dataKey="name" type="category" width={100} tick={{ fontSize: 12 }} />
                  <Tooltip />
                  <Bar dataKey="value" radius={[0, 4, 4, 0]}>
                    {categoryData.map((entry, index) => (
                      <Cell key={`cell-${index}`} fill={entry.color} />
                    ))}
                  </Bar>
                </BarChart>
              </ResponsiveContainer>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Trend Chart */}
      <Card className="relative">
        <ChartLoadingOverlay isLoading={trendFetching} />
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <TrendingUp className="w-5 h-5 text-gray-400" />
            Incident Trend
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div style={{ height: 256 }}>
            <ResponsiveContainer width="100%" height={256}>
              <AreaChart data={trendData}>
                <defs>
                  <linearGradient id="colorCount" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#3B82F6" stopOpacity={0.3} />
                    <stop offset="95%" stopColor="#3B82F6" stopOpacity={0} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="date" tick={{ fontSize: 10 }} interval={2} />
                <YAxis />
                <Tooltip />
                <Area
                  type="monotone"
                  dataKey="count"
                  stroke="#3B82F6"
                  fillOpacity={1}
                  fill="url(#colorCount)"
                  name="Daily Incidents"
                />
                <Line
                  type="monotone"
                  dataKey="average"
                  stroke="#F59E0B"
                  strokeWidth={2}
                  strokeDasharray="5 5"
                  dot={false}
                  name="7-Day Average"
                />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </CardContent>
      </Card>

      {/* Charts Row 2 */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Time Distribution */}
        <Card className="relative">
          <ChartLoadingOverlay isLoading={timeHeatMapFetching} />
          <CardHeader>
            <CardTitle>Incidents by Time of Day</CardTitle>
          </CardHeader>
          <CardContent>
            <div style={{ height: 256 }}>
              <ResponsiveContainer width="100%" height={256}>
                <BarChart data={hourData}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="hour" tick={{ fontSize: 10 }} />
                  <YAxis />
                  <Tooltip />
                  <Bar dataKey="count" fill="#8B5CF6" radius={[4, 4, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </CardContent>
        </Card>

        {/* Top Locations */}
        <Card className="relative">
          <ChartLoadingOverlay isLoading={locationFetching} />
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <MapPin className="w-5 h-5 text-gray-400" />
              Top Locations
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-3">
              {locationData.map((location, index) => (
                <motion.div
                  key={location.site}
                  initial={{ opacity: 0, x: -20 }}
                  animate={{ opacity: 1, x: 0 }}
                  transition={{ delay: index * 0.1 }}
                  className="flex items-center justify-between p-3 bg-gray-50 rounded-lg"
                >
                  <div className="flex items-center gap-3">
                    <div className="w-8 h-8 rounded-full bg-primary-100 text-primary-600 flex items-center justify-center font-medium text-sm">
                      {index + 1}
                    </div>
                    <span className="font-medium text-gray-900">{location.site}</span>
                  </div>
                  <span className="text-sm font-medium text-gray-500">{location.count} incidents</span>
                </motion.div>
              ))}
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
