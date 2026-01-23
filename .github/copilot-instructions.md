# Copilot Instructions

## General Guidelines
- First general instruction
- Second general instruction

## Code Style
- Use specific formatting rules
- Follow naming conventions

## Project-Specific Rules
- Implement PBKDF2-based `HashPassword`, `VerifyPassword`, and `ReadPassword` methods in `Menu.cs` for sign-up and sign-in functionality. The `VerifyPassword` method is required as it was reported missing. Prefer a package-free PBKDF2 implementation for password hashing instead of external libraries like BCrypt. If the user prefers BCrypt, provide instructions on how to install it.