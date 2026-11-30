import { z } from 'zod';
import { InfractionSeverity } from '../types';

// Schema para Tipo de Infração
export const createInfractionTypeSchema = z.object({
  code: z
    .string()
    .min(2, 'O código é obrigatório e deve conter no mínimo 2 caracteres.')
    .max(20, 'O código deve conter no máximo 20 caracteres.')
    .regex(/^[A-Za-z0-9_-]+$/, 'O código deve conter apenas letras, números, hífen ou underline.'),
  name: z
    .string()
    .min(3, 'O nome é obrigatório e deve conter no mínimo 3 caracteres.')
    .max(100, 'O nome deve conter no máximo 100 caracteres.'),
  defaultSeverity: z
    .nativeEnum(InfractionSeverity)
    .refine((val) => val !== InfractionSeverity.Undefined, { message: 'Selecione uma gravidade válida.' }),
  requiresFormalInvestigation: z.boolean().default(false),
  allowsTerminationRecommendation: z.boolean().default(false),
  description: z.string().max(500, 'A descrição deve ter no máximo 500 caracteres.').optional().or(z.literal('')),
  legalReference: z.string().max(200, 'A referência legal deve ter no máximo 200 caracteres.').optional().or(z.literal('')),
});

export const updateInfractionTypeSchema = z.object({
  name: z
    .string()
    .min(3, 'O nome é obrigatório e deve conter no mínimo 3 caracteres.')
    .max(100, 'O nome deve conter no máximo 100 caracteres.'),
  defaultSeverity: z
    .nativeEnum(InfractionSeverity)
    .refine((val) => val !== InfractionSeverity.Undefined, { message: 'Selecione uma gravidade válida.' }),
  requiresFormalInvestigation: z.boolean().default(false),
  allowsTerminationRecommendation: z.boolean().default(false),
  description: z.string().max(500, 'A descrição deve ter no máximo 500 caracteres.').optional().or(z.literal('')),
  legalReference: z.string().max(200, 'A referência legal deve ter no máximo 200 caracteres.').optional().or(z.literal('')),
});

// Schema para Validação de Paginação e Filtros
export const paginationQuerySchema = z.object({
  page: z.number().int().positive().default(1),
  pageSize: z.number().int().min(1).max(100).default(10),
  searchTerm: z.string().optional(),
});
