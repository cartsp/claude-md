import { useNavigate } from 'react-router-dom';
import { ArrowLeft } from 'lucide-react';
import { Button } from '@/components/ui/Button';
import { IncidentForm } from '@/features/incidents/components/IncidentForm';

export function IncidentFormPage() {
  const navigate = useNavigate();

  return (
    <div className="max-w-2xl mx-auto">
      <Button
        variant="ghost"
        onClick={() => navigate(-1)}
        icon={<ArrowLeft className="w-4 h-4" />}
        className="mb-6"
      >
        Back
      </Button>

      <div className="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
        <h1 className="text-2xl font-bold text-gray-900 mb-2">Report a Near Miss</h1>
        <p className="text-gray-500 mb-6">
          Help us improve safety by reporting incidents that could have resulted in injury or damage.
        </p>

        <IncidentForm
          onSuccess={() => navigate('/incidents')}
          onCancel={() => navigate('/incidents')}
        />
      </div>
    </div>
  );
}
