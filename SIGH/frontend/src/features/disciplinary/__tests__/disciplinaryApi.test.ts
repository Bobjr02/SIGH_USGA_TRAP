import { describe, it, expect } from 'vitest';
import {
  extractErrorMessage,
  mapInfractionTypesQueryParams,
} from '../api/disciplinaryApi';
import { GetInfractionTypesQuery, ProblemDetails } from '../types';

describe('disciplinaryApi mapping and error extraction', () => {
  it('preserves boolean false for IsActive in infraction types mapping', () => {
    const typeFilters: GetInfractionTypesQuery = {
      companyId: '11111111-1111-1111-1111-111111111111',
      isActive: false,
      searchTerm: 'Leve',
      pageNumber: 1,
      pageSize: 10,
    };
    const mappedTypeParams = mapInfractionTypesQueryParams(typeFilters);
    expect(mappedTypeParams?.IsActive).toBe(false);
  });

  it('extracts error messages from ProblemDetails RFC 7807', () => {
    const err400 = {
      response: {
        status: 400,
        data: {
          title: 'Validation Failed',
          detail: 'General validation error message.',
          validationErrors: {
            Title: ['O título é obrigatório.'],
          },
        } as ProblemDetails,
      },
    };
    expect(extractErrorMessage(err400)).toBe('O título é obrigatório.');

    const err403 = {
      response: {
        status: 403,
        data: {
          title: 'Forbidden',
          detail: 'Você não possui a permissão Disciplinary.InfractionTypes.Create.',
        } as ProblemDetails,
      },
    };
    expect(extractErrorMessage(err403)).toContain('Você não possui a permissão');
  });
});
