CREATE DATABASE JoinsDB;
GO

USE JoinsDB;
GO

CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);


INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');

SELECT e.EmployeeName,d.DepartmentName
from Employees e
inner join departments d
on e.departmentID=d.departmentID;


SELECT e.EmployeeName,d.DepartmentName
from Employees e
left join departments d
on e.departmentID=d.departmentID;

SELECT e.EmployeeName,d.DepartmentName
from Employees e
right join departments d
on e.departmentID=d.departmentID;

SELECT e.EmployeeName,d.DepartmentName
from Employees e
full outer join departments d
on e.departmentID=d.departmentID;

WITH HighSalaryEmployees as(
    select employeeID,Employeename,salary
    from employees
    where salary>60000
)
select * from HighSalaryEmployees;

with employeedetails as(
    select e.employeename,
    e.salary,d.departmentname
    from employees e
    inner join departments d
    on e.departmentid=d.departmentid
)
select * from employeedetails
where departmentname='IT';

CREATE PROCEDURE GetAllEmployees
as
BEGIN
    select * from employees;
end;
GO

Exec GetAllEmployees;


Create procedure GetEmployeesbydepartment
    @DepartmentID INT
AS 
BEGIN
    SELECT * 
    FROM Employees
    where DepartmentID=@DepartmentID;
end;
go
exec GetEmployeesbydepartment 103;


CREATE PROCEDURE GetEmployeesBySalary
    @DepartmentID INT,
    @MinSalary DECIMAL(10,2)
AS
BEGIN
    SELECT *
    FROM Employees
    WHERE DepartmentID = @DepartmentID
      AND Salary > @MinSalary;
END;

EXEC GetEmployeesBySalary 101,60000;

create procedure getminandmax
    @Minsalary DECIMAL(10,2),
    @MaxSalary DECIMAL(10,2)
AS
BEGIN
    SELECT EmployeeName,Salary
    FROM Employees
    where salary between @Minsalary and @MaxSalary;
end;
go
exec getminandmax 45000,75000;


create procedure getmax
    @Minsalary DECIMAL(10,2)=50000
AS
BEGIN
    SELECT *
    FROM Employees
    where salary>@Minsalary;
end;
go
exec getmax;


create procedure findemployee
    @EmployeeID INT
AS
BEGIN
    IF EXISTS(
        SELECT 1
        FROM Employees
        where EmployeeID=@EmployeeID
    )
    BEGIN
        SELECT *
        FROM Employees
        where EmployeeID=@EmployeeID;
    END
    ELSE
    BEGIN
        PRINT 'Employee not found';
    END
END;
GO
EXEC FindEmployee 1;


CREATE PROCEDURE UpdateEmployeeSalary
    @EmployeeID INT,
    @NewSalary DECIMAL(10,2)
AS
BEGIN
    UPDATE Employees
    SET Salary = @NewSalary
    WHERE EmployeeID = @EmployeeID;
END;

EXEC UpdateEmployeeSalary 1,70000;

create database BankingDB;
GO
USE BankingDB;
GO
CREATE TABLE Accounts(
    AccountID INT PRIMARY KEY,
    AccountHolder VARCHAR(100),
    Balance DECIMAL(12,2)
);

INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;


BEGIN TRANSACTION;
UPDATE Accounts
SET Balance =Balance-10000
WHERE AccountID=101;

UPDATE ACCOUNTS
SET Balance=Balance+10000
where AccountID=102;

COMMIT TRANSACTION;
SELECT * FROM Accounts;
