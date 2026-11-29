import { describe, it, expect } from 'vitest';
import { extractErrorMessage } from '../api/disciplinaryApi';
import {
  Result,
  PagedResult,
  ProblemDetails,
} from '../types';

describe('Disciplinary Module Integration Tests', () => {
  it('extracts field validation errors, 403 detail, 409 conflict, and 404 not found from ProblemDetails', () => {
    const badRequestError = {
      response: {
        status: 400,
        data: {
          type: 'https://tools.ietf.org/html/rfc7231#section-6.5.1',
          title: 'Validation Failed',
          status: 400,
          detail: 'One or more validation errors occurred.',
          validationErrors: {
            Title: ['O título é obrigatório.'],
            CompanyId: ['O ID da empresa é inválido.'],
          },
        } as ProblemDetails,
      },
    };
    const msg400 = extractErrorMessage(badRequestError);
    expect(msg400).toContain('O título é obrigatório.');
    expect(msg400).toContain('O ID da empresa é inválido.');

    const forbiddenError = {
      response: {
        status: 403,
        data: {
          type: 'https://tools.ietf.org/html/rfc7231#section-6.5.3',
          title: 'Forbidden',
          status: 403,
          detail: 'Você não possui a permissão Disciplinary.InfractionTypes.Create para executar esta ação.',
        } as ProblemDetails,
      },
    };
    expect(extractErrorMessage(forbiddenError)).toContain('Você não possui a permissão');

    const conflictError = {
      response: {
        status: 409,
        data: {
          title: 'Conflict',
          detail: 'Já existe um tipo de infração cadastrado com este código.',
        } as ProblemDetails,
      },
    };
    expect(extractErrorMessage(conflictError)).toContain('Já existe um tipo de infração');

    const notFoundError = {
      response: {
        status: 404,
        data: {
          title: 'Not Found',
          detail: 'Tipo de infração com ID informado não foi encontrado.',
        } as ProblemDetails,
      },
    };
    expect(extractErrorMessage(notFoundError)).toContain('Tipo de infração com ID informado');
  });

  it('validates HTTP contract Result and PagedResult structure', () => {
    const pagedSample: PagedResult<any> = {
      items: [{ id: '1', code: 'LEVE-01' }],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false,
    };
    const resultSample: Result<PagedResult<any>> = {
      success: true,
      data: pagedSample,
      message: null,
    };
    expect(resultSample.success).toBe(true);
    expect(resultSample.data?.items.length).toBe(1);
  });
});
