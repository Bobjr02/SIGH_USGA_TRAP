// Espelho exato de PermissionCodes.All (backend: SIGH.Application/Common/Authorization/PermissionCodes.cs).
//
// Como manter sincronizado:
// 1. Ao criar/renomear/remover uma permissão no backend, atualize permission-codes.json
//    (mesma ordem de PermissionCodes.All). O teste do backend PermissionCodesFrontendSyncTests falha se divergir.
// 2. Atualize este objeto. O teste do front permissions.test.ts falha se ele divergir do JSON.
export const PERMISSIONS = {
  USERS_VIEW: 'Users.View',
  USERS_CREATE: 'Users.Create',
  USERS_CHANGE_STATUS: 'Users.ChangeStatus',
  USERS_UNLOCK: 'Users.Unlock',
  USERS_MANAGE_ROLES: 'Users.ManageRoles',
  MANAGEMENT_UNITS_MANAGE: 'ManagementUnits.Manage',
  DISCIPLINARY_RECORDS_VIEW: 'Disciplinary.Records.View',
  DISCIPLINARY_RECORDS_VIEW_ALL: 'Disciplinary.Records.ViewAll',
  DISCIPLINARY_RECORDS_REGISTER: 'Disciplinary.Records.Register',
  DISCIPLINARY_RECORDS_APPROVE: 'Disciplinary.Records.Approve',
  EMPLOYEES_VIEW: 'Employees.View',
  EMPLOYEES_CREATE: 'Employees.Create',
  EMPLOYEES_UPDATE: 'Employees.Update',
  EMPLOYEES_CHANGE_ORGANIZATIONAL_ASSIGNMENT: 'Employees.ChangeOrganizationalAssignment',
  EMPLOYEES_CHANGE_SUPERVISOR: 'Employees.ChangeSupervisor',
  EMPLOYEES_CHANGE_STATUS: 'Employees.ChangeStatus',
  EMPLOYEES_TERMINATE: 'Employees.Terminate',
  EMPLOYEES_REACTIVATE: 'Employees.Reactivate',
  EMPLOYEES_LINK_USER: 'Employees.LinkUser',
  EMPLOYEES_UNLINK_USER: 'Employees.UnlinkUser',
  EMPLOYEES_IMPORT: 'Employees.Import',
  // Anexos das medidas: os códigos mantêm o prefixo do processo em etapas, que foi removido.
  DISCIPLINARY_CASES_ADD_EVIDENCE: 'Disciplinary.Cases.AddEvidence',
  DISCIPLINARY_CASES_REMOVE_EVIDENCE: 'Disciplinary.Cases.RemoveEvidence',
  DISCIPLINARY_HISTORY_IMPORT: 'Disciplinary.History.Import',
  DISCIPLINARY_INFRACTION_TYPES_VIEW: 'Disciplinary.InfractionTypes.View',
  DISCIPLINARY_INFRACTION_TYPES_CREATE: 'Disciplinary.InfractionTypes.Create',
  DISCIPLINARY_INFRACTION_TYPES_UPDATE: 'Disciplinary.InfractionTypes.Update',
  DISCIPLINARY_INFRACTION_TYPES_ACTIVATE: 'Disciplinary.InfractionTypes.Activate',
  DISCIPLINARY_INFRACTION_TYPES_DEACTIVATE: 'Disciplinary.InfractionTypes.Deactivate',
  DISCIPLINARY_REPORTS_VIEW_DASHBOARD: 'Disciplinary.Reports.ViewDashboard',
  DISCIPLINARY_REPORTS_VIEW_MEASURES: 'Disciplinary.Reports.ViewMeasures',
  DISCIPLINARY_REPORTS_VIEW_EMPLOYEE_HISTORY: 'Disciplinary.Reports.ViewEmployeeHistory',
  DISCIPLINARY_REPORTS_EXPORT: 'Disciplinary.Reports.Export',
  NOTIFICATIONS_VIEW: 'Notifications.View',
  NOTIFICATIONS_READ: 'Notifications.Read',
  NOTIFICATIONS_MANAGE: 'Notifications.Manage',
  AUDIT_VIEW: 'Audit.View',
  AUDIT_VIEW_ACCESS: 'Audit.ViewAccess',
} as const;

export type PermissionCode = (typeof PERMISSIONS)[keyof typeof PERMISSIONS];

/**
 * Permissões de ESCRITA: no modo "Todas" (só leitura) elas não valem na tela — registrar, aprovar, anexar,
 * importar e administrar exigem uma empresa específica selecionada (o servidor também recusa).
 */
export const WRITE_PERMISSIONS: ReadonlySet<string> = new Set<string>([
  PERMISSIONS.USERS_CREATE,
  PERMISSIONS.USERS_CHANGE_STATUS,
  PERMISSIONS.USERS_UNLOCK,
  PERMISSIONS.USERS_MANAGE_ROLES,
  PERMISSIONS.MANAGEMENT_UNITS_MANAGE,
  PERMISSIONS.DISCIPLINARY_RECORDS_REGISTER,
  PERMISSIONS.DISCIPLINARY_RECORDS_APPROVE,
  PERMISSIONS.EMPLOYEES_CREATE,
  PERMISSIONS.EMPLOYEES_UPDATE,
  PERMISSIONS.EMPLOYEES_CHANGE_ORGANIZATIONAL_ASSIGNMENT,
  PERMISSIONS.EMPLOYEES_CHANGE_SUPERVISOR,
  PERMISSIONS.EMPLOYEES_CHANGE_STATUS,
  PERMISSIONS.EMPLOYEES_TERMINATE,
  PERMISSIONS.EMPLOYEES_REACTIVATE,
  PERMISSIONS.EMPLOYEES_LINK_USER,
  PERMISSIONS.EMPLOYEES_UNLINK_USER,
  PERMISSIONS.EMPLOYEES_IMPORT,
  PERMISSIONS.DISCIPLINARY_CASES_ADD_EVIDENCE,
  PERMISSIONS.DISCIPLINARY_CASES_REMOVE_EVIDENCE,
  PERMISSIONS.DISCIPLINARY_HISTORY_IMPORT,
  PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_CREATE,
  PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_UPDATE,
  PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_ACTIVATE,
  PERMISSIONS.DISCIPLINARY_INFRACTION_TYPES_DEACTIVATE,
  PERMISSIONS.NOTIFICATIONS_MANAGE,
]);
