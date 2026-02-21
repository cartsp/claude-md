import { apiClient } from '@/lib/api';
import type { DashboardStats, IncidentsByStatus, IncidentsByCategory, IncidentsBySeverity, IncidentTrend } from '@/features/incidents/types/incidents.types';

export const analyticsApi = {
  getDashboardStats: async (): Promise<DashboardStats> => {
    const response = await apiClient.get('/api/analytics/dashboard');
    return response.data;
  },

  getByStatus: async (): Promise<IncidentsByStatus> => {
    const response = await apiClient.get('/api/analytics/by-status');
    return response.data;
  },

  getByCategory: async (): Promise<IncidentsByCategory> => {
    const response = await apiClient.get('/api/analytics/by-category');
    return response.data;
  },

  getBySeverity: async (): Promise<IncidentsBySeverity> => {
    const response = await apiClient.get('/api/analytics/by-severity');
    return response.data;
  },

  getTrend: async (startDate: string, endDate: string): Promise<IncidentTrend> => {
    const response = await apiClient.get('/api/analytics/trend', { params: { startDate, endDate } });
    return response.data;
  },
};
