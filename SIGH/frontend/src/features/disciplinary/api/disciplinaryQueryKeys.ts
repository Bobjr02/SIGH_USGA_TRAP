import { GetInfractionTypesQuery } from '../types';

export const disciplinaryQueryKeys = {
  infractionTypes: {
    all: ['infraction-types'] as const,
    lists: () => [...disciplinaryQueryKeys.infractionTypes.all, 'list'] as const,
    list: (filters?: GetInfractionTypesQuery) =>
      [...disciplinaryQueryKeys.infractionTypes.lists(), filters || {}] as const,
    details: () => [...disciplinaryQueryKeys.infractionTypes.all, 'detail'] as const,
    detail: (id: string) =>
      [...disciplinaryQueryKeys.infractionTypes.details(), id] as const,
  },
};
