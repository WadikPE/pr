using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VisaCenter.Models;

namespace VisaCenter.Services
{
    public sealed class LeadBoardService
    {
        private readonly string _connectionString;

        public LeadBoardService()
        {
            var settings = ConfigurationManager.ConnectionStrings["VisaCenterDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("В App.config не найдена строка подключения VisaCenterDb.");
            }

            _connectionString = settings.ConnectionString;
        }

        public IList<Manager> GetManagers()
        {
            const string sql = @"
SELECT ManagerId, FullName, Email, RoleName, IsActive
FROM dbo.Managers
WHERE IsActive = 1
ORDER BY FullName;";

            var result = new List<Manager>();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(new Manager
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        RoleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        IsActive = reader.GetBoolean(4)
                    });
                }
            }

            return result;
        }

        public IList<Manager> GetAllManagers()
        {
            const string sql = @"
SELECT ManagerId, FullName, Email, RoleName, IsActive
FROM dbo.Managers
ORDER BY IsActive DESC, FullName;";

            var result = new List<Manager>();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(new Manager
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        RoleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        IsActive = reader.GetBoolean(4)
                    });
                }
            }

            return result;
        }

        public Manager GetManagerByActor(string actor)
        {
            if (string.IsNullOrWhiteSpace(actor))
            {
                return null;
            }

            const string sql = @"
SELECT TOP (1) ManagerId, FullName, Email, RoleName
FROM dbo.Managers
WHERE IsActive = 1
  AND (Email = @Actor OR FullName = @Actor)
ORDER BY ManagerId;";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Actor", actor.Trim());
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Manager
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        RoleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                    };
                }
            }
        }

        public IList<string> GetLeadSources()
        {
            return GetLookupValues("dbo.LeadSources", "SourceName");
        }

        public IList<string> GetVisaTypes()
        {
            return GetLookupValues("dbo.VisaTypes", "VisaTypeName");
        }

        public DataTable GetClientsTable(LeadQuery query)
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("ФИО");
            table.Columns.Add("Телефон");
            table.Columns.Add("Источник");
            table.Columns.Add("Виза");
            table.Columns.Add("Страна");
            table.Columns.Add("Этап");
            table.Columns.Add("Менеджер");
            table.Columns.Add("Создан", typeof(DateTime));
            table.Columns.Add("Обновлен", typeof(DateTime));

            foreach (var lead in GetLeads(query))
            {
                table.Rows.Add(
                    lead.Id,
                    lead.FullName,
                    lead.PhoneNumber,
                    lead.LeadSource,
                    lead.VisaType,
                    lead.Country,
                    GetStageTitle(lead.Stage),
                    lead.ManagerName,
                    lead.CreatedAt,
                    lead.UpdatedAt);
            }

            return table;
        }

        public DataTable GetDocumentsTable(int? managerId)
        {
            const string sql = @"
SELECT
    a.LeadAttachmentId AS [ID],
    a.FileName AS [Файл],
    a.FilePath AS [Путь],
    l.FullName AS [Клиент],
    l.PhoneNumber AS [Телефон],
    ISNULL(m.FullName, N'Не указан') AS [Загрузил],
    a.UploadedAt AS [Дата загрузки]
FROM dbo.LeadAttachments a
INNER JOIN dbo.Leads l ON l.LeadId = a.LeadId
LEFT JOIN dbo.Managers m ON m.ManagerId = a.UploadedByManagerId
WHERE (@ManagerId IS NULL OR l.ManagerId = @ManagerId)
ORDER BY a.UploadedAt DESC;";

            return FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(managerId)));
        }

        public DataTable GetStageReportTable(int? managerId)
        {
            const string sql = @"
SELECT
    s.StageName AS [Этап],
    COUNT(l.LeadId) AS [Количество],
    CAST(
        CASE
            WHEN SUM(COUNT(l.LeadId)) OVER() = 0 THEN 0
            ELSE COUNT(l.LeadId) * 100.0 / SUM(COUNT(l.LeadId)) OVER()
        END AS decimal(5,2)
    ) AS [Доля, %]
FROM dbo.LeadStages s
LEFT JOIN dbo.Leads l ON l.LeadStageId = s.LeadStageId
    AND (@ManagerId IS NULL OR l.ManagerId = @ManagerId)
GROUP BY s.StageName, s.SortOrder
ORDER BY s.SortOrder;";

            return FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(managerId)));
        }

        public DataTable GetManagerReportTable(int? managerId, bool isAdmin)
        {
            const string sql = @"
SELECT
    m.FullName AS [Менеджер],
    COUNT(l.LeadId) AS [Всего лидов],
    SUM(CASE WHEN l.LeadStageId = 6 THEN 1 ELSE 0 END) AS [Успешных],
    SUM(CASE WHEN l.LeadStageId = 7 THEN 1 ELSE 0 END) AS [Неуспешных],
    SUM(CASE WHEN l.LeadStageId IN (2,3,4,5) THEN 1 ELSE 0 END) AS [В работе]
FROM dbo.Managers m
LEFT JOIN dbo.Leads l ON l.ManagerId = m.ManagerId
WHERE m.IsActive = 1
  AND (@ManagerId IS NULL OR m.ManagerId = @ManagerId)
GROUP BY m.FullName
ORDER BY [Всего лидов] DESC, m.FullName;";

            return FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(isAdmin ? null : managerId)));
        }

        public DataTable GetSourceReportTable(int? managerId)
        {
            const string sql = @"
SELECT
    src.SourceName AS [Источник],
    COUNT(l.LeadId) AS [Лидов],
    SUM(CASE WHEN l.LeadStageId = 6 THEN 1 ELSE 0 END) AS [Успешных],
    CAST(
        CASE
            WHEN COUNT(l.LeadId) = 0 THEN 0
            ELSE SUM(CASE WHEN l.LeadStageId = 6 THEN 1 ELSE 0 END) * 100.0 / COUNT(l.LeadId)
        END AS decimal(5,2)
    ) AS [Конверсия, %]
FROM dbo.LeadSources src
LEFT JOIN dbo.Leads l ON l.LeadSourceId = src.LeadSourceId
    AND (@ManagerId IS NULL OR l.ManagerId = @ManagerId)
GROUP BY src.SourceName
ORDER BY [Лидов] DESC, src.SourceName;";

            return FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(managerId)));
        }

        public DataTable GetUpcomingTasksTable(int? managerId)
        {
            const string sql = @"
SELECT TOP (20)
    t.Title AS [Задача],
    l.FullName AS [Клиент],
    ISNULL(m.FullName, N'Не назначено') AS [Ответственный],
    t.DueAt AS [Срок],
    CASE WHEN t.IsCompleted = 1 THEN N'Выполнено' ELSE N'Открыто' END AS [Статус]
FROM dbo.LeadTasks t
INNER JOIN dbo.Leads l ON l.LeadId = t.LeadId
LEFT JOIN dbo.Managers m ON m.ManagerId = t.AssignedManagerId
WHERE (@ManagerId IS NULL OR l.ManagerId = @ManagerId)
ORDER BY t.IsCompleted, t.DueAt;";

            return FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(managerId)));
        }

        public DataTable GetRecentActivityTable(int? managerId)
        {
            const string sql = @"
SELECT TOP (20)
    a.CreatedAt AS [Дата],
    l.FullName AS [Клиент],
    a.ActionType AS [Тип],
    a.Description AS [Описание],
    ISNULL(m.FullName, N'Система') AS [Автор]
FROM dbo.ActivityLog a
INNER JOIN dbo.Leads l ON l.LeadId = a.LeadId
LEFT JOIN dbo.Managers m ON m.ManagerId = a.ManagerId
WHERE (@ManagerId IS NULL OR l.ManagerId = @ManagerId)
ORDER BY a.CreatedAt DESC;";

            var table = FillDataTable(sql, new SqlParameter("@ManagerId", ToDbValue(managerId)));
            if (table.Columns.Contains("Описание"))
            {
                foreach (DataRow row in table.Rows)
                {
                    row["Описание"] = SanitizeActivityDescription(Convert.ToString(row["Тип"]), Convert.ToString(row["Описание"]));
                }
            }

            return table;
        }

        public IList<Lead> GetLeads(LeadQuery query)
        {
            var sql = new StringBuilder(@"
SELECT
    l.LeadId,
    l.FullName,
    l.PhoneNumber,
    src.SourceName,
    ISNULL(vt.VisaTypeName, N'') AS VisaTypeName,
    ISNULL(c.CountryName, N'') AS CountryName,
    l.Notes,
    l.LeadStageId,
    ISNULL(l.ManagerId, 0) AS ManagerId,
    ISNULL(m.FullName, N'') AS ManagerName,
    l.CreatedAt,
    l.UpdatedAt
FROM dbo.Leads l
INNER JOIN dbo.LeadSources src ON src.LeadSourceId = l.LeadSourceId
LEFT JOIN dbo.VisaTypes vt ON vt.VisaTypeId = l.VisaTypeId
LEFT JOIN dbo.Countries c ON c.CountryId = l.CountryId
LEFT JOIN dbo.Managers m ON m.ManagerId = l.ManagerId
WHERE 1 = 1");

            var parameters = new List<SqlParameter>();

            if (query != null)
            {
                if (!string.IsNullOrWhiteSpace(query.SearchText))
                {
                    sql.Append(" AND (l.FullName LIKE @Search OR l.PhoneNumber LIKE @Search)");
                    parameters.Add(new SqlParameter("@Search", "%" + query.SearchText.Trim() + "%"));
                }

                if (!string.IsNullOrWhiteSpace(query.Source))
                {
                    sql.Append(" AND src.SourceName = @Source");
                    parameters.Add(new SqlParameter("@Source", query.Source));
                }

                if (!string.IsNullOrWhiteSpace(query.VisaType))
                {
                    sql.Append(" AND vt.VisaTypeName = @VisaType");
                    parameters.Add(new SqlParameter("@VisaType", query.VisaType));
                }

                if (query.ManagerId.HasValue)
                {
                    sql.Append(" AND l.ManagerId = @ManagerId");
                    parameters.Add(new SqlParameter("@ManagerId", query.ManagerId.Value));
                }
                else if (!string.IsNullOrWhiteSpace(query.ManagerName))
                {
                    sql.Append(" AND m.FullName = @ManagerName");
                    parameters.Add(new SqlParameter("@ManagerName", query.ManagerName));
                }
            }

            sql.Append(" ORDER BY l.CreatedAt ASC;");

            var leads = new List<Lead>();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql.ToString(), connection))
            {
                command.Parameters.AddRange(parameters.ToArray());
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        leads.Add(MapLead(reader));
                    }
                }
            }

            return leads;
        }

        public Lead AddLead(Lead lead, string actor)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                var sourceId = EnsureLookupValue(connection, transaction, "dbo.LeadSources", "LeadSourceId", "SourceName", lead.LeadSource);
                var visaTypeId = EnsureNullableLookupValue(connection, transaction, "dbo.VisaTypes", "VisaTypeId", "VisaTypeName", lead.VisaType);
                var countryId = EnsureNullableLookupValue(connection, transaction, "dbo.Countries", "CountryId", "CountryName", lead.Country);

                const string insertSql = @"
INSERT INTO dbo.Leads
(
    FullName,
    PhoneNumber,
    LeadSourceId,
    VisaTypeId,
    CountryId,
    LeadStageId,
    ManagerId,
    Notes
)
OUTPUT INSERTED.LeadId
VALUES
(
    @FullName,
    @PhoneNumber,
    @LeadSourceId,
    @VisaTypeId,
    @CountryId,
    @LeadStageId,
    @ManagerId,
    @Notes
);";

                int leadId;
                using (var command = new SqlCommand(insertSql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@FullName", lead.FullName);
                    command.Parameters.AddWithValue("@PhoneNumber", lead.PhoneNumber);
                    command.Parameters.AddWithValue("@LeadSourceId", sourceId);
                    command.Parameters.AddWithValue("@VisaTypeId", ToDbValue(visaTypeId));
                    command.Parameters.AddWithValue("@CountryId", ToDbValue(countryId));
                    command.Parameters.AddWithValue("@LeadStageId", (int)LeadStage.Unsorted);
                    command.Parameters.AddWithValue("@ManagerId", ToDbValue(lead.ManagerId > 0 ? (int?)lead.ManagerId : null));
                    command.Parameters.AddWithValue("@Notes", ToDbValue(lead.Notes));
                    leadId = Convert.ToInt32(command.ExecuteScalar());
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "CREATE", "Лид создан через форму добавления.");
                transaction.Commit();
                return GetLead(leadId);
            }
        }

        public void UpdateLead(Lead lead, string actor)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                var sourceId = EnsureLookupValue(connection, transaction, "dbo.LeadSources", "LeadSourceId", "SourceName", lead.LeadSource);
                var visaTypeId = EnsureNullableLookupValue(connection, transaction, "dbo.VisaTypes", "VisaTypeId", "VisaTypeName", lead.VisaType);
                var countryId = EnsureNullableLookupValue(connection, transaction, "dbo.Countries", "CountryId", "CountryName", lead.Country);

                const string updateSql = @"
UPDATE dbo.Leads
SET
    FullName = @FullName,
    PhoneNumber = @PhoneNumber,
    LeadSourceId = @LeadSourceId,
    VisaTypeId = @VisaTypeId,
    CountryId = @CountryId,
    ManagerId = @ManagerId,
    Notes = @Notes,
    UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(updateSql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadId", lead.Id);
                    command.Parameters.AddWithValue("@FullName", lead.FullName);
                    command.Parameters.AddWithValue("@PhoneNumber", lead.PhoneNumber);
                    command.Parameters.AddWithValue("@LeadSourceId", sourceId);
                    command.Parameters.AddWithValue("@VisaTypeId", ToDbValue(visaTypeId));
                    command.Parameters.AddWithValue("@CountryId", ToDbValue(countryId));
                    command.Parameters.AddWithValue("@ManagerId", ToDbValue(lead.ManagerId > 0 ? (int?)lead.ManagerId : null));
                    command.Parameters.AddWithValue("@Notes", ToDbValue(lead.Notes));
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, lead.Id, ResolveManagerId(connection, transaction, actor), "UPDATE", "Обновлены данные клиента.");
                transaction.Commit();
            }
        }

        public void MoveLead(int leadId, LeadStage newStage, string actor)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string sql = @"
UPDATE dbo.Leads
SET LeadStageId = @LeadStageId,
    UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    command.Parameters.AddWithValue("@LeadStageId", (int)newStage);
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "MOVE", "Лид переведен в этап: " + GetStageTitle(newStage));
                transaction.Commit();
            }
        }

        public void AddComment(int leadId, string actor, string commentText)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string sql = @"
INSERT INTO dbo.LeadComments (LeadId, AuthorManagerId, CommentText)
VALUES (@LeadId, @AuthorManagerId, @CommentText);

UPDATE dbo.Leads
SET UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    command.Parameters.AddWithValue("@AuthorManagerId", ToDbValue(ResolveManagerId(connection, transaction, actor)));
                    command.Parameters.AddWithValue("@CommentText", commentText);
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "COMMENT", "Добавлен комментарий.");
                transaction.Commit();
            }
        }

        public void AddTask(int leadId, string actor, string title, DateTime dueAt)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string sql = @"
INSERT INTO dbo.LeadTasks (LeadId, Title, AssignedManagerId, DueAt)
VALUES (@LeadId, @Title, @AssignedManagerId, @DueAt);

UPDATE dbo.Leads
SET UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    command.Parameters.AddWithValue("@Title", title);
                    command.Parameters.AddWithValue("@AssignedManagerId", ToDbValue(ResolveManagerId(connection, transaction, actor)));
                    command.Parameters.AddWithValue("@DueAt", dueAt);
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "TASK", "Создана задача: " + title);
                transaction.Commit();
            }
        }

        public void CompleteTask(int leadTaskId, string actor)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string taskSql = @"
SELECT LeadId, Title
FROM dbo.LeadTasks
WHERE LeadTaskId = @LeadTaskId;";

                int leadId;
                string title;

                using (var command = new SqlCommand(taskSql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadTaskId", leadTaskId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Задача не найдена.");
                        }

                        leadId = reader.GetInt32(0);
                        title = reader.GetString(1);
                    }
                }

                const string sql = @"
UPDATE dbo.LeadTasks
SET IsCompleted = 1
WHERE LeadTaskId = @LeadTaskId;

UPDATE dbo.Leads
SET UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadTaskId", leadTaskId);
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "TASK_DONE", "Задача выполнена: " + title);
                transaction.Commit();
            }
        }

        public void AddAttachment(int leadId, string actor, string fileName, string path)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string sql = @"
INSERT INTO dbo.LeadAttachments (LeadId, FileName, FilePath, UploadedByManagerId)
VALUES (@LeadId, @FileName, @FilePath, @UploadedByManagerId);

UPDATE dbo.Leads
SET UpdatedAt = SYSDATETIME()
WHERE LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    command.Parameters.AddWithValue("@FileName", fileName);
                    command.Parameters.AddWithValue("@FilePath", path);
                    command.Parameters.AddWithValue("@UploadedByManagerId", ToDbValue(ResolveManagerId(connection, transaction, actor)));
                    command.ExecuteNonQuery();
                }

                InsertActivity(connection, transaction, leadId, ResolveManagerId(connection, transaction, actor), "FILE", "Прикреплен файл: " + fileName);
                transaction.Commit();
            }
        }

        public Lead GetLead(int leadId)
        {
            using (var connection = OpenConnection())
            {
                Lead lead;
                const string sql = @"
SELECT
    l.LeadId,
    l.FullName,
    l.PhoneNumber,
    src.SourceName,
    ISNULL(vt.VisaTypeName, N'') AS VisaTypeName,
    ISNULL(c.CountryName, N'') AS CountryName,
    l.Notes,
    l.LeadStageId,
    ISNULL(l.ManagerId, 0) AS ManagerId,
    ISNULL(m.FullName, N'') AS ManagerName,
    l.CreatedAt,
    l.UpdatedAt
FROM dbo.Leads l
INNER JOIN dbo.LeadSources src ON src.LeadSourceId = l.LeadSourceId
LEFT JOIN dbo.VisaTypes vt ON vt.VisaTypeId = l.VisaTypeId
LEFT JOIN dbo.Countries c ON c.CountryId = l.CountryId
LEFT JOIN dbo.Managers m ON m.ManagerId = l.ManagerId
WHERE l.LeadId = @LeadId;";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@LeadId", leadId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Лид не найден.");
                        }

                        lead = MapLead(reader);
                    }
                }

                lead.Comments = GetComments(connection, leadId);
                lead.Tasks = GetTasks(connection, leadId);
                lead.Attachments = GetAttachments(connection, leadId);
                lead.ActivityLog = GetActivityLog(connection, leadId);
                return lead;
            }
        }

        public IDictionary<LeadStage, int> GetSummary(int? managerId)
        {
            var result = Enum.GetValues(typeof(LeadStage))
                .Cast<LeadStage>()
                .ToDictionary(stage => stage, stage => 0);

            const string sql = @"
SELECT LeadStageId, COUNT(*) AS LeadCount
FROM dbo.Leads
WHERE (@ManagerId IS NULL OR ManagerId = @ManagerId)
GROUP BY LeadStageId;";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ManagerId", ToDbValue(managerId));
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var stage = (LeadStage)reader.GetInt32(0);
                        result[stage] = reader.GetInt32(1);
                    }
                }
            }

            return result;
        }

        public string GetStageTitle(LeadStage stage)
        {
            switch (stage)
            {
                case LeadStage.Unsorted:
                    return "\u041d\u0435\u0440\u0430\u0437\u043e\u0431\u0440\u0430\u043d\u043d\u043e\u0435";
                case LeadStage.FirstContact:
                    return "\u041f\u0435\u0440\u0432\u044b\u0439 \u043a\u043e\u043d\u0442\u0430\u043a\u0442";
                case LeadStage.Consultation:
                    return "\u041a\u043e\u043d\u0441\u0443\u043b\u044c\u0442\u0430\u0446\u0438\u044f";
                case LeadStage.Documents:
                    return "\u0421\u0431\u043e\u0440 \u0434\u043e\u043a\u0443\u043c\u0435\u043d\u0442\u043e\u0432";
                case LeadStage.Submission:
                    return "\u041f\u043e\u0434\u0430\u0447\u0430 \u0437\u0430\u044f\u0432\u043a\u0438";
                case LeadStage.Won:
                    return "\u0423\u0441\u043f\u0435\u0448\u043d\u0430\u044f \u0441\u0434\u0435\u043b\u043a\u0430";
                case LeadStage.Lost:
                    return "\u041d\u0435\u0443\u0441\u043f\u0435\u0448\u043d\u0430\u044f \u0441\u0434\u0435\u043b\u043a\u0430";
                default:
                    return stage.ToString();
            }
        }

        private List<string> GetLookupValues(string tableName, string nameColumn)
        {
            var result = new List<string>();
            var sql = string.Format("SELECT {0} FROM {1} ORDER BY {0};", nameColumn, tableName);

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(reader.GetString(0));
                }
            }

            return result;
        }

        private SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private DataTable FillDataTable(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                adapter.Fill(table);
            }

            return table;
        }

        private static Lead MapLead(SqlDataReader reader)
        {
            return new Lead
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                PhoneNumber = reader.GetString(2),
                LeadSource = reader.GetString(3),
                VisaType = reader.GetString(4),
                Country = reader.GetString(5),
                Notes = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                Stage = (LeadStage)reader.GetInt32(7),
                ManagerId = reader.GetInt32(8),
                ManagerName = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10),
                UpdatedAt = reader.GetDateTime(11)
            };
        }

        private List<LeadComment> GetComments(SqlConnection connection, int leadId)
        {
            const string sql = @"
SELECT
    c.LeadCommentId,
    c.LeadId,
    ISNULL(m.FullName, N'\u0421\u0438\u0441\u0442\u0435\u043c\u0430') AS AuthorName,
    c.CommentText,
    c.CreatedAt
FROM dbo.LeadComments c
LEFT JOIN dbo.Managers m ON m.ManagerId = c.AuthorManagerId
WHERE c.LeadId = @LeadId
ORDER BY c.CreatedAt DESC;";

            var result = new List<LeadComment>();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@LeadId", leadId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new LeadComment
                        {
                            Id = reader.GetInt32(0),
                            LeadId = reader.GetInt32(1),
                            AuthorName = reader.GetString(2),
                            CommentText = reader.GetString(3),
                            CreatedAt = reader.GetDateTime(4)
                        });
                    }
                }
            }

            return result;
        }

        private List<LeadTask> GetTasks(SqlConnection connection, int leadId)
        {
            const string sql = @"
SELECT
    t.LeadTaskId,
    t.LeadId,
    t.Title,
    t.DueAt,
    t.IsCompleted,
    ISNULL(m.FullName, N'\u041d\u0435 \u043d\u0430\u0437\u043d\u0430\u0447\u0435\u043d') AS AssignedTo
FROM dbo.LeadTasks t
LEFT JOIN dbo.Managers m ON m.ManagerId = t.AssignedManagerId
WHERE t.LeadId = @LeadId
ORDER BY t.DueAt;";

            var result = new List<LeadTask>();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@LeadId", leadId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new LeadTask
                        {
                            Id = reader.GetInt32(0),
                            LeadId = reader.GetInt32(1),
                            Title = reader.GetString(2),
                            DueAt = reader.GetDateTime(3),
                            IsCompleted = reader.GetBoolean(4),
                            AssignedTo = reader.GetString(5)
                        });
                    }
                }
            }

            return result;
        }

        private List<LeadAttachment> GetAttachments(SqlConnection connection, int leadId)
        {
            const string sql = @"
SELECT LeadAttachmentId, LeadId, FileName, FilePath
FROM dbo.LeadAttachments
WHERE LeadId = @LeadId
ORDER BY UploadedAt DESC;";

            var result = new List<LeadAttachment>();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@LeadId", leadId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new LeadAttachment
                        {
                            Id = reader.GetInt32(0),
                            LeadId = reader.GetInt32(1),
                            FileName = reader.GetString(2),
                            FilePath = reader.GetString(3)
                        });
                    }
                }
            }

            return result;
        }

        private List<ActivityLogEntry> GetActivityLog(SqlConnection connection, int leadId)
        {
            const string sql = @"
SELECT
    a.ActivityLogId,
    a.LeadId,
    a.ActionType,
    a.Description,
    ISNULL(m.FullName, N'\u0421\u0438\u0441\u0442\u0435\u043c\u0430') AS CreatedBy,
    a.CreatedAt
FROM dbo.ActivityLog a
LEFT JOIN dbo.Managers m ON m.ManagerId = a.ManagerId
WHERE a.LeadId = @LeadId
ORDER BY a.CreatedAt DESC;";

            var result = new List<ActivityLogEntry>();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@LeadId", leadId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new ActivityLogEntry
                        {
                            Id = reader.GetInt32(0),
                            LeadId = reader.GetInt32(1),
                            ActionType = reader.GetString(2),
                            Description = SanitizeActivityDescription(reader.GetString(2), reader.GetString(3)),
                            CreatedBy = reader.GetString(4),
                            CreatedAt = reader.GetDateTime(5)
                        });
                    }
                }
            }

            return result;
        }

        private int EnsureLookupValue(SqlConnection connection, SqlTransaction transaction, string tableName, string idColumn, string nameColumn, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException("Значение справочника не может быть пустым.");
            }

            return EnsureLookupCore(connection, transaction, tableName, idColumn, nameColumn, value.Trim());
        }

        private int? EnsureNullableLookupValue(SqlConnection connection, SqlTransaction transaction, string tableName, string idColumn, string nameColumn, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return EnsureLookupCore(connection, transaction, tableName, idColumn, nameColumn, value.Trim());
        }

        private int EnsureLookupCore(SqlConnection connection, SqlTransaction transaction, string tableName, string idColumn, string nameColumn, string value)
        {
            var selectSql = string.Format("SELECT {0} FROM {1} WHERE {2} = @Value;", idColumn, tableName, nameColumn);
            using (var select = new SqlCommand(selectSql, connection, transaction))
            {
                select.Parameters.AddWithValue("@Value", value);
                var existing = select.ExecuteScalar();
                if (existing != null)
                {
                    return Convert.ToInt32(existing);
                }
            }

            var insertSql = string.Format("INSERT INTO {0} ({1}) OUTPUT INSERTED.{2} VALUES (@Value);", tableName, nameColumn, idColumn);
            using (var insert = new SqlCommand(insertSql, connection, transaction))
            {
                insert.Parameters.AddWithValue("@Value", value);
                return Convert.ToInt32(insert.ExecuteScalar());
            }
        }

        private int? ResolveManagerId(SqlConnection connection, SqlTransaction transaction, string actor)
        {
            if (string.IsNullOrWhiteSpace(actor))
            {
                return null;
            }

            const string sql = @"
SELECT TOP (1) ManagerId
FROM dbo.Managers
WHERE Email = @Actor OR FullName = @Actor
ORDER BY ManagerId;";

            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@Actor", actor.Trim());
                var value = command.ExecuteScalar();
                if (value == null)
                {
                    return null;
                }

                return Convert.ToInt32(value);
            }
        }

        private void InsertActivity(SqlConnection connection, SqlTransaction transaction, int leadId, int? managerId, string actionType, string description)
        {
            const string sql = @"
INSERT INTO dbo.ActivityLog (LeadId, ManagerId, ActionType, Description)
VALUES (@LeadId, @ManagerId, @ActionType, @Description);";

            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@LeadId", leadId);
                command.Parameters.AddWithValue("@ManagerId", ToDbValue(managerId));
                command.Parameters.AddWithValue("@ActionType", actionType);
                command.Parameters.AddWithValue("@Description", description);
                command.ExecuteNonQuery();
            }
        }

        public Manager AddManager(string fullName, string email, string password, string roleName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidOperationException("Укажите ФИО менеджера.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException("Укажите email менеджера.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Укажите пароль менеджера.");
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new InvalidOperationException("Укажите роль менеджера.");
            }

            const string sql = @"
INSERT INTO dbo.Managers (FullName, Email, PasswordHash, RoleName, IsActive)
OUTPUT INSERTED.ManagerId
VALUES (@FullName, @Email, @PasswordHash, @RoleName, 1);";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@FullName", fullName.Trim());
                command.Parameters.AddWithValue("@Email", email.Trim());
                command.Parameters.AddWithValue("@PasswordHash", password.Trim());
                command.Parameters.AddWithValue("@RoleName", roleName.Trim());

                try
                {
                    var managerId = Convert.ToInt32(command.ExecuteScalar());
                    return new Manager
                    {
                        Id = managerId,
                        FullName = fullName.Trim(),
                        Email = email.Trim(),
                        RoleName = roleName.Trim()
                    };
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    throw new InvalidOperationException("Менеджер с таким email уже существует.");
                }
            }
        }

        public void UpdateManager(int managerId, string fullName, string email, string roleName)
        {
            if (managerId <= 0)
            {
                throw new InvalidOperationException("Не выбран менеджер для редактирования.");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidOperationException("Укажите ФИО менеджера.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException("Укажите email менеджера.");
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new InvalidOperationException("Укажите роль менеджера.");
            }

            const string sql = @"
UPDATE dbo.Managers
SET FullName = @FullName,
    Email = @Email,
    RoleName = @RoleName
WHERE ManagerId = @ManagerId;";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ManagerId", managerId);
                command.Parameters.AddWithValue("@FullName", fullName.Trim());
                command.Parameters.AddWithValue("@Email", email.Trim());
                command.Parameters.AddWithValue("@RoleName", roleName.Trim());

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    throw new InvalidOperationException("Менеджер с таким email уже существует.");
                }
            }
        }

        public void ChangeManagerPassword(int managerId, string newPassword)
        {
            if (managerId <= 0)
            {
                throw new InvalidOperationException("Не выбран менеджер.");
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new InvalidOperationException("Введите новый пароль.");
            }

            const string sql = @"
UPDATE dbo.Managers
SET PasswordHash = @PasswordHash
WHERE ManagerId = @ManagerId;";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ManagerId", managerId);
                command.Parameters.AddWithValue("@PasswordHash", newPassword.Trim());
                command.ExecuteNonQuery();
            }
        }

        public void SetManagerActive(int managerId, bool isActive)
        {
            if (managerId <= 0)
            {
                throw new InvalidOperationException("Не выбран менеджер.");
            }

            const string sql = @"
UPDATE dbo.Managers
SET IsActive = @IsActive
WHERE ManagerId = @ManagerId;";

            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ManagerId", managerId);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.ExecuteNonQuery();
            }
        }

        private static string NormalizePossiblyBrokenText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            if (value.IndexOf("Р", StringComparison.Ordinal) < 0 &&
                value.IndexOf("С", StringComparison.Ordinal) < 0)
            {
                return value;
            }

            try
            {
                var bytes = Encoding.GetEncoding(1251).GetBytes(value);
                var restored = Encoding.UTF8.GetString(bytes);
                return string.IsNullOrWhiteSpace(restored) ? value : restored;
            }
            catch
            {
                return value;
            }
        }

        private static string SanitizeActivityDescription(string actionType, string description)
        {
            var normalized = NormalizePossiblyBrokenText(description);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                return GetDefaultActivityDescription(actionType);
            }

            if (ContainsBrokenMarkers(normalized))
            {
                return GetDefaultActivityDescription(actionType, normalized);
            }

            return normalized;
        }

        private static string GetDefaultActivityDescription(string actionType, string currentValue = null)
        {
            switch ((actionType ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "CREATE":
                    return "Лид создан через форму добавления.";
                case "UPDATE":
                    return "Обновлены данные клиента.";
                case "MOVE":
                    return "Лид переведен на другой этап.";
                case "COMMENT":
                    return "Добавлен комментарий.";
                case "TASK":
                    return ContainsBrokenMarkers(currentValue) || string.IsNullOrWhiteSpace(currentValue) ? "Создана задача." : currentValue;
                case "TASK_DONE":
                    return ContainsBrokenMarkers(currentValue) || string.IsNullOrWhiteSpace(currentValue) ? "Задача выполнена." : currentValue;
                case "FILE":
                    return ContainsBrokenMarkers(currentValue) || string.IsNullOrWhiteSpace(currentValue) ? "Прикреплен файл." : currentValue;
                default:
                    return ContainsBrokenMarkers(currentValue) || string.IsNullOrWhiteSpace(currentValue) ? "Выполнено действие по лиду." : currentValue;
            }
        }

        private static bool ContainsBrokenMarkers(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   (value.IndexOf('\uFFFD') >= 0 || value.IndexOf('?') >= 0);
        }

        private static object ToDbValue(object value)
        {
            return value ?? DBNull.Value;
        }
    }
}

