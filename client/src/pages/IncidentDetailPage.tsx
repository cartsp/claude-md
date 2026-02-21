import { useQuery } from '@tanstack/react-query';
import { useParams, useNavigate } from 'react-router-dom';
import { useState, useEffect, useCallback } from 'react';
import { ArrowLeft, Calendar, MapPin, User, Clock, AlertTriangle, X, ChevronLeft, ChevronRight } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';
import { Button } from '@/components/ui/Button';
import { LoadingPage } from '@/components/ui/LoadingSpinner';
import { Card, CardHeader, CardTitle, CardContent } from '@/components/ui/Card';
import { StatusBadge, SeverityBadge } from '@/features/incidents/components/StatusBadge';
import { incidentsApi } from '@/features/incidents/api/incidentsApi';
import { format } from 'date-fns';
import type { Photo } from '@/features/incidents/types/incident.types';

export function IncidentDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [selectedPhoto, setSelectedPhoto] = useState<Photo | null>(null);
  const [photoIndex, setPhotoIndex] = useState(0);

  const { data: incident, isLoading, error } = useQuery({
    queryKey: ['incident', id],
    queryFn: () => incidentsApi.getById(id!),
    enabled: !!id,
  });

  const openLightbox = (photo: Photo, index: number) => {
    setSelectedPhoto(photo);
    setPhotoIndex(index);
  };

  const closeLightbox = useCallback(() => {
    setSelectedPhoto(null);
  }, []);

  const goToPrevious = useCallback(() => {
    if (incident?.photos && photoIndex > 0) {
      const newIndex = photoIndex - 1;
      setPhotoIndex(newIndex);
      setSelectedPhoto(incident.photos[newIndex]);
    }
  }, [incident?.photos, photoIndex]);

  const goToNext = useCallback(() => {
    if (incident?.photos && photoIndex < incident.photos.length - 1) {
      const newIndex = photoIndex + 1;
      setPhotoIndex(newIndex);
      setSelectedPhoto(incident.photos[newIndex]);
    }
  }, [incident?.photos, photoIndex]);

  // Keyboard navigation for lightbox
  useEffect(() => {
    if (!selectedPhoto) return;

    const handleKeyDown = (e: KeyboardEvent) => {
      switch (e.key) {
        case 'Escape':
          closeLightbox();
          break;
        case 'ArrowLeft':
          goToPrevious();
          break;
        case 'ArrowRight':
          goToNext();
          break;
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => document.removeEventListener('keydown', handleKeyDown);
  }, [selectedPhoto, closeLightbox, goToPrevious, goToNext]);

  if (isLoading) {
    return <LoadingPage />;
  }

  if (error || !incident) {
    return (
      <div className="text-center py-12">
        <AlertTriangle className="w-12 h-12 text-gray-300 mx-auto mb-4" />
        <h3 className="text-lg font-medium text-gray-900">Incident not found</h3>
        <p className="text-gray-500 mt-1">The incident you're looking for doesn't exist.</p>
        <Button onClick={() => navigate('/incidents')} className="mt-4">
          Back to Incidents
        </Button>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <Button
          variant="ghost"
          onClick={() => navigate(-1)}
          icon={<ArrowLeft className="w-4 h-4" />}
        >
          Back
        </Button>
      </div>

      {/* Main Card */}
      <Card>
        <CardHeader>
          <div className="flex flex-col sm:flex-row sm:items-start sm:justify-between gap-3">
            <div>
              <div className="flex items-center gap-2 mb-1">
                <span className="text-sm text-gray-500">{incident.referenceNumber}</span>
              </div>
              <CardTitle className="text-xl">{incident.title}</CardTitle>
            </div>
            <div className="flex gap-2">
              <StatusBadge status={incident.status} />
              <SeverityBadge severity={incident.severity} />
            </div>
          </div>
        </CardHeader>
        <CardContent className="space-y-6">
          {/* Meta Info */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div className="flex items-center gap-2 text-sm text-gray-600">
              <Calendar className="w-4 h-4 text-gray-400" />
              <span>Incident: {format(new Date(incident.incidentDateTime), 'MMM d, yyyy HH:mm')}</span>
            </div>
            <div className="flex items-center gap-2 text-sm text-gray-600">
              <Clock className="w-4 h-4 text-gray-400" />
              <span>Reported: {format(new Date(incident.reportedDateTime), 'MMM d, yyyy')}</span>
            </div>
            <div className="flex items-center gap-2 text-sm text-gray-600">
              <MapPin className="w-4 h-4 text-gray-400" />
              <span>{incident.location.site}</span>
            </div>
            {incident.reporter && !incident.reporter.isAnonymous && (
              <div className="flex items-center gap-2 text-sm text-gray-600">
                <User className="w-4 h-4 text-gray-400" />
                <span>{incident.reporter.name}</span>
              </div>
            )}
            {incident.reporter?.isAnonymous && (
              <div className="flex items-center gap-2 text-sm text-gray-500 italic">
                <User className="w-4 h-4 text-gray-400" />
                <span>Anonymous Reporter</span>
              </div>
            )}
          </div>

          {/* Category */}
          {incident.categoryName && (
            <div>
              <h4 className="text-sm font-medium text-gray-700 mb-1">Category</h4>
              <span
                className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium"
                style={{
                  backgroundColor: `${incident.categoryColor}20`,
                  color: incident.categoryColor,
                }}
              >
                {incident.categoryName}
              </span>
            </div>
          )}

          {/* Description */}
          <div>
            <h4 className="text-sm font-medium text-gray-700 mb-2">Description</h4>
            <p className="text-gray-900 whitespace-pre-wrap">{incident.description}</p>
          </div>

          {/* Location Details */}
          <div>
            <h4 className="text-sm font-medium text-gray-700 mb-2">Location Details</h4>
            <div className="bg-gray-50 rounded-lg p-4 space-y-1 text-sm">
              <p><span className="font-medium">Site:</span> {incident.location.site}</p>
              {incident.location.area && <p><span className="font-medium">Area:</span> {incident.location.area}</p>}
              {incident.location.specificLocation && <p><span className="font-medium">Specific Location:</span> {incident.location.specificLocation}</p>}
              {incident.location.hasCoordinates && (
                <p><span className="font-medium">Coordinates:</span> {incident.location.latitude?.toFixed(6)}, {incident.location.longitude?.toFixed(6)}</p>
              )}
            </div>
          </div>

          {/* Immediate Actions */}
          {incident.immediateActionsTaken && (
            <div>
              <h4 className="text-sm font-medium text-gray-700 mb-2">Immediate Actions Taken</h4>
              <p className="text-gray-900 whitespace-pre-wrap">{incident.immediateActionsTaken}</p>
            </div>
          )}

          {/* Photos */}
          {incident.photos && incident.photos.length > 0 && (
            <div>
              <h4 className="text-sm font-medium text-gray-700 mb-2">Photos</h4>
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
                {incident.photos.map((photo, index) => (
                  <button
                    key={photo.id}
                    onClick={() => openLightbox(photo, index)}
                    className="relative group cursor-pointer focus:outline-none focus:ring-2 focus:ring-primary-500 rounded-lg"
                  >
                    <img
                      src={photo.url}
                      alt={photo.caption || 'Photo'}
                      className="w-full h-32 object-cover rounded-lg transition-transform group-hover:scale-[1.02]"
                    />
                    <div className="absolute inset-0 bg-black/0 group-hover:bg-black/10 transition-colors rounded-lg flex items-center justify-center">
                      <span className="text-white opacity-0 group-hover:opacity-100 transition-opacity text-sm font-medium">
                        Click to view
                      </span>
                    </div>
                    {photo.caption && (
                      <p className="text-xs text-gray-600 mt-1 truncate">{photo.caption}</p>
                    )}
                  </button>
                ))}
              </div>
            </div>
          )}

          {/* Resolution */}
          {incident.rootCause && (
            <div>
              <h4 className="text-sm font-medium text-gray-700 mb-2">Root Cause</h4>
              <p className="text-gray-900 whitespace-pre-wrap">{incident.rootCause}</p>
            </div>
          )}

          {incident.resolutionNotes && (
            <div>
              <h4 className="text-sm font-medium text-gray-700 mb-2">Resolution Notes</h4>
              <p className="text-gray-900 whitespace-pre-wrap">{incident.resolutionNotes}</p>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Photo Lightbox */}
      <AnimatePresence>
        {selectedPhoto && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 z-50 bg-black/90 flex items-center justify-center"
            onClick={closeLightbox}
          >
            {/* Close button */}
            <button
              onClick={closeLightbox}
              className="absolute top-4 right-4 p-2 text-white/80 hover:text-white transition-colors z-10"
              aria-label="Close"
            >
              <X className="w-8 h-8" />
            </button>

            {/* Navigation buttons */}
            {incident.photos && incident.photos.length > 1 && (
              <>
                <button
                  onClick={(e) => {
                    e.stopPropagation();
                    goToPrevious();
                  }}
                  disabled={photoIndex === 0}
                  className="absolute left-4 p-3 text-white/80 hover:text-white transition-colors disabled:opacity-30 disabled:cursor-not-allowed"
                  aria-label="Previous photo"
                >
                  <ChevronLeft className="w-10 h-10" />
                </button>
                <button
                  onClick={(e) => {
                    e.stopPropagation();
                    goToNext();
                  }}
                  disabled={photoIndex === incident.photos.length - 1}
                  className="absolute right-4 p-3 text-white/80 hover:text-white transition-colors disabled:opacity-30 disabled:cursor-not-allowed"
                  aria-label="Next photo"
                >
                  <ChevronRight className="w-10 h-10" />
                </button>
              </>
            )}

            {/* Photo */}
            <motion.div
              initial={{ scale: 0.9, opacity: 0 }}
              animate={{ scale: 1, opacity: 1 }}
              exit={{ scale: 0.9, opacity: 0 }}
              transition={{ duration: 0.2 }}
              className="max-w-[90vw] max-h-[85vh] flex flex-col items-center"
              onClick={(e) => e.stopPropagation()}
            >
              <img
                src={selectedPhoto.url}
                alt={selectedPhoto.caption || 'Photo'}
                className="max-w-full max-h-[75vh] object-contain rounded-lg shadow-2xl"
              />
              {selectedPhoto.caption && (
                <p className="text-white text-center mt-4 text-lg">{selectedPhoto.caption}</p>
              )}
              {incident.photos && incident.photos.length > 1 && (
                <p className="text-white/60 text-sm mt-2">
                  {photoIndex + 1} of {incident.photos.length}
                </p>
              )}
            </motion.div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
