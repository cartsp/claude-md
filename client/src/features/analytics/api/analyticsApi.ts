import { api } from '@/lib/api';
import type {
  DashboardStats,
  IncidentsByStatusResponse,
  IncidentsByCategoryResponse,
  IncidentsBySeverityResponse,
  IncidentTrendResponse,
  TimeHeatMapResponse,
  IncidentsByLocationResponse,
} from '../types/analytics.types';

const BASE_URL = '/api/analytics';

export const analyticsApi = {
  getDashboardStats: async (startDate?: string, endDate?: string): Promise<DashboardStats> => {
    return api.get<DashboardStats>(`${BASE_URL}/dashboard`, { startDate, endDate });
  },

  getByStatus: async (startDate?: string, endDate?: string): Promise<IncidentsByStatusResponse> => {
    return api.get<IncidentsByStatusResponse>(`${BASE_URL}/by-status`, { startDate, endDate });
  },

  getByCategory: async (startDate?: string, endDate?: string): Promise<IncidentsByCategoryResponse> => {
    return api.get<IncidentsByCategoryResponse>(`${BASE_URL}/by-category`, { startDate, endDate });
  },

  getBySeverity: async (startDate?: string, endDate?: string): Promise<IncidentsBySeverityResponse> => {
    return api.get<IncidentsBySeverityResponse>(`${BASE_URL}/by-severity`, { startDate, endDate });
  },

  getTrend: async (startDate: string, endDate: string, granularity = 'day'): Promise<IncidentTrendResponse> => {
    return api.get<IncidentTrendResponse>(`${BASE_URL}/trend`, { startDate, endDate, granularity });
  },

  getTimeHeatMap: async (startDate?: string, endDate?: string): Promise<TimeHeatMapResponse> => {
    return api.get<TimeHeatMapResponse>(`${BASE_URL}/time-heatmap`, { startDate, endDate });
  },

  getByLocation: async (startDate?: string, endDate?: string, limit = 20): Promise<IncidentsByLocationResponse> => {
    return api.get<IncidentsByLocationResponse>(`${BASE_URL}/by-location`, { startDate, endDate, limit });
  },
};
