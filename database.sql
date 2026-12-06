-- ============================================================
--  Student Grade Tracker MVC - PostgreSQL setup
--  Run this once in pgAdmin or psql before starting the app.
-- ============================================================

-- Step 1: create the database (run this line alone first)
-- CREATE DATABASE grade_tracker_mvc_db;

-- Step 2: connect to grade_tracker_mvc_db, then run the rest.

-- Users table  (FR1 - Login and Registration)
CREATE TABLE IF NOT EXISTS users (
    id       SERIAL PRIMARY KEY,
    username VARCHAR(50)  UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL
);

-- Students table  (FR2 - Student Registration)
CREATE TABLE IF NOT EXISTS students (
    id         SERIAL PRIMARY KEY,
    student_code VARCHAR(30)  UNIQUE NOT NULL,
    full_name    VARCHAR(100) NOT NULL,
    course       VARCHAR(100) NOT NULL
);

-- Grades table  (FR3 - Grade Entry)
-- Each row is one subject mark for one student.
-- When a student is deleted, all their grades are deleted too.
CREATE TABLE IF NOT EXISTS grades (
    id         SERIAL PRIMARY KEY,
    student_id INT         NOT NULL REFERENCES students(id) ON DELETE CASCADE,
    subject    VARCHAR(50) NOT NULL,
    mark       INT         NOT NULL CHECK (mark >= 0 AND mark <= 100),
    UNIQUE (student_id, subject)
);

-- Sample data so you can test straight away
INSERT INTO students (student_code, full_name, course) VALUES
    ('STD-001', 'Alice Uwase',    'S3A'),
    ('STD-002', 'Bob Nkurunziza','S3B'),
    ('STD-003', 'Sifa Mukamana', 'S4A')
ON CONFLICT DO NOTHING;

INSERT INTO grades (student_id, subject, mark) VALUES
    (1, 'Mathematics', 78),
    (1, 'English',     65),
    (1, 'Science',     82),
    (2, 'Mathematics', 45),
    (2, 'English',     55),
    (3, 'Mathematics', 90),
    (3, 'Science',     88)
ON CONFLICT DO NOTHING;
