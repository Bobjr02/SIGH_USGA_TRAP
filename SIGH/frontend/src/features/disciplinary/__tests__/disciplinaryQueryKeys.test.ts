import { describe, it, expect } from 'vitest';
import { disciplinaryQueryKeys } from '../api/disciplinaryQueryKeys';
import { GetInfractionTypesQuery } from '../types';

describe('disciplinaryQueryKeys', () => {
  it('generates correct query keys for infraction types', () => {
    expect(disciplinaryQueryKeys.infractionTypes.all).toEqual(['infraction-types']);
    expect(disciplinaryQueryKeys.infractionTypes.lists()).toEqual(['infraction-types', 'list']);

    const infFilters: GetInfractionTypesQuery = { pageNumber: 1, pageSize: 10, isActive: true };
    expect(disciplinaryQueryKeys.infractionTypes.list(infFilters)).toEqual(['infraction-types', 'list', infFilters]);
    expect(disciplinaryQueryKeys.infractionTypes.detail('type-456')).toEqual(['infraction-types', 'detail', 'type-456']);
  });
});
