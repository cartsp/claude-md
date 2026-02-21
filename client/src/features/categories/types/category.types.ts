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

export interface CreateCategoryRequest {
  name: string;
  description: string;
  color: string;
  icon?: string;
  displayOrder: number;
}
