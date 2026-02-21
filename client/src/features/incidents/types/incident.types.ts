export type IncidentSeverity = 'Low' | 'Medium' | 'High' | 'Critical';
export type IncidentStatus = 'Draft' | 'Submitted' | 'UnderReview' | 'InformationRequested' | 'Investigation' | 'Resolved' | 'Closed';

export interface Location {
  site: string;
  area?: string;
  specificLocation?: string;
  latitude?: number;
  longitude?: number;
  address?: string;
  postcode?: string;
}

export interface LocationResponse {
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

export interface Incident {
  id: string;
  referenceNumber: string;
  title: string;
  description: string;
  categoryId: string;
  categoryName?: string;
  categoryColor?: string;
  severity: IncidentSeverity;
  severityLabel: string;
  status: IncidentStatus;
  statusLabel: string;
  incidentDateTime: string;
  reportedDateTime: string;
  location: LocationResponse;
  reporter?: Reporter;
  immediateActionsTaken?: string;
  rootCause?: string;
  resolutionNotes?: string;
  photos: Photo[];
  witnesses: Witness[];
  correctiveActions: CorrectiveAction[];
  createdAt: string;
}

export interface CreateIncidentRequest {
  title: string;
  description: string;
  categoryId: string;
  severity: IncidentSeverity;
  incidentDateTime: string;
  location: Location;
  reporterId?: string;
  reporterName?: string;
  reporterEmail?: string;
  reporterPhone?: string;
  reporterDepartment?: string;
  isAnonymous: boolean;
  immediateActionsTaken?: string;
  witnesses?: {
    name: string;
    email?: string;
    phone?: string;
    department?: string;
    statement?: string;
  }[];
  photos?: {
    fileName: string;
    base64Content: string;
    caption?: string;
  }[];
}

export interface UpdateIncidentRequest {
  title: string;
  description: string;
  categoryId: string;
  severity: IncidentSeverity;
  incidentDateTime: string;
  location: Location;
  immediateActionsTaken?: string;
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

export interface IncidentFilters {
  status?: IncidentStatus;
  categoryId?: string;
  severity?: IncidentSeverity;
  startDate?: string;
  endDate?: string;
  searchTerm?: string;
  page?: number;
  pageSize?: number;
}

export const SEVERITY_COLORS: Record<IncidentSeverity, string> = {
  Low: '#22C55E',
  Medium: '#F59E0B',
  High: '#F97316',
  Critical: '#EF4444',
};

export const STATUS_COLORS: Record<IncidentStatus, string> = {
  Draft: '#6B7280',
  Submitted: '#3B82F6',
  UnderReview: '#8B5CF6',
  InformationRequested: '#F59E0B',
  Investigation: '#F97316',
  Resolved: '#22C55E',
  Closed: '#10B981',
};

export const STATUS_LABELS: Record<IncidentStatus, string> = {
  Draft: 'Draft',
  Submitted: 'Submitted',
  UnderReview: 'Under Review',
  InformationRequested: 'Info Requested',
  Investigation: 'In Investigation',
  Resolved: 'Resolved',
  Closed: 'Closed',
};
