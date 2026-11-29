import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { test, type Page } from '@playwright/test';
import { login, profile, selectCompany, settle } from './support/demo';
import { DETAILS, openDetail } from './support/pages';
import { attachableRecord, EMPLOYEES_FILE, HISTORY_FILE, otherCompanyPreview, trapicheExportPreview, trapicheUnitsFilter } from './support/files';

// Capturas para o dono do produto (SIGH/docs/telas), deviceScaleFactor 1, temas escuro e claro;
// login e painel também em largura de celular (390 px). Só roda com SIGH_SCREENSHOTS=1.
// Rode SÓ este spec (o no-english cria um usuário fictício que apareceria na lista de usuários):
//   SIGH_SCREENSHOTS=1 scripts/e2e-stack.sh --demo e2e-demo/screenshots.spec.ts
const HERE = path.dirname(fileURLToPath(import.meta.url));
const OUT = path.resolve(HERE, '../../docs/telas');

test.skip(process.env.SIGH_SCREENSHOTS !== '1', 'capturas só com SIGH_SCREENSHOTS=1');

const REFERENCE_LOGO = path.resolve(HERE, '../../docs/design/logo/referencia-logo-original.png');

const shot = (page: Page, file: string) => page.screenshot({ path: path.join(OUT, `${file}.png`) });

const SCREENS: { file: string; who: string; path?: string; detail?: string; prepare?: (page: Page) => Promise<void> }[] = [
  { file: '02-painel', who: 'juridico', path: '/painel' },
  { file: '03-registrar-medida', who: 'auxiliar', path: '/medidas/registrar' },
  { file: '04-aprovacoes', who: 'encarregado', path: '/medidas/aprovacoes' },
  { file: '05-medidas', who: 'juridico', path: '/medidas' },
  // Medida aprovada no SIGH: mostra "Aplicado por".
  { file: '06-detalhe-de-medida', who: 'juridico', path: '/medidas', detail: 'approved' },
  { file: '07-funcionarios', who: 'juridico', path: '/employees' },
  { file: '08-detalhe-de-funcionario', who: 'juridico', detail: 'detalhe de funcionário' },
  { file: '09-relatorios', who: 'juridico', path: '/relatorios' },
  { file: '10-auditoria', who: 'juridico', path: '/audit' },
  { file: '11-usuarios', who: 'admin', path: '/admin/usuarios' },
  { file: '12-detalhe-de-usuario', who: 'admin', detail: 'detalhe de usuário' },
  // Seletor de arquivo (FilePicker) e indicador de etapas: a tela vazia e com o arquivo escolhido.
  { file: '14-importar-funcionarios', who: 'admin', path: '/employees/import' },
  {
    file: '14-importar-funcionarios-arquivo',
    who: 'admin',
    path: '/employees/import',
    prepare: (page) => page.getByLabel('Planilha do SAP').setInputFiles(EMPLOYEES_FILE),
  },
  { file: '15-importar-historico', who: 'admin', path: '/admin/history-import' },
  {
    file: '15-importar-historico-arquivo',
    who: 'admin',
    path: '/admin/history-import',
    prepare: (page) => page.getByLabel('Planilha de penalidades').setInputFiles(HISTORY_FILE),
  },
  // Anexos da medida: o auxiliar numa medida aprovada (pode anexar a carta assinada).
  { file: '16-anexos-da-medida', who: 'auxiliar', prepare: attachableRecord },
  // Multiempresa: o seletor (jurídico, nas duas empresas), o modo "Todas" e o alerta de arquivo de outra empresa.
  { file: '17-seletor-de-empresa', who: 'juridico', path: '/painel', prepare: (page) => page.getByRole('combobox', { name: 'Empresa' }).click() },
  {
    file: '18-modo-todas',
    who: 'juridico',
    path: '/medidas',
    prepare: (page) => selectCompany(page, 'Todas'),
  },
  { file: '19-importacao-outra-empresa', who: 'admin.trap', path: '/employees/import', prepare: otherCompanyPreview },
  // Chaves organizacionais da Trapiche: a exportação dela (TRAP, TRAP180, TRAP220, TRAP230 e 2 autônomos TRAPAUT ignorados)
  // e as chaves oficiais no filtro de gerência da lista de funcionários.
  { file: '26-importar-funcionarios-trapiche', who: 'admin.trap', path: '/employees/import', prepare: trapicheExportPreview },
  {
    file: '27-funcionarios-trapiche',
    who: 'juridico',
    path: '/employees',
    prepare: async (page) => {
      await selectCompany(page, 'Trapiche');
      await settle(page);
      await trapicheUnitsFilter(page);
    },
  },
  // Modo "Todas" nas telas de administração (admin.grupo, nas duas empresas): coluna Empresa e importações só para consulta.
  { file: '20-usuarios-modo-todas', who: 'admin.grupo', path: '/admin/usuarios', prepare: (page) => selectCompany(page, 'Todas') },
  { file: '21-importar-funcionarios-modo-todas', who: 'admin.grupo', path: '/employees/import', prepare: (page) => selectCompany(page, 'Todas') },
  { file: '22-importar-historico-modo-todas', who: 'admin.grupo', path: '/admin/history-import', prepare: (page) => selectCompany(page, 'Todas') },
  // O Administrador só gerencia acessos: a auditoria de acesso e o "Novo usuário" sem senha (link de 48 h por e-mail).
  { file: '23-auditoria-de-acesso', who: 'admin', path: '/audit' },
  {
    file: '24-novo-usuario',
    who: 'admin',
    path: '/admin/usuarios',
    prepare: async (page) => {
      await page.getByRole('button', { name: 'Novo usuário' }).click();
      await page.getByRole('dialog', { name: 'Novo usuário' }).getByTestId('setup-link-info').waitFor();
    },
  },
];

for (const theme of ['escuro', 'claro'] as const) {
  const mode = theme === 'escuro' ? 'dark' : 'light';

  test(`login (${theme})`, async ({ page }) => {
    await page.addInitScript((t) => window.localStorage.setItem('sigh.theme', t), mode);
    await page.goto('/login');
    await settle(page);
    await shot(page, `01-login-${theme}`);
    await page.setViewportSize({ width: 390, height: 844 });
    await settle(page);
    await shot(page, `01-login-${theme}-celular`);
  });

  test(`menu recolhido (${theme})`, async ({ page }) => {
    await login(page, profile('juridico'), mode);
    await page.goto('/painel');
    await settle(page);
    await page.getByTestId('menu-toggle').click();
    await page.waitForTimeout(400);
    await shot(page, `13-menu-recolhido-${theme}`);
    await page.getByTestId('menu-toggle').click(); // volta ao padrão (preferência salva no navegador)
  });

  for (const screen of SCREENS) {
    test(`${screen.file} (${theme})`, async ({ page }) => {
      await login(page, profile(screen.who), mode);
      if (screen.detail === 'approved') {
        await page.goto('/medidas');
        await settle(page);
        await page.getByRole('combobox', { name: 'Situação' }).click();
        await page.getByRole('option', { name: 'Aprovada' }).click();
        await settle(page);
        await page.locator('[data-testid="record-row"] a[href^="/medidas/"]').first().click();
      } else if (screen.detail) {
        await openDetail(page, DETAILS.find((d) => d.name === screen.detail)!);
      } else if (screen.path) {
        await page.goto(screen.path);
      }
      await settle(page);
      if (screen.prepare) {
        await screen.prepare(page);
        await settle(page);
      }
      await shot(page, `${screen.file}-${theme}`);
      if (screen.file === '02-painel') {
        await page.setViewportSize({ width: 390, height: 844 });
        await settle(page);
        await shot(page, `${screen.file}-${theme}-celular`);
      }
    });
  }
}

// Quadro "Apoio à decisão" (funcionário 50090007, com histórico) no detalhe do funcionário: largo (a página inteira,
// painel com a largura do conteúdo) e estreito (painel com 320 px, como no registro de medida), nos dois temas.
for (const theme of ['escuro', 'claro'] as const) {
  test(`25-apoio-a-decisao (${theme})`, async ({ page }) => {
    await login(page, profile('juridico'), theme === 'escuro' ? 'dark' : 'light');
    await page.goto('/employees');
    await settle(page);
    await page.getByRole('textbox', { name: 'Nome ou matrícula', exact: true }).fill('50090007');
    await page.getByRole('button', { name: 'Filtrar' }).click();
    await page.getByTestId('employee-row-50090007').getByRole('link', { name: 'Ver funcionário' }).click();
    await page.getByRole('tab', { name: 'Apoio à decisão' }).click();
    const panel = page.getByTestId('decision-support');
    await panel.getByTestId('support-stats').waitFor();
    await settle(page);
    await shot(page, `25-apoio-a-decisao-larga-${theme}`);

    await panel.evaluate((el) => {
      el.style.width = '320px';
    });
    await settle(page);
    await panel.screenshot({ path: path.join(OUT, `25-apoio-a-decisao-estreita-${theme}.png`) });
  });
}

// Login lado a lado com a imagem original do logo (conferência do logo oficial).
test('comparação do logo com o original', async ({ page, browser }) => {
  const login = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });
  await login.addInitScript(() => window.localStorage.setItem('sigh.theme', 'dark'));
  await login.goto('/login');
  await settle(login);
  const panel = await login.locator('aside[aria-label="Sobre o SIGH"]').screenshot();
  await login.close();
  const fs = await import('node:fs');
  const original = fs.readFileSync(REFERENCE_LOGO).toString('base64');
  await page.setViewportSize({ width: 1600, height: 900 });
  await page.setContent(`<html><body style="margin:0;background:#0b1324;color:#e8edf7;font-family:sans-serif;display:flex;gap:24px;padding:24px;align-items:flex-start">
    <figure style="margin:0;flex:1"><figcaption style="margin-bottom:8px">Login do SIGH (tema escuro)</figcaption>
      <img style="width:100%" src="data:image/png;base64,${panel.toString('base64')}"></figure>
    <figure style="margin:0;flex:1"><figcaption style="margin-bottom:8px">referencia-logo-original.png</figcaption>
      <img style="width:100%" src="data:image/png;base64,${original}"></figure></body></html>`);
  await page.screenshot({ path: path.join(OUT, '00-comparacao-logo.png'), fullPage: true });
});
