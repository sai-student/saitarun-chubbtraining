CREATE DATABASE EmployeeDB;
GO
USE EmployeeDB;
GO

CREATE TABLE Employees(
	EmployeeID INT PRIMARY KEY IDENTITY(1,1),
	EmployeeName VARCHAR(100) NOT NULL,
	Department VARCHAR(50),
	Salary DECIMAL(10,2),
	City VARCHAR(50),
	JoiningDate DATE
);

INSERT INTO Employees
(EmployeeName,Department,Salary,City,JoiningDate)
VALUES
('Rahul Sharma','IT',65000,'Hyderabad','2024-01-15');

SELECT TOP(1000) [EmployeeID]
      ,[EmployeeName]
      ,[Department]
      ,[Salary]
      ,[City]
      ,[JoiningDate]
  FROM [EmployeeDB].[dbo].[Employees]


  INSERT INTO Employees
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');



select * from Employees;
select employeename,Department from Employees;

select * from Employees
where department='IT';


select * from Employees
where Salary>60000;

select * from Employees
where Salary>60000 and City='Hyderabad';


update Employees
set salary=70000
where EmployeeID=1;

update Employees
set salary=70000,city='Hyderabad'
where EmployeeID=1;


DELETE FROM Employees
where EmployeeID=5;

DELETE FROM Employees
where city='Delhi';

select * from employees
where department='Finance';

select * from employees
where salary>50000;


select * from employees
where City='Bangalore';