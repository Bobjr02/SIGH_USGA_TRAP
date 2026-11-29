namespace SIGH.Application.Common.Authorization;

/// <summary>
/// Definição de uma permissão do sistema, usada pelo seed e pela validação de consistência.
/// </summary>
public sealed record PermissionDefinition(string Code, string Name, string Description);

/// <summary>
/// Fonte única de verdade dos códigos de permissão do SIGH.
/// Todo [Permission("...")] dos controllers deve usar estas constantes, e o seed do banco
/// cadastra exatamente a lista <see cref="All"/>.
/// </summary>
public static class PermissionCodes
{
    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string ChangeStatus = "Users.ChangeStatus";
        public const string Unlock = "Users.Unlock";
        public const string ManageRoles = "Users.ManageRoles";
    }

    public static class ManagementUnits
    {
        public const string Manage = "ManagementUnits.Manage";
    }

    /// <summary>
    /// Fluxo do RH: registrar a medida já decidida e aprová-la ou rejeitá-la. É o único fluxo disciplinar:
    /// o processo em etapas (Disciplinary.Cases.*) foi removido, exceto as permissões de anexo
    /// (<see cref="DisciplinaryEvidences"/>).
    /// </summary>
    public static class DisciplinaryRecords
    {
        public const string View = "Disciplinary.Records.View";
        public const string ViewAll = "Disciplinary.Records.ViewAll";
        public const string Register = "Disciplinary.Records.Register";
        public const string Approve = "Disciplinary.Records.Approve";
    }

    public static class Employees
    {
        public const string View = "Employees.View";
        public const string Create = "Employees.Create";
        public const string Update = "Employees.Update";
        public const string ChangeOrganizationalAssignment = "Employees.ChangeOrganizationalAssignment";
        public const string ChangeSupervisor = "Employees.ChangeSupervisor";
        public const string ChangeStatus = "Employees.ChangeStatus";
        public const string Terminate = "Employees.Terminate";
        public const string Reactivate = "Employees.Reactivate";
        public const string LinkUser = "Employees.LinkUser";
        public const string UnlinkUser = "Employees.UnlinkUser";
        public const string Import = "Employees.Import";
    }

    /// <summary>
    /// Anexos das medidas (evidências). Os códigos mantêm o prefixo "Disciplinary.Cases." do processo em etapas, que foi
    /// removido: são os que já estão gravados nos bancos e nos perfis, e trocá-los obrigaria a migrar os vínculos.
    /// </summary>
    public static class DisciplinaryEvidences
    {
        public const string AddEvidence = "Disciplinary.Cases.AddEvidence";
        public const string RemoveEvidence = "Disciplinary.Cases.RemoveEvidence";
    }

    /// <summary>Importação do histórico disciplinar (planilha de penalidades), até o go-live.</summary>
    public static class DisciplinaryHistory
    {
        public const string Import = "Disciplinary.History.Import";
    }

    public static class InfractionTypes
    {
        public const string View = "Disciplinary.InfractionTypes.View";
        public const string Create = "Disciplinary.InfractionTypes.Create";
        public const string Update = "Disciplinary.InfractionTypes.Update";
        public const string Activate = "Disciplinary.InfractionTypes.Activate";
        public const string Deactivate = "Disciplinary.InfractionTypes.Deactivate";
    }

    public static class DisciplinaryReports
    {
        public const string ViewDashboard = "Disciplinary.Reports.ViewDashboard";
        public const string ViewMeasures = "Disciplinary.Reports.ViewMeasures";
        public const string ViewEmployeeHistory = "Disciplinary.Reports.ViewEmployeeHistory";
        public const string Export = "Disciplinary.Reports.Export";
    }

    public static class Audit
    {
        /// <summary>Trilha completa (inclui medidas e funcionários): Jurídico.</summary>
        public const string View = "Audit.View";

        /// <summary>Só os eventos de acesso e segurança (contas, perfis, gerências, motivos, logins): Administrador.</summary>
        public const string ViewAccess = "Audit.ViewAccess";
    }

    public static class Notifications
    {
        public const string View = "Notifications.View";
        public const string Read = "Notifications.Read";
        public const string Manage = "Notifications.Manage";
    }

    public static IReadOnlyList<PermissionDefinition> All { get; } = new List<PermissionDefinition>
    {
        // Usuários
        new(Users.View, "Visualizar usuários", "Consultar a lista e os detalhes de usuários."),
        new(Users.Create, "Criar usuários", "Cadastrar novos usuários no sistema."),
        new(Users.ChangeStatus, "Alterar status de usuários", "Ativar, inativar ou suspender usuários."),
        new(Users.Unlock, "Desbloquear usuários", "Desbloquear usuários bloqueados por tentativas de login."),
        new(Users.ManageRoles, "Atribuir perfis e gerências", "Atribuir e retirar perfis e gerências de outros usuários, com validade."),

        // Gerências
        new(ManagementUnits.Manage, "Editar gerências", "Editar os nomes das gerências (Chave Organização do SAP)."),

        // Medidas disciplinares (fluxo simplificado)
        new(DisciplinaryRecords.View, "Consultar medidas", "Consultar medidas disciplinares dentro do escopo de gerências do usuário."),
        new(DisciplinaryRecords.ViewAll, "Consultar todas as gerências", "Escopo total: dados de funcionários e medidas de todas as gerências."),
        new(DisciplinaryRecords.Register, "Registrar medidas", "Registrar medidas já decididas, corrigir e cancelar as rejeitadas e anexar documentos."),
        new(DisciplinaryRecords.Approve, "Aprovar medidas", "Aprovar ou rejeitar medidas registradas por outra pessoa."),

        // Funcionários
        new(Employees.View, "Visualizar funcionários", "Consultar a lista e os detalhes de funcionários."),
        new(Employees.Create, "Cadastrar funcionários", "Cadastrar novos funcionários."),
        new(Employees.Update, "Atualizar funcionários", "Atualizar os dados cadastrais de funcionários."),
        new(Employees.ChangeOrganizationalAssignment, "Alterar lotação de funcionários", "Alterar unidade, departamento e cargo de funcionários."),
        new(Employees.ChangeSupervisor, "Alterar supervisor de funcionários", "Definir ou alterar o supervisor imediato de funcionários."),
        new(Employees.ChangeStatus, "Alterar status de funcionários", "Alterar a situação funcional de funcionários."),
        new(Employees.Terminate, "Desligar funcionários", "Registrar o desligamento de funcionários."),
        new(Employees.Reactivate, "Reativar funcionários", "Reativar funcionários desligados ou inativos."),
        new(Employees.LinkUser, "Vincular usuário a funcionário", "Vincular uma conta de usuário a um funcionário."),
        new(Employees.UnlinkUser, "Desvincular usuário de funcionário", "Remover o vínculo entre usuário e funcionário."),
        new(Employees.Import, "Importar funcionários", "Importar a base de funcionários exportada do SAP (pré-visualizar e confirmar)."),

        // Anexos das medidas (evidências)
        new(DisciplinaryEvidences.AddEvidence, "Anexar evidências", "Anexar evidências a processos disciplinares."),
        new(DisciplinaryEvidences.RemoveEvidence, "Remover evidências", "Remover logicamente evidências de processos disciplinares, informando o motivo."),

        // Histórico disciplinar
        new(DisciplinaryHistory.Import, "Importar histórico disciplinar", "Importar a planilha de penalidades anterior ao SIGH e encerrar essa importação."),

        // Tipos de infração
        new(InfractionTypes.View, "Visualizar tipos de infração", "Consultar o catálogo de tipos de infração."),
        new(InfractionTypes.Create, "Criar tipos de infração", "Cadastrar novos tipos de infração."),
        new(InfractionTypes.Update, "Atualizar tipos de infração", "Atualizar tipos de infração existentes."),
        new(InfractionTypes.Activate, "Ativar tipos de infração", "Ativar tipos de infração."),
        new(InfractionTypes.Deactivate, "Inativar tipos de infração", "Inativar tipos de infração."),

        // Relatórios disciplinares
        new(DisciplinaryReports.ViewDashboard, "Visualizar painel disciplinar", "Consultar os indicadores do painel disciplinar."),
        new(DisciplinaryReports.ViewMeasures, "Visualizar relatório de medidas", "Consultar o relatório de medidas disciplinares."),
        new(DisciplinaryReports.ViewEmployeeHistory, "Visualizar histórico disciplinar", "Consultar o histórico disciplinar de funcionários."),
        new(DisciplinaryReports.Export, "Exportar relatórios disciplinares", "Exportar relatórios disciplinares em CSV."),

        // Notificações
        new(Notifications.View, "Visualizar notificações", "Consultar as próprias notificações."),
        new(Notifications.Read, "Marcar notificações como lidas", "Marcar as próprias notificações como lidas."),
        new(Notifications.Manage, "Gerenciar notificações", "Executar rotinas administrativas de notificações."),

        // Auditoria
        new(Audit.View, "Consultar auditoria", "Consultar a trilha de auditoria do sistema."),
        new(Audit.ViewAccess, "Consultar auditoria de acesso", "Consultar só os eventos de acesso e segurança: contas, perfis, gerências, motivos, logins e senhas (sem dados de funcionários nem de medidas)."),
    };
}
