import { Badge } from '@/components/ui/Badge';
import type { IncidentSeverity, IncidentStatus } from '../types/incident.types';
import { SEVERITY_COLORS, STATUS_COLORS, STATUS_LABELS } from '../types/incident.types';

interface StatusBadgeProps {
  status: IncidentStatus;
  className?: string;
}

export function StatusBadge({ status, className }: StatusBadgeProps) {
  const color = STATUS_COLORS[status];
  return (
    <Badge
      className={className}
      style={{ backgroundColor: `${color}20`, color: color }}
    >
      {STATUS_LABELS[status]}
    </Badge>
  );
}

interface SeverityBadgeProps {
  severity: IncidentSeverity;
  className?: string;
}

export function SeverityBadge({ severity, className }: SeverityBadgeProps) {
  const color = SEVERITY_COLORS[severity];
  return (
    <Badge
      className={className}
      style={{ backgroundColor: `${color}20`, color: color }}
    >
      {severity}
    </Badge>
  );
}
