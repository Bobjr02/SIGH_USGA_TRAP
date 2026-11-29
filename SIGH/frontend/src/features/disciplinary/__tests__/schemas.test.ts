import { describe, it, expect } from 'vitest';
import { createInfractionTypeSchema } from '../schemas';
import { InfractionSeverity } from '../types';

describe('Disciplinary Schemas', () => {
  it('validates InfractionType schema', () => {
    const validInfraction = createInfractionTypeSchema.safeParse({
      code: 'LEVE-01',
      name: 'Atraso Injustificado',
      defaultSeverity: InfractionSeverity.Low,
      requiresFormalInvestigation: false,
      allowsTerminationRecommendation: false,
      description: 'Atrasos repetidos sem justificativa.',
      legalReference: 'Artigo 482 CLT',
    });
    expect(validInfraction.success).toBe(true);

    const invalidInfraction = createInfractionTypeSchema.safeParse({
      code: 'LEVE@01!',
      name: 'Atraso',
      defaultSeverity: InfractionSeverity.Low,
    });
    expect(invalidInfraction.success).toBe(false);
  });
});
