# SIGH - Sistema Inteligente de Gestão de Histórico Disciplinar

## Descrição do Projeto

O **SIGH (Sistema Inteligente de Gestão de Histórico Disciplinar)** é uma plataforma corporativa desenvolvida para gerenciar e acompanhar históricos disciplinares com alto nível de integridade, auditoria e inteligência operacional. 

Esta versão marca a **Fundação da Arquitetura**, preparando toda a infraestrutura backend e frontend com suporte a containers Docker, sem implementar regras de negócio ou formulários de produção nesta etapa inicial.

---

## Tecnologias Utilizadas

### Frontend
- **React 19**
- **TypeScript**
- **Vite**
- **Material UI (MUI v6)**
- **React Router v7**
- **Axios**
- **React Query (@tanstack/react-query)**
- **React Hook Form**
- **Zod & @hookform/resolvers**
- **Recharts**
- **DayJS**

### Backend (.NET 9)
- **ASP.NET Core Web API (.NET 9)**
- **Entity Framework Core 9** (SqlServer, Design, Tools)
- **FluentValidation**
- **AutoMapper**
- **JWT Authentication** (Somente dependências configuradas)
- **Swagger / OpenAPI** (Swashbuckle com suporte a JWT)
- **Serilog** (Console & Arquivos)

### Banco de Dados & Infraestrutura
- **SQL Server 2022**
- **Docker & Docker Compose**

---

## Estrutura do Projeto

```
SIGH/
├── frontend/
│   └── src/
│       ├── assets/
│       ├── components/
│       ├── contexts/
│       ├── hooks/
│       ├── layouts/
│       ├── pages/
│       ├── routes/
│       ├── services/
│       ├── styles/
│       ├── types/
│       └── utils/
├── backend/
│   ├── src/
│   │   ├── SIGH.Api/
│   │   ├── SIGH.Application/
│   │   ├── SIGH.Domain/
│   │   ├── SIGH.Infrastructure/
│   │   └── SIGH.Persistence/
│   └── tests/
│       ├── SIGH.UnitTests/
│       └── SIGH.IntegrationTests/
├── database/
│   ├── migrations/
│   └── scripts/
├── docs/
│   └── architecture/
└── scripts/
```

---

## Rodar na sua máquina (Windows)

Este passo a passo é para quem quer **ver o SIGH funcionando** no próprio computador, sem ser desenvolvedor.
Tudo roda em containers, com a mesma estrutura de produção (um servidor web que entrega as telas e encaminha
`/api` para a API), e com **dados fictícios de demonstração**: todos os nomes terminam com "TESTE" e uma
faixa laranja "AMBIENTE DE DEMONSTRAÇÃO" aparece no topo de todas as telas.

### 1. Instalar o Rancher Desktop
1. Baixe e instale o **Rancher Desktop** (gratuito e de código aberto): https://rancherdesktop.io
   — não usamos o Docker Desktop porque a licença dele é paga para empresas do porte da USGA.
2. Se o Windows pedir, ative a virtualização/WSL2: abra o **PowerShell como administrador**, rode
   `wsl --install` e reinicie o computador. (Se o computador não tiver a virtualização ligada, veja "Problemas comuns".)
3. Abra o Rancher Desktop. Na primeira tela, em **Container Engine**, escolha **dockerd (moby)**.
   O Kubernetes pode ficar desligado.
4. Em **Preferences → Virtual Machine**, deixe pelo menos **4 GB de memória** (o banco usa cerca de 2 GB).
5. Confira num PowerShell comum: `docker compose version` deve mostrar a versão.

### 2. Baixar o SIGH
1. Instale o **Git para Windows**: https://git-scm.com/download/win (pode aceitar as opções padrão).
2. No PowerShell:
   ```powershell
   cd $HOME\Documents
   git clone https://github.com/Bobjr02/SIGH.git
   cd SIGH
   ```

### 3. Subir o SIGH
```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass   # só se o Windows bloquear o script; vale só para esta janela
.\scripts\local-up.ps1
```
A primeira vez baixa as imagens e compila (alguns minutos). O script:
- cria o arquivo `.env.local` com senhas aleatórias e fortes, **só desta máquina** (ele está no `.gitignore`
  pela regra `.env.*` e nunca vai para o git);
- sobe banco, e-mail, API e web, espera tudo ficar saudável e cria os dados de demonstração;
- no final mostra o endereço e os usuários de demonstração (com o administrador `admin@demo.local`) e a senha deles.

O SIGH local só responde **neste computador** (http://localhost:8080 e http://localhost:8025): as portas são
publicadas só em 127.0.0.1, então outras máquinas da rede não conseguem abrir a demonstração.

As próximas vezes reaproveitam o `.env.local` e sobem em menos de um minuto.

### 4. Entrar e conferir cada perfil
Abra **http://localhost:8080** (Chrome ou Edge). A senha dos usuários abaixo é a que o script mostrou.

| Usuário | Empresa e perfil | O que deve aparecer |
|---|---|---|
| `auxiliar@demo.local` | USGA · RH – Registro | "Minhas medidas", com a rejeitada destacada; botão **Registrar medida** |
| `encarregado@demo.local` | USGA · RH – Aprovador | "Aguardando a sua aprovação" (2 medidas) e o contador em **Aprovações** no menu |
| `juridico@demo.local` | **USGA e Trapiche** · Jurídico | O seletor **Empresa** no topo (USGA, Trapiche, Todas); em **Todas**, as medidas das duas empresas com a coluna Empresa e nenhuma ação de escrita; **Auditoria** no menu |
| `gestor.industrial@demo.local` | USGA · Gestor da USGA131 | O **Painel**, as medidas e os funcionários só da Industrial (USGA131) |
| `gestor.agricola@demo.local` | USGA · Gestor da USGA137 e USGA141 | O **Painel**, as medidas e os funcionários só das gerências agrícolas |
| `preposto@demo.local` | USGA · RH – Registro + RH – Aprovador | A fila de aprovação e as próprias medidas (não aprova as que ele mesmo registrar) |
| `admin.usga@demo.local`, `auxiliar.usga@demo.local`, `encarregado.usga@demo.local`, `gestor.usga131@demo.local` | USGA · Administrador, RH – Registro, RH – Aprovador, Gestor da USGA131 | Os mesmos papéis acima, com o nome da empresa na faixa do topo |
| `admin.grupo@demo.local` | **USGA e Trapiche** · Administrador | O seletor **Empresa**; em **Todas**, **Usuários** com a coluna Empresa e as telas de importação só para consulta (lotes das duas empresas com a coluna Empresa e o aviso **"Selecione uma empresa"**, sem envio de arquivo) |
| `admin.trap@demo.local` | Trapiche · Administrador | Só os usuários da Trapiche; em **Usuários → Novo usuário** com o e-mail de alguém da USGA, a opção **Vincular este usuário à Trapiche** |
| `auxiliar.trap@demo.local`, `encarregado.trap@demo.local`, `gestor.trap220@demo.local` | Trapiche · RH – Registro, RH – Aprovador, Gestor da TRAP220 | As medidas e os funcionários fictícios da Trapiche (TRAP, TRAP180, TRAP220 e TRAP230); o gestor, só os da TRAP220 |
| `admin@demo.local` | USGA · Administrador (o primeiro, do seed) | Entra com a senha de demonstração: na demonstração (e só nela) a carga de dados usa, internamente, o link de definição de senha que o seed enviou. Fora da demonstração ninguém conhece a senha dele: ele a define pelo e-mail **"Acesso de administrador no SIGH"**. Vê **Auditoria de acesso** e, em **Administração**, Usuários, Gerências, Importar funcionários, Importar histórico e Motivos. **Nenhuma** tela de funcionários, medidas, painel ou relatórios |

Os administradores (`admin@`, `admin.usga@`, `admin.grupo@`, `admin.trap@`) só gerenciam **acessos**: não veem
funcionários, medidas, anexos, painel, relatórios, exportações, avisos nem a auditoria de medidas (a API responde 403).
Continuam importando funcionários e histórico.

Os dados de demonstração da **USGA** têm 43 funcionários fictícios (os 40 da carga do pacote de referência e mais 3 nas
chaves USGA, USGA010 e USGA161, acrescentados em memória por `SIGH.Demo/UsgaDemoSpreadsheet.cs`), o **histórico disciplinar fictício** importado da
planilha de penalidades (14 registros, com o selo "Histórico importado") e 8 medidas do SIGH em todos os estados
(aprovadas, uma suspensão, pendentes, uma rejeitada aguardando correção, uma cancelada e uma com carta em PDF
anexada). No funcionário 50090007, a aba **Apoio à decisão** mostra o histórico separado das medidas do SIGH.
A **Trapiche** tem 15 funcionários fictícios (6 na TRAP220, 6 na TRAP230, 2 na TRAP e 1 na TRAP180, nomes terminando
em "TESTE"), 5 registros de histórico e 5 medidas (aprovadas, uma suspensão, pendente, rejeitada e cancelada), todos de
planilhas **geradas por código** (`SIGH/backend/src/SIGH.Demo/TrapicheDemoSpreadsheets.cs`), sem nenhum arquivo
versionado. A exportação fictícia da Trapiche traz também 2 linhas de autônomos (`TRAPAUT`), que a importação ignora: a
pré-visualização mostra **"2 linhas de autônomos ignoradas"**. Tudo o que é de
demonstração fica no projeto `SIGH.Demo` (com o `DocumentFormat.OpenXml`, MIT), fora da API: o seeder só é registrado e
executado com `Seed:DemoData=true`, então em produção nada dele, nem o OpenXml, chega a ser carregado.
O tema escuro é o padrão; o botão de lua (no topo) troca para o claro. As capturas de todas as telas, nos dois
temas, estão em [`SIGH/docs/telas`](SIGH/docs/telas).

### 5. Ver os e-mails
Nada sai para a internet: todos os e-mails (conta criada, medida registrada, aprovada, rejeitada...) ficam
no **Mailpit**: http://localhost:8025

### 6. Parar, reiniciar e zerar
```powershell
.\scripts\local-down.ps1    # para; os dados ficam guardados
.\scripts\local-up.ps1      # sobe de novo, com os mesmos dados
.\scripts\local-reset.ps1   # APAGA os dados do SIGH local (pede para digitar APAGAR); o próximo local-up recria tudo
```
O `local-reset` apaga só os volumes deste SIGH local (projeto compose `sigh-local`); não mexe em mais nada.

### 7. Problemas comuns
- **"A porta 8080 (ou 8025) já está em uso"**: outro programa usa a porta. Feche-o, ou troque `SIGH_WEB_PORT`
  (ou `SIGH_MAILPIT_PORT`) no arquivo `.env.local` e rode o `local-up` de novo.
- **Fica lento, o banco não sobe ou cai**: falta memória. O SQL Server precisa de cerca de **2 GB livres**;
  aumente a memória em Rancher Desktop → Preferences → Virtual Machine (4 GB ou mais) e feche programas pesados.
- **Rancher Desktop não inicia / erro de WSL ou virtualização**: a virtualização está desligada. Ative
  "Intel VT-x" ou "AMD-V/SVM" na BIOS/UEFI do computador (procure o modelo + "ativar virtualização") e rode
  `wsl --install` como administrador.
- **"docker" não é reconhecido**: o Rancher Desktop não está aberto, ou o motor escolhido não é o dockerd (moby).
- **O script não roda ("execução de scripts foi desabilitada")**: use a linha `Set-ExecutionPolicy -Scope Process ...` acima.
- **Ver o que deu errado**: `docker compose -p sigh-local -f compose.app.yml logs api`.

> Para desenvolvedores: a stack é `compose.app.yml` (separado do `docker-compose.yml` de desenvolvimento, que
> continua igual para `dotnet run` + `npm run dev`). No Linux/macOS use `scripts/local-up.sh`. O teste de ponta a
> ponta contra a stack em containers é `npx playwright test -c playwright.local.config.ts` (em `SIGH/frontend`).
>
> `scripts/local-up-check.sh` roda o `local-up.sh` e confere o caminho inteiro: o log da API tem "Demo: dados de
> demonstração prontos" e não tem "Demo: falha", a saída lista o administrador com a senha de demonstração e o
> `admin@demo.local`, o `admin.usga@demo.local` e o `juridico@demo.local` entram. O CI roda o mesmo script em todo PR
> (workflow `SIGH Local-up`, check "Local-up (stack de demonstração)"), com a MESMA configuração do local-up. O
> `scripts/e2e-stack.sh --demo` também usa o administrador `admin@demo.local` com a senha de demonstração.

## Como Executar

### 1. Pré-requisitos
- **Node.js** 24
- **.NET 9 SDK**
- **Docker & Docker Compose**

Ou abra o repositório num **Codespace / devcontainer** (`.devcontainer/devcontainer.json`): ele já traz
.NET 9, Node 24, docker-in-docker e GitHub CLI, encaminha as portas 5000 (API), 3000 (front) e 8025
(Mailpit) e, no `postCreateCommand` (`.devcontainer/post-create.sh`), instala o Claude Code pelo
instalador nativo (`curl -fsSL https://claude.ai/install.sh | bash`, em `~/.local/bin`, que entra no
PATH), roda `dotnet tool restore` em `SIGH/backend` e `npm ci` em `SIGH/frontend`.

### 2. Subindo o Banco de Dados (SQL Server)
```bash
cp .env.example .env   # troque MSSQL_SA_PASSWORD (o .env não vai para o git)
docker compose up -d   # aguarde o status "healthy" em: docker compose ps
```
O container roda como o usuário `mssql` (não root), com o volume nomeado montado em `/var/opt/mssql`.
O mesmo `docker compose up -d` sobe o **Mailpit** (SMTP em `localhost:1025`, interface web em `http://localhost:8025`),
que captura os e-mails de desenvolvimento.

API em container (opcional): `docker compose --profile api up -d --build`. Ela roda sem root e grava as
evidências no volume nomeado `sigh-evidences` (`/var/lib/sigh/evidences`).

### 3. Executando o Backend (.NET 9)
Segredos **não** ficam nos `appsettings*.json`. Sem configuração válida a API não sobe e lista o que falta.

| Chave | Obrigatória | Observação |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | sim | — |
| `JwtOptions:SecretKey` | sim | pelo menos 32 bytes (UTF-8) |
| `JwtOptions:Issuer` / `JwtOptions:Audience` | sim | já definidos no `appsettings.json` |
| `Seed:CompanyAdmins:N:CompanyCode` / `Email` / `Name` | para criar o primeiro administrador de cada empresa | sem senha: recebe o link de definição por e-mail (veja "Primeiro administrador de cada empresa") |
| `Auth:AllowedEmailDomains:N` | não | domínios aceitos em contas novas; padrão `usga.com.br` |

Em desenvolvimento, use user-secrets:
```bash
cd SIGH/backend/src/SIGH.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SIGH_DB;User Id=sa;Password=<senha do .env>;TrustServerCertificate=True;"
dotnet user-secrets set "JwtOptions:SecretKey" "$(openssl rand -base64 48)"
dotnet user-secrets set "Seed:AdminEmail" "<seu e-mail>@usga.com.br"   # primeiro administrador da USGA
dotnet run   # o link de definição de senha chega ao Mailpit (http://localhost:8025)
```
Em CI/produção, use variáveis de ambiente (`ConnectionStrings__DefaultConnection`, `JwtOptions__SecretKey`, …; veja `.env.example`).

O Swagger estará acessível em: `http://localhost:5000/swagger` ou `https://localhost:5001/swagger`.

#### Troca de senha obrigatória
Contas com troca de senha pendente (hoje, só as de bancos antigos, criadas com senha pelo seed de antes) recebem um access token com a claim `pwd_change_required: "true"`.
Com ele, qualquer endpoint autenticado responde **403** (ProblemDetails com `"code": "PASSWORD_CHANGE_REQUIRED"`),
exceto `POST /api/v1/auth/change-password`, `POST /api/v1/auth/logout`, `POST /api/v1/auth/refresh` e `GET /api/v1/auth/me`.

Depois de `change-password`, todos os refresh tokens anteriores do usuário são revogados; a resposta traz um novo
`accessToken` já sem a claim e o novo refresh token vai no cookie. O access token antigo continua restrito até expirar.

#### Refresh token em cookie
O refresh token **nunca** aparece no corpo das respostas: `login`, `refresh` e `change-password` o gravam no cookie
`sigh_rt` (`HttpOnly; Secure; SameSite=Strict; Path=/api/v1/auth`, com a expiração do refresh token).
`POST /auth/refresh` lê o cookie e ignora o corpo; `POST /auth/logout` revoga o token e apaga o cookie.
`GET /auth/me` devolve o usuário com perfis e permissões efetivas lidas do banco.

**"Lembrar-me"** (campo opcional `rememberMe` no `POST /auth/login`):
- desmarcado (`false`, o padrão da tela): o cookie `sigh_rt` é gravado **sem** `Expires` — cookie de sessão, que o
  navegador apaga ao ser fechado. O refresh token continua expirando no servidor no prazo normal;
- marcado (`true`) ou omitido (clientes antigos): comportamento anterior, o cookie expira junto com o refresh token.

A escolha fica em `RefreshTokens.IsPersistent` e passa para o token novo a cada `refresh` (inclusive na janela de
tolerância entre abas) e na `change-password` (que herda a escolha do cookie da sessão atual). Tokens emitidos antes
desta mudança continuam persistentes (a migration `RefreshTokenRememberMe` cria a coluna com `true`).
Testes: `RememberMeTests` (integração, os dois casos e o campo omitido).

Origens de CORS: `Cors:AllowedOrigins` (lista). Em dev o front usa o proxy do Vite e não precisa de CORS.

#### Evidências (arquivos)
São os anexos das medidas (o `{id}` é o da medida). Os endereços ficaram em `/api/v1/disciplinary-cases`, que hoje só
tem estas rotas e a trilha de auditoria da medida: o processo em etapas que existia ali foi removido.
Fluxo em dois passos:
1. `POST /api/v1/disciplinary-cases/{id}/evidences` (JSON: tipo, título, descrição, data de coleta; exige
   `Disciplinary.Cases.AddEvidence`) cadastra a evidência;
2. `POST /api/v1/disciplinary-cases/{id}/evidences/{evidenceId}/file` (multipart, campo `file`; exige
   `Disciplinary.Cases.AddEvidence`) anexa o arquivo, **uma única vez**.

- Formatos: pdf, jpg/jpeg, png, webp, mp4, mp3, m4a, docx, xlsx, validados pela **assinatura** (magic bytes).
  O tipo gravado é o detectado; o SHA-256 é calculado no servidor.
- Tamanho máximo: `Storage:MaxUploadSizeBytes` (padrão 25 MB), aplicado também no Kestrel e no `FormOptions`.
- Arquivos em `Storage:Local:RootPath`, **fora** do diretório da aplicação (dev: `SIGH/backend/.data/evidences`, ignorado
  pelo git). Nome físico = GUID + extensão.
- Download: `GET .../evidences/{evidenceId}/file` (exige `Disciplinary.Records.View`; registrado na auditoria).
- Remoção: `DELETE .../evidences/{evidenceId}` com `{ "reason": "..." }` (lógica; exige `Disciplinary.Cases.RemoveEvidence`).
- Medidas canceladas não aceitam evidência, arquivo nem remoção (a aprovada ainda aceita a carta assinada).
- Antivírus: ainda não há (`IMalwareScanner` no-op é o ponto de extensão).

#### E-mail
Configuração em `Email` (`Enabled`, `From`, `FromName`, `SendDeadlineAlerts`, `Smtp:Host/Port/Username/Password/UseStartTls`)
e `App:PublicBaseUrl` (base dos links). A senha SMTP só via user-secrets ou variável de ambiente (`Email__Smtp__Password`).
Com `Email:Enabled=false` nada é enviado (aviso no startup). Os e-mails passam por uma outbox (tabela `EmailOutbox`),
enviada por um worker com até 5 tentativas; nenhuma requisição espera o SMTP.

Em desenvolvimento a API usa o Mailpit. Para ver os e-mails:
- local: `http://localhost:8025`;
- **Codespace**: aba *Ports* → porta **8025** → abrir no navegador. Para os links dos e-mails apontarem para o front do
  Codespace, defina a URL pública da porta 3000:
  `dotnet user-secrets --project SIGH/backend/src/SIGH.Api set "App:PublicBaseUrl" "https://<codespace>-3000.app.github.dev"`.

#### O administrador nunca conhece a senha
- **Criação de usuário sem senha** (`POST /api/v1/users`): não há campo de senha (um `initialPassword` enviado por um
  cliente antigo é ignorado). A conta nasce com uma senha aleatória que ninguém conhece e a pessoa recebe por e-mail um
  link de **uso único**, válido por **48 h** (`Auth:AccountSetupTokenHours`), para definir a própria senha. O token é
  guardado **só como hash** (SHA-256); o e-mail nunca contém senha.
- **Reenvio**: na tela do usuário, **Reenviar link de definição de senha** (`POST /api/v1/users/{id}/setup-link`,
  permissão `Users.Create`), só para quem ainda não definiu a senha. O link anterior deixa de valer. Quem já definiu a
  senha usa "Esqueci minha senha". Registrado na auditoria (`Security.AccountSetupLinkSent`).
- **Domínios**: contas novas só com e-mail `@usga.com.br` (`Auth:AllowedEmailDomains:0`, `:1`...; subdomínio não vale).
  A demonstração (`compose.app.yml`) aceita também os domínios fictícios dos testes (`demo.local`, `e2e.local`,
  `sigh.local`, `sigh.test`); os testes de integração, `sigh.test` e `demo.local`. Vincular à empresa uma
  conta que já existe não depende do domínio.
- `POST /api/v1/auth/forgot-password` sempre responde a mesma mensagem (sem revelar se o e-mail existe), com rate limit
  próprio. O link (`/reset-password?token=...`) é de uso único, guardado como hash e vale `Auth:PasswordResetTokenMinutes`
  (30 min). Depois do reset, todas as sessões e refresh tokens do usuário são revogados.

#### Primeiro administrador de cada empresa
Na publicação, `Seed:CompanyAdmins` (lista de `{ CompanyCode, Email, Name }`) é lida no startup, junto com o seed (`Database:ApplyMigrationsOnStartup`). Para cada empresa que
**não tiver nenhum Administrador vigente** (perfil vigente agora e conta ativa, aguardando o primeiro acesso ou
bloqueada), o SIGH cria a conta, se o e-mail ainda não existir, **só com o perfil Administrador naquela empresa** e envia
o link de definição de senha (e-mail "Acesso de administrador no SIGH - <empresa>"). Se a conta já existe (a mesma
pessoa em outra empresa), ela só recebe o perfil. Empresa que já tem administrador não muda. Cada concessão é registrada
na auditoria (`Security.CompanyAdminProvisioned`, origem "publicação"). E-mail fora dos domínios aceitos é recusado
(registrado no log; o startup não cai).

```json
"Seed": {
  "CompanyAdmins": [
    { "CompanyCode": "USGA", "Email": "ti.sigh@usga.com.br", "Name": "Administrador do Sistema" },
    { "CompanyCode": "TRAP", "Email": "ti.sigh@usga.com.br" }
  ]
}
```

As chaves antigas continuam valendo e usam o mesmo mecanismo: `Seed:AdminEmail` vira a entrada da USGA e
`Seed:Companies:<código>:AdminEmail` a da empresa. `Seed:AdminPassword` e `Seed:Companies:<código>:AdminPassword` são
ignoradas (aviso no log). Bancos existentes não mudam: a empresa já tem administrador. Testes: `AdministratorAccountsTests`.

#### Recuperação de administrador
Se uma empresa ficar sem administrador (ou ele perder o acesso), o TI concede o perfil **pela linha de comando no
servidor**, com a mesma configuração da API (connection string etc.):

```bash
dotnet SIGH.Api.dll admin-recover --company TRAP --email pessoa@usga.com.br [--name "Nome completo"]
# na stack em containers:
docker compose -p sigh-local -f compose.app.yml exec api dotnet SIGH.Api.dll admin-recover --company TRAP --email pessoa@usga.com.br
```

- Concede o perfil Administrador naquela empresa (mesmo que ela já tenha outro), cria a conta se o e-mail não existir,
  reativa a conta se estiver inativa e envia o link de definição de senha (48 h, uso único). O e-mail sai pela outbox,
  enviada pela API em execução.
- **Só existe na linha de comando**: não há endpoint (o teste `AdminRecover_HasNoHttpEndpoint` confere).
- Registrado na auditoria (`Security.AdministratorRecovered`, origem **"linha de comando"**, sem usuário).
- Se a empresa já tem outros administradores vigentes, cada um recebe o e-mail **"Novo administrador no SIGH -
  <empresa>"**, avisando que um administrador foi concedido pela linha de comando, a quem (nome e e-mail) e quando
  (horário de Brasília). O aviso não traz link nem senha.
- Saída: 0 (feito), 1 (uso incorreto), 2 (recusado: empresa inexistente ou e-mail fora dos domínios aceitos).
- **CPF técnico**: a conta criada pelo seed ou pelo `admin-recover` precisa de um CPF, mas não é de uma pessoa do RH.
  Ela recebe um CPF da faixa técnica `000000000` + 2 dígitos (`00000000000`, `00000000002`…`00000000099`), diferente
  para cada conta (índice único em `Users.Cpf`). Nenhum passa na validação de CPF real; a API devolve o CPF vazio nessas
  contas (lista e detalhe de usuários), a busca por CPF não os encontra e o cadastro manual de usuário recusa a faixa.
  Funcionários, relatórios e exportações não usam o CPF de usuário.

#### Alerta de administrador
Na tela **Usuários**, um alerta aparece quando a empresa ativa tem **um só Administrador vigente**, ou quando o acesso
do último termina em **menos de 15 dias** (`GET /api/v1/users/admin-status`). Continua valendo: ninguém altera os
próprios perfis, e o último Administrador ativo não pode ser retirado nem desativado.

#### Várias abas
O refresh é serializado entre abas (Web Locks + BroadcastChannel no front) e o backend tolera, por
`Auth:RefreshTokenReuseGraceSeconds` (30 s), um refresh token recém-rotacionado apresentado de novo, sem disparar a
detecção de reuso.

#### Multiempresa
O SIGH atende **duas empresas do grupo**: **USGA** (Usina Serra Grande S.A., prefixo de gerência `USGA`) e
**Trapiche** (prefixo `TRAP`). Cada empresa tem os próprios funcionários, gerências, medidas, histórico, motivos,
lotes de importação, avisos, auditoria e administradores. O e-mail (todos @usga.com.br) **não** identifica a empresa.

**Como cadastrar uma empresa** (não há tela para criar empresas nesta versão): `Seed:Companies:<código>` no
`appsettings.json` ou em variáveis de ambiente.

| Chave | Exemplo | Observação |
| --- | --- | --- |
| `Seed:Companies:<código>:Name` | `Trapiche` | nome de exibição; só vale na criação (depois é editável no banco) |
| `Seed:Companies:<código>:ManagementUnitPrefix` | `TRAP` | prefixo das Chaves Organização da empresa (`TRAP` e `TRAP220`) |
| `Seed:CompanyAdmins:N:CompanyCode` / `Email` / `Name` | `TRAP` / `admin.trap@usga.com.br` | primeiro administrador da empresa, sem senha (veja "Primeiro administrador de cada empresa") |

- O seed cria só o que falta: a USGA usa o Id da antiga empresa padrão (`00000000-…-0001`); a Trapiche, o Id
  `00000000-…-0002`. Nenhum nome jurídico é inventado: a Trapiche nasce como "Trapiche", com o nome editável.
- **Primeiro administrador**: por `Seed:CompanyAdmins`, com o link de definição de senha por e-mail (ninguém conhece a
  senha). Se o e-mail já existe (a mesma pessoa administra as duas), ela só recebe o perfil Administrador na empresa
  nova. Empresa que já tem administrador não muda.
- **Gerências (chaves organizacionais)**: a lista oficial do cliente, 20 chaves, fica no código
  (`SIGH.Application/Employees/Common/OfficialManagementUnits.cs`). O seed cria ou atualiza cada uma **por código**, na
  empresa do seu prefixo, ativa e com o nome oficial (o nome oficial substitui o do seed antigo e o nome provisório que a
  importação dava, o próprio código; um nome editado na tela **Gerências** é mantido e o log registra o nome oficial).
  Chave que está no banco e não está na lista é **desativada** se não tiver funcionários, medidas nem gestores
  vinculados; se tiver, continua ativa e o log registra um aviso com o código e as quantidades. Nada é apagado. A
  importação **não cria** gerências.

  | Empresa | Chave | Nome |
  |---|---|---|
  | USGA | `USGA` | Serra Grande Escritório |
  | USGA | `USGA010` | Superintendência |
  | USGA | `USGA131` | Gerência Industrial |
  | USGA | `USGA132` | Gerência de Manutenção |
  | USGA | `USGA133` | Gerência de Engenharia Civil |
  | USGA | `USGA134` | Gerência Automotiva |
  | USGA | `USGA135` | Gerência Administrativa |
  | USGA | `USGA136` | Gerência de Assistência Social |
  | USGA | `USGA137` | Gerência Agrícola |
  | USGA | `USGA138` | Gerência de Patrimônio |
  | USGA | `USGA141` | Gerência Agrícola Rural |
  | USGA | `USGA161` | Escritório Maceió |
  | Trapiche | `TRAP` | Trapiche Recife |
  | Trapiche | `TRAP180` | Diretoria |
  | Trapiche | `TRAP220` | Gerência Administrativa |
  | Trapiche | `TRAP230` | Gerência Industrial |
  | Trapiche | `TRAP240` | Gerência Automotiva |
  | Trapiche | `TRAP250` | Gerência de Relação do Trabalho |
  | Trapiche | `TRAP260` | Gerência Agrícola |
  | Trapiche | `TRAP300` | Administração Usina |

  **Formato** (`SIGH.Domain/Employees/ManagementUnitCodes.cs`, e `src/utils/managementUnits.ts` no front): só dois, em
  maiúsculas e sem espaços — o prefixo da empresa sozinho (`USGA`, `TRAP`) ou o prefixo seguido de exatamente 3 dígitos
  (`USGA010`, `TRAP180`). `TRAP12`, `TRAP1234`, `USGATRAP`, `TRAP 230` e `trap230` não valem. Nas telas, a chave sem
  sufixo vem primeiro e depois os números em ordem (USGA, USGA010, USGA131…; TRAP, TRAP180…TRAP300).
- **Migration `MultiCompany`**: tudo o que existia (perfis, usuários, motivos, lotes, estado do histórico, auditoria)
  vai para a USGA; a Trapiche é criada e recebe uma **cópia dos motivos ativos** da USGA. Índices únicos passam a ser
  por empresa (matrícula, CPF, código de gerência, código de motivo, chave do histórico; perfil por usuário + perfil +
  empresa). O teste `MultiCompanyMigrationTests` migra um banco "só USGA" com dados e confere que nada se perde.

**Regras de acesso** (todas aplicadas no servidor):
- **Perfis por empresa**: Administrador, RH – Registro, RH – Aprovador e Gestor valem só na empresa em que foram
  atribuídos; o Jurídico é atribuído em cada empresa que a pessoa deve ver. A validade (`ValidFrom`/`ValidUntil`) é por
  atribuição. As regras de sempre valem dentro de cada empresa: quem registra não aprova, o administrador não registra
  nem aprova, ninguém altera os próprios perfis, **um administrador ativo por empresa**, o Gestor exige uma gerência
  **daquela** empresa.
- **Isolamento**: fora do alcance do usuário a resposta é **404** (nunca 403) e as listas não trazem o registro, em
  todas as telas, exportações CSV, avisos, e-mails e auditoria. Toda permissão é avaliada na **empresa do recurso**
  (a do funcionário, da medida, do lote...), cruzada com os perfis vigentes do usuário nela.
- **Empresa ativa**: quem tem perfil em uma empresa só trabalha nela; quem tem em duas ou mais vê no topo o seletor
  **Empresa: USGA | Trapiche | Todas** (a escolha fica no navegador; sem escolha lembrada, a tela começa na empresa do primeiro perfil vigente e a mostra no
  seletor e na faixa do topo). O front manda a escolha no cabeçalho `X-SIGH-Company` (código da empresa ou `TODAS`), e o
  servidor **sempre** valida: empresa sem perfil vigente é 404 (`COMPANY_NOT_FOUND`) — nunca 401, que a tela entenderia
  como sessão expirada. O servidor **nunca escolhe empresa por conta própria**: sem o cabeçalho, só quem tem uma única
  empresa é atendido; com duas ou mais, a resposta é 400 (`COMPANY_REQUIRED`).
- **"Todas" é só leitura**: listas (medidas, funcionários, usuários, lotes de importação), detalhes, relatórios, painel,
  CSV, avisos e auditoria das empresas do usuário, com a coluna (ou etiqueta) **Empresa**. Os avisos no modo "Todas" são
  os de todas as empresas da requisição (listar, contar e marcar como lidos). O que só existe por empresa — a situação da
  importação de histórico — responde 400 (`COMPANY_REQUIRED`) e a tela mostra **"Selecione uma empresa"**; as telas de
  importação abrem só para consulta dos lotes. Qualquer escrita (registrar, aprovar, rejeitar, corrigir, cancelar, anexar, importar, administrar)
  exige uma empresa específica e a permissão nela: no modo "Todas" a API responde 400 (`COMPANY_REQUIRED`).
- **Administrador por empresa**: vê os usuários que têm (ou tiveram) perfil na empresa dele ou que foram criados nela;
  atribui e retira só perfis da empresa dele. Ao criar um usuário com e-mail que já existe em outra empresa, a API
  responde 409 (`USER_EXISTS_IN_ANOTHER_COMPANY`) e a tela oferece **"Vincular este usuário à <empresa>"**
  (`POST /api/v1/users/link`): os perfis são dados nesta empresa, sem criar outra conta e sem mostrar os perfis da outra.
  Desativar ou desbloquear a **conta** (todas as empresas) só é permitido se a pessoa não tiver perfil vigente em outra
  empresa (mais exatamente: se o administrador tiver a permissão em todas as empresas em que ela tem perfil vigente);
  senão ele retira os perfis da empresa dele e a pessoa perde o acesso só a ela.
- **Importações** (funcionários e histórico): sempre para a empresa ativa ("Importando para: Trapiche"); o lote grava
  a empresa. Linha com Chave Organização (ou GERÊNCIA, no histórico) de outra empresa é rejeitada com "gerência de outra
  empresa — confira se o arquivo é desta empresa"; com mais da metade das linhas assim, a pré-visualização mostra o
  alerta **"Este arquivo parece ser de outra empresa"** e a confirmação é recusada. Chave com o prefixo da empresa,
  mas fora do formato, fora da lista oficial ou inativa, é erro da linha, com a mensagem dizendo qual dos três. No
  histórico, a GERÊNCIA é comparada com a chave e o nome das gerências ativas da empresa (com ou sem o "Gerência"/"Gerência
  de" do nome oficial, e os nomes antigos das planilhas, como "AGRÍCOLA URBANO" = USGA137); nome desconhecido gera aviso e
  usa a gerência atual do funcionário. O encerramento da importação de histórico é por empresa.
- **Autônomos** não fazem parte do SIGH: as linhas com Chave Organização de `Import:IgnoredManagementUnitCodes` (padrão
  `["TRAPAUT"]`) são ignoradas na importação de funcionários — não entram, não contam como erro nem para o alerta de
  outra empresa — e aparecem só no contador **"N linhas de autônomos ignoradas"** da pré-visualização.
- **Funcionários**: matrícula única por empresa e regra de CPF dentro de cada empresa — a mesma pessoa pode existir nas
  duas, com cadastros e históricos separados.
- **Avisos e e-mails** vão só para quem tem o perfil na empresa da medida, e o e-mail cita o nome da empresa (nunca o
  nome nem o CPF do funcionário). **Auditoria**: cada registro grava a empresa; o jurídico vê só as empresas em que tem
  `Audit.View` (eventos sem empresa, como login, só com escopo total em todas); o administrador vê só a **auditoria de
  acesso** (`Audit.ViewAccess`) das empresas dele.

**Desenho técnico**: as permissões **não** vão mais no token. A cada requisição o `CompanyContext` lê do banco os
perfis vigentes do usuário por empresa (uma consulta, memorizada na requisição), valida o `X-SIGH-Company` e o
`PermissionHandler` exige a permissão na empresa ativa (no modo "Todas", em alguma empresa, e as leituras ficam só nas
empresas em que ela existe). O `AccessScope` vira "empresas com escopo total + gerências vigentes das demais", e os
serviços de escrita conferem a empresa do recurso (`EnsureCanWriteAsync`). O `SecurityStamp` continua derrubando o
token quando os perfis mudam em **qualquer** empresa. `GET /auth/me` devolve `companies` (código, nome, perfis,
permissões e gerências de cada empresa). Toda rota tem `[CompanyRoute(Read|Write|Personal|NotApplicable)]`:
`RouteCompanyCoverageTests` falha se uma rota nova não tiver classificação ou caso de isolamento em
`CompanyIsolationTests` (leitura: usuário só da USGA não vê a Trapiche, com controle positivo; escrita: usuário com
todas as permissões na USGA tenta agir sobre um recurso da Trapiche e recebe 404, sem alterar nada).

#### Importação de funcionários (exportação do SAP)
Fluxo em duas etapas (permissão `Employees.Import`):
1. `POST /api/v1/employees/import/preview` (multipart, campo `file`, .xlsx): *dry-run*. Nada é gravado em funcionários.
   Cria um **lote** (`EmployeeImportBatches`) com o SHA-256 do arquivo, a impressão digital do plano calculado e a validade
   (`Import:PreviewValidityMinutes`, 30 min), e devolve o resumo: novos, alterados (campo, valor antigo e novo; CPF mascarado),
   a desligar (ausentes do arquivo), reativados, sem mudança, erros e avisos.
2. `POST /api/v1/employees/import/{batchId}/confirm` (multipart: `file` + `confirmMassTermination`): o arquivo **não é guardado**,
   então o mesmo arquivo é reenviado. O servidor confere o hash, a validade e se o plano recalculado é idêntico ao pré-visualizado
   (se a base mudou no meio do caminho, 409) e aplica tudo numa transação. Se os desligamentos por ausência passarem de
   `Import:MaxTerminationPercent` (10%) dos ativos, exige `confirmMassTermination=true` (422 sem ele).
3. `GET /api/v1/employees/import/batches`: histórico (contagens e erros; sem CPF nem colunas sensíveis).

Regras: matrícula nova cria; existente com dados diferentes atualiza (a auditoria registra os campos); status de desligado no
arquivo desliga; matrícula ativa ausente do arquivo é desligada com a data da importação (**nunca apagada**); desligada que volta
ativa é reativada. Importar o mesmo arquivo de novo não altera nada. Linhas com erro são rejeitadas (identificadas por linha e
matrícula, nunca pelo CPF) e **não** contam como ausentes. CPF de outra matrícula desligada é aviso de possível readmissão.
CPF repetido no arquivo em linhas não desligadas: se uma delas é a matrícula que já tem esse CPF no banco, ela é mantida e as
outras são rejeitadas; se nenhuma é dona, todas são rejeitadas.

Leitura: só as colunas da lista fechada em `HrImportColumns` (Application/Employees/Import), conferida contra a tabela
"Colunas que o SIGH importa" do `SIGH/docs/referencias/LEIAME.md` e contra os arquivos fictícios do pacote: `Matrícula`,
`Nome`, `CPF`, `Status`, `Grupo_Emp`, `Cargo`, `Descr.Cargo`, `Uni.Org`, `Descr.Unid.Org.`, `Data admissão`, `Data demissão`,
`Descrição Turma` e `Chave Organização`. As demais (inclusive `Turma`, que é só o código, e as duas `Estado`) nunca são lidas,
gravadas, logadas nem citadas em mensagens. Cabeçalhos são comparados sem acento, maiúsculas, espaços ou pontuação.
Coluna obrigatória ausente bloqueia o arquivo com o nome dela; coluna opcional ausente (`Grupo_Emp`, `Descrição Turma`,
`Data demissão`) gera um aviso no topo da pré-visualização ("o campo X ficará vazio para todos").

Os arquivos fictícios do pacote (`SIGH/docs/referencias/importacao-funcionarios`) também estão em
`SIGH/backend/tests/SIGH.IntegrationTests/Fixtures/Referencias`, onde o teste `LeiameReferenceImportTests` confere a tabela
de resultados esperados do LEIAME linha a linha. Desempenho: `EmployeeImportPerformanceTests` importa 6.000 linhas x 72 colunas e
exige pré-visualização, confirmação e segunda pré-visualização abaixo de 15 s cada; roda **sozinho**, numa coleção xUnit
sem paralelismo (executada depois das outras), para medir a importação e não a disputa com os outros testes.

#### Funcionários e apoio à decisão
- `/employees`: lista com busca por nome ou matrícula e filtros (situação, grupo, gerência, setor); CPF sempre mascarado
  (`***.982.247-**`). `/employees/:id`: dados com CPF completo, histórico disciplinar e o quadro de apoio à decisão.
- `GET /api/v1/employees/{id}/decision-support` (`Employees.View` + `Disciplinary.Reports.ViewEmployeeHistory`): medidas
  aplicadas por tipo e por motivo, advertências, suspensões e dias de suspensão (dias corridos, contando início e fim), última
  medida e medidas nos últimos 6 e 12 meses. Só informativo. O cálculo soma todas as `IEmployeeMeasureSource` (hoje, as
  medidas do SIGH; o histórico importado entra como outra fonte).

#### Medidas disciplinares (fluxo do RH)
O SIGH só registra e aprova medidas: o processo em etapas foi removido. O fluxo é: o auxiliar de escritório **registra** a medida já decidida e
o encarregado do RH **aprova** ou **rejeita**. A API (`/api/v1/disciplinary-records`) é uma fachada sobre o domínio
existente: cada operação executa, numa única transação, as etapas reais do `DisciplinaryCase` (criar, abrir, vincular
o acusado, ocorrências, investigação, decisão submetida; na aprovação: aprovar, criar e aplicar a medida e concluir).
- Tipos aceitos: advertência verbal, advertência escrita, suspensão (início e fim; os dias contam os dois extremos)
  e demissão por justa causa. `TerminationRecommendation`, `Guidance` e `Other` não aparecem no registro.
- Quem registra (ou corrige) nunca aprova a mesma medida; rejeição exige motivo e devolve a medida ao registrante,
  que corrige (`PUT`) e reenvia, ou cancela com motivo.
- Funcionário desligado não recebe medida; suspensão sobreposta a outra pendente/aprovada é bloqueada; mesmo
  funcionário + tipo + data de ocorrência pendente/aprovada devolve `409 POSSIBLE_DUPLICATE` até ser confirmada.
- **Justa causa não altera o status do funcionário**: o SAP é a fonte da verdade e a próxima importação marca o
  desligamento.
- Anexos (carta assinada, escaneada ou fotografada) usam as evidências: com a medida pendente ou aprovada, nunca cancelada.
- Avisos no sistema e por e-mail (`Records:NotifyByEmail`, padrão `true`); pendências há mais de
  `Records:PendingApprovalAlertDays` (padrão 3) dias geram um aviso por dia para os aprovadores.
- O processo em etapas foi removido (endpoints, casos de uso, validadores, permissões, hooks e tipos do front). Das
  permissões `Disciplinary.Cases.*` só restam `AddEvidence` e `RemoveEvidence`, que os anexos usam (o código ficou com
  o prefixo antigo para não migrar os vínculos gravados). O seed desativa as 13 que saíram e as retira de qualquer
  perfil em bancos existentes, com um log por perfil. As tabelas do domínio continuam: a medida é um `DisciplinaryCase`.

#### Perfis (fixos no seed) e validade
| Permissão | Administrador | RH – Registro | RH – Aprovador | Jurídico | Gestor |
|---|:-:|:-:|:-:|:-:|:-:|
| Users.View / Create / ChangeStatus / Unlock / ManageRoles | ✔ | | | | |
| ManagementUnits.Manage | ✔ | | | | |
| Disciplinary.InfractionTypes.* (motivos) | ✔ | | | | |
| Audit.ViewAccess (auditoria de acesso) | ✔ | | | | |
| Employees.Import | ✔ | | | | |
| Disciplinary.History.Import | ✔ | | | | |
| Employees.View | | ✔ | ✔ | ✔ | ✔ |
| Disciplinary.Records.View | | ✔ | ✔ | ✔ | ✔ (só as gerências dele) |
| Disciplinary.Records.ViewAll (escopo total) | | ✔ | ✔ | ✔ | |
| Disciplinary.Records.Register | | ✔ | | | |
| Disciplinary.Records.Approve | | | ✔ | | |
| Disciplinary.Cases.AddEvidence | | ✔ | ✔ | | |
| Disciplinary.Cases.RemoveEvidence | | | ✔ | | |
| Disciplinary.Reports.* (4: painel, relatório, histórico, exportação) | | ✔ | ✔ | ✔ | ✔ |
| Notifications.View / Read | | ✔ | ✔ | | |
| Audit.View (trilha completa) | | | | ✔ | |

Os perfis valem por empresa (a mesma matriz na USGA e na Trapiche). O **Administrador só gerencia acessos**: usuários,
perfis e gerências de usuários, gerências, motivos e a auditoria de acesso, e continua importando funcionários e
histórico (decisão do cliente). Ele não lê funcionários, medidas, anexos, relatórios, painel, exportações, avisos nem a
auditoria de medidas: toda rota que exige outra permissão responde **403** (`AdministratorWithoutDataTests`, uma linha
por rota, lida dos controllers). O seed retira as permissões que sobram em bancos existentes. Os outros quatro perfis
não mudaram (teste de unidade com a lista de antes).

As permissões de cada perfil ficam em `SystemRoles` e o seed as sincroniza a cada inicialização (o que sobra é
retirado logicamente); não há tela para editá-las. Perfis e gerências de um usuário têm validade opcional
(`ValidFrom` inclusivo, `ValidUntil` exclusivo; na tela, "até" é o último dia): só vínculos vigentes contam.
Ninguém altera os próprios perfis, gerências ou status; o último Administrador ativo não pode ser retirado nem
desativado; o perfil Gestor exige pelo menos uma gerência. Toda atribuição/retirada é auditada
(`Security.RoleAssigned/RoleRevoked/ManagementUnitAssigned/ManagementUnitRevoked`).

#### Escopo por gerência (no servidor)
`IAccessScope`: escopo total com `Disciplinary.Records.ViewAll`; senão, as gerências vigentes do usuário. Aplicado
em funcionários, medidas, relatórios, dashboard, CSV, download de evidências, notificações e trilha de
auditoria. Fora do escopo: listas sem o registro e detalhe `404` (nunca `403`). Uma medida é visível se o funcionário
pertence **hoje** a uma gerência do escopo (o histórico acompanha a pessoa); a gerência da época fica em
`DisciplinaryCaseEmployee.ManagementUnitIdAtTime`. `RouteScopeCoverageTests` falha se surgir uma rota GET sem
classificação, e `ScopeEnforcementTests` testa cada rota com escopo (gestor da USGA132 × funcionário da USGA131).

#### Perda de acesso imediata
O access token carrega o `SecurityStamp` do usuário e o próximo início/fim de vigência de perfil ou gerência.
`SecurityStampMiddleware` responde `401` (`SESSION_REVOKED` ou `ACCESS_CHANGED`) se o stamp mudou (desativação,
bloqueio, troca/redefinição de senha, perfis, gerências), se o usuário está inativo ou se o instante passou. O cache
do stamp dura no máximo 30 s (`Auth:SecurityStampCacheSeconds`). A desativação também revoga os refresh tokens; o
refresh é negado para usuário inativo. O front renova o token e recarrega as permissões.

#### Auditoria
Toda alteração de medidas (e subentidades), evidências, funcionários, usuários, perfis, permissões e tipos de infração
gera um registro em `AuditLogs` (campos alterados com valor antigo/novo, usuário, data UTC, IP, correlation id). Eventos de
segurança (login, falha, bloqueio, troca/redefinição de senha, logout, reuso de token, mudança de perfis/permissões,
download de evidência) são gravados explicitamente. Senhas, hashes de token, segredos, caminho do storage, CPF e conteúdo
de arquivo nunca são gravados (`AuditPolicy`). A trilha só recebe inserções. Consulta: `GET /api/v1/audit-logs`
(permissão `Audit.View`) e `GET /api/v1/disciplinary-cases/{id}/audit-trail` (a linha do tempo de uma medida).
**Auditoria de acesso** (`Audit.ViewAccess`, do Administrador): `GET /api/v1/audit-logs/access` e
`GET /api/v1/audit-logs/access/users`. Só contas, perfis, gerências de usuários, gerências, motivos e eventos de
segurança (login, senha, bloqueio, link de definição de senha, primeiro administrador, recuperação pelo TI), das empresas
em que ele tem a permissão; eventos sem empresa (login) entram se forem de uma pessoa ligada a essas empresas. Nada de
funcionário, medida, anexo (nem o download) ou importação, e sem a busca por medida ou matrícula. Na tela, "Auditoria de
acesso".
Na tela, a busca é por número da medida (`reference=MED-…`, traz a medida e as subentidades) ou matrícula
(`reference=50090006`), e o usuário é escolhido pelo nome (`GET /api/v1/audit-logs/users?search=`). Campos e valores
aparecem em português (datas em dd/MM/aaaa HH:mm de Maceió, Sim/Não, "(oculto)" para `[redacted]`, "—" para vazio);
os IDs técnicos ficam em "Detalhes técnicos".

#### Português na tela
Todo valor de enum que chega ao front está em `SIGH/frontend/src/i18n/enum-values.json`, gerado a partir do backend
por `EnumValuesFrontendSyncTests` (para regenerar: `UPDATE_ENUM_VALUES=1 dotnet test tests/SIGH.UnitTests --filter
EnumValuesFrontendSyncTests`). Os rótulos ficam em `src/i18n/labels.ts`; `enumLabels.test.ts` falha se algum valor não
tiver rótulo. Números, percentuais e datas usam `src/utils/formatters.ts` (1.248; 12,5%; dd/MM/aaaa).
As mensagens padrão do ASP.NET (ProblemDetails, binding, JSON) e do FluentValidation saem em português.

#### Relatórios e painel
- `GET /api/v1/disciplinary-records/stats`: distribuição por situação e por tipo (mesmos filtros da lista);
- `GET /api/v1/disciplinary-records/export`: CSV (UTF-8 com BOM, `;`) com cabeçalhos em português;
- `GET /api/v1/disciplinary-records/overview?period=Last30Days|Last90Days|Last12Months|CurrentYear`: indicadores do
  período comparados ao período anterior de mesmo tamanho, evolução mensal e atividades recentes.

Todos respeitam o escopo por gerência. Os endpoints antigos de `/api/v1/disciplinary-reports/*` (sem uso pela tela) foram
removidos, com a permissão `Disciplinary.Reports.ViewCases`, que só eles usavam (o seed a desativa em bancos antigos).

#### Testes
```bash
cd SIGH/backend
dotnet test tests/SIGH.UnitTests
dotnet test tests/SIGH.IntegrationTests   # requer Docker: sobe um SQL Server via Testcontainers
```

### 4. Executando o Frontend (React + Vite)
O frontend é um projeto independente em `SIGH/frontend` (o antigo scaffold do AI Studio na raiz foi removido).
```bash
cd SIGH/frontend
npm ci
npm run dev        # http://localhost:3000, com proxy de /api para a API em http://localhost:5000
```
Outros comandos: `npm run typecheck`, `npm test` (Vitest + Testing Library + msw), `npm run build`,
`npm run check:bundle` (falha se o chunk de entrada passar de 500 kB) e `npm run e2e` (Playwright; veja
`SIGH/frontend/e2e/README.md`).

**E2E contra a stack em contêineres** (o mesmo que o CI roda no workflow `SIGH E2E` a cada PR para a `main`):
```bash
scripts/e2e-stack.sh                       # sobe compose.app.yml + compose.e2e.yml, roda a suíte e desmonta tudo
scripts/e2e-stack.sh e2e/records.spec.ts   # só um spec (as dependências entre projetos do Playwright rodam antes)
```
Projeto `sigh-e2e`, portas 18080/18025, segredos aleatórios só na memória do script e nenhum volume: não interfere
na stack de demonstração (`sigh-local`) nem no `.env.local`.

`SIGH_API_TARGET=http://localhost:8080 npm run dev` usa a stack em contêineres como API (o nginx repassa `/api`).

**Telas com os dados de demonstração** (`SIGH/frontend/e2e-demo`): `scripts/e2e-stack.sh --demo` (stack em contêineres,
sem user-secrets; `compose.e2e-demo.yml` liga o seed de demonstração) ou `npx playwright test -c playwright.demo.config.ts`
(API com `dotnet run`). Os dois usam um banco descartável `SIGH_E2E_<data>`. Roda:
- `no-english.spec`: percorre todas as páginas do menu, os detalhes e as abas com cada perfil (administrador e os
  usuários de demonstração das duas empresas) e falha se achar um termo em inglês (os nomes de todos os enums e palavras como Pending,
  Loading, Save, Not found… e os textos padrão do MUI: Close, Rows per page, of, Open, Clear, Previous, Next, Go to page;
  palavra inteira, sem diferenciar maiúsculas). Confere o texto visível **e** os atributos acessíveis (`aria-label`,
  `title`, `alt`, `placeholder`), inclusive no alerta "Usuário criado", nos diálogos, na paginação e no Autocomplete.
  Os textos padrão dos componentes vêm da localização `ptBR` do MUI, aplicada no tema (`src/styles/theme.ts`).
  Roda nos temas escuro e claro (`E2E_THEME=dark` ou `E2E_THEME=light` restringe a um só);
- `accessibility.spec`: axe-core (WCAG 2.1 AA) nas telas principais, nos temas escuro e claro;
- `screenshots.spec`: com `SIGH_SCREENSHOTS=1`, grava as capturas em `SIGH/docs/telas/`
  (`SIGH_SCREENSHOTS=1 scripts/e2e-stack.sh --demo e2e-demo/screenshots.spec.ts`, sozinho).

No CI, o workflow `SIGH E2E Demo` (`.github/workflows/e2e-demo.yml`, check "E2E Demo (acessibilidade e nenhum termo em
inglês)") roda o `setup`, o `accessibility.spec` e o `no-english.spec` a cada PR para a `main`, no mesmo modelo do
`SIGH E2E`. As capturas não rodam no CI.

**Tema**: os tokens (cores, tipografia, raios, sombras) estão em `src/styles/tokens.ts` e viram variáveis CSS
(`--sigh-*`) usadas pelo tema do MUI e pelo Tailwind (`src/index.css`). Escuro é o padrão; o claro fica salvo no
navegador (`localStorage["sigh.theme"]`). Fonte Inter empacotada (`@fontsource-variable/inter`), sem CDN.

**Logo oficial**: `SIGH/docs/design/logo/` (ver `LOGO.md`). Os SVGs ficam em `src/assets/logo/` sem nenhuma alteração
(nem svgo) e são usados por `<SighLogo variant="horizontal|completo|simbolo" />` como `<img alt="SIGH">`: todos os
arquivos usam os mesmos ids internos nos degradês, que colidiriam se embutidos na mesma página, e assim não pesam no JS.
O horizontal e o completo trocam entre as versões para fundo escuro e claro conforme o tema. A cor de destaque do tema
(`primary`) é o azul do escudo, `#0062FE`. Ícones: `public/favicon.ico`, `sigh-32.png`, `sigh-180.png` e `sigh-512.png`
(no `manifest.webmanifest`).

O access token fica só em memória; ao recarregar a página a sessão é restaurada com `POST /auth/refresh` (cookie)
e `GET /auth/me`. As permissões do front (`src/auth/permissions.ts`) espelham `PermissionCodes.All` via
`src/auth/permission-codes.json`; um teste no backend e outro no front falham se as listas divergirem.

### Pouco espaço no Codespace
O Codespace tem 32 GB e as imagens do SQL Server e do SDK do .NET, o cache de build do Docker e os caches de pacotes
enchem o disco rápido. Para ver e liberar espaço:
```bash
df -h /workspaces
scripts/limpar-espaco.sh              # leve; a pesada só entra se o disco estiver cheio
scripts/limpar-espaco.sh --completo   # leve + pesada, sempre
```
O script mostra o espaço livre antes e depois e apaga **só o que se recria sozinho**, em duas etapas:

| Etapa | Quando | O que apaga |
| --- | --- | --- |
| Leve | sempre | cache de build do Docker, imagens órfãs, containers parados e bancos `SIGH_E2E_*` que sobraram |
| Pesada | com `--completo`, ou quando o espaço livre em `/workspaces` está abaixo de `LIMPEZA_LIMITE_GB` (padrão **6**) | caches do npm, do NuGet e dos navegadores do Playwright, e as pastas `bin/`/`obj/` |

**Nunca** apaga volumes Docker (o banco de dev e o da demonstração continuam lá), o `.env`/`.env.local` nem arquivos
versionados. Pode rodar quantas vezes quiser. Outro limite: `LIMPEZA_LIMITE_GB=10 scripts/limpar-espaco.sh`.

- O `.devcontainer` roda `scripts/limpar-espaco.sh --silencioso` a cada início do Codespace (`postStartCommand`):
  a leve sempre; a pesada só com menos de 6 GB livres. Para mudar o limite do início, defina `LIMPEZA_LIMITE_GB`
  nos secrets/variáveis do Codespace.
- `scripts/local-up` apaga o cache de build depois de compilar as imagens (`SIGH_KEEP_BUILD_CACHE=1` mantém).
- `scripts/e2e-stack.sh` remove no final os containers e as imagens `sigh-*:e2e` que criou.
- Depois de uma limpeza pesada, se for usar: `cd SIGH/backend && dotnet tool restore` (dotnet-ef) e
  `cd SIGH/frontend && npx playwright install chromium` (e2e).
- Ainda sem espaço? `docker system df -v` mostra o que ocupa mais. Volumes que você não usa mais só saem com
  `docker volume rm <nome>`, de propósito, um por um.

---

## Arquitetura e Boas Práticas

- **Clean Architecture & DDD Ready**: Separação rigorosa entre Domínio, Aplicação, Infraestrutura e Persistência.
- **SOLID & Clean Code**: Injeção de dependência modularizada, nomenclaturas claras em inglês e interfaces em português.
- **Resiliência e Observabilidade**: Logs estruturados via Serilog e monitoramento de saúde via Healthchecks.
