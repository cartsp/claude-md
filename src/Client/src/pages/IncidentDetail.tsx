import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useParams, Link } from 'react-router-dom';
import { incidentsApi } from '@/features/incidents/api/incidentsApi';
import type { IncidentStatus, Witness, CorrectiveAction } from '@/features/incidents/types/incidents.types';
import { format } from 'date-fns';
import { ArrowLeft, MapPin, Calendar, User, AlertTriangle, CheckCircle } from 'lucide-react';

const statusColors: Record<IncidentStatus, string> = {
  Draft: 'bg-gray-100 text-gray-800',
  Submitted: 'bg-blue-100 text-blue-800',
  UnderReview: 'bg-purple-100 text-purple-800',
  InformationRequested: 'bg-amber-100 text-amber-800',
  Investigation: 'bg-orange-100 text-orange-800',
  Resolved: 'bg-green-100 text-green-800',
  Closed: 'bg-gray-100 text-gray-600',
};

const severityColors: Record<string, string> = {
  Low: 'bg-green-100 text-green-800',
  Medium: 'bg-yellow-100 text-yellow-800',
  High: 'bg-orange-100 text-orange-800',
  Critical: 'bg-red-100 text-red-800',
};

export default function IncidentDetail() {
  const { id } = useParams<{ id: string }>();
  const queryClient = useQueryClient();

  const { data: incident, isLoading } = useQuery({
    queryKey: ['incident', id],
    queryFn: () => incidentsApi.getById(id!),
    enabled: !!id,
  });

  const submitMutation = useMutation({
    mutationFn: () => incidentsApi.submit(id!),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['incident', id] });
    },
  });

  const resolveMutation = useMutation({
    mutationFn: () => incidentsApi.resolve(id!, 'Incident resolved with appropriate corrective actions.'),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['incident', id] });
    },
  });

  const closeMutation = useMutation({
    mutationFn: () => incidentsApi.close(id!),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['incident', id] });
    },
  });

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  if (!incident) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-500">Incident not found</p>
        <Link to="/incidents" className="btn-primary mt-4">Back to Incidents</Link>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center space-x-4">
        <Link to="/incidents" className="text-gray-500 hover:text-gray-700">
          <ArrowLeft className="w-5 h-5" />
        </Link>
        <div className="flex-1">
          <div className="flex items-center space-x-3">
            <h1 className="text-2xl font-bold text-gray-900">{incident.referenceNumber}</h1>
            <span className={`badge ${statusColors[incident.status]}`}>{incident.statusLabel}</span>
            <span className={`badge ${severityColors[incident.severity]}`}>{incident.severity}</span>
          </div>
          <p className="text-gray-600 mt-1">{incident.title}</p>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Main Content */}
        <div className="lg:col-span-2 space-y-6">
          <div className="card">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Description</h3>
            <p className="text-gray-700 whitespace-pre-wrap">{incident.description}</p>
          </div>

          {incident.immediateActionsTaken && (
            <div className="card">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Immediate Actions Taken</h3>
              <p className="text-gray-700 whitespace-pre-wrap">{incident.immediateActionsTaken}</p>
            </div>
          )}

          {incident.rootCause && (
            <div className="card">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Root Cause Analysis</h3>
              <p className="text-gray-700 whitespace-pre-wrap">{incident.rootCause}</p>
            </div>
          )}

          {incident.resolutionNotes && (
            <div className="card bg-green-50 border-green-200">
              <h3 className="text-lg font-semibold text-green-900 mb-4">Resolution</h3>
              <p className="text-green-800 whitespace-pre-wrap">{incident.resolutionNotes}</p>
            </div>
          )}

          {/* Actions */}
          <div className="card">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Actions</h3>
            <div className="flex flex-wrap gap-2">
              {incident.status === 'Draft' && (
                <button
                  onClick={() => submitMutation.mutate()}
                  disabled={submitMutation.isPending}
                  className="btn-primary"
                >
                  Submit for Review
                </button>
              )}
              {incident.status === 'Investigation' && (
                <button
                  onClick={() => resolveMutation.mutate()}
                  disabled={resolveMutation.isPending}
                  className="btn-primary"
                >
                  Mark Resolved
                </button>
              )}
              {incident.status === 'Resolved' && (
                <button
                  onClick={() => closeMutation.mutate()}
                  disabled={closeMutation.isPending}
                  className="btn-primary"
                >
                  Close Incident
                </button>
              )}
            </div>
          </div>
        </div>

        {/* Sidebar */}
        <div className="space-y-6">
          {/* Details */}
          <div className="card">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Details</h3>
            <dl className="space-y-4">
              <div className="flex items-start space-x-3">
                <AlertTriangle className="w-5 h-5 text-gray-400 mt-0.5" />
                <div>
                  <dt className="text-sm font-medium text-gray-500">Category</dt>
                  <dd className="text-sm text-gray-900">{incident.categoryName}</dd>
                </div>
              </div>
              <div className="flex items-start space-x-3">
                <Calendar className="w-5 h-5 text-gray-400 mt-0.5" />
                <div>
                  <dt className="text-sm font-medium text-gray-500">Incident Date</dt>
                  <dd className="text-sm text-gray-900">
                    {format(new Date(incident.incidentDateTime), 'MMMM dd, yyyy h:mm a')}
                  </dd>
                </div>
              </div>
              <div className="flex items-start space-x-3">
                <MapPin className="w-5 h-5 text-gray-400 mt-0.5" />
                <div>
                  <dt className="text-sm font-medium text-gray-500">Location</dt>
                  <dd className="text-sm text-gray-900">{incident.location.fullAddress}</dd>
                </div>
              </div>
              {incident.reporter && !incident.reporter.isAnonymous && (
                <div className="flex items-start space-x-3">
                  <User className="w-5 h-5 text-gray-400 mt-0.5" />
                  <div>
                    <dt className="text-sm font-medium text-gray-500">Reported By</dt>
                    <dd className="text-sm text-gray-900">
                      {incident.reporter.name}
                      {incident.reporter.department && ` (${incident.reporter.department})`}
                    </dd>
                  </div>
                </div>
              )}
              {incident.reporter?.isAnonymous && (
                <div className="flex items-start space-x-3">
                  <User className="w-5 h-5 text-gray-400 mt-0.5" />
                  <div>
                    <dt className="text-sm font-medium text-gray-500">Reported By</dt>
                    <dd className="text-sm text-gray-500 italic">Anonymous</dd>
                  </div>
                </div>
              )}
            </dl>
          </div>

          {/* Witnesses */}
          {incident.witnesses.length > 0 && (
            <div className="card">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Witnesses</h3>
              <ul className="space-y-2">
                {incident.witnesses.map((w: Witness) => (
                  <li key={w.id} className="text-sm">
                    <span className="font-medium text-gray-900">{w.name}</span>
                    {w.department && <span className="text-gray-500"> - {w.department}</span>}
                  </li>
                ))}
              </ul>
            </div>
          )}

          {/* Corrective Actions */}
          {incident.correctiveActions.length > 0 && (
            <div className="card">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Corrective Actions</h3>
              <ul className="space-y-2">
                {incident.correctiveActions.map((a: CorrectiveAction) => (
                  <li key={a.id} className="flex items-start space-x-2">
                    <CheckCircle className={`w-4 h-4 mt-0.5 ${a.isCompleted ? 'text-green-500' : 'text-gray-300'}`} />
                    <span className={`text-sm ${a.isCompleted ? 'text-gray-500 line-through' : 'text-gray-900'}`}>
                      {a.description}
                    </span>
                  </li>
                ))}
              </ul>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
