import { api } from '@/lib/api';
import type { Category, CreateCategoryRequest } from '../types/category.types';

const BASE_URL = '/api/categories';

export const categoriesApi = {
  getAll: async (): Promise<Category[]> => {
    return api.get<Category[]>(BASE_URL);
  },

  getActive: async (): Promise<Category[]> => {
    return api.get<Category[]>(`${BASE_URL}/active`);
  },

  getById: async (id: string): Promise<Category> => {
    return api.get<Category>(`${BASE_URL}/${id}`);
  },

  create: async (data: CreateCategoryRequest): Promise<Category> => {
    return api.post<Category>(BASE_URL, data);
  },

  update: async (id: string, data: CreateCategoryRequest): Promise<Category> => {
    return api.put<Category>(`${BASE_URL}/${id}`, data);
  },

  delete: async (id: string): Promise<void> => {
    return api.delete(`${BASE_URL}/${id}`);
  },

  activate: async (id: string): Promise<Category> => {
    return api.post<Category>(`${BASE_URL}/${id}/activate`);
  },

  deactivate: async (id: string): Promise<Category> => {
    return api.post<Category>(`${BASE_URL}/${id}/deactivate`);
  },
};
