using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Bogus;

namespace BogusDemo
{
   public class CustomerSupportTicket
   {
      public int TicketID { get; set; }
      public int CustomerID { get; set; }
      public int EmployeeID { get; set; }
      public string Subject { get; set; }
      public int TicketTypeID { get; set; }
      public string Description { get; set; }
      public int StatusID { get; set; }
      public int PriorityID { get; set; }
      public DateTime CreateTime { get; set; }
      public DateTime UpdateTime { get; set; }
   }

   public class CustomerSupportMessage
   {
      public int MessageID { get; set; }
      public int TicketID { get; set; }
      public int SenderID { get; set; }
      public int ReceiverID { get; set; }
      public string MessageContent { get; set; }
      public int UnreadCount { get; set; }
      public DateTime SentTime { get; set; }
   }

   public class CustomerSupportFeedback
   {
      public int FeedbackID { get; set; }
      public int TicketID { get; set; }
      public int CustomerID { get; set; }
      public int FeedbackRating { get; set; }
      public string FeedbackComment { get; set; }
      public DateTime CreateTime { get; set; }
   }
   internal class Program
   {
      static void Main(string[] args)
      {
         var faker = new Faker("zh_TW");

         // 父表資料
         var ticketTypes = new Dictionary<int, string>
            {
                {1, "帳號問題"},
                {2, "付款問題"},
                {3, "訂單/行程問題"},
                {4, "客服回覆延遲"},
                {5, "其他問題"}
            };

         var ticketStatus = new Dictionary<int, string>
            {
                {1, "待處理"},
                {2, "進行中"},
                {3, "已完成"}
            };

         var ticketPriority = new Dictionary<int, string>
            {
                {1, "低"},
                {2, "中"},
                {3, "高"}
            };
         // 工單範例
         var ticketsData = new List<(string Subject, string Description, int TicketTypeID)>
   {
         ("住宿查詢與變更", "我想了解已訂住宿的狀態，或希望變更住宿安排。", 3),
         ("詢問景點資訊", "我想知道旅遊景點的開放時間、票價或門票資訊。", 3),
         ("交通安排疑問", "我想了解接駁車、租車或其他交通安排的細節。", 3),
         ("旅遊服務投訴", "我對導遊或旅遊服務不太滿意，想提出投訴。", 5),
         ("行程建議或諮詢", "我想請客服提供行程安排建議或推薦方案。", 5),
         ("付款或退款進度", "我想確認付款是否成功，或者退款進度如何。", 2),
         ("同行家人加購服務", "我和家人想在原本行程上加購額外服務，想確認是否可行。", 3),
         ("臨時需求變動", "我臨時有行程變動，需要客服協助重新安排。", 3),
         ("特殊餐飲需求", "我或家人有特殊餐飲需求（例如過敏或素食），想請客服幫忙安排。", 3),
         ("無法登入帳號", "我試著登入帳號，但一直跳出錯誤訊息，完全進不去系統，可以幫我看看嗎？", 1),
         ("忘記密碼需要重設", "我忘記帳號密碼了，想重設一下才能登入。", 1),
         ("查詢訂單狀態", "我已經預訂了行程，可是還沒收到確認信，想了解目前進度。", 3),
         ("取消行程並退款", "我家人預訂的行程需要取消，想請問退款流程怎麼操作。", 2),
         ("付款失敗求助", "我在支付旅遊行程或住宿時，付款一直失敗，麻煩協助處理。", 2),
         ("客服回覆太慢", "我聯絡客服後一直沒回覆，能幫忙加快處理速度嗎？", 4),
         ("其他需求諮詢", "我有一些特殊需求或想法，想請客服看看能否幫忙。", 5),
         ("修改個人資料遇到問題", "我想更新聯絡電話或電子郵件，但系統操作失敗，需要協助。", 1),
         ("會員等級異常", "我發現會員等級或優惠沒更新正確，想請客服幫我確認。", 1),
         ("變更行程申請", "我想調整原訂行程的日期或人數，不確定能否修改，麻煩幫忙。", 3),
         ("行程提醒設定", "我想知道能不能設定行程提醒，避免錯過活動時間。", 3),
         ("查詢訂單明細", "我想確認已預訂行程的詳細內容，怕有漏掉的項目。", 3),
         ("同行家人名單修改", "我想新增或刪除同行家人名單，需要客服協助處理。", 3),
         ("特殊座位需求", "我或家人想指定座位（例如靠窗或無障礙座位），麻煩協助。", 3),
         ("行程票券遺失", "我不小心遺失了行程票券，想請客服幫我補發。", 3),
         ("交通接送更改", "我想修改接駁車或租車時間，請客服協助調整。", 3),
         ("行程時間衝突", "我原訂行程和其他安排衝突，想請客服幫忙重新調整。", 3),
         ("住宿特殊需求", "我或家人需要特殊住宿安排（例如嬰兒床或無障礙房），麻煩協助。", 3),
         ("付款方式變更", "我想更改付款方式，從信用卡換成轉帳，需要怎麼操作？", 2),
         ("優惠券使用問題", "我有優惠券，但不知道如何在訂單中使用，請客服指導。", 2),
         ("行程確認提醒", "我想確認行程是否已經完成付款與確認，避免遺漏。", 3),
   };
         var messageContents = new List<string>
    {
        "您好，我已收到您的訊息，會盡快處理。",
        "您的問題我們正在處理中，請稍等。",
        "感謝您的回覆，已經更新您的訂單狀態。",
        "請提供更多資料以協助處理您的需求。",
        "您的請求已經轉交相關部門，將儘快回覆。",
        "我們已確認您的訂單，請稍後查看更新。",
        "抱歉造成不便，我們會立即跟進處理。",
        "感謝您的耐心，您的問題已經解決。",
        "如有其他問題，請隨時聯絡客服。",
        "已為您完成設定，請確認是否符合需求。"
    };
         var startDate = new DateTime(2024, 6, 1);
         var endDate = new DateTime(2025, 8, 28);

         var tickets = new List<CustomerSupportTicket>();
         var messages = new List<CustomerSupportMessage>();
         var feedbacks = new List<CustomerSupportFeedback>();

         int messageIdCounter = 1;

         // 生成 Tickets / Messages / Feedback
         for (int i = 1; i <= 100; i++)
         {
            var createTime = faker.Date.Between(startDate, endDate);
            var updateTime = faker.Date.Between(createTime, createTime.AddDays(5) < endDate ? createTime.AddDays(5) : endDate);

            var ticketData = faker.PickRandom(ticketsData);
            var statusId = faker.Random.Int(1, 3);
            var priorityId = faker.Random.Int(1, 3);

            var ticket = new CustomerSupportTicket
            {
               TicketID = i,
               CustomerID = faker.Random.Int(1, 200),
               EmployeeID = faker.Random.Int(1, 50),
               Subject = ticketData.Subject,
               Description = ticketData.Description,
               TicketTypeID = ticketData.TicketTypeID,
               StatusID = statusId,
               PriorityID = priorityId,
               CreateTime = createTime,
               UpdateTime = updateTime
            };
            tickets.Add(ticket);

            // 1~3 筆 Messages
            int msgCount = faker.Random.Int(1, 3);
            for (int j = 0; j < msgCount; j++)
            {
               var sentTime = faker.Date.Between(ticket.CreateTime, ticket.UpdateTime);
               bool senderIsCustomer = faker.Random.Bool();

               messages.Add(new CustomerSupportMessage
               {
                  MessageID = messageIdCounter++,
                  TicketID = ticket.TicketID,
                  SenderID = senderIsCustomer ? ticket.CustomerID : ticket.EmployeeID,
                  ReceiverID = senderIsCustomer ? ticket.EmployeeID : ticket.CustomerID,
                  MessageContent = faker.Random.ArrayElement(messageContents.ToArray()),
                  UnreadCount = faker.Random.Int(0, 5),
                  SentTime = sentTime
               });
            }

            // 每票 1 筆 Feedback
            var feedbackTime = faker.Date.Between(ticket.UpdateTime, ticket.UpdateTime.AddDays(5) < endDate ? ticket.UpdateTime.AddDays(5) : endDate);
            feedbacks.Add(new CustomerSupportFeedback
            {
               FeedbackID = ticket.TicketID,
               TicketID = ticket.TicketID,
               CustomerID = ticket.CustomerID,
               FeedbackRating = faker.Random.Int(1, 5),
               FeedbackComment = $"回饋訊息 {ticket.TicketID}",
               CreateTime = feedbackTime
            });
         }

         string SqlSafe(string s) => s?.Replace("'", "''") ?? "";

         // CSV 寫入 (Big5 編碼)
         void WriteCsv<T>(string fileName, List<T> data, Func<T, string> rowSelector)
         {
            using (var writer = new StreamWriter(fileName, false, Encoding.GetEncoding("big5")))
            {
               foreach (var item in data)
                  writer.WriteLine(rowSelector(item));
            }
         }

         // SQL 寫入 (UTF-8 帶 BOM)
         void WriteSql<T>(string fileName, string tableName, List<T> data, Func<T, string> valueSelector)
         {
            using (var writer = new StreamWriter(fileName, false, new UTF8Encoding(true)))
            {
               writer.WriteLine($"INSERT INTO {tableName} VALUES");
               for (int i = 0; i < data.Count; i++)
               {
                  var line = $"({valueSelector(data[i])})";
                  line += i < data.Count - 1 ? "," : ";";
                  writer.WriteLine(line);
               }
            }
         }

         // 先生成父表 SQL
         string ticketTypesSql = "INSERT INTO TicketTypes (TicketTypeID, TicketTypeName) VALUES\n" +
             " (1, N'帳號問題'),\n (2, N'付款問題'),\n (3, N'訂單/行程問題'),\n (4, N'客服回覆延遲'),\n (5, N'其他問題');";
         File.WriteAllText("TicketTypes.sql", ticketTypesSql, new UTF8Encoding(true));

         string ticketStatusSql = "INSERT INTO TicketStatus (StatusID, StatusDesc) VALUES\n" +
             " (1, N'待處理'), (2, N'進行中'), (3, N'已完成');";
         File.WriteAllText("TicketStatus.sql", ticketStatusSql, new UTF8Encoding(true));

         string ticketPrioritySql = "INSERT INTO TicketPriority (PriorityID, PriorityDesc) VALUES\n" +
             " (1, N'低'), (2, N'中'), (3, N'高');";
         File.WriteAllText("TicketPriority.sql", ticketPrioritySql, new UTF8Encoding(true));

         // 生成 Tickets / Messages / Feedback CSV
         WriteCsv("Tickets.csv", tickets, t =>
             $"{t.TicketID},{t.CustomerID},{t.EmployeeID},\"{SqlSafe(t.Subject)}\",{t.TicketTypeID},\"{SqlSafe(t.Description)}\",{t.StatusID},{t.PriorityID},{t.CreateTime:yyyy-MM-dd HH:mm:ss},{t.UpdateTime:yyyy-MM-dd HH:mm:ss}");

         WriteCsv("Messages.csv", messages, m =>
           $"{m.MessageID},{m.TicketID},{m.SenderID},{m.ReceiverID},\"{SqlSafe(m.MessageContent)}\",{m.UnreadCount},{m.SentTime:yyyy-MM-dd HH:mm:ss}");

         WriteCsv("Feedbacks.csv", feedbacks, f =>
             $"{f.FeedbackID},{f.TicketID},{f.CustomerID},{f.FeedbackRating},\"{SqlSafe(f.FeedbackComment)}\",{f.CreateTime:yyyy-MM-dd HH:mm:ss}");

         // 生成 SQL
         WriteSql("Tickets.sql", "CustomerSupportTickets", tickets, t =>
             $"{t.TicketID},{t.CustomerID},{t.EmployeeID},N'{SqlSafe(t.Subject)}',{t.TicketTypeID},N'{SqlSafe(t.Description)}',{t.StatusID},{t.PriorityID},'{t.CreateTime:yyyy-MM-dd HH:mm:ss}','{t.UpdateTime:yyyy-MM-dd HH:mm:ss}'");

         WriteSql("Messages.sql", "CustomerSupportMessages", messages, m =>
           $"{m.MessageID},{m.TicketID},{m.SenderID},{m.ReceiverID},N'{SqlSafe(m.MessageContent)}',{m.UnreadCount},'{m.SentTime:yyyy-MM-dd HH:mm:ss}'");

         WriteSql("Feedbacks.sql", "CustomerSupportFeedback", feedbacks, f =>
             $"{f.FeedbackID},{f.TicketID},{f.CustomerID},{f.FeedbackRating},N'{SqlSafe(f.FeedbackComment)}','{f.CreateTime:yyyy-MM-dd HH:mm:ss}'");

         Console.WriteLine("已生成。");
      }
   }
}

