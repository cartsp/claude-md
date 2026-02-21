export interface Incident {
  id: string;
  referenceNumber: string;
  title: string;
  description: string;
  categoryId: string;
  categoryName?: string;
  categoryColor?: string;
  severity: Severity;
  severityLabel: string;
  status: IncidentStatus;
  statusLabel: string;
  incidentDateTime: string;
  reportedDateTime: string;
  location: Location;
  reporter?: Reporter;
  immediateActionsTaken?: string;
  rootCause?: string;
  resolutionNotes?: string;
  photos: Photo[];
  witnesses: Witness[];
  correctiveActions: CorrectiveAction[];
  createdAt: string;
}

export type Severity = 'Low' | 'Medium' | 'High' | 'Critical';
export type IncidentStatus = 'Draft' | 'Submitted' | 'UnderReview' | 'InformationRequested' | 'Investigation' | 'Resolved' | 'Closed';

export interface Location {
  site: string;
  area?: string;
  specificLocation?: string;
  latitude?: number;
  longitude?: number;
  fullAddress: string;
  hasCoordinates: boolean;
}

export interface Reporter {
  id?: string;
  name?: string;
  email?: string;
  department?: string;
  isAnonymous: boolean;
}

export interface Photo {
  id: string;
  fileName: string;
  url: string;
  caption?: string;
  uploadedAt: string;
}

export interface Witness {
  id: string;
  name: string;
  department?: string;
  statement?: string;
}

export interface CorrectiveAction {
  id: string;
  description: string;
  assignedTo?: string;
  dueDate?: string;
  isCompleted: boolean;
}

export interface Category {
  id: string;
  name: string;
  description: string;
  color: string;
  icon?: string;
  displayOrder: number;
  isActive: boolean;
  incidentCount: number;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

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
    trend: string;
  };
}

export interface IncidentsByStatus {
  items: { status: string; statusLabel: string; count: number; percentage: number }[];
}

export interface IncidentsByCategory {
  items: { categoryId: string; categoryName: string; categoryColor: string; count: number; percentage: number }[];
}

export interface IncidentsBySeverity {
  items: { severity: string; severityLabel: string; color: string; count: number; percentage: number }[];
}

export interface TrendDataPoint {
  date: string;
  label: string;
  count: number;
  cumulativeCount: number;
  movingAverage7?: number;
}

export interface IncidentTrend {
  dataPoints: TrendDataPoint[];
  startDate: string;
  endDate: string;
}
