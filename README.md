SI, Tengo otro proyecto en curso, entonces ¿Porqué no termino primero ese? La respuesta es, soy muy inquieto.

CREATE DATABASE PrestaYa
USE PrestaYa
GO

-- CREATE
CREATE TABLE Clients(
	id_client INT PRIMARY KEY IDENTITY (1,1),
	ssn NVARCHAR(20) NOT NULL,
	name NVARCHAR(100) NOT NULL, 
	phone NVARCHAR(11) NOT NULL, 
	email NVARCHAR(50),
	qualification DECIMAL (3,2)
)

CREATE TABLE Loans(
	id_loan INT PRIMARY KEY IDENTITY (1,1),
	id_lender INT NOT NULL, 
	id_borrower INT NULL,
	amount DECIMAL(13, 3) NOT NULL,
	interest INT,
	months INT,
	monthly_payment DECIMAL(13, 3) NOT NULL, -- si si sii
	start_date DATE NOT NULL,
	total_debt DECIMAL(13, 3),
	remaining_balance DECIMAL(13, 3),
	state NVARCHAR(20)
)

CREATE TABLE Payments(
	id_payment INT PRIMARY KEY IDENTITY(1,1),
	id_loan INT NOT NULL,
	payment_date DATE NOT NULL,
	payment_amount DECIMAL(13, 3) NOT NULL,
)


-- SELECT
SELECT * FROM Clients
SELECT * FROM Loans
SELECT * FROM Payments


-- CREATE PROCEDURE FOR SEARCH THE LOAN FROM THE CLIENT
CREATE PROCEDURE sp_SearchLoans
	@id_borrower INT
	AS
	SELECT L.id_loan, CB.name AS borrower, L.amount, L.interest, L.months, 
		L.monthly_payment, L.start_date, L.total_debt, L.remaining_balance, L.state
	FROM Clients AS CB INNER JOIN Loans AS L ON CB.id_client = L.id_borrower
	WHERE L.id_borrower = @id_borrower
	
-- PROCEDURE FOR SEARCH DE PAYMENTS
CREATE PROCEDURE sp_SearchPayments
	@id_loan INT
	AS
	SELECT P.id_payment, L.id_loan, L.id_borrower, L.id_lender, 
		P.payment_date, P.payment_amount
	FROM Loans AS L INNER JOIN Payments AS P ON L.id_loan = P.id_loan
	WHERE P.id_loan = @id_loan
