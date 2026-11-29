import React from 'react';
import { Chip, ChipProps } from '@mui/material';
import { InfractionSeverity } from '../types';

interface CaseSeverityChipProps {
  severity: InfractionSeverity | number;
  size?: ChipProps['size'];
}

export const getSeverityLabel = (sev: InfractionSeverity | number): string => {
  switch (Number(sev)) {
    case InfractionSeverity.Low:
      return 'Baixa';
    case InfractionSeverity.Moderate:
      return 'Média';
    case InfractionSeverity.High:
      return 'Alta';
    case InfractionSeverity.Critical:
      return 'Crítica';
    default:
      return 'Não Definida';
  }
};

export const getSeverityColor = (sev: InfractionSeverity | number): ChipProps['color'] => {
  switch (Number(sev)) {
    case InfractionSeverity.Low:
      return 'success';
    case InfractionSeverity.Moderate:
      return 'info';
    case InfractionSeverity.High:
      return 'warning';
    case InfractionSeverity.Critical:
      return 'error';
    default:
      return 'default';
  }
};

export const CaseSeverityChip: React.FC<CaseSeverityChipProps> = ({ severity, size = 'small' }) => {
  return (
    <Chip
      label={getSeverityLabel(severity)}
      color={getSeverityColor(severity)}
      size={size}
      variant="outlined"
      sx={{ fontWeight: 600 }}
    />
  );
};
