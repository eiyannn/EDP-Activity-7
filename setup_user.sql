-- ═══════════════════════════════════════════════════════════════
--  setup_users.sql
--  Run this in MySQL Workbench against your LibraryManagementSystem DB
--  Creates the Users table and inserts a default admin account
-- ═══════════════════════════════════════════════════════════════

USE LibraryManagementSystem;
 
-- ── Create Users table ────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Users (
    id         INT          AUTO_INCREMENT PRIMARY KEY,
    fullname   VARCHAR(100) NOT NULL,
    username   VARCHAR(50)  NOT NULL UNIQUE,
    password   VARCHAR(255) NOT NULL,
    email      VARCHAR(100) NOT NULL,
    status     ENUM('active','inactive') NOT NULL DEFAULT 'active',
    created_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);
 
-- ── Default admin account ─────────────────────────────────────
--  Username : admin
--  Password : password123
INSERT INTO Users (fullname, username, password, email, status)
VALUES ('Administrator', 'admin', 'password123', 'admin@library.com', 'active')
ON DUPLICATE KEY UPDATE id = id;   -- safe to re-run: skips if already exists
 