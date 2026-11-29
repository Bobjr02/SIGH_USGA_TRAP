import { describe, it, expect } from 'vitest';
import { PERMISSIONS } from '../../../auth/permissions';

describe('useDisciplinaryPermissions', () => {
  it('só restam as permissões dos motivos e as de anexo (o processo em etapas foi removido)', () => {
    const disciplinary = Object.values(PERMISSIONS).filter(
      (code) => code.startsWith('Disciplinary.InfractionTypes.') || code.startsWith('Disciplinary.Cases.'),
    );
    expect(disciplinary).toEqual([
      'Disciplinary.Cases.AddEvidence',
      'Disciplinary.Cases.RemoveEvidence',
      'Disciplinary.InfractionTypes.View',
      'Disciplinary.InfractionTypes.Create',
      'Disciplinary.InfractionTypes.Update',
      'Disciplinary.InfractionTypes.Activate',
      'Disciplinary.InfractionTypes.Deactivate',
    ]);
  });
});
