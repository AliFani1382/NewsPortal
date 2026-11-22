# NewsPortal



**NewsPortal** is a full-stack news platform built with **ASP.NET Core Web API, .NET 9, React, and SQL Server**.



The project provides a complete news publishing platform with user authentication, content management, editorial moderation, comments, reactions, bookmarks, notifications, and an administrative dashboard.



This repository uses a **monorepo structure** to maintain the backend and frontend applications in one place.



## Project Overview



- Full-stack news publishing platform

- JWT-based authentication and role-based authorization

- News submission and editorial review workflow

- Categories, cities, and tags

- News images and media gallery

- Comments and reactions

- Bookmarks and notifications

- User profiles and account management

- Email verification and password reset

- Administrative dashboard and content moderation

- Responsive Persian RTL user interface



## Screenshots



### Home Page



![NewsPortal Home Page](frontend/screenshots/Screenshots.home.png)



### News Details



![News Details](frontend/screenshots/news-detail-gallery-reactions.png)



### Admin Dashboard



![Admin Dashboard](frontend/screenshots/admin-dashboard.png)



### Mobile Interface



![Mobile Home Page](frontend/screenshots/mobile-home.png)



For more screenshots, see the [Frontend Documentation](frontend/README.md).



## Technology Stack



| Backend | Frontend | Database & Tools |

|---|---|---|

| C# | React 19 | SQL Server |

| .NET 9 | Vite | Entity Framework Core |

| ASP.NET Core Web API | JavaScript | Git & GitHub |

| JWT Authentication | CSS | xUnit |

| Repository Pattern | React Router | Moq |

| Unit of Work | Axios | Docker |



## Repository Structure



```text

NewsPortal/

│

├── backend/

│   ├── NewsPortal.API/

│   ├── NewsPortal.Application/

│   ├── NewsPortal.Application.Tests/

│   ├── NewsPortal.Domain/

│   ├── NewsPortal.Infrastructure/

│   ├── NewsPortal.slnx

│   └── README.md

│

├── frontend/

│   ├── public/

│   ├── screenshots/

│   ├── src/

│   ├── package.json

│   └── README.md

│

├── .gitignore

└── README.md

```



## Architecture



The application is organized into two main components:



**Backend**



A layered ASP.NET Core Web API responsible for:



- Business logic and application services

- Authentication and authorization

- Database operations and persistence

- News management and moderation

- API validation and error handling



**Frontend**



A React application responsible for:



- User interface and navigation

- Authentication and account management

- News browsing and submission

- Comments, reactions, and bookmarks

- Administrative dashboard

- Responsive RTL experience



The frontend communicates with the backend through RESTful APIs.



## Getting Started



### Prerequisites



- .NET 9 SDK

- Node.js and npm

- SQL Server or SQL Server LocalDB

- Git



### 1. Clone the Repository



```bash

git clone https://github.com/AliFani1382/NewsPortal.git

cd NewsPortal

```



### 2. Run the Backend



```bash

cd backend

dotnet restore NewsPortal.slnx

dotnet build NewsPortal.slnx

dotnet test NewsPortal.slnx

```



Configure the required application settings, including the database connection string and JWT key, using .NET User Secrets or environment variables.



Apply database migrations:



```bash

dotnet ef database update --project NewsPortal.Infrastructure/NewsPortal.Infrastructure.csproj --startup-project NewsPortal.API/NewsPortal.API.csproj

```



Start the API:



```bash

dotnet run --project NewsPortal.API/NewsPortal.API.csproj

```



### 3. Run the Frontend



Open another terminal from the repository root:



```bash

cd frontend

npm ci

npm run dev

```



Configure the frontend API endpoint according to the backend URL and the frontend environment configuration.



For detailed setup instructions, refer to the individual project documentation.



## Testing



The backend includes unit tests written with:



- xUnit

- Moq

- Microsoft.NET.Test.Sdk



Run the backend test suite:



```bash

cd backend

dotnet test NewsPortal.slnx

```



## Documentation



- [Backend Documentation](backend/README.md)

- [Frontend Documentation](frontend/README.md)



## Developer



**Ali Fani**



- GitHub: [AliFani1382](https://github.com/AliFani1382)



---



Built with **ASP.NET Core, .NET 9, React, Entity Framework Core, and SQL Server**.

