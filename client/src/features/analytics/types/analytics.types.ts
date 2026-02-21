export interface DashboardStats {
  totalIncidents: number;
  incidentsThisMonth: number;
  incidentsThisWeek: number;
  openIncidents: number;
  closedIncidents: number;
  averageResolutionDays: number;
  previousPeriodComparison: {
    totalIncidentsChange: number;
    totalIncidentsChangePercent: number;
    trend: 'up' | 'down' | 'stable';
  };
}

export interface StatusCountItem {
  status: string;
  statusLabel: string;
  count: number;
  percentage: number;
}

export interface CategoryCountItem {
  categoryId: string;
  categoryName: string;
  categoryColor: string;
  count: number;
  percentage: number;
}

export interface SeverityCountItem {
  severity: string;
  severityLabel: string;
  color: string;
  count: number;
  percentage: number;
}

export interface TrendDataPoint {
  date: string;
  label: string;
  count: number;
  cumulativeCount: number;
  movingAverage7?: number;
}

export interface HourlyCount {
  hour: number;
  label: string;
  count: number;
}

export interface DailyCount {
  dayOfWeek: number;
  label: string;
  count: number;
}

export interface LocationCountItem {
  site: string;
  count: number;
  latitude?: number;
  longitude?: number;
}

export interface IncidentsByStatusResponse {
  items: StatusCountItem[];
}

export interface IncidentsByCategoryResponse {
  items: CategoryCountItem[];
}

export interface IncidentsBySeverityResponse {
  items: SeverityCountItem[];
}

export interface IncidentTrendResponse {
  dataPoints: TrendDataPoint[];
  startDate: string;
  endDate: string;
}

export interface TimeHeatMapResponse {
  byHour: HourlyCount[];
  byDayOfWeek: DailyCount[];
}

export interface IncidentsByLocationResponse {
  items: LocationCountItem[];
}
