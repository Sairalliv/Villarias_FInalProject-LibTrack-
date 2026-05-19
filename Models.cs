using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace LibTrack
{
    // ── USER ──────────────────────────────────────────────────────
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string Course { get; set; }
        public string ProfileImagePath { get; set; }
        public bool IsActive { get; set; } = true;

        public string GetRole() => Role;

        public static User Login(string username, string password)
        {
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Username=? AND PasswordHash=? AND IsActive=True",
                DatabaseHelper.PText("u", username),
                DatabaseHelper.PText("p", password));

            return dt.Rows.Count > 0 ? FromRow(dt.Rows[0]) : null;
        }

        public static User GetById(int id)
        {
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Id=?",
                DatabaseHelper.PInt("Id", id));
            return dt.Rows.Count > 0 ? FromRow(dt.Rows[0]) : null;
        }

        public static List<User> GetAllStudents()
        {
            var list = new List<User>();
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Role='Student' ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<User> GetAllLibrarians()
        {
            var list = new List<User>();
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Role='Librarian' AND IsActive=True ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<User> GetAllBorrowers()
        {
            var list = new List<User>();
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Role IN ('Student','Teacher') AND IsActive=True ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<User> GetAllStaff()
        {
            var list = new List<User>();
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Role IN ('Librarian','Assistant') AND IsActive=True ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<User> GetPendingApproval()
        {
            var list = new List<User>();
            var dt = DatabaseHelper.Query(
                "SELECT * FROM Users WHERE Role IN ('Teacher','Assistant') AND IsActive=False ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<User> GetAllByRole(string role, bool activeOnly = true)
        {
            var list = new List<User>();
            string sql = activeOnly
                ? "SELECT * FROM Users WHERE Role=? AND IsActive=True ORDER BY Name"
                : "SELECT * FROM Users WHERE Role=? ORDER BY Name";
            var dt = DatabaseHelper.Query(sql, DatabaseHelper.PText("r", role));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static void Delete(int id)
            => DatabaseHelper.Execute("DELETE FROM Users WHERE Id=?", DatabaseHelper.PInt("id", id));

        public static void Save(User u)
        {
            if (u.Id == 0)
                DatabaseHelper.Execute(
                    "INSERT INTO Users (Name,Username,PasswordHash,Role,Course,ProfileImagePath,IsActive) VALUES (?,?,?,?,?,?,?)",
                    DatabaseHelper.PText("n", u.Name),
                    DatabaseHelper.PText("un", u.Username),
                    DatabaseHelper.PText("pw", u.PasswordHash),
                    DatabaseHelper.PText("r", u.Role),
                    DatabaseHelper.PText("c", u.Course ?? ""),
                    DatabaseHelper.PText("img", u.ProfileImagePath ?? ""),
                    DatabaseHelper.PBool("ia", u.IsActive));
            else
                DatabaseHelper.Execute(
                    "UPDATE Users SET Name=?,Username=?,Role=?,Course=?,IsActive=? WHERE Id=?",
                    DatabaseHelper.PText("n", u.Name),
                    DatabaseHelper.PText("un", u.Username),
                    DatabaseHelper.PText("r", u.Role),
                    DatabaseHelper.PText("c", u.Course ?? ""),
                    DatabaseHelper.PBool("ia", u.IsActive),
                    DatabaseHelper.PInt("id", u.Id));
        }

        public static User FromRow(DataRow row) => new User
        {
            Id = Convert.ToInt32(row["Id"]),
            Name = row["Name"].ToString(),
            Username = row["Username"].ToString(),
            PasswordHash = row["PasswordHash"].ToString(),
            Role = row["Role"].ToString(),
            Course = row["Course"]?.ToString() ?? "",
            ProfileImagePath = row["ProfileImagePath"]?.ToString() ?? "",
            IsActive = Convert.ToBoolean(row["IsActive"])
        };
    }

    // ── CATEGORY ──────────────────────────────────────────────────
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public static List<Category> GetAll()
        {
            var list = new List<Category>();
            var dt = DatabaseHelper.Query("SELECT * FROM Categories ORDER BY Name");
            foreach (DataRow row in dt.Rows)
                list.Add(new Category { Id = Convert.ToInt32(row["Id"]), Name = row["Name"].ToString() });
            return list;
        }
    }

    // ── BOOK ──────────────────────────────────────────────────────
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ISBN { get; set; }
        public string CoverImagePath { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string YearPublished { get; set; }
        public string Publisher { get; set; }

        public bool IsAvailable() => AvailableCopies > 0;
        public string GetAvailabilityLabel() => IsAvailable() ? "Available" : "Borrowed";

        public static List<Book> GetAll(string categoryFilter = null, string search = null)
        {
            string sql = @"SELECT b.*, c.Name AS CategoryName
                           FROM Books b LEFT JOIN Categories c ON b.CategoryId = c.Id
                           WHERE 1=1";
            var parms = new System.Collections.Generic.List<OleDbParameter>();

            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All Categories")
            {
                sql += " AND c.Name=?";
                parms.Add(DatabaseHelper.PText("cat", categoryFilter));
            }
            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (b.Title LIKE ? OR b.Author LIKE ?)";
                parms.Add(DatabaseHelper.PText("s1", "%" + search + "%"));
                parms.Add(DatabaseHelper.PText("s2", "%" + search + "%"));
            }
            sql += " ORDER BY b.Title";

            var list = new List<Book>();
            var dt = DatabaseHelper.Query(sql, parms.ToArray());
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static Book GetById(int id)
        {
            var dt = DatabaseHelper.Query(
                "SELECT b.*, c.Name AS CategoryName FROM Books b LEFT JOIN Categories c ON b.CategoryId=c.Id WHERE b.Id=?",
                DatabaseHelper.PInt("Id", id));
            return dt.Rows.Count > 0 ? FromRow(dt.Rows[0]) : null;
        }

        public static void Save(Book b)
        {
            if (b.Id == 0)
                DatabaseHelper.Execute(
                    "INSERT INTO Books (Title,Author,CategoryId,ISBN,CoverImagePath,TotalCopies,AvailableCopies,YearPublished,Publisher) VALUES (?,?,?,?,?,?,?,?,?)",
                    DatabaseHelper.PText("t", b.Title),
                    DatabaseHelper.PText("a", b.Author),
                    DatabaseHelper.PInt("c", b.CategoryId),
                    DatabaseHelper.PText("i", b.ISBN ?? ""),
                    DatabaseHelper.PText("img", b.CoverImagePath ?? ""),
                    DatabaseHelper.PInt("tc", b.TotalCopies),
                    DatabaseHelper.PInt("ac", b.AvailableCopies),
                    DatabaseHelper.PText("yr", b.YearPublished ?? ""),
                    DatabaseHelper.PText("pub", b.Publisher ?? ""));
            else
                DatabaseHelper.Execute(
                    "UPDATE Books SET Title=?,Author=?,CategoryId=?,ISBN=?,TotalCopies=?,AvailableCopies=?,YearPublished=?,Publisher=? WHERE Id=?",
                    DatabaseHelper.PText("t", b.Title),
                    DatabaseHelper.PText("a", b.Author),
                    DatabaseHelper.PInt("c", b.CategoryId),
                    DatabaseHelper.PText("i", b.ISBN ?? ""),
                    DatabaseHelper.PInt("tc", b.TotalCopies),
                    DatabaseHelper.PInt("ac", b.AvailableCopies),
                    DatabaseHelper.PText("yr", b.YearPublished ?? ""),
                    DatabaseHelper.PText("pub", b.Publisher ?? ""),
                    DatabaseHelper.PInt("id", b.Id));
        }

        public static void Delete(int id)
            => DatabaseHelper.Execute("DELETE FROM Books WHERE Id=?", DatabaseHelper.PInt("Id", id));

        public static Book FromRow(DataRow row) => new Book
        {
            Id = Convert.ToInt32(row["Id"]),
            Title = row["Title"].ToString(),
            Author = row["Author"].ToString(),
            CategoryId = Convert.ToInt32(row["CategoryId"]),
            CategoryName = row["CategoryName"]?.ToString() ?? "",
            ISBN = row["ISBN"]?.ToString() ?? "",
            CoverImagePath = row["CoverImagePath"]?.ToString() ?? "",
            TotalCopies = Convert.ToInt32(row["TotalCopies"]),
            AvailableCopies = Convert.ToInt32(row["AvailableCopies"]),
            YearPublished = row["YearPublished"]?.ToString() ?? "",
            Publisher = row["Publisher"]?.ToString() ?? ""
        };
    }

    // ── BORROW RECORD ─────────────────────────────────────────────
    public class BorrowRecord
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string CategoryName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }

        public string BorrowType => (DueDate - BorrowDate).Days > 14 ? "Semester" : "Regular";

        public bool IsOverdue() => ReturnDate == null && DateTime.Today > DueDate;
        public int GetOverdueDays() => IsOverdue() ? (DateTime.Today - DueDate).Days : 0;

        public static List<BorrowRecord> GetActiveForStudent(int studentId)
        {
            var list = new List<BorrowRecord>();
            var dt = DatabaseHelper.Query(
                @"SELECT br.*, b.Title AS BookTitle, c.Name AS CategoryName
                  FROM (BorrowRecords br
                  LEFT JOIN Books b ON br.BookId = b.Id)
                  LEFT JOIN Categories c ON b.CategoryId = c.Id
                  WHERE br.StudentId=? AND br.Status NOT IN ('Returned','Rejected')
                  ORDER BY br.DueDate",
                DatabaseHelper.PInt("s", studentId));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<BorrowRecord> GetAllForStudent(int studentId)
        {
            var list = new List<BorrowRecord>();
            var dt = DatabaseHelper.Query(
                @"SELECT br.*, b.Title AS BookTitle, c.Name AS CategoryName
                  FROM (BorrowRecords br
                  LEFT JOIN Books b ON br.BookId = b.Id)
                  LEFT JOIN Categories c ON b.CategoryId = c.Id
                  WHERE br.StudentId=? ORDER BY br.BorrowDate DESC",
                DatabaseHelper.PInt("s", studentId));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<BorrowRecord> GetPending()
        {
            var list = new List<BorrowRecord>();
            var dt = DatabaseHelper.Query(
                @"SELECT br.*, u.Name AS StudentName, b.Title AS BookTitle, c.Name AS CategoryName
                  FROM ((BorrowRecords br
                  LEFT JOIN Users u ON br.StudentId = u.Id)
                  LEFT JOIN Books b ON br.BookId = b.Id)
                  LEFT JOIN Categories c ON b.CategoryId = c.Id
                  WHERE br.Status='Pending' ORDER BY br.BorrowDate");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<BorrowRecord> GetActive()
        {
            var list = new List<BorrowRecord>();
            var dt = DatabaseHelper.Query(
                @"SELECT br.*, u.Name AS StudentName, b.Title AS BookTitle, c.Name AS CategoryName
                  FROM ((BorrowRecords br
                  LEFT JOIN Users u ON br.StudentId = u.Id)
                  LEFT JOIN Books b ON br.BookId = b.Id)
                  LEFT JOIN Categories c ON b.CategoryId = c.Id
                  WHERE br.Status IN ('Active','Overdue') ORDER BY br.DueDate");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static void ApproveBorrow(int id, DateTime dueDate)
        {
            DatabaseHelper.Execute(
                "UPDATE BorrowRecords SET Status='Active', DueDate=? WHERE Id=?",
                DatabaseHelper.PDate("d", dueDate),
                DatabaseHelper.PInt("id", id));
            var br = GetById(id);
            if (br != null)
                DatabaseHelper.Execute(
                    "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE Id=? AND AvailableCopies > 0",
                    DatabaseHelper.PInt("bid", br.BookId));
        }

        public static void RejectBorrow(int id)
            => DatabaseHelper.Execute(
                "UPDATE BorrowRecords SET Status='Rejected' WHERE Id=?",
                DatabaseHelper.PInt("id", id));

        public static void ProcessReturn(int id)
        {
            var br = GetById(id);
            if (br == null) return;

            int overdueDays = br.GetOverdueDays();
            DatabaseHelper.Execute(
                "UPDATE BorrowRecords SET Status='Returned', ReturnDate=? WHERE Id=?",
                DatabaseHelper.PDate("rd", DateTime.Today),
                DatabaseHelper.PInt("id", id));
            DatabaseHelper.Execute(
                "UPDATE Books SET AvailableCopies = IIF(AvailableCopies + 1 > TotalCopies, TotalCopies, AvailableCopies + 1) WHERE Id=?",
                DatabaseHelper.PInt("bid", br.BookId));

            if (overdueDays > 0)
            {
                double fine = FineCalculator.Calculate(overdueDays);

                var existingFineCheck = DatabaseHelper.Query(
                    "SELECT Id, IsPaid FROM Fines WHERE BorrowRecordId=?",
                    DatabaseHelper.PInt("brid", id));

                if (existingFineCheck.Rows.Count > 0)
                {
                    bool alreadyPaid = Convert.ToBoolean(existingFineCheck.Rows[0]["IsPaid"]);
                    if (!alreadyPaid)
                    {
                        int existingFineId = Convert.ToInt32(existingFineCheck.Rows[0]["Id"]);
                        DatabaseHelper.Execute(
                            "UPDATE Fines SET OverdueDays=?, TotalAmount=?, AmountPaid=0, IsPaid=False WHERE Id=?",
                            DatabaseHelper.PInt("od", overdueDays),
                            DatabaseHelper.PCurrency("ta", fine),
                            DatabaseHelper.PInt("fid", existingFineId));
                    }
                }
                else
                {
                    DatabaseHelper.Execute(
                        "INSERT INTO Fines (StudentId,BorrowRecordId,OverdueDays,TotalAmount,AmountPaid,IsPaid) VALUES (?,?,?,?,?,?)",
                        DatabaseHelper.PInt("sid", br.StudentId),
                        DatabaseHelper.PInt("brid", id),
                        DatabaseHelper.PInt("od", overdueDays),
                        DatabaseHelper.PCurrency("ta", fine),
                        DatabaseHelper.PCurrency("ap", 0),
                        DatabaseHelper.PBool("ip", false));
                }
            }
        }

        public static BorrowRecord GetById(int id)
        {
            var dt = DatabaseHelper.Query(
                "SELECT br.*, b.Title AS BookTitle FROM BorrowRecords br LEFT JOIN Books b ON br.BookId=b.Id WHERE br.Id=?",
                DatabaseHelper.PInt("id", id));
            return dt.Rows.Count > 0 ? FromRow(dt.Rows[0]) : null;
        }

        public static int GetActiveBorrowCount(int bookId)
        {
            var dt = DatabaseHelper.Query(
                "SELECT COUNT(*) AS Cnt FROM BorrowRecords WHERE BookId=? AND Status IN ('Active','Overdue')",
                DatabaseHelper.PInt("bid", bookId));
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["Cnt"]) : 0;
        }

        public static void SubmitRequest(int studentId, int bookId, string borrowType = "Regular")
        {
            int days = borrowType == "Semester" ? 150 : 7;
            DatabaseHelper.Execute(
                "INSERT INTO BorrowRecords (StudentId,BookId,BorrowDate,DueDate,Status) VALUES (?,?,?,?,?)",
                DatabaseHelper.PInt("sid", studentId),
                DatabaseHelper.PInt("bid", bookId),
                DatabaseHelper.PDate("bd", DateTime.Today),
                DatabaseHelper.PDate("dd", DateTime.Today.AddDays(days)),
                DatabaseHelper.PText("st", "Pending"));
        }

        public static BorrowRecord FromRow(DataRow row) => new BorrowRecord
        {
            Id = Convert.ToInt32(row["Id"]),
            StudentId = Convert.ToInt32(row["StudentId"]),
            StudentName = row.Table.Columns.Contains("StudentName") ? row["StudentName"]?.ToString() : "",
            BookId = Convert.ToInt32(row["BookId"]),
            BookTitle = row.Table.Columns.Contains("BookTitle") ? row["BookTitle"]?.ToString() : "",
            CategoryName = row.Table.Columns.Contains("CategoryName") ? row["CategoryName"]?.ToString() : "",
            BorrowDate = Convert.ToDateTime(row["BorrowDate"]),
            DueDate = Convert.ToDateTime(row["DueDate"]),
            ReturnDate = row["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ReturnDate"]),
            Status = row["Status"].ToString()
        };
    }

    // ── FINE ──────────────────────────────────────────────────────
    public class Fine
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int BorrowRecordId { get; set; }
        public string BookTitle { get; set; }
        public int OverdueDays { get; set; }
        public double TotalAmount { get; set; }
        public double AmountPaid { get; set; }
        public bool IsPaid { get; set; }
        public double GetBalance() => TotalAmount - AmountPaid;

        public static List<Fine> GetAllOutstanding()
        {
            var list = new List<Fine>();
            var dt = DatabaseHelper.Query(
                @"SELECT f.*, u.Name AS StudentName, b.Title AS BookTitle
                  FROM ((Fines f
                  LEFT JOIN Users u ON f.StudentId = u.Id)
                  LEFT JOIN BorrowRecords br ON f.BorrowRecordId = br.Id)
                  LEFT JOIN Books b ON br.BookId = b.Id
                  WHERE f.IsPaid=False ORDER BY f.Id");
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<Fine> GetForStudent(int studentId)
        {
            var list = new List<Fine>();
            var dt = DatabaseHelper.Query(
                @"SELECT f.*, b.Title AS BookTitle
                  FROM (Fines f
                  LEFT JOIN BorrowRecords br ON f.BorrowRecordId = br.Id)
                  LEFT JOIN Books b ON br.BookId = b.Id
                  WHERE f.StudentId=? ORDER BY f.Id",
                DatabaseHelper.PInt("s", studentId));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static void RecordPayment(int fineId, double amount)
        {
            var dt = DatabaseHelper.Query("SELECT * FROM Fines WHERE Id=?", DatabaseHelper.PInt("id", fineId));
            if (dt.Rows.Count == 0) return;
            double total = Convert.ToDouble(dt.Rows[0]["TotalAmount"]);
            double paid = Convert.ToDouble(dt.Rows[0]["AmountPaid"]) + amount;
            bool isPaid = paid >= total;
            DatabaseHelper.Execute(
                "UPDATE Fines SET AmountPaid=?, IsPaid=? WHERE Id=?",
                DatabaseHelper.PCurrency("ap", paid),
                DatabaseHelper.PBool("ip", isPaid),
                DatabaseHelper.PInt("id", fineId));
        }

        public static Fine FromRow(DataRow row) => new Fine
        {
            Id = Convert.ToInt32(row["Id"]),
            StudentId = Convert.ToInt32(row["StudentId"]),
            StudentName = row.Table.Columns.Contains("StudentName") ? row["StudentName"]?.ToString() : "",
            BorrowRecordId = Convert.ToInt32(row["BorrowRecordId"]),
            BookTitle = row.Table.Columns.Contains("BookTitle") ? row["BookTitle"]?.ToString() : "",
            OverdueDays = Convert.ToInt32(row["OverdueDays"]),
            TotalAmount = Convert.ToDouble(row["TotalAmount"]),
            AmountPaid = Convert.ToDouble(row["AmountPaid"]),
            IsPaid = Convert.ToBoolean(row["IsPaid"])
        };
    }

    // ── FINE CALCULATOR ───────────────────────────────────────────
    public static class FineCalculator
    {
        public const double FirstOffenseFee = 1.00;
        public const double DailyRate = 18.00;

        public static double Calculate(int overdueDays)
        {
            if (overdueDays <= 0) return 0;
            return FirstOffenseFee + (overdueDays * DailyRate);
        }
    }

    // ── CONSULTATION ──────────────────────────────────────────────
    public class Consultation
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int LibrarianId { get; set; }
        public string LibrarianName { get; set; }
        public DateTime PreferredDate { get; set; }
        public string Topic { get; set; }
        public string Status { get; set; }

        public static List<Consultation> GetForLibrarian(int librarianId)
        {
            var list = new List<Consultation>();
            var dt = DatabaseHelper.Query(
                @"SELECT c.*, u.Name AS StudentName
                  FROM Consultations c LEFT JOIN Users u ON c.StudentId = u.Id
                  WHERE c.LibrarianId=? ORDER BY c.PreferredDate",
                DatabaseHelper.PInt("l", librarianId));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static List<Consultation> GetForStudent(int studentId)
        {
            var list = new List<Consultation>();
            var dt = DatabaseHelper.Query(
                @"SELECT c.*, u.Name AS LibrarianName
                  FROM Consultations c LEFT JOIN Users u ON c.LibrarianId = u.Id
                  WHERE c.StudentId=? ORDER BY c.PreferredDate DESC",
                DatabaseHelper.PInt("s", studentId));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static void Submit(int studentId, int librarianId, DateTime date, string topic)
            => DatabaseHelper.Execute(
                "INSERT INTO Consultations (StudentId,LibrarianId,PreferredDate,Topic,Status) VALUES (?,?,?,?,?)",
                DatabaseHelper.PInt("sid", studentId),
                DatabaseHelper.PInt("lid", librarianId),
                DatabaseHelper.PDate("pd", date),
                DatabaseHelper.PText("tp", topic),
                DatabaseHelper.PText("st", "Pending"));

        public static void UpdateStatus(int id, string status)
            => DatabaseHelper.Execute(
                "UPDATE Consultations SET Status=? WHERE Id=?",
                DatabaseHelper.PText("s", status),
                DatabaseHelper.PInt("id", id));

        public static void Delete(int id)
            => DatabaseHelper.Execute(
                "DELETE FROM Consultations WHERE Id=?",
                DatabaseHelper.PInt("id", id));

        public static Consultation FromRow(DataRow row) => new Consultation
        {
            Id = Convert.ToInt32(row["Id"]),
            StudentId = Convert.ToInt32(row["StudentId"]),
            StudentName = row.Table.Columns.Contains("StudentName") ? row["StudentName"]?.ToString() : "",
            LibrarianId = Convert.ToInt32(row["LibrarianId"]),
            LibrarianName = row.Table.Columns.Contains("LibrarianName") ? row["LibrarianName"]?.ToString() : "",
            PreferredDate = Convert.ToDateTime(row["PreferredDate"]),
            Topic = row["Topic"].ToString(),
            Status = row["Status"].ToString()
        };
    }

    // ── CHAT MESSAGE ──────────────────────────────────────────────
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; }
        public int ReceiverId { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }

        public static List<ChatMessage> GetConversation(int userA, int userB)
        {
            var list = new List<ChatMessage>();
            var dt = DatabaseHelper.Query(
                @"SELECT m.*, u.Name AS SenderName FROM ChatMessages m
                  LEFT JOIN Users u ON m.SenderId = u.Id
                  WHERE (m.SenderId=? AND m.ReceiverId=?)
                     OR (m.SenderId=? AND m.ReceiverId=?)
                  ORDER BY m.SentAt",
                DatabaseHelper.PInt("s1", userA), DatabaseHelper.PInt("r1", userB),
                DatabaseHelper.PInt("s2", userB), DatabaseHelper.PInt("r2", userA));
            foreach (DataRow row in dt.Rows)
                list.Add(FromRow(row));
            return list;
        }

        public static void Send(int senderId, int receiverId, string message)
            => DatabaseHelper.Execute(
                "INSERT INTO ChatMessages (SenderId,ReceiverId,Message,SentAt,IsRead) VALUES (?,?,?,?,?)",
                DatabaseHelper.PInt("sid", senderId),
                DatabaseHelper.PInt("rid", receiverId),
                DatabaseHelper.PText("msg", message),
                DatabaseHelper.PDateTime("sa", DateTime.Now),
                DatabaseHelper.PBool("ir", false));

        public static void MarkRead(int senderId, int receiverId)
            => DatabaseHelper.Execute(
                "UPDATE ChatMessages SET IsRead=True WHERE SenderId=? AND ReceiverId=? AND IsRead=False",
                DatabaseHelper.PInt("sid", senderId),
                DatabaseHelper.PInt("rid", receiverId));

        public static ChatMessage FromRow(DataRow row) => new ChatMessage
        {
            Id = Convert.ToInt32(row["Id"]),
            SenderId = Convert.ToInt32(row["SenderId"]),
            SenderName = row["SenderName"]?.ToString() ?? "",
            ReceiverId = Convert.ToInt32(row["ReceiverId"]),
            Message = row["Message"].ToString(),
            SentAt = Convert.ToDateTime(row["SentAt"]),
            IsRead = Convert.ToBoolean(row["IsRead"])
        };
    }
}