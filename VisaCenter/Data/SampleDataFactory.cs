using System;
using System.Collections.Generic;
using VisaCenter.Models;

namespace VisaCenter.Data
{
    internal static class SampleDataFactory
    {
        public static List<Manager> CreateManagers()
        {
            return new List<Manager>
            {
                new Manager { Id = 1, FullName = "Анна Смирнова", Email = "anna@visacenter.local" },
                new Manager { Id = 2, FullName = "Дмитрий Лебедев", Email = "dmitry@visacenter.local" },
                new Manager { Id = 3, FullName = "Елена Орлова", Email = "elena@visacenter.local" }
            };
        }

        public static List<Lead> CreateLeads()
        {
            var now = DateTime.Now;
            return new List<Lead>
            {
                BuildLead(1, "Иван Петров", "+7 (999) 100-22-33", "WIX", "Туристическая", "Франция", LeadStage.Unsorted, "Анна Смирнова", now.AddHours(-14), "Оставил заявку ночью, просил обратный звонок после 14:00."),
                BuildLead(2, "Мария Соколова", "+7 (926) 777-15-00", "ВКонтакте", "Студенческая", "Испания", LeadStage.FirstContact, "Дмитрий Лебедев", now.AddHours(-20), "Уточнить список документов и дедлайн по подаче."),
                BuildLead(3, "Артур Велиев", "+7 (901) 505-11-88", "Рекомендация", "Гостевая", "Италия", LeadStage.Consultation, "Елена Орлова", now.AddDays(-1), "Консультация проведена, ждет смету."),
                BuildLead(4, "Ольга Миронова", "+7 (915) 330-90-12", "Интернет-портал", "Рабочая", "Германия", LeadStage.Documents, "Анна Смирнова", now.AddDays(-2), "Ожидаем справку с работы и бронь отеля."),
                BuildLead(5, "Роман Киселев", "+7 (903) 445-18-18", "Форма записи", "Бизнес", "Китай", LeadStage.Submission, "Дмитрий Лебедев", now.AddDays(-5), "Документы переданы в визовый центр, контроль по срокам."),
                BuildLead(6, "Наталья Крылова", "+7 (912) 870-44-17", "Рекомендация", "Туристическая", "Греция", LeadStage.Won, "Елена Орлова", now.AddDays(-7), "Виза одобрена, клиент забрал паспорт и оплатил услугу."),
                BuildLead(7, "Павел Морозов", "+7 (910) 624-77-09", "WIX", "Туристическая", "США", LeadStage.Lost, "Анна Смирнова", now.AddDays(-10), "Клиент отказался после расчета стоимости.")
            };
        }

        private static Lead BuildLead(int id, string fullName, string phone, string source, string visaType, string country, LeadStage stage, string managerName, DateTime createdAt, string notes)
        {
            var lead = new Lead
            {
                Id = id,
                FullName = fullName,
                PhoneNumber = phone,
                LeadSource = source,
                VisaType = visaType,
                Country = country,
                Stage = stage,
                ManagerName = managerName,
                ManagerId = id % 3 + 1,
                CreatedAt = createdAt,
                UpdatedAt = createdAt.AddHours(4),
                Notes = notes
            };

            lead.Comments.Add(new LeadComment
            {
                Id = id * 10 + 1,
                LeadId = id,
                AuthorName = managerName,
                CreatedAt = createdAt.AddHours(2),
                CommentText = "Первичная фиксация запроса и проверка контактов."
            });

            lead.Tasks.Add(new LeadTask
            {
                Id = id * 10 + 2,
                LeadId = id,
                Title = "Связаться с клиентом",
                AssignedTo = managerName,
                DueAt = createdAt.AddDays(1),
                IsCompleted = stage != LeadStage.Unsorted
            });

            lead.Attachments.Add(new LeadAttachment
            {
                Id = id * 10 + 3,
                LeadId = id,
                FileName = "passport_scan.pdf",
                FilePath = @"C:\Docs\passport_scan.pdf"
            });

            lead.ActivityLog.Add(new ActivityLogEntry
            {
                Id = id * 10 + 4,
                LeadId = id,
                ActionType = "CREATE",
                CreatedAt = createdAt,
                CreatedBy = managerName,
                Description = "Лид создан в CRM."
            });

            return lead;
        }
    }
}
