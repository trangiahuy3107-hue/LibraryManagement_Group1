-- =====================================================
-- TẠO LẠI DATABASE Library VỚI CẤU TRÚC CẢI TIẾN
-- =====================================================
USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'Library')
    DROP DATABASE Library;
GO

CREATE DATABASE Library;
GO

USE Library;
GO

-- =====================================================
-- 1. BẢNG Book
-- =====================================================
CREATE TABLE [dbo].[Book](
    [title] [nvarchar](150) NOT NULL,
    [authors] [nvarchar](150) NULL,
    [publisher] [nvarchar](150) NULL,
    [bookNumber] [int] IDENTITY(1,1) NOT NULL,
    [ISBN] [nvarchar](20) NULL,
    [PublishedYear] [int] NULL,
    [TotalCopies] [int] NOT NULL DEFAULT 0,
    [AvailableCopies] [int] NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Book] PRIMARY KEY CLUSTERED ([bookNumber] ASC)
);
GO

-- =====================================================
-- 2. BẢNG Member
-- =====================================================
CREATE TABLE [dbo].[Member](
    [memberNumber] [int] IDENTITY(1,1) NOT NULL,
    [name] [nvarchar](150) NOT NULL,
    [sex] [bit] NOT NULL,
    [address] [nvarchar](150) NOT NULL,
    [telephone] [nvarchar](15) NOT NULL,
    [email] [nvarchar](50) NOT NULL,
    [RegistrationDate] [date] NOT NULL DEFAULT GETDATE(),
    [MemberStatus] [int] NOT NULL DEFAULT 1, -- 1: Active, 2: Suspended, 3: Expired
    [MembershipType] [int] NOT NULL DEFAULT 1, -- 1: Normal, 2: VIP
    [MaxBorrowLimit] [int] NOT NULL DEFAULT 5,
    CONSTRAINT [PK_Member] PRIMARY KEY CLUSTERED ([memberNumber] ASC),
    CONSTRAINT [CK_Member_Status] CHECK ([MemberStatus] BETWEEN 1 AND 3),
    CONSTRAINT [CK_Member_MembershipType] CHECK ([MembershipType] IN (1,2)),
    CONSTRAINT [CK_Member_Email] CHECK ([email] LIKE '%@%._%'),
    CONSTRAINT [CK_Member_Telephone] CHECK ([telephone] NOT LIKE '%[^0-9]%')
);
GO

-- =====================================================
-- 3. BẢNG Copy
-- =====================================================
CREATE TABLE [dbo].[Copy](
    [copyNumber] [int] IDENTITY(1,1) NOT NULL,
    [bookNumber] [int] NOT NULL,
    [sequenceNumber] [int] NOT NULL,
    [type] [int] NULL, -- Loại sách: 0: Reference, 1: Circulating, ...
    [price] [money] NOT NULL,
    [Status] [int] NOT NULL DEFAULT 1, -- 1: Available, 2: Borrowed, 3: Lost, 4: Damaged
    [AcquisitionDate] [date] NULL,
    [PurchasePrice] [money] NULL,
    CONSTRAINT [PK_Copy] PRIMARY KEY CLUSTERED ([copyNumber] ASC),
    CONSTRAINT [FK_Copy_Book] FOREIGN KEY ([bookNumber]) REFERENCES [Book]([bookNumber]),
    CONSTRAINT [CK_Copy_Status] CHECK ([Status] BETWEEN 1 AND 4)
);
GO

-- =====================================================
-- 4. BẢNG CirculatedCopy (giữ nguyên tên cột returnedDate)
-- =====================================================
CREATE TABLE [dbo].[CirculatedCopy](
    [circulatedCopyId] [int] IDENTITY(1,1) NOT NULL,
    [copyNumber] [int] NOT NULL,
    [memberNumber] [int] NOT NULL,
    [borrowedDate] [datetime] NOT NULL,
    [dueDate] [datetime] NOT NULL,
    [returnedDate] [datetime] NULL,
    [fineAmount] [money] NULL,
    [numberRenew] [int] NULL,
    CONSTRAINT [PK_CirculatedCopy] PRIMARY KEY CLUSTERED ([circulatedCopyId] ASC),
    CONSTRAINT [FK_CirculatedCopy_Copy] FOREIGN KEY ([copyNumber]) REFERENCES [Copy]([copyNumber]),
    CONSTRAINT [FK_CirculatedCopy_Member] FOREIGN KEY ([memberNumber]) REFERENCES [Member]([memberNumber]),
    CONSTRAINT [CK_CirculatedCopy_DueDate] CHECK ([dueDate] >= [borrowedDate]),
    CONSTRAINT [CK_CirculatedCopy_NumberRenew] CHECK ([numberRenew] BETWEEN 0 AND 3)
);
GO

-- =====================================================
-- 5. BẢNG Reservation
-- =====================================================
CREATE TABLE [dbo].[Reservation](
    [reservationID] [int] IDENTITY(1,1) NOT NULL,
    [memberNumber] [int] NOT NULL,
    [bookNumber] [int] NOT NULL,
    [date] [datetime] NOT NULL,
    [status] [bit] NOT NULL,
    [ExpiryDate] [date] NOT NULL,
    CONSTRAINT [PK_Reservation] PRIMARY KEY CLUSTERED ([reservationID] ASC),
    CONSTRAINT [FK_Reservation_Book] FOREIGN KEY ([bookNumber]) REFERENCES [Book]([bookNumber]),
    CONSTRAINT [FK_Reservation_Member] FOREIGN KEY ([memberNumber]) REFERENCES [Member]([memberNumber])
);
GO

-- =====================================================
-- 6. CHỈ MỤC (Indexes)
-- =====================================================
CREATE INDEX IX_CirculatedCopy_copyNumber ON CirculatedCopy(copyNumber);
CREATE INDEX IX_CirculatedCopy_memberNumber ON CirculatedCopy(memberNumber);
CREATE INDEX IX_CirculatedCopy_borrowedDate ON CirculatedCopy(borrowedDate);
CREATE INDEX IX_CirculatedCopy_dueDate ON CirculatedCopy(dueDate);
CREATE INDEX IX_CirculatedCopy_returnedDate ON CirculatedCopy(returnedDate);
CREATE INDEX IX_Member_Name ON Member(name);
CREATE INDEX IX_Member_Email ON Member(email);
CREATE INDEX IX_Reservation_memberNumber ON Reservation(memberNumber);
CREATE INDEX IX_Reservation_bookNumber ON Reservation(bookNumber);
CREATE INDEX IX_Reservation_status ON Reservation(status);
CREATE INDEX IX_Reservation_ExpiryDate ON Reservation(ExpiryDate);
GO

-- =====================================================
-- 7. TRIGGER cập nhật TotalCopies, AvailableCopies
-- =====================================================
CREATE TRIGGER trg_UpdateBookCopies ON Copy
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    WITH CopyStats AS (
        SELECT bookNumber,
               COUNT(*) AS TotalCopies,
               SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) AS AvailableCopies
        FROM Copy
        GROUP BY bookNumber
    )
    UPDATE b
    SET TotalCopies = cs.TotalCopies,
        AvailableCopies = cs.AvailableCopies
    FROM Book b
    INNER JOIN CopyStats cs ON b.bookNumber = cs.bookNumber;
END;
GO

-- Trigger cập nhật trạng thái bản sao khi mượn/trả (dùng returnedDate)
CREATE TRIGGER trg_UpdateCopyStatus ON CirculatedCopy
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Cập nhật trạng thái bản sao thành 2 (Đã mượn) khi có bản ghi mới chưa trả
    UPDATE c
    SET Status = 2
    FROM Copy c
    INNER JOIN inserted i ON c.copyNumber = i.copyNumber
    WHERE i.returnedDate IS NULL;
    
    -- Cập nhật trạng thái bản sao thành 1 (Có sẵn) khi bản ghi được trả
    UPDATE c
    SET Status = 1
    FROM Copy c
    INNER JOIN inserted i ON c.copyNumber = i.copyNumber
    WHERE i.returnedDate IS NOT NULL;
END;
GO

-- =====================================================
-- 8. VIEW thống kê
-- =====================================================
CREATE VIEW vw_BorrowStatistics AS
SELECT
    m.memberNumber,
    m.name AS MemberName,
    COUNT(cc.circulatedCopyId) AS TotalBorrowed,
    SUM(CASE WHEN cc.returnedDate IS NULL THEN 1 ELSE 0 END) AS CurrentlyBorrowed,
    SUM(CASE WHEN cc.dueDate < GETDATE() AND cc.returnedDate IS NULL THEN 1 ELSE 0 END) AS OverdueCount,
    ISNULL(SUM(cc.fineAmount), 0) AS TotalFine
FROM Member m
LEFT JOIN CirculatedCopy cc ON m.memberNumber = cc.memberNumber
GROUP BY m.memberNumber, m.name;
GO

CREATE VIEW vw_BookInventory AS
SELECT
    b.bookNumber,
    b.title,
    b.authors,
    b.publisher,
    b.ISBN,
    b.PublishedYear,
    b.TotalCopies,
    b.AvailableCopies,
    (b.TotalCopies - b.AvailableCopies) AS BorrowedCopies
FROM Book b;
GO

-- =====================================================
-- 9. CHÈN DỮ LIỆU MẪU (đã chỉnh sửa để tránh lỗi)
-- =====================================================
SET IDENTITY_INSERT [dbo].[Book] ON;
INSERT [dbo].[Book] ([title], [authors], [publisher], [bookNumber], [ISBN], [PublishedYear]) VALUES
(N'The Hunger Games', N'Suzanne Collins', N'Scholastic', 1, N'9780439023481', 2008),
(N'1984', N'George Orwell', N'ABC Group', 2, N'9780451524935', 1949),
(N'Animal Farm', N'George Orwell', N'Unknown Cop', 3, N'9780451526342', 1945),
(N'Cosmos', N'Carl Sagan', N'Ballantine Books', 5, N'9780345539434', 1980),
(N'Coraline', N'Neil Gaiman', N'ABC Group', 6, N'9780380977789', 2002);
SET IDENTITY_INSERT [dbo].[Book] OFF;
GO

SET IDENTITY_INSERT [dbo].[Member] ON;
INSERT [dbo].[Member] ([memberNumber], [name], [sex], [address], [telephone], [email], [RegistrationDate], [MemberStatus], [MembershipType], [MaxBorrowLimit]) VALUES
(1, N'Nguyen Tuan Ngoc', 1, N'31 Khuong Thuong', N'0336081795', N'ngocnthe141341@fpt.edu.vn', '2020-01-01', 1, 1, 5),
(2, N'Hoang Thuy Tien', 0, N'52 Thach Hoa', N'0335824852', N'tienkami123@gmail.com', '2020-01-01', 1, 2, 7),
(3, N'Le Anh Tuan', 1, N'56 Tran Phu', N'0389554555', N'anhtuanlee56@gmail.com', '2020-01-01', 1, 1, 5),
(4, N'Ha Hong Son', 1, N'Dai Hoc FPT', N'0335614574', N'sonhh123@gmail.com', '2020-01-01', 1, 1, 5);
SET IDENTITY_INSERT [dbo].[Member] OFF;
GO

SET IDENTITY_INSERT [dbo].[Copy] ON;
INSERT [dbo].[Copy] ([copyNumber], [bookNumber], [sequenceNumber], [type], [price], [Status], [AcquisitionDate], [PurchasePrice]) VALUES
(1, 1, 1, 1, 50000.0000, 2, '2020-01-01', 45000),
(2, 1, 2, 1, 50000.0000, 2, '2020-01-01', 45000),
(3, 2, 1, 1, 70000.0000, 2, '2020-01-01', 60000),
(4, 2, 2, 0, 75000.0000, 1, '2020-01-01', 68000);
SET IDENTITY_INSERT [dbo].[Copy] OFF;
GO

SET IDENTITY_INSERT [dbo].[CirculatedCopy] ON;
INSERT [dbo].[CirculatedCopy] ([circulatedCopyId], [copyNumber], [memberNumber], [borrowedDate], [dueDate], [returnedDate], [fineAmount], [numberRenew]) VALUES
(14, 1, 1, '2020-07-26T08:46:55.410', '2020-08-09T08:46:55.410', '2020-07-26T10:22:39.263', 0.0000, 0),
(15, 2, 1, '2020-07-26T08:46:55.410', '2020-08-09T08:46:55.410', '2020-07-26T10:25:22.043', 0.0000, 0),
(16, 1, 1, '2020-07-26T10:27:24.963', '2020-08-09T10:27:24.963', '2020-07-26T10:27:53.633', 0.0000, 0),
(17, 2, 1, '2020-07-26T10:27:24.963', '2020-08-09T10:27:24.963', '2020-07-26T10:28:39.470', 0.0000, 0),
(18, 1, 2, '2020-07-26T14:51:30.813', '2020-08-09T14:51:30.813', '2020-07-26T14:56:43.533', 0.0000, 0),
(19, 2, 2, '2020-07-26T14:51:30.813', '2020-10-18T14:51:30.813', NULL, NULL, 3),
(20, 1, 1, '2020-07-26T14:57:21.437', '2020-08-09T14:57:21.437', '2020-07-26T21:31:56.470', 0.0000, 0),
(21, 3, 2, '2020-07-26T21:29:53.690', '2020-11-01T21:29:53.690', NULL, NULL, 3),
(22, 1, 3, '2020-07-26T21:35:53.257', '2020-08-23T21:35:53.257', NULL, NULL, 1);
SET IDENTITY_INSERT [dbo].[CirculatedCopy] OFF;
GO

SET IDENTITY_INSERT [dbo].[Reservation] ON;
INSERT [dbo].[Reservation] ([reservationID], [memberNumber], [bookNumber], [date], [status], [ExpiryDate]) VALUES
(1, 1, 1, '2020-07-26T14:55:54.837', 1, '2020-08-02'),
(2, 3, 1, '2020-07-26T21:30:48.783', 1, '2020-08-02');
SET IDENTITY_INSERT [dbo].[Reservation] OFF;
GO

-- =====================================================
-- 10. CHẠY TRIGGER ĐỂ CẬP NHẬT SỐ LƯỢNG SÁCH LẦN ĐẦU
-- =====================================================
-- Trigger đã tự động chạy khi insert, nhưng để đảm bảo ta gọi thủ công
UPDATE Book SET TotalCopies = TotalCopies; -- kích hoạt trigger
GO

-- =====================================================
-- KIỂM TRA KẾT QUẢ
-- =====================================================
SELECT * FROM Book;
SELECT * FROM Member;
SELECT * FROM Copy;
SELECT * FROM CirculatedCopy;
SELECT * FROM Reservation;
SELECT * FROM vw_BookInventory;
SELECT * FROM vw_BorrowStatistics;
GO
ALTER TABLE Copy ADD Status INT NOT NULL DEFAULT 1;

SELECT 
    b.bookNumber, 
    b.title, 
    b.authors, 
    b.publisher,
    ISNULL((
        SELECT TOP 1 price 
        FROM Copy 
        WHERE bookNumber = b.bookNumber 
        ORDER BY copyNumber
    ), 0) AS Price,
    ISNULL((
        SELECT TOP 1 
            CASE type 
                WHEN 0 THEN N'Thường' 
                WHEN 1 THEN N'Tham khảo' 
                ELSE N'Không xác định' 
            END
        FROM Copy 
        WHERE bookNumber = b.bookNumber 
        ORDER BY copyNumber
    ), N'Không có') AS TypeName,
    COUNT(c.copyNumber) AS TotalCopies,
    SUM(CASE WHEN c.Status = 1 THEN 1 ELSE 0 END) AS AvailableCopies
FROM Book b
LEFT JOIN Copy c ON b.bookNumber = c.bookNumber
GROUP BY b.bookNumber, b.title, b.authors, b.publisher
ORDER BY b.bookNumber;