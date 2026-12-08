# RecipeHub

Aplicação de receitas com API ASP.NET Core e frontend Angular.

## Estrutura

- Backend — API, domínio, dados e testes
- Frontend/ — aplicação Angular (projeto recipe-hub, código em Frontend/src): catálogo, receitas, sessão e administração

## Pré-requisitos

- SDK .NET 10
- SQL Server local, com autenticação Windows
- Node.js e npm (só para o frontend)

## Backend

Na pasta da API:

powershell
cd Backend\src\Rumos.RecipeHub.WebAPI
dotnet run


A API fica disponível em:

- https://localhost:7037
- http://localhost:5031


A base RecipeHub é criada na primeira execução. O SQL Server tem de estar a correr em `localhost`.


## Frontend

O cliente chama a API em https://localhost:7037/api. Arranca primeiro o backend.

powershell
cd Frontend
npm install
npm start

A aplicação abre em http://localhost:4200.