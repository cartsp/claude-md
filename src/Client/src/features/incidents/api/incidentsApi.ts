import { apiClient } from '@/lib/api';
import type { Incident, PaginatedResponse, IncidentStatus, Severity } from '../types/incidents.types';

export const incidentsApi = {
  getAll: async (params?: {
    status?: IncidentStatus;
    categoryId?: string;
    severity?: Severity;
    startDate?: string;
    endDate?: string;
    searchTerm?: string;
    page?: number;
    pageSize?: number;
  }): Promise<PaginatedResponse<Incident>> => {
    const response = await apiClient.get('/api/incidents', { params });
    return response.data;
  },

  getById: async (id: string): Promise<Incident> => {
    const response = await apiClient.get(`/api/incidents/${id}`);
    return response.data;
  },

  getRecent: async (count: number = 10): Promise<Incident[]> => {
    const response = await apiClient.get('/api/incidents/recent', { params: { count } });
    return response.data;
  },

  create: async (data: CreateIncidentRequest): Promise<Incident> => {
    const response = await apiClient.post('/api/incidents', data);
    return response.data;
  },

  submit: async (id: string): Promise<Incident> => {
    const response = await apiClient.post(`/api/incidents/${id}/submit`);
    return response.data;
  },

  startReview: async (id: string, reviewedBy: string): Promise<Incident> => {
    const response = await apiClient.post(`/api/incidents/${id}/review`, { reviewedBy });
    return response.data;
  },

  resolve: async (id: string, resolutionNotes: string): Promise<Incident> => {
    const response = await apiClient.post(`/api/incidents/${id}/resolve`, { resolutionNotes });
    return response.data;
  },

  close: async (id: string): Promise<Incident> => {
    const response = await apiClient.post(`/api/incidents/${id}/close`);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/incidents/${id}`);
  },
};

export interface CreateIncidentRequest {
  title: string;
  description: string;
  categoryId: string;
  severity: Severity;
  incidentDateTime: string;
  location: {
    site: string;
    area?: string;
    specificLocation?: string;
    latitude?: number;
    longitude?: number;
  };
  reporterName?: string;
  reporterEmail?: string;
  reporterPhone?: string;
  reporterDepartment?: string;
  isAnonymous: boolean;
  immediateActionsTaken?: string;
}
