import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import { useState } from 'react';
import { ArrowLeft, ArrowRight, MapPin, Camera, Users, Send, AlertCircle, CheckCircle } from 'lucide-react';
import { Button } from '@/components/ui/Button';
import { Input } from '@/components/ui/Input';
import { Textarea } from '@/components/ui/Textarea';
import { Select } from '@/components/ui/Select';
import { Card } from '@/components/ui/Card';
import { Modal } from '@/components/ui/Modal';
import { incidentsApi } from '../api/incidentsApi';
import { categoriesApi } from '@/features/categories/api/categoriesApi';
import type { IncidentSeverity, Location } from '../types/incident.types';

const schema = z.object({
  title: z.string().min(5, 'Title must be at least 5 characters'),
  description: z.string().min(20, 'Description must be at least 20 characters'),
  categoryId: z.string().min(1, 'Please select a category'),
  severity: z.enum(['Low', 'Medium', 'High', 'Critical']),
  incidentDateTime: z.string().min(1, 'Please select date and time'),
  location: z.object({
    site: z.string().min(1, 'Site is required'),
    area: z.string().optional(),
    specificLocation: z.string().optional(),
    latitude: z.number().optional(),
    longitude: z.number().optional(),
  }),
  reporterName: z.string().optional(),
  reporterEmail: z.string().email('Invalid email').optional().or(z.literal('')),
  reporterPhone: z.string().optional(),
  reporterDepartment: z.string().optional(),
  isAnonymous: z.boolean(),
  immediateActionsTaken: z.string().optional(),
});

type FormData = z.infer<typeof schema>;

interface IncidentFormProps {
  onSuccess?: () => void;
  onCancel?: () => void;
}

const STEPS = [
  { id: 1, title: 'Basic Info', icon: null },
  { id: 2, title: 'Location', icon: MapPin },
  { id: 3, title: 'Details', icon: null },
  { id: 4, title: 'Reporter', icon: Users },
];

export function IncidentForm({ onSuccess, onCancel }: IncidentFormProps) {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [currentStep, setCurrentStep] = useState(1);
  const [photos, setPhotos] = useState<{ file: File; caption: string; preview: string }[]>([]);
  const [locationStatus, setLocationStatus] = useState<'idle' | 'loading' | 'success' | 'error'>('idle');
  const [locationError, setLocationError] = useState<string | null>(null);
  const [showSuccessModal, setShowSuccessModal] = useState(false);

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: categoriesApi.getActive,
  });

  const createMutation = useMutation({
    mutationFn: incidentsApi.create,
    onSuccess: () => {
      // Invalidate the incidents query cache so the new incident appears
      queryClient.invalidateQueries({ queryKey: ['incidents'] });
      queryClient.invalidateQueries({ queryKey: ['analytics'] });
      setShowSuccessModal(true);
      onSuccess?.();
    },
    onError: (error: Error) => {
      console.error('Failed to create incident:', error);
    },
  });

  const {
    register,
    handleSubmit,
    watch,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: {
      severity: 'Medium',
      incidentDateTime: new Date().toISOString().slice(0, 16),
      isAnonymous: false,
    },
  });

  const isAnonymous = watch('isAnonymous');

  const categoryOptions = categories?.map(c => ({ value: c.id, label: c.name })) || [];
  const severityOptions = [
    { value: 'Low', label: 'Low' },
    { value: 'Medium', label: 'Medium' },
    { value: 'High', label: 'High' },
    { value: 'Critical', label: 'Critical' },
  ];

  const handleGetLocation = () => {
    if (!('geolocation' in navigator)) {
      setLocationError('Geolocation is not supported by your browser');
      setLocationStatus('error');
      return;
    }

    setLocationStatus('loading');
    setLocationError(null);

    navigator.geolocation.getCurrentPosition(
      (position) => {
        setValue('location.latitude', position.coords.latitude);
        setValue('location.longitude', position.coords.longitude);
        setLocationStatus('success');
        setTimeout(() => setLocationStatus('idle'), 2000);
      },
      (error) => {
        console.error('Geolocation error:', error);
        setLocationStatus('error');
        switch (error.code) {
          case error.PERMISSION_DENIED:
            setLocationError('Location permission denied. Please enable it in your browser settings.');
            break;
          case error.POSITION_UNAVAILABLE:
            setLocationError('Location information is unavailable.');
            break;
          case error.TIMEOUT:
            setLocationError('Location request timed out.');
            break;
          default:
            setLocationError('An unknown error occurred getting your location.');
        }
      },
      { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
    );
  };

  const handlePhotoUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (files) {
      Array.from(files).forEach(file => {
        const reader = new FileReader();
        reader.onload = (e) => {
          setPhotos(prev => [...prev, {
            file,
            caption: '',
            preview: e.target?.result as string,
          }]);
        };
        reader.readAsDataURL(file);
      });
    }
  };

  const onSubmit = async (data: FormData) => {
    try {
      console.log('Form submitted with data:', data);

      const location: Location = {
        site: data.location.site,
        area: data.location.area,
        specificLocation: data.location.specificLocation,
        latitude: data.location.latitude,
        longitude: data.location.longitude,
      };

      // Convert photos to base64 format expected by backend
      const photoData = await Promise.all(
        photos.map(async (photo) => {
          const base64Content = photo.preview; // Already in data URL format from FileReader
          return {
            fileName: photo.file.name,
            base64Content,
            caption: photo.caption || undefined,
          };
        })
      );

      const requestData = {
        title: data.title,
        description: data.description,
        categoryId: data.categoryId,
        severity: data.severity as IncidentSeverity,
        incidentDateTime: new Date(data.incidentDateTime).toISOString(),
        location,
        reporterName: data.isAnonymous ? undefined : data.reporterName,
        reporterEmail: data.isAnonymous ? undefined : data.reporterEmail,
        reporterPhone: data.isAnonymous ? undefined : data.reporterPhone,
        reporterDepartment: data.isAnonymous ? undefined : data.reporterDepartment,
        isAnonymous: data.isAnonymous,
        immediateActionsTaken: data.immediateActionsTaken || undefined,
        photos: photoData.length > 0 ? photoData : undefined,
      };

      console.log('Sending request with photos:', photoData.length);
      await createMutation.mutateAsync(requestData);
    } catch (error) {
      console.error('Submit error:', error);
      // Error is handled by mutation onError callback
    }
  };

  // Handler that validates before submit and shows errors
  const handleFormSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    // Trigger validation on all fields
    handleSubmit(onSubmit)(e);

    // Log any validation errors
    if (Object.keys(errors).length > 0) {
      console.log('Validation errors:', errors);

      // Navigate to the first step with an error
      if (errors.title || errors.description || errors.categoryId || errors.severity || errors.incidentDateTime) {
        setCurrentStep(1);
      } else if (errors.location) {
        setCurrentStep(2);
      } else if (errors.immediateActionsTaken) {
        setCurrentStep(3);
      } else if (errors.reporterName || errors.reporterEmail) {
        setCurrentStep(4);
      }
    }
  };

  const nextStep = () => setCurrentStep(s => Math.min(s + 1, 4));
  const prevStep = () => setCurrentStep(s => Math.max(s - 1, 1));

  // Get all validation error messages
  const validationErrors = Object.entries(errors)
    .filter(([_, value]) => value?.message)
    .map(([key, value]) => ({ field: key, message: value?.message }));

  return (
    <form onSubmit={handleFormSubmit} className="space-y-6">
      {/* Progress Steps */}
      <div className="flex items-center justify-between mb-8">
        {STEPS.map((step, index) => (
          <div key={step.id} className="flex items-center flex-1">
            <div
              className={`flex items-center justify-center w-8 h-8 rounded-full text-sm font-medium transition-colors ${
                currentStep >= step.id
                  ? 'bg-primary-600 text-white'
                  : 'bg-gray-200 text-gray-500'
              }`}
            >
              {step.id}
            </div>
            <span className={`ml-2 text-sm hidden sm:block ${
              currentStep >= step.id ? 'text-gray-900 font-medium' : 'text-gray-500'
            }`}>
              {step.title}
            </span>
            {index < STEPS.length - 1 && (
              <div className={`flex-1 h-0.5 mx-4 ${
                currentStep > step.id ? 'bg-primary-600' : 'bg-gray-200'
              }`} />
            )}
          </div>
        ))}
      </div>

      {/* Validation Errors Display */}
      {validationErrors.length > 0 && (
        <div className="p-4 bg-red-50 border border-red-200 rounded-lg text-red-700">
          <div className="flex items-center gap-2 mb-2">
            <AlertCircle className="w-5 h-5 flex-shrink-0" />
            <p className="font-medium">Please fix the following errors:</p>
          </div>
          <ul className="list-disc list-inside text-sm space-y-1 ml-7">
            {validationErrors.map(({ field, message }) => (
              <li key={field}>{message}</li>
            ))}
          </ul>
        </div>
      )}

      {/* API Error Display */}
      {createMutation.error && (
        <div className="flex items-center gap-2 p-4 bg-red-50 border border-red-200 rounded-lg text-red-700">
          <AlertCircle className="w-5 h-5 flex-shrink-0" />
          <div>
            <p className="font-medium">Failed to submit report</p>
            <p className="text-sm">{createMutation.error?.message || 'Please try again'}</p>
          </div>
        </div>
      )}

      <AnimatePresence mode="wait">
        {/* Step 1: Basic Info */}
        {currentStep === 1 && (
          <motion.div
            key="step1"
            initial={{ opacity: 0, x: 20 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -20 }}
            className="space-y-4"
          >
            <Input
              label="Incident Title *"
              placeholder="Brief description of the near miss"
              error={errors.title?.message}
              {...register('title')}
            />

            <Textarea
              label="Description *"
              placeholder="Describe what happened, what could have gone wrong, and any contributing factors"
              error={errors.description?.message}
              rows={4}
              {...register('description')}
            />

            <Select
              label="Category *"
              options={categoryOptions}
              placeholder="Select a category"
              error={errors.categoryId?.message}
              {...register('categoryId')}
            />

            <Select
              label="Severity *"
              options={severityOptions}
              error={errors.severity?.message}
              {...register('severity')}
            />

            <Input
              label="Date and Time of Incident *"
              type="datetime-local"
              error={errors.incidentDateTime?.message}
              {...register('incidentDateTime')}
            />
          </motion.div>
        )}

        {/* Step 2: Location */}
        {currentStep === 2 && (
          <motion.div
            key="step2"
            initial={{ opacity: 0, x: 20 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -20 }}
            className="space-y-4"
          >
            <Input
              label="Site / Location *"
              placeholder="e.g., Belfast Depot, Derry Substation"
              error={errors.location?.site?.message}
              {...register('location.site')}
            />

            <Input
              label="Area"
              placeholder="e.g., Main Building, Switch Room, Yard"
              {...register('location.area')}
            />

            <Input
              label="Specific Location"
              placeholder="e.g., Area 5, Near transformer T-12"
              {...register('location.specificLocation')}
            />

            <div className="space-y-2">
              <div className="flex gap-3 items-center">
                <Button
                  type="button"
                  variant="secondary"
                  onClick={handleGetLocation}
                  icon={<MapPin className="w-4 h-4" />}
                  loading={locationStatus === 'loading'}
                  disabled={locationStatus === 'loading'}
                >
                  {locationStatus === 'success' ? 'Location Found!' : 'Get My Location'}
                </Button>
                {locationStatus === 'success' && (
                  <span className="text-sm text-green-600">Coordinates updated</span>
                )}
              </div>
              {locationError && (
                <p className="text-sm text-red-600">{locationError}</p>
              )}
            </div>

            <div className="grid grid-cols-2 gap-4">
              <Input
                label="Latitude"
                type="number"
                step="any"
                {...register('location.latitude', { valueAsNumber: true })}
              />
              <Input
                label="Longitude"
                type="number"
                step="any"
                {...register('location.longitude', { valueAsNumber: true })}
              />
            </div>
          </motion.div>
        )}

        {/* Step 3: Details */}
        {currentStep === 3 && (
          <motion.div
            key="step3"
            initial={{ opacity: 0, x: 20 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -20 }}
            className="space-y-4"
          >
            <Textarea
              label="Immediate Actions Taken"
              placeholder="What actions were taken immediately after the near miss?"
              rows={3}
              {...register('immediateActionsTaken')}
            />

            <div>
              <label className="label">Photos (optional, max 10)</label>
              <div className="mt-2">
                <label className="flex flex-col items-center justify-center w-full h-32 border-2 border-dashed border-gray-300 rounded-lg cursor-pointer hover:border-primary-500 transition-colors">
                  <Camera className="w-8 h-8 text-gray-400" />
                  <span className="mt-2 text-sm text-gray-500">Click to upload photos</span>
                  <input
                    type="file"
                    className="hidden"
                    accept="image/*"
                    multiple
                    onChange={handlePhotoUpload}
                  />
                </label>
              </div>

              {photos.length > 0 && (
                <div className="mt-4 grid grid-cols-2 sm:grid-cols-4 gap-4">
                  {photos.map((photo, index) => (
                    <div key={index} className="relative group">
                      <img
                        src={photo.preview}
                        alt={`Photo ${index + 1}`}
                        className="w-full h-24 object-cover rounded-lg"
                      />
                      <button
                        type="button"
                        onClick={() => setPhotos(prev => prev.filter((_, i) => i !== index))}
                        className="absolute -top-2 -right-2 w-6 h-6 bg-red-500 text-white rounded-full text-xs opacity-0 group-hover:opacity-100 transition-opacity"
                      >
                        ×
                      </button>
                      <Input
                        placeholder="Caption (required)"
                        className="mt-1 text-xs"
                        value={photo.caption}
                        onChange={(e) => {
                          const newPhotos = [...photos];
                          newPhotos[index].caption = e.target.value;
                          setPhotos(newPhotos);
                        }}
                      />
                    </div>
                  ))}
                </div>
              )}
            </div>
          </motion.div>
        )}

        {/* Step 4: Reporter */}
        {currentStep === 4 && (
          <motion.div
            key="step4"
            initial={{ opacity: 0, x: 20 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -20 }}
            className="space-y-4"
          >
            <Card className="bg-gray-50">
              <label className="flex items-center gap-3 cursor-pointer">
                <input
                  type="checkbox"
                  className="w-5 h-5 rounded border-gray-300 text-primary-600 focus:ring-primary-500"
                  {...register('isAnonymous')}
                />
                <div>
                  <span className="font-medium text-gray-900">Report Anonymously</span>
                  <p className="text-sm text-gray-500">Your identity will not be visible to reviewers</p>
                </div>
              </label>
            </Card>

            {!isAnonymous && (
              <div className="space-y-4">
                <Input
                  label="Your Name"
                  placeholder="Full name"
                  {...register('reporterName')}
                />

                <Input
                  label="Email"
                  type="email"
                  placeholder="your.email@company.com"
                  error={errors.reporterEmail?.message}
                  {...register('reporterEmail')}
                />

                <Input
                  label="Phone (optional)"
                  type="tel"
                  placeholder="Contact number"
                  {...register('reporterPhone')}
                />

                <Input
                  label="Department"
                  placeholder="e.g., Operations, Maintenance, Engineering"
                  {...register('reporterDepartment')}
                />
              </div>
            )}
          </motion.div>
        )}
      </AnimatePresence>

      {/* Navigation Buttons */}
      <div className="flex justify-between pt-6 border-t">
        <Button
          type="button"
          variant="ghost"
          onClick={currentStep === 1 ? onCancel : prevStep}
          icon={<ArrowLeft className="w-4 h-4" />}
        >
          {currentStep === 1 ? 'Cancel' : 'Back'}
        </Button>

        {currentStep < 4 ? (
          <Button type="button" onClick={nextStep} icon={<ArrowRight className="w-4 h-4" />}>
            Next
          </Button>
        ) : (
          <Button
            type="submit"
            loading={isSubmitting || createMutation.isPending}
            icon={<Send className="w-4 h-4" />}
          >
            Submit Report
          </Button>
        )}
      </div>

      {/* Success Confirmation Modal */}
      <Modal
        isOpen={showSuccessModal}
        onClose={() => setShowSuccessModal(false)}
        showCloseButton={false}
        size="md"
      >
        <div className="text-center">
          <div className="mx-auto w-16 h-16 bg-green-100 rounded-full flex items-center justify-center mb-4">
            <CheckCircle className="w-10 h-10 text-green-600" />
          </div>
          <h3 className="text-xl font-semibold text-gray-900 mb-2">Report Submitted Successfully</h3>
          <p className="text-gray-600 mb-6">
            Thank you for helping improve workplace safety. Your near-miss report has been submitted and will be reviewed.
          </p>
          <div className="flex flex-col sm:flex-row gap-3 justify-center">
            <Button
              variant="secondary"
              onClick={() => {
                setShowSuccessModal(false);
                setCurrentStep(1);
                setPhotos([]);
              }}
            >
              Report Another
            </Button>
            <Button
              onClick={() => {
                setShowSuccessModal(false);
                navigate('/incidents');
              }}
            >
              View Incidents
            </Button>
          </div>
        </div>
      </Modal>
    </form>
  );
}
