import { useQuery } from '@tanstack/react-query';
import { motion } from 'framer-motion';
import { Plus, Search, Filter, AlertTriangle } from 'lucide-react';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Button } from '@/components/ui/Button';
import { Input } from '@/components/ui/Input';
import { Select } from '@/components/ui/Select';
import { LoadingPage } from '@/components/ui/LoadingSpinner';
import { IncidentCard } from './IncidentCard';
import { incidentsApi } from '../api/incidentsApi';
import { categoriesApi } from '@/features/categories/api/categoriesApi';
import type { IncidentFilters, IncidentSeverity, IncidentStatus } from '../types/incident.types';

interface IncidentListProps {
  onSelectIncident?: (id: string) => void;
}

export function IncidentList({ onSelectIncident: _onSelectIncident }: IncidentListProps) {
  const navigate = useNavigate();
  const [filters, setFilters] = useState<IncidentFilters>({ page: 1, pageSize: 12 });
  const [showFilters, setShowFilters] = useState(false);

  const { data: incidents, isLoading } = useQuery({
    queryKey: ['incidents', filters],
    queryFn: () => incidentsApi.getAll(filters),
  });

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: categoriesApi.getActive,
  });

  const statusOptions = [
    { value: '', label: 'All Statuses' },
    { value: 'Draft', label: 'Draft' },
    { value: 'Submitted', label: 'Submitted' },
    { value: 'UnderReview', label: 'Under Review' },
    { value: 'Investigation', label: 'In Investigation' },
    { value: 'Resolved', label: 'Resolved' },
    { value: 'Closed', label: 'Closed' },
  ];

  const severityOptions = [
    { value: '', label: 'All Severities' },
    { value: 'Low', label: 'Low' },
    { value: 'Medium', label: 'Medium' },
    { value: 'High', label: 'High' },
    { value: 'Critical', label: 'Critical' },
  ];

  const categoryOptions = [
    { value: '', label: 'All Categories' },
    ...(categories?.map(c => ({ value: c.id, label: c.name })) || []),
  ];

  const handleFilterChange = (key: keyof IncidentFilters, value: string | number | undefined) => {
    setFilters(prev => {
      if (key === 'page') {
        const numValue = typeof value === 'string' ? parseInt(value, 10) : value;
        return { ...prev, [key]: numValue };
      }
      return { ...prev, [key]: value || undefined, page: 1 };
    });
  };

  const handleCreateNew = () => {
    navigate('/report');
  };

  const handleSelectIncident = (id: string) => {
    navigate(`/incidents/${id}`);
  };

  if (isLoading) {
    return <LoadingPage />;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Near Miss Incidents</h1>
          <p className="text-gray-500 mt-1">
            {incidents?.totalCount ?? 0} incidents reported
          </p>
        </div>
        <Button onClick={handleCreateNew} icon={<Plus className="w-4 h-4" />}>
          Report Incident
        </Button>
      </div>

      {/* Search and Filter Bar */}
      <div className="flex flex-col sm:flex-row gap-3">
        <div className="flex-1 relative">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-400" />
          <Input
            placeholder="Search incidents..."
            className="pl-10"
            value={filters.searchTerm || ''}
            onChange={(e) => handleFilterChange('searchTerm', e.target.value)}
          />
        </div>
        <Button
          variant="secondary"
          icon={<Filter className="w-4 h-4" />}
          onClick={() => setShowFilters(!showFilters)}
        >
          Filters
        </Button>
      </div>

      {/* Filters Panel */}
      {showFilters && (
        <motion.div
          initial={{ opacity: 0, height: 0 }}
          animate={{ opacity: 1, height: 'auto' }}
          exit={{ opacity: 0, height: 0 }}
          className="grid grid-cols-1 sm:grid-cols-3 gap-4 p-4 bg-gray-50 rounded-lg"
        >
          <Select
            options={statusOptions}
            value={filters.status || ''}
            onChange={(e) => handleFilterChange('status', e.target.value as IncidentStatus)}
            placeholder="Filter by status"
          />
          <Select
            options={severityOptions}
            value={filters.severity || ''}
            onChange={(e) => handleFilterChange('severity', e.target.value as IncidentSeverity)}
            placeholder="Filter by severity"
          />
          <Select
            options={categoryOptions}
            value={filters.categoryId || ''}
            onChange={(e) => handleFilterChange('categoryId', e.target.value)}
            placeholder="Filter by category"
          />
        </motion.div>
      )}

      {/* Incidents Grid */}
      {incidents?.items.length === 0 ? (
        <div className="text-center py-12">
          <AlertTriangle className="w-12 h-12 text-gray-300 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-gray-900">No incidents found</h3>
          <p className="text-gray-500 mt-1">
            {filters.searchTerm || filters.status || filters.categoryId
              ? 'Try adjusting your filters'
              : 'Be the first to report a near miss incident'}
          </p>
          {!filters.searchTerm && !filters.status && !filters.categoryId && (
            <Button onClick={handleCreateNew} className="mt-4">
              Report an Incident
            </Button>
          )}
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {incidents?.items.map((incident) => (
              <IncidentCard
                key={incident.id}
                incident={incident}
                onClick={() => handleSelectIncident(incident.id)}
              />
            ))}
          </div>

          {/* Pagination */}
          {incidents && incidents.totalPages > 1 && (
            <div className="flex justify-center gap-2">
              <Button
                variant="secondary"
                disabled={!incidents.hasPreviousPage}
                onClick={() => handleFilterChange('page', (filters.page || 1) - 1)}
              >
                Previous
              </Button>
              <span className="flex items-center px-4 text-sm text-gray-600">
                Page {filters.page} of {incidents.totalPages}
              </span>
              <Button
                variant="secondary"
                disabled={!incidents.hasNextPage}
                onClick={() => handleFilterChange('page', (filters.page || 1) + 1)}
              >
                Next
              </Button>
            </div>
          )}
        </>
      )}
    </div>
  );
}
