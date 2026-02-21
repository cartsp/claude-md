import { apiClient } from '@/lib/api';
import type { Category } from '@/features/incidents/types/incidents.types';

export const categoriesApi = {
  getAll: async (): Promise<Category[]> => {
    const response = await apiClient.get('/api/categories');
    return response.data;
  },

  getActive: async (): Promise<Category[]> => {
    const response = await apiClient.get('/api/categories/active');
    return response.data;
  },
};
