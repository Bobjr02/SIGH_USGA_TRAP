import { useAuth } from '../../../hooks/useAuth';
import { PERMISSIONS } from '../../../auth/permissions';

export const useDisciplinaryPermissions = () => {
  const { hasPermission, hasAnyPermission, permissions } = useAuth();

  return {
    // Permissões de Tipos de Infração
    canViewInfractionTypes: hasPermission(PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_VIEW),
    canCreateInfractionTypes: hasPermission(PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_CREATE),
    canUpdateInfractionTypes: hasPermission(PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_UPDATE),
    canActivateInfractionTypes: hasPermission(PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_ACTIVATE),
    canDeactivateInfractionTypes: hasPermission(PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_DEACTIVATE),

    hasPermission,
    hasAnyPermission,
    permissions,
  };
};
