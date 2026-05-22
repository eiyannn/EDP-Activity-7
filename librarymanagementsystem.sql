USE LibraryManagementSystem;

-- 1. Books Table (Inventory)
CREATE TABLE IF NOT EXISTS Books (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    author VARCHAR(100) NOT NULL,
    status ENUM('available', 'borrowed', 'lost') DEFAULT 'available'
);

-- 2. Loans Table (Borrowing Transaction linked to Users)
CREATE TABLE IF NOT EXISTS Loans (
    id INT AUTO_INCREMENT PRIMARY KEY,
    book_id INT NOT NULL,
    user_id INT NOT NULL,
    loan_date DATETIME DEFAULT CURRENT_TIMESTAMP,
    due_date DATETIME NOT NULL,
    return_date DATETIME NULL,
    status ENUM('active', 'returned', 'overdue') DEFAULT 'active',
    FOREIGN KEY (book_id) REFERENCES Books(id),
    FOREIGN KEY (user_id) REFERENCES Users(id)
);

-- 3. Fines Table (Sales/Payment linked to Users)
CREATE TABLE IF NOT EXISTS Fines (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    loan_id INT NULL,
    amount DECIMAL(10,2) NOT NULL,
    reason VARCHAR(255) NOT NULL,
    status ENUM('unpaid', 'paid') DEFAULT 'unpaid',
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    paid_at DATETIME NULL,
    FOREIGN KEY (user_id) REFERENCES Users(id),
    FOREIGN KEY (loan_id) REFERENCES Loans(id)
);

-- VIEWS FOR REPORTING AND DASHBOARD
CREATE OR REPLACE VIEW vw_ActiveLoans AS
SELECT l.id AS LoanID, b.title AS Book, u.fullname AS User, l.loan_date, l.due_date 
FROM Loans l
JOIN Books b ON l.book_id = b.id
JOIN Users u ON l.user_id = u.id
WHERE l.status = 'active';

CREATE OR REPLACE VIEW vw_OverdueBooks AS
SELECT l.id AS LoanID, b.title AS Book, u.fullname AS User, l.due_date, DATEDIFF(NOW(), l.due_date) AS DaysLate
FROM Loans l
JOIN Books b ON l.book_id = b.id
JOIN Users u ON l.user_id = u.id
WHERE l.status = 'active' AND l.due_date < NOW();

CREATE OR REPLACE VIEW vw_MemberFinesSummary AS
SELECT f.id AS FineID, u.fullname AS User, f.amount, f.reason, f.status, f.created_at
FROM Fines f
JOIN Users u ON f.user_id = u.id;