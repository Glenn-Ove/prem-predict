Prem Predict

A football prediction platform built with React, TypeScript and ASP.NET Core.

Tech Stack
Frontend
React
TypeScript
Vite
Backend
C#
ASP.NET Core Web API
Entity Framework Core
Database
PostgreSQL
Infrastructure
Docker
Docker Compose
Project Structure
text
prem-predict/
├── frontend/          # React application
├── backend/           # ASP.NET Core API
├── infrastructure/    # Docker and infrastructure configuration
├── .gitignore
└── README.md

Getting Started
Frontend
bash
cd frontend
npm install
npm run dev

Backend
bash
cd backend
dotnet run --project PremPredict.Api

Development

The project is maintained as a monorepo, with frontend and backend applications in the same Git repository.