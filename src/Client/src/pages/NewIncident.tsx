import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { incidentsApi } from '@/features/incidents/api/incidentsApi';
import { categoriesApi } from '@/features/categories/api/categoriesApi';
import type { Severity, Category, Incident } from '@/features/incidents/types/incidents.types';
import { format } from 'date-fns';

export default function NewIncident() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const [formData, setFormData] = useState({
    title: '',
    description: '',
    categoryId: '',
    severity: 'Medium' as Severity,
    incidentDateTime: format(new Date(), "yyyy-MM-dd'T'HH:mm"),
    site: '',
    area: '',
    specificLocation: '',
    reporterName: '',
    reporterEmail: '',
    reporterPhone: '',
    reporterDepartment: '',
    isAnonymous: false,
    immediateActionsTaken: '',
  });

  const { data: categories } = useQuery<Category[]>({
    queryKey: ['categories'],
    queryFn: categoriesApi.getActive,
  });

  const createMutation = useMutation<Incident, Error, typeof formData>({
    mutationFn: (data) =>
      incidentsApi.create({
        title: data.title,
        description: data.description,
        categoryId: data.categoryId,
        severity: data.severity,
        incidentDateTime: new Date(data.incidentDateTime).toISOString(),
        location: {
          site: data.site,
          area: data.area || undefined,
          specificLocation: data.specificLocation || undefined,
        },
        reporterName: data.isAnonymous ? undefined : data.reporterName,
        reporterEmail: data.isAnonymous ? undefined : data.reporterEmail,
        reporterPhone: data.isAnonymous ? undefined : data.reporterPhone,
        reporterDepartment: data.isAnonymous ? undefined : data.reporterDepartment,
        isAnonymous: data.isAnonymous,
        immediateActionsTaken: data.immediateActionsTaken || undefined,
      }),
    onSuccess: (incident: Incident) => {
      queryClient.invalidateQueries({ queryKey: ['incidents'] });
      navigate(`/incidents/${incident.id}`);
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    createMutation.mutate(formData);
  };

  return (
    <div className="max-w-3xl mx-auto space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Report Near Miss Incident</h1>
        <p className="text-gray-600">Complete the form below to report a near miss incident</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        {/* Incident Details */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Incident Details</h3>
          <div className="space-y-4">
            <div>
              <label className="label">Title *</label>
              <input
                type="text"
                className="input"
                value={formData.title}
                onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                placeholder="Brief title describing the incident"
                required
              />
            </div>

            <div>
              <label className="label">Description *</label>
              <textarea
                className="input min-h-32"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                placeholder="Provide a detailed description of what happened..."
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label className="label">Category *</label>
                <select
                  className="input"
                  value={formData.categoryId}
                  onChange={(e) => setFormData({ ...formData, categoryId: e.target.value })}
                  required
                >
                  <option value="">Select category</option>
                  {categories?.map((cat: Category) => (
                    <option key={cat.id} value={cat.id}>{cat.name}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="label">Severity *</label>
                <select
                  className="input"
                  value={formData.severity}
                  onChange={(e) => setFormData({ ...formData, severity: e.target.value as Severity })}
                >
                  <option value="Low">Low</option>
                  <option value="Medium">Medium</option>
                  <option value="High">High</option>
                  <option value="Critical">Critical</option>
                </select>
              </div>

              <div>
                <label className="label">Date & Time *</label>
                <input
                  type="datetime-local"
                  className="input"
                  value={formData.incidentDateTime}
                  onChange={(e) => setFormData({ ...formData, incidentDateTime: e.target.value })}
                  required
                />
              </div>
            </div>
          </div>
        </div>

        {/* Location */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Location</h3>
          <div className="space-y-4">
            <div>
              <label className="label">Site / Facility *</label>
              <input
                type="text"
                className="input"
                value={formData.site}
                onChange={(e) => setFormData({ ...formData, site: e.target.value })}
                placeholder="e.g., Belfast Depot, Derry Substation"
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="label">Area</label>
                <input
                  type="text"
                  className="input"
                  value={formData.area}
                  onChange={(e) => setFormData({ ...formData, area: e.target.value })}
                  placeholder="e.g., Switch Room, Workshop"
                />
              </div>

              <div>
                <label className="label">Specific Location</label>
                <input
                  type="text"
                  className="input"
                  value={formData.specificLocation}
                  onChange={(e) => setFormData({ ...formData, specificLocation: e.target.value })}
                  placeholder="e.g., Zone 3, near main entrance"
                />
              </div>
            </div>
          </div>
        </div>

        {/* Reporter Information */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Reporter Information</h3>
          <div className="space-y-4">
            <div className="flex items-center">
              <input
                type="checkbox"
                id="anonymous"
                className="h-4 w-4 text-blue-600 focus:ring-blue-500 border-gray-300 rounded"
                checked={formData.isAnonymous}
                onChange={(e) => setFormData({ ...formData, isAnonymous: e.target.checked })}
              />
              <label htmlFor="anonymous" className="ml-2 text-sm text-gray-700">
                Report anonymously
              </label>
            </div>

            {!formData.isAnonymous && (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="label">Name</label>
                  <input
                    type="text"
                    className="input"
                    value={formData.reporterName}
                    onChange={(e) => setFormData({ ...formData, reporterName: e.target.value })}
                    placeholder="Your name"
                  />
                </div>

                <div>
                  <label className="label">Email</label>
                  <input
                    type="email"
                    className="input"
                    value={formData.reporterEmail}
                    onChange={(e) => setFormData({ ...formData, reporterEmail: e.target.value })}
                    placeholder="your.email@company.com"
                  />
                </div>

                <div>
                  <label className="label">Phone</label>
                  <input
                    type="tel"
                    className="input"
                    value={formData.reporterPhone}
                    onChange={(e) => setFormData({ ...formData, reporterPhone: e.target.value })}
                    placeholder="Your phone number"
                  />
                </div>

                <div>
                  <label className="label">Department</label>
                  <input
                    type="text"
                    className="input"
                    value={formData.reporterDepartment}
                    onChange={(e) => setFormData({ ...formData, reporterDepartment: e.target.value })}
                    placeholder="Your department"
                  />
                </div>
              </div>
            )}
          </div>
        </div>

        {/* Immediate Actions */}
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Immediate Actions Taken</h3>
          <textarea
            className="input min-h-24"
            value={formData.immediateActionsTaken}
            onChange={(e) => setFormData({ ...formData, immediateActionsTaken: e.target.value })}
            placeholder="Describe any immediate actions taken to address the situation..."
          />
        </div>

        {/* Submit */}
        <div className="flex justify-end space-x-4">
          <button
            type="button"
            onClick={() => navigate('/incidents')}
            className="btn-secondary"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={createMutation.isPending}
            className="btn-primary"
          >
            {createMutation.isPending ? 'Submitting...' : 'Submit Report'}
          </button>
        </div>

        {createMutation.isError && (
          <div className="p-4 bg-red-50 border border-red-200 rounded-lg text-red-700">
            Failed to submit incident. Please try again.
          </div>
        )}
      </form>
    </div>
  );
}
