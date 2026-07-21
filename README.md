```markdown
# MiniBankApi

A secure and scalable Banking REST API built with ASP.NET Core Web API. This project demonstrates backend development best practices including layered architecture, Repository Pattern, Service Layer, JWT Authentication, FluentValidation, and Global Exception Handling.

---

## Features

- User Registration
- User Login
- JWT Authentication
- Account Creation
- Deposit Funds
- Withdraw Funds
- Transfer Funds
- Transaction History
- Input Validation
- Global Exception Handling
- Password Hashing
- Duplicate Email and Username Validation

---

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- Swagger

---

## Project Structure

MiniBankApi
│
├── Controllers
├── Data
├── DTOs
├── Exceptions
├── Interfaces
├── Middleware
├── Models
├── Repositories
├── Services
└── Validators

---

## Authentication

The API uses JWT Bearer Authentication.

Available endpoints:

POST /api/auth/register

POST /api/auth/login

After login, copy the token and authorize using Swagger.

Authorization:

Bearer YOUR_TOKEN

---

## Main Endpoints

### Authentication

POST /api/auth/register

POST /api/auth/login

### Accounts

POST /api/accounts

POST /api/accounts/{accountNumber}/deposit

POST /api/accounts/{accountNumber}/withdraw

POST /api/accounts/transfer

GET /api/accounts/{accountNumber}/transactions

---

## Validation

Validation is implemented using FluentValidation.

Examples:

- Account name is required.
- Initial deposit must be greater than zero.
- Deposit amount must be greater than zero.
- Withdrawal amount must be greater than zero.
- Transfer amount must be greater than zero.
- Cannot transfer to the same account.

---

## Security

- Password hashing using ASP.NET Core PasswordHasher
- JWT Authentication
- Duplicate email validation
- Duplicate username validation
- Protected endpoints using JWT Bearer tokens

---

## Error Handling

Global exception middleware handles:

- BadRequestException
- NotFoundException
- InsufficientFundsException
- UnauthorizedAccessException

---

## Future Improvements

- Clean Architecture
- Generic Repository
- AutoMapper
- CQRS with MediatR
- Docker Support
- Redis Caching
- Azure Deployment
- Serilog Logging

## Roadmap

- [x] User Registration
- [x] User Login
- [x] JWT Authentication
- [x] Account Creation
- [x] Deposit
- [x] Withdraw
- [x] Transfer
- [x] Transaction History
- [x] FluentValidation
- [x] Global Exception Handling
- [ ] Clean Architecture
- [ ] Generic Repository
- [ ] AutoMapper
- [ ] Docker
- [ ] Azure Deployment
- [ ] Redis Caching

---

## Author

Sunday Adegboye

Backend Developer (.NET)
```
