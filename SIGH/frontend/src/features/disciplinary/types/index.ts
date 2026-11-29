// DTOs e tipos do módulo disciplinar que sobraram: motivos (tipos de infração) e arquivo dos anexos.

export interface Result<T = unknown> {
  data?: T | null;
  success: boolean;
  message?: string | null;
  errorCode?: string | null;
  errors?: string[] | null;
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  validationErrors?: Record<string, string[]>;
  errors?: Record<string, string[]>;
}

// Enums Domain
export enum InfractionSeverity {
  Undefined = 0,
  Low = 1,
  Moderate = 2,
  High = 3,
  Critical = 4,
}

export enum EvidenceType {
  Undefined = 0,
  Document = 1,
  Image = 2,
  Video = 3,
  Audio = 4,
  Text = 5,
  Other = 6,
}

export interface InfractionTypeDto {
  id: string;
  code: string;
  name: string;
  defaultSeverity: InfractionSeverity;
  requiresFormalInvestigation: boolean;
  allowsTerminationRecommendation: boolean;
  description?: string;
  legalReference?: string;
  isActive: boolean;
}

export interface CreateInfractionTypeRequest {
  code: string;
  name: string;
  defaultSeverity: InfractionSeverity;
  requiresFormalInvestigation?: boolean;
  allowsTerminationRecommendation?: boolean;
  description?: string;
  legalReference?: string;
}

export interface CreateInfractionTypeResponse {
  id: string;
  code: string;
  name: string;
}

export interface UpdateInfractionTypeRequest {
  name: string;
  defaultSeverity: InfractionSeverity;
  requiresFormalInvestigation?: boolean;
  allowsTerminationRecommendation?: boolean;
  description?: string;
  legalReference?: string;
}

export interface GetInfractionTypesQuery {
  page?: number;
  pageNumber?: number;
  pageSize?: number;
  companyId?: string;
  searchTerm?: string;
  isActive?: boolean;
}

/** Arquivo de uma evidência (anexo da medida), como o backend devolve no upload. */
export interface EvidenceFileDto {
  evidenceId: string;
  originalFileName: string;
  contentType: string;
  fileSize: number;
  sha256Hash: string;
  uploadedAt: string;
  uploadedByUserId: string;
}
