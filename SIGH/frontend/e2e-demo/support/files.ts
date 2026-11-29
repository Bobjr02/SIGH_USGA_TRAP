import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { expect, type Page } from '@playwright/test';
import { sapFile, syntheticCpf } from '../../e2e/support/xlsx';
import { settle } from './demo';

// Arquivos FICTÍCIOS do pacote de referência, usados para mostrar o seletor com um arquivo escolhido.
const HERE = path.dirname(fileURLToPath(import.meta.url));
const REFS = path.resolve(HERE, '../../../docs/referencias');
export const EMPLOYEES_FILE = path.join(REFS, 'importacao-funcionarios', 'funcionarios_carga_inicial.xlsx');
export const HISTORY_FILE = path.join(REFS, 'historico-disciplinar', 'base_disciplinar_ficticia.xlsx');

/** Administrador da Trapiche pré-visualizando o arquivo da USGA: o alerta "Este arquivo parece ser de outra empresa". */
export const otherCompanyPreview = async (page: Page) => {
  await page.getByLabel('Planilha do SAP').setInputFiles(EMPLOYEES_FILE);
  await page.getByRole('button', { name: 'Pré-visualizar' }).click();
  await expect(page.getByTestId('other-company-alert')).toBeVisible({ timeout: 30_000 });
  await page.getByTestId('other-company-alert').scrollIntoViewIfNeeded();
};

/** Abre uma medida aprovada (aceita anexos) na aba Anexos, com o seletor de arquivo. */
export const attachableRecord = async (page: Page) => {
  await page.goto('/medidas');
  await settle(page);
  await page.getByRole('combobox', { name: 'Situação' }).click();
  await page.getByRole('option', { name: 'Aprovada' }).click();
  await settle(page);
  await page.locator('[data-testid="record-row"] a[href^="/medidas/"]').first().click();
  await settle(page);
  await page.getByRole('tab', { name: /^Anexos/ }).click();
  const attachments = page.getByRole('region', { name: 'Anexos' });
  await expect(attachments.getByTestId('file-picker')).toBeVisible();
  await attachments.scrollIntoViewIfNeeded();
};

// Exportação FICTÍCIA da Trapiche, igual à da demonstração (SIGH.Demo/TrapicheDemoSpreadsheets.cs): 15 funcionários nas
// chaves TRAP, TRAP180, TRAP220 e TRAP230 e, no fim, 2 linhas de autônomos (TRAPAUT), que a importação ignora.
const TRAP_EMPLOYEES: [string, string, string, string, string, string, string, string][] = [
  ['70090001', 'JOAO DA SILVA TESTE', 'TRAP220', '70001101', 'Assistente Administrativo', '71101000', 'Administração', '03/02/2020'],
  ['70090002', 'MARIA DE SOUZA TESTE', 'TRAP220', '70001102', 'Auxiliar de Escritório', '71101000', 'Administração', '10/03/2021'],
  ['70090003', 'JOSE PEREIRA TESTE', 'TRAP220', '70001103', 'Almoxarife', '71102000', 'Almoxarifado', '15/06/2019'],
  ['70090004', 'ANA LIMA TESTE', 'TRAP220', '70001104', 'Assistente de Compras', '71103000', 'Compras', '01/08/2022'],
  ['70090005', 'PEDRO ALVES TESTE', 'TRAP220', '70001105', 'Auxiliar de Almoxarifado', '71102000', 'Almoxarifado', '20/01/2018'],
  ['70090006', 'LUCIA FERREIRA TESTE', 'TRAP220', '70001106', 'Recepcionista', '71101000', 'Administração', '05/05/2023'],
  ['70090007', 'CARLOS SANTOS TESTE', 'TRAP230', '70001001', 'Operador de Caldeira', '71001000', 'Caldeiraria', '12/02/2020'],
  ['70090008', 'FRANCISCA ROCHA TESTE', 'TRAP230', '70001002', 'Operador de Moenda', '71002000', 'Moagem', '18/07/2021'],
  ['70090009', 'ANTONIO GOMES TESTE', 'TRAP230', '70001003', 'Eletricista', '71003000', 'Manutenção Elétrica', '30/09/2019'],
  ['70090010', 'RAIMUNDA COSTA TESTE', 'TRAP230', '70001001', 'Operador de Caldeira', '71001000', 'Caldeiraria', '04/04/2022'],
  ['70090011', 'SEBASTIAO RIBEIRO TESTE', 'TRAP230', '70001004', 'Mecânico', '71004000', 'Oficina', '22/11/2017'],
  ['70090012', 'TEREZA MARTINS TESTE', 'TRAP230', '70001002', 'Operador de Moenda', '71002000', 'Moagem', '14/03/2024'],
  ['70090013', 'HELENA BARROS TESTE', 'TRAP', '70001201', 'Analista de RH', '71201000', 'Recursos Humanos', '06/06/2016'],
  ['70090014', 'MARCOS VIEIRA TESTE', 'TRAP', '70001202', 'Analista Financeiro', '71202000', 'Financeiro', '09/09/2021'],
  ['70090015', 'ROBERTO NUNES TESTE', 'TRAP180', '70001301', 'Assessor da Diretoria', '71301000', 'Diretoria', '11/11/2014'],
];
const TRAP_AUTONOMOUS: [string, string, string][] = [
  ['70090091', 'AUTONOMO UM TESTE', '01/03/2025'],
  ['70090092', 'AUTONOMA DOIS TESTE', '15/04/2025'],
];

export const trapicheExportFile = () =>
  sapFile([
    ...TRAP_EMPLOYEES.map(([number, name, mu, jobCode, jobName, deptCode, deptName, admission]) => ({
      number, name, cpf: syntheticCpf(number.replace(/^7009/, '70090')), mu, group: 'Indústria', team: '',
      job: [jobCode, jobName] as [string, string], dept: [deptCode, deptName] as [string, string], admission,
    })),
    ...TRAP_AUTONOMOUS.map(([number, name, admission]) => ({
      number, name, cpf: syntheticCpf(number.replace(/^7009/, '70090')), mu: 'TRAPAUT', group: 'Campo', team: 'TURMA A',
      job: ['70009001', 'Prestador de Serviço'] as [string, string], dept: ['79001000', 'Serviços de Terceiros'] as [string, string], admission,
    })),
  ]);

/** Administrador da Trapiche pré-visualizando a exportação da Trapiche: o contador "2 linhas de autônomos ignoradas". */
export const trapicheExportPreview = async (page: Page) => {
  await page.getByLabel('Planilha do SAP').setInputFiles({
    name: 'funcionarios_trapiche_ficticio.xlsx',
    mimeType: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    buffer: trapicheExportFile(),
  });
  await page.getByRole('button', { name: 'Pré-visualizar' }).click();
  await expect(page.getByTestId('ignored-rows')).toHaveText('2 linhas de autônomos ignoradas', { timeout: 30_000 });
  await page.getByRole('region', { name: 'Pré-visualização' }).scrollIntoViewIfNeeded();
};

/** Filtro "Gerência" aberto na lista de funcionários da Trapiche: as chaves oficiais dela (TRAP, TRAP180…TRAP300). */
export const trapicheUnitsFilter = async (page: Page) => {
  await page.getByRole('combobox', { name: 'Gerência' }).click();
  for (const code of ['TRAP', 'TRAP180', 'TRAP220', 'TRAP230'])
    await expect(page.getByRole('option', { name: new RegExp(`^${code} - `) })).toBeVisible();
};
