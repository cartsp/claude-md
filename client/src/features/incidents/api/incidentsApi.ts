import { api } from '@/lib/api';
import type {
  Incident,
  CreateIncidentRequest,
  UpdateIncidentRequest,
  PaginatedResponse,
  IncidentFilters,
} from '../types/incident.types';

const BASE_URL = '/api/incidents';

export const incidentsApi = {
  getAll: async (filters?: IncidentFilters): Promise<PaginatedResponse<Incident>> => {
    return api.get<PaginatedResponse<Incident>>(BASE_URL, filters as Record<string, unknown>);
  },

  getById: async (id: string): Promise<Incident> => {
    return api.get<Incident>(`${BASE_URL}/${id}`);
  },

  getByReference: async (referenceNumber: string): Promise<Incident> => {
    return api.get<Incident>(`${BASE_URL}/reference/${referenceNumber}`);
  },

  getRecent: async (count = 10): Promise<Incident[]> => {
    return api.get<Incident[]>(`${BASE_URL}/recent`, { count });
  },

  create: async (data: CreateIncidentRequest): Promise<Incident> => {
    return api.post<Incident>(BASE_URL, data);
  },

  update: async (id: string, data: UpdateIncidentRequest): Promise<Incident> => {
    return api.put<Incident>(`${BASE_URL}/${id}`, data);
  },

  delete: async (id: string): Promise<void> => {
    return api.delete(`${BASE_URL}/${id}`);
  },

  submit: async (id: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/submit`);
  },

  startReview: async (id: string, reviewedBy: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/review`, { reviewedBy });
  },

  startInvestigation: async (id: string, assignedToId: string, assignedToName: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/investigate`, { assignedToId, assignedToName });
  },

  setRootCause: async (id: string, rootCause: string, rootCauseCategory?: string, correctiveActions?: string[]): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/root-cause`, { rootCause, rootCauseCategory, correctiveActions });
  },

  resolve: async (id: string, resolutionNotes: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/resolve`, { resolutionNotes });
  },

  close: async (id: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/close`);
  },

  reopen: async (id: string, reason: string): Promise<Incident> => {
    return api.post<Incident>(`${BASE_URL}/${id}/reopen`, { reason });
  },

  addPhoto: async (id: string, photo: { fileName: string; base64Content: string; caption?: string }): Promise<void> => {
    return api.post(`${BASE_URL}/${id}/photos`, photo);
  },

  removePhoto: async (id: string, photoId: string): Promise<void> => {
    return api.delete(`${BASE_URL}/${id}/photos/${photoId}`);
  },

  addWitness: async (id: string, witness: { name: string; email?: string; phone?: string; department?: string; statement?: string }): Promise<void> => {
    return api.post(`${BASE_URL}/${id}/witnesses`, witness);
  },

  removeWitness: async (id: string, witnessId: string): Promise<void> => {
    return api.delete(`${BASE_URL}/${id}/witnesses/${witnessId}`);
  },
};
