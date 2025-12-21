CREATE DATABASE CrystalStore;

go
USE CrystalStore;

CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL
);

CREATE TABLE Companies (
    CompanyID INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName VARCHAR(150) NOT NULL
);

CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName VARCHAR(200) NOT NULL,
    CategoryID INT NOT NULL,
    CompanyID INT,
    Description TEXT,
    Price DECIMAL(10,2) NOT NULL,
    ImageURL VARCHAR(500),
    LastUpdate DATE,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    FOREIGN KEY (CompanyID) REFERENCES Companies(CompanyID)
);

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(150) NOT NULL,
    Phone VARCHAR(20),
    Email VARCHAR(200),
    Address VARCHAR(250)
);
ALTER TABLE Customers
ADD BirthDate DATE;

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATE NOT NULL,
    TotalPayment DECIMAL(10,2),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE OrderDetails (
    OrderDetailsID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

------------------------------------------------------------
-- 1. קטגוריות
------------------------------------------------------------
INSERT INTO Categories (CategoryName) VALUES
(' לבית'),
('לרכב'),
('למשרד');

------------------------------------------------------------
-- 2. חברות
------------------------------------------------------------
INSERT INTO Companies (CompanyName) VALUES
('CrystalLux'),
('ShinyDecor'),
('ElegantGems');

------------------------------------------------------------
-- 3. מוצרים
------------------------------------------------------------
-- קטגוריה: בית
INSERT INTO Products (ProductName, CategoryID, CompanyID, Description, Price, ImageURL, LastUpdate) VALUES
('ינשוף קריסטל זוהר', 1, 1, 'פיסת קריסטל מעוצבת בדמות ינשוף כסוף מבריק עם רמת גימור גבוהה.', 180.00, 'D:\project\images\home\ינשוף.png', '2025-11-10'),
('טווס יוקרתי צבעוני', 1, 2, 'טווס מרהיב עשוי קריסטל, בעל נוצות צבעוניות המשדרגות כל חלל בבית.', 240.00, 'D:\project\images\home\טווס.png', '2025-11-10'),
('דובי קריסטל מחבק', 1, 3, 'דובי קטן ומתוק בעיצוב קריסטלי מושלם – תוספת חמה למדף.', 160.00, 'D:\project\images\home\דובי.png', '2025-11-10'),
('זוג דובונים עם לב', 1, 1, 'זוג דובוני קריסטל אוחזים בלב אדום – מתאים כמתנה ביתית מושלמת.', 260.00, 'D:\project\images\home\זוג דובונים עם לב.jpg', '2025-11-10'),
('זוג דובדבנים אדומים', 1, 2, 'דקורציית קריסטל ייחודית בצורת זוג דובדבנים אדומים מבריקים.', 190.00, 'D:\project\images\home\דובדבנים.png', '2025-11-10'),
('ברבורים נוצצים', 1, 3, 'זוג ברבורים מעוצבים מקריסטל המשדרים רומנטיקה ויוקרה לבית.', 270.00, 'D:\project\images\home\ברבורים.png', '2025-11-10'),
('ארנב קריסטל לבן', 1, 1, 'ארנבון קריסטל לבן ועדין עם נגיעה אלגנטית של יוקרה.', 150.00, 'D:\project\images\home\ארנב.png', '2025-11-10'),
('אריה מלכותי', 1, 2, 'פסלון אריה מרשים מקריסטל צבעוני – תוספת מלכותית לכל חלל.', 320.00, 'D:\project\images\home\אריה.png', '2025-11-10'),
('עץ מזל אגת כחול', 1, 3, 'עץ מזל עשוי קריסטלים כחולים מרהיבים, מוסיף שלווה ואנרגיה חיובית.', 210.00, 'D:\project\images\home\אגרטל.png', '2025-11-10'),
('ציפור על גזע', 1, 1, 'פסלון מרשים של ציפור מנצנצת על גזע עץ – נוכחות אלגנטית לבית.', 260.00, 'D:\project\images\home\ציפור על גזע.png', '2025-11-10'),
('פרח ורוד עדין', 1, 2, 'פרח קריסטל ורוד עם עלי כותרת מעוצבים בקפידה – תוספת רכה ומרגיעה.', 170.00, 'D:\project\images\home\פרפר.png', '2025-11-10'),
('פרח לוטוס צבעוני', 1, 3, 'לוטוס קריסטלי מרהיב בצבעים עדינים – סמל של רוגע ויופי.', 200.00, 'D:\project\images\home\פרח2.png', '2025-11-10'),
('פרח קריסטל ירוק', 1, 1, 'פרח קריסטל מיוחד עם עלים ירוקים מבריקים.', 160.00, 'D:\project\images\home\פרח.png', '2025-11-10'),
('פלמינגו צבעוני', 1, 2, 'פסלון פלמינגו מרהיב עם גוונים חיים, מוסיף אופי למרחב.', 290.00, 'D:\project\images\home\פלמינגו.png', '2025-11-10'),
('פיל צבעי קשת', 1, 3, 'פיל מעוצב מקריסטל צבעוני – פריט דקורטיבי בעל נוכחות.', 300.00, 'D:\project\images\home\פיל.png', '2025-11-10'),
('עכביש דקורטיבי', 1, 1, 'דקורציית עכביש ייחודית עם שילוב צבעים מרהיב.', 180.00, 'D:\project\images\home\עכביש.png', '2025-11-10'),
('סוס קריסטל אלגנטי', 1, 2, 'פסלון סוס עשוי קריסטל שקוף ויפהפה, מלא פרטים עדינים.', 270.00, 'D:\project\images\home\סוס.png', '2025-11-10'),
('סוס צבעוני', 1, 3, 'סוס קריסטל צבעוני בעל נוכחות מרשימה וחיות.', 320.00, 'D:\project\images\home\סוס צבעוני.png', '2025-11-10'),
('תרנגול יוקרתי', 1, 1, 'פסלון תרנגול צבעוני ומלא חיים מקריסטל איכותי.', 260.00, 'D:\project\images\home\תרנגול.png', '2025-11-10'),
('תוכי קריסטל', 1, 2, 'תוכי מעוצב מקריסטל בצבעים עזים – מושלם למדף או שולחן ביתי.', 250.00, 'D:\project\images\home\תוכי.png', '2025-11-10');

INSERT INTO Products (ProductName, CategoryID, CompanyID, Description, Price, ImageURL, LastUpdate) VALUES
-- קטגוריה: לרכב
('מובייל רכב – רכב זהוב', 2, 1, 'מובייל יוקרתי בצורת רכב זהוב לתלייה ברכב.', 75.00, 'D:\project\images\car\רכב.png', '2025-11-10'),
('מובייל רכב – פרח צבעוני', 2, 2, 'מובייל עם פרח צבעוני יפהפה לתלייה ברכב.', 60.00, 'D:\project\images\car\פרח צבעוני.png', '2025-11-10'),
('מובייל רכב – תליון פרח', 2, 3, 'תליון פרח מעוצב לתלייה ברכב.', 65.00, 'D:\project\images\car\פרח מתלה.png', '2025-11-10'),
('פנינים עם תליון תפוח', 2, 1, 'פנינים דקורטיביות עם תליון בצורת תפוח לתלייה ברכב.', 55.00, 'D:\project\images\car\פנינים עם תפוח.png', '2025-11-10'),
('מפיץ ריח לרכב יוקרתי', 2, 2, 'מפיץ ריח מעוצב מקריסטל לרכב.', 120.00, 'D:\project\images\car\מפיץ ריח.png', '2025-11-10'),
('מפיץ ריח גבוה', 2, 3, 'מפיץ ריח גבוה ואיכותי לרכב.', 110.00, 'D:\project\images\car\מפיץ ריח גבוה.png', '2025-11-10'),
('מפזר ריח עם פרפר', 2, 1, 'מפזר ריח עם דקורציה של פרפר לרכב.', 95.00, 'D:\project\images\car\מפזר ריח פרפר.png', '2025-11-10'),
('מחזיק מפתחות כחול', 2, 2, 'מחזיק מפתחות מעוצב בצבע כחול לרכב.', 40.00, 'D:\project\images\car\מחזיק דולפין כחול.png', '2025-11-10'),

-- קטגוריה: שולחן עבודה
('עט יוקרתי ירוק', 3, 1, 'עט יוקרתי בצבע ירוק עם נגיעות זהב.', 30.00, 'D:\project\images\office\עט ירוק.png', '2025-11-10'),
('סוס מים דקורטיבי', 3, 2, 'כדור מים מעוצב עם סוס יוקרתי למשרד.', 55.00, 'D:\project\images\office\סוס במים.png', '2025-11-10'),
('מפזר ריח למשרד', 3, 3, 'מפזר ריח קטן ואלגנטי למשרד.', 90.00, 'D:\project\images\office\מפזר ריח למשרד.png', '2025-11-10'),
('מעמד לעטים שקוף', 3, 1, 'מעמד שקוף ויוקרתי לאחסון עטים.', 45.00, 'D:\project\images\office\מעמד לעטים.png', '2025-11-10'),
('מעמד לדפים', 3, 2, 'מעמד מודרני לקריאת דפים ושמירתם.', 70.00, 'D:\project\images\office\מעמד לדפים.png', '2025-11-10'),
('מעמד כדור הארץ', 3, 3, 'מעמד דקורטיבי בצורת כדור הארץ לשולחן העבודה.', 150.00, 'D:\project\images\office\מעמד כדור הארץ.png', '2025-11-10'),
('כוסיות לעטים', 3, 1, 'סט כוסיות דקורטיביות לאחסון עטים במשרד.', 55.00, 'D:\project\images\office\כוסיות לעטים.png', '2025-11-10'),
('כדור הארץ שולחני', 3, 2, 'כדור הארץ דקורטיבי קטן לשולחן העבודה.', 85.00, 'D:\project\images\office\כדור הארץ.png', '2025-11-10'),
('אחסון עטים יוקרתי', 3, 3, 'מחזיק עטים מעוצב מקריסטל לשולחן העבודה.', 95.00, 'D:\project\images\office\אחסון עטים.png', '2025-11-10'),
('פרפר למשרד', 3, 1, 'דקורציה בצורת פרפר למעמד עטים.', 35.00, 'D:\project\images\office\פרפר למשרד.png', '2025-11-10'),
('סט עטים יוקרתי', 3, 2, 'סט עטים דקורטיבי יוקרתי למשרד.', 65.00, 'D:\project\images\office\עטים.png', '2025-11-10'),
('סט עטים משובצים', 3, 3, 'סט עטים משובצים לנראות יוקרתית.', 75.00, 'D:\project\images\office\עטים משובצים.png', '2025-11-10'),
('סט עטים מוזהבים', 3, 1, 'סט עטים מוזהבים אלגנטיים למשרד.', 80.00, 'D:\project\images\office\עטים מוזהבים.png', '2025-11-10'),
('עט עם מעמד', 3, 2, 'עט עם מעמד דקורטיבי לשולחן העבודה.', 50.00, 'D:\project\images\office\עט עם מעמד.png', '2025-11-10');


------------------------------------------------------------
-- 4. לקוחות
------------------------------------------------------------
INSERT INTO Customers (FullName, Phone, Email, Address, BirthDate) VALUES
('אפרת כהן', '050-1234567', 'efrat@example.com', 'רחוב הנשיא 12, תל אביב', '1995-03-12'),
('דניאל לוי', '052-9876543', 'daniel@example.com', 'רחוב השקד 5, ירושלים', '1990-07-22'),
('נועה ברק', '054-5671234', 'noa@example.com', 'רחוב הדקל 22, חיפה', '1998-01-05'),
('רותם כהן', '050-1112233', 'rotem@example.com', 'רחוב הדקל 10, תל אביב', '1996-06-18'),
('יוסי אביטל', '052-3344556', 'yossi@example.com', 'רחוב התמר 8, רמת גן', '1988-11-30'),
('מאיה שפירא', '054-9988776', 'maya@example.com', 'רחוב הרימון 15, חיפה', '1992-09-14'),
('אלון פרידמן', '053-7766554', 'alon@example.com', 'רחוב השקד 3, ירושלים', '1985-02-20'),
('נועה לוי', '050-4455667', 'noa.levi@example.com', 'רחוב האקליפטוס 12, ראשון לציון', '1999-12-07'),
('דודו ישראלי', '052-6677889', 'dudu@example.com', 'רחוב הזית 7, פתח תקווה', '1991-04-25'),
('ענת ברק', '054-2233445', 'anat@example.com', 'רחוב התפוז 19, נתניה', '1997-08-16'),
('אורי כהן', '050-8899001', 'uri@example.com', 'רחוב החרוב 21, רעננה', '1993-05-03');


------------------------------------------------------------
-- 5. קניה
------------------------------------------------------------
INSERT INTO Orders (CustomerID, OrderDate, TotalPayment) VALUES
(1, '2025-11-10', 488.90),
(2, '2025-11-11', 79.50),
(3, '2025-11-12', 149.00);

------------------------------------------------------------
-- 6. פרטי קניה
------------------------------------------------------------
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES
(1, 1, 1),
(1, 4, 1),
(2, 2, 1),
(3, 3, 1),
(1, 1, 1),
(1, 4, 1),
(2, 2, 1),
(3, 3, 1),
(1, 1, 1),
(1, 4, 1),
(2, 2, 1),
(3, 3, 1);


UPDATE Products SET ImageURL='images/office/עט ירוק.png' WHERE ProductName=N'עט יוקרתי ירוק';
UPDATE Products SET ImageURL='images/office/סוס במים.png' WHERE ProductName=N'סוס מים דקורטיבי';
UPDATE Products SET ImageURL='images/office/מפזר ריח למשרד.png' WHERE ProductName=N'מפזר ריח למשרד';
UPDATE Products SET ImageURL='images/office/מעמד לעטים.png' WHERE ProductName=N'מעמד לעטים שקוף';
UPDATE Products SET ImageURL='images/office/מעמד לדפים.png' WHERE ProductName=N'מעמד לדפים';
UPDATE Products SET ImageURL='images/office/מעמד כדור הארץ.png' WHERE ProductName=N'מעמד כדור הארץ';
UPDATE Products SET ImageURL='images/office/כוסיות לעטים.png' WHERE ProductName=N'כוסיות לעטים';
UPDATE Products SET ImageURL='images/office/כדור הארץ.png' WHERE ProductName=N'כדור הארץ שולחני';
UPDATE Products SET ImageURL='images/office/אחסון עטים.png' WHERE ProductName=N'אחסון עטים יוקרתי';
UPDATE Products SET ImageURL='images/office/פרפר למשרד.png' WHERE ProductName=N'פרפר למשרד';
UPDATE Products SET ImageURL='images/office/עטים.png' WHERE ProductName=N'סט עטים יוקרתי';
UPDATE Products SET ImageURL='images/office/עטים משובצים.png' WHERE ProductName=N'סט עטים משובצים';
UPDATE Products SET ImageURL='images/office/עטים מוזהבים.png' WHERE ProductName=N'סט עטים מוזהבים';
UPDATE Products SET ImageURL='images/office/עט עם מעמד.png' WHERE ProductName=N'עט עם מעמד';

UPDATE Products SET ImageURL='images/car/רכב.png' WHERE ProductName=N'מובייל רכב – רכב זהוב';
UPDATE Products SET ImageURL='images/car/פרח צבעוני.png' WHERE ProductName=N'מובייל רכב – פרח צבעוני';
UPDATE Products SET ImageURL='images/car/פרח מתלה.png' WHERE ProductName=N'מובייל רכב – תליון פרח';
UPDATE Products SET ImageURL='images/car/פנינים עם תפוח.png' WHERE ProductName=N'פנינים עם תליון תפוח';
UPDATE Products SET ImageURL='images/car/מפיץ ריח.png' WHERE ProductName=N'מפיץ ריח לרכב יוקרתי';
UPDATE Products SET ImageURL='images/car/מפיץ ריח גבוה.png' WHERE ProductName=N'מפיץ ריח גבוה';
UPDATE Products SET ImageURL='images/car/מפזר ריח פרפר.png' WHERE ProductName=N'מפזר ריח עם פרפר';
UPDATE Products SET ImageURL='images/car/מחזיק דולפין כחול.png' WHERE ProductName=N'מחזיק מפתחות כחול';

UPDATE Products SET ImageURL='images/home/ינשוף.png' WHERE ProductName=N'ינשוף קריסטל זוהר';
UPDATE Products SET ImageURL='images/home/טווס.png' WHERE ProductName=N'טווס יוקרתי צבעוני';
UPDATE Products SET ImageURL='images/home/דובי.png' WHERE ProductName=N'דובי קריסטל מחבק';
UPDATE Products SET ImageURL='images/home/זוג דובונים עם לב.jpg' WHERE ProductName=N'זוג דובונים עם לב';
UPDATE Products SET ImageURL='images/home/דובדבנים.png' WHERE ProductName=N'זוג דובדבנים אדומים';
UPDATE Products SET ImageURL='images/home/ברבורים.png' WHERE ProductName=N'ברבורים נוצצים';
UPDATE Products SET ImageURL='images/home/ארנב.png' WHERE ProductName=N'ארנב קריסטל לבן';
UPDATE Products SET ImageURL='images/home/אריה.png' WHERE ProductName=N'אריה מלכותי';
UPDATE Products SET ImageURL='images/home/אגרטל.png' WHERE ProductName=N'עץ מזל אגת כחול';
UPDATE Products SET ImageURL='images/home/ציפור על גזע.png' WHERE ProductName=N'ציפור על גזע';
UPDATE Products SET ImageURL='images/home/פרפר.png' WHERE ProductName=N'פרח ורוד עדין';
UPDATE Products SET ImageURL='images/home/פרח2.png' WHERE ProductName=N'פרח לוטוס צבעוני';
UPDATE Products SET ImageURL='images/home/פרח.png' WHERE ProductName=N'פרח קריסטל ירוק';
UPDATE Products SET ImageURL='images/home/פלמינגו.png' WHERE ProductName=N'פלמינגו צבעוני';
UPDATE Products SET ImageURL='images/home/פיל.png' WHERE ProductName=N'פיל צבעי קשת';
UPDATE Products SET ImageURL='images/home/עכביש.png' WHERE ProductName=N'עכביש דקורטיבי';
UPDATE Products SET ImageURL='images/home/סוס.png' WHERE ProductName=N'סוס קריסטל אלגנטי';
UPDATE Products SET ImageURL='images/home/סוס צבעוני.png' WHERE ProductName=N'סוס צבעוני';
UPDATE Products SET ImageURL='images/home/תרנגול.png' WHERE ProductName=N'תרנגול יוקרתי';
UPDATE Products SET ImageURL='images/home/תוכי.png' WHERE ProductName=N'תוכי קריסטל';


CREATE TABLE ShoppingCart (
    ShoppingCartID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    StartDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalPrice DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
