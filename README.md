# ElectronicsStore

Backend pet project for an electronics online store built with ASP.NET Core.

## Goal

Practice backend development with ASP.NET Core using a clean layered architecture and modern .NET development practices.

## Tech Stack

- ASP.NET Core
- .NET 10
- C#
- xUnit
- Git / GitHub

## Project Structure

src/
  ElectronicsStore.Api/
  ElectronicsStore.Application/
  ElectronicsStore.Domain/
  ElectronicsStore.Infrastructure/

tests/
  ElectronicsStore.UnitTests/
  ElectronicsStore.IntegrationTests/

## Architecture

- Domain: core business entities and rules.
- Application: use cases, contracts, application logic.
- Infrastructure: database, external services, technical implementations.
- Api: HTTP API, controllers, middleware, dependency injection.
