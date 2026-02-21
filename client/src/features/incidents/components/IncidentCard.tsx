import { motion } from 'framer-motion';
import { Calendar, MapPin, User } from 'lucide-react';
import { Card } from '@/components/ui/Card';
import { formatRelativeTime } from '@/lib/utils';
import { StatusBadge, SeverityBadge } from './StatusBadge';
import type { Incident } from '../types/incident.types';

interface IncidentCardProps {
  incident: Incident;
  onClick?: () => void;
}

export function IncidentCard({ incident, onClick }: IncidentCardProps) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.2 }}
    >
      <Card hover={!!onClick} onClick={onClick} className="h-full">
        <div className="flex items-start justify-between gap-3 mb-3">
          <div className="flex-1 min-w-0">
            <h3 className="font-semibold text-gray-900 truncate">{incident.title}</h3>
            <p className="text-sm text-gray-500">{incident.referenceNumber}</p>
          </div>
          <SeverityBadge severity={incident.severity} />
        </div>

        <p className="text-sm text-gray-600 line-clamp-2 mb-4">{incident.description}</p>

        <div className="flex flex-wrap gap-2 mb-4">
          <StatusBadge status={incident.status} />
          {incident.categoryName && (
            <span
              className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium"
              style={{
                backgroundColor: `${incident.categoryColor}20`,
                color: incident.categoryColor,
              }}
            >
              {incident.categoryName}
            </span>
          )}
        </div>

        <div className="flex items-center gap-4 text-xs text-gray-500">
          <div className="flex items-center gap-1">
            <Calendar className="w-3.5 h-3.5" />
            <span>{formatRelativeTime(incident.incidentDateTime)}</span>
          </div>
          <div className="flex items-center gap-1">
            <MapPin className="w-3.5 h-3.5" />
            <span className="truncate max-w-[120px]">{incident.location.site}</span>
          </div>
          {!incident.reporter?.isAnonymous && incident.reporter?.name && (
            <div className="flex items-center gap-1">
              <User className="w-3.5 h-3.5" />
              <span className="truncate max-w-[100px]">{incident.reporter.name}</span>
            </div>
          )}
        </div>
      </Card>
    </motion.div>
  );
}
