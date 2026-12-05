# NewsPortal Frontend

A modern Persian news platform frontend built with **React 19 and Vite**, designed to work with the NewsPortal RESTful backend API.

The frontend provides the user interface for browsing news, authentication, user accounts, news submission, bookmarks, notifications, and administrative content management.

## 📌 Project Overview

NewsPortal Frontend is the client-side application of the NewsPortal full-stack project.

The application communicates with the NewsPortal ASP.NET Core Web API through RESTful APIs and provides separate experiences for regular users and administrators.

### Main Capabilities

* News browsing and article details
* User registration and login
* JWT-based authentication
* Email verification
* Password reset flow
* User profile management
* News submission
* Pending review workflow
* Bookmarks
* Notifications
* Categories, cities, and tags
* Comments and reactions
* Administrative dashboard
* News management
* Category, city, and tag management
* Comment moderation
* User management
* Responsive Persian RTL interface

## 🛠️ Tech Stack

### Frontend

* React 19
* Vite
* JavaScript (ES Modules)
* React Router
* Axios
* HTML5
* CSS

### Development Tools

* Vite
* Oxlint
* Git
* GitHub

### Backend Integration

* ASP.NET Core Web API
* .NET 9
* RESTful APIs
* JWT Authentication

## 🏗️ Application Structure

The frontend is organized around reusable components, pages, API modules, authentication state, and protected routes.

```text
src/
│
├── api/
│   ├── client.js
│   ├── authApi.js
│   ├── newsApi.js
│   ├── profileApi.js
│   ├── passwordResetApi.js
│   ├── emailVerificationApi.js
│   └── ...
│
├── components/
│   ├── Layout
│   ├── ProtectedRoute
│   ├── AdminRoute
│   └── reusable UI components
│
├── context/
│   └── AuthContext.jsx
│
├── pages/
│   ├── Home
│   ├── NewsDetail
│   ├── Login
│   ├── Register
│   ├── Account
│   ├── ForgotPassword
│   ├── ResetPassword
│   ├── VerifyEmail
│   ├── NewsSubmit
│   ├── MyBookmarks
│   ├── Notifications
│   └── admin/
│
├── App.jsx
└── main.jsx
```

## 🔐 Authentication & Authorization

The frontend integrates with the backend authentication system using JWT access tokens.

### Authentication Features

* User registration
* User login
* JWT access token handling
* Logout
* Email verification
* Password reset
* Authentication state management
* Automatic handling of expired authentication sessions

### Login & Registration

<details>
<summary><b>Login & registration screenshots</b></summary>

<br>

![Login](screenshots/login.png)

![Register](screenshots/register.png)

</details>

### Protected Routes

Authenticated user pages are protected through a dedicated `ProtectedRoute` component.

Examples include:

* Account
* News submission
* Bookmarks
* Notifications

Administrative pages use a separate `AdminRoute` to provide an additional client-side role check before displaying the admin interface.

> Frontend route protection is used for navigation and user experience. Final authorization and access control are enforced by the backend API.

## 📰 News Features

The frontend provides the main user-facing news functionality.

### Public News

Users can:

* Browse published news
* View news details
* Navigate by categories
* Explore news based on different classifications
* View featured, popular, and related content

### Home Page

![NewsPortal Home Page](screenshots/Screenshots.home.png)

<details>
<summary><b>More home page screenshots</b></summary>

<br>

Latest news grid with the most viewed sidebar:

![Latest News](screenshots/home-latest-news.png)

Filtering news by category, city, or keyword:

![Category Filter](screenshots/home-category-filter.png)

</details>

### News Details

Each article shows its category, author, publish and update dates, share and bookmark actions, an image gallery, tags, reactions, related news, and comments.

<details>
<summary><b>News details & comments screenshots</b></summary>

<br>

Article header and main image:

![News Details](screenshots/news-detail.png)

Image gallery, reactions, and related news:

![News Gallery and Reactions](screenshots/news-detail-gallery-reactions.png)

Tags and bookmark state:

![News Bookmark and Tags](screenshots/news-detail-bookmark-tags.png)

Comments section:

![Comments](screenshots/comments.png)

</details>

### News Submission

Authenticated users can submit news through the frontend.

The application supports the backend publication workflow:

```text
User submits news
       ↓
PendingReview
       ↓
Administrator review
       ↓
Published
```

This allows regular users to contribute content while administrators maintain control over publication.

<details>
<summary><b>News submission screenshots</b></summary>

<br>

Submission form:

![News Submission Form](screenshots/news-submit-form.png)

Category, city, tags, and image selection:

![News Submission Options](screenshots/news-submit-options.png)

</details>

## 👤 User Account

Authenticated users can access their personal account and manage profile-related information.

Available functionality includes:

* View profile information
* Update profile information
* Change password
* Manage personal content
* Access bookmarks
* View notifications

<details>
<summary><b>User account screenshots</b></summary>

<br>

![Account Profile](screenshots/account-profile.png)

![Change Password](screenshots/account-change-password.png)

</details>

## 🔔 Notifications

The frontend integrates with the backend notification system.

Users can:

* View notifications
* View unread notification count
* Mark individual notifications as read
* Mark all notifications as read

<details>
<summary><b>Notifications screenshot</b></summary>

<br>

![Notifications](screenshots/notifications.png)

</details>

## 🔖 Bookmarks

Authenticated users can save news articles for later access.

The frontend provides a dedicated bookmarks page for managing saved articles.

<details>
<summary><b>Bookmarks screenshot</b></summary>

<br>

![Bookmarks](screenshots/bookmarks.png)

</details>

## 🛡️ Admin Panel

The frontend includes a dedicated administrative interface for users with the Admin role.

### Admin Features

* Dashboard
* News management
* Create and edit news
* Categories management
* Cities management
* Tags management
* Comment moderation
* User management

Administrative routes are separated from regular user routes and protected through the frontend routing layer.

The backend remains responsible for enforcing the actual authorization rules.

### Admin Panel Screenshots

<details>
<summary><b>Show admin panel screenshots</b></summary>

<br>

Dashboard:

![Admin Dashboard](screenshots/admin-dashboard.png)

News management with publication status control (Draft, Pending Review, Published, Rejected):

![Admin News Management](screenshots/admin-news-management.png)

Creating and editing news:

![Admin News Edit](screenshots/admin-news-edit.png)

Category, tag, and city selection with multiple image upload:

![Admin News Edit Media](screenshots/admin-news-edit-media.png)

Category management:

![Admin Categories](screenshots/admin-categories.png)

Comment moderation:

![Admin Comments](screenshots/admin-comments.png)

User and role management:

![Admin Users](screenshots/admin-users.png)

</details>

## 📡 API Communication

API communication is centralized through Axios.

The frontend uses a shared API client to:

* Configure the backend base URL
* Send HTTP requests
* Attach the JWT access token to authenticated requests
* Handle authentication expiration
* Keep API communication consistent across application modules

### Session Handling

* The API issues a short-lived access token and a rotating refresh token.
* When a request is rejected with `401`, the client refreshes the session once and retries the request.
* The backend revokes a refresh token as soon as it is used, so refreshes are serialized across browser tabs (Web Locks API) and parallel requests share a single refresh call.
* A `401` from `/auth/*` (for example a wrong password) never clears the session.
* A network error or a server error during refresh keeps the user signed in; only a rejected refresh ends the session.
* Signing out in one tab signs out the other tabs as well.

Example API flow:

```text
React Component
      ↓
API Module
      ↓
Axios API Client
      ↓
ASP.NET Core Web API
      ↓
Application / Domain / Infrastructure
      ↓
SQL Server
```

## ⚙️ Configuration

The API base URL can be configured through the Vite environment system.

Example:

```env
VITE_API_BASE_URL=https://localhost:7285/api
```

Environment files containing local configuration should not be committed to source control.

The repository includes a `.gitignore` configuration for environment files and other local development artifacts.

## 🚀 Getting Started

### Prerequisites

Make sure the following are installed:

* Node.js
* npm
* Git
* NewsPortal Backend

### Installation

Clone the repository:

```bash
git clone https://github.com/AliFani1382/NewsPortal.git
```

Navigate to the frontend directory:

```bash
cd NewsPortal/frontend
```

Install dependencies:

```bash
npm ci
```

### Configure the Backend URL

Copy `.env.example` to `.env` and adjust it if required:

```env
VITE_API_BASE_URL=https://localhost:7285/api
```

Make sure the NewsPortal backend is running before using the application.

### Run Development Server

```bash
npm run dev
```

The Vite development server will start the application locally.

### Build for Production

```bash
npm run build
```

### Preview Production Build

```bash
npm run preview
```

### Lint

```bash
npm run lint
```

## 📧 E-mail Verification & Newsletter

### E-mail verification

* Creating or editing news and posting comments require a verified e-mail address (administrators are exempt).
* The account page shows the verification status and lets the user request a new link.
* After registration, and after changing the e-mail address, the user is told that a verification link was sent.
* The link opens `/verify-email?token=...`. The token is single-use.

### Newsletter (double opt-in)

* The footer form only sends a confirmation link; the subscription becomes active after the link is opened.
* `/newsletter/confirm?token=...` confirms a subscription.
* `/newsletter/unsubscribe?token=...` cancels a subscription and needs an explicit click.
* The API answers with the same neutral message for valid and invalid links, so the pages do not claim more than the API tells them.

## 🔒 Security Considerations

The frontend follows several practices to avoid exposing sensitive configuration:

* Environment files are excluded from Git
* No API keys or backend secrets are stored in the frontend source code
* Authentication requests are handled through the centralized API client
* JWT authentication is integrated with protected application routes
* Administrative access is also enforced by the backend API
* Sensitive backend configuration remains outside the frontend repository

The frontend should not contain server-side secrets because values included in a browser application can ultimately be exposed to users.

Known limitations and recommendations:

* The access and refresh tokens are stored in `localStorage`, so any XSS vulnerability could read them. The application never renders user content as HTML, but moving the refresh token to an `HttpOnly` cookie would require changes in the API.
* The font (Vazirmatn) is self-hosted through `@fontsource/vazirmatn`, so no third-party request is made.
* Configure a Content-Security-Policy in the hosting layer, for example `default-src 'self'; img-src 'self' data: <api-origin>; connect-src 'self' <api-origin>`.
* The page sets `Referrer-Policy: same-origin` (meta tag) so the tokens in the verification and password reset links are not sent to other sites.
* `AdminRoute` only hides the admin pages; every admin endpoint is enforced by the API.
* There are currently no automated frontend tests (only `npm run lint`).

## 📱 User Interface

The application is designed for a Persian news platform and uses a **right-to-left (RTL)** interface.

The UI includes dedicated layouts for:

* Public news pages
* Authentication pages
* User account pages
* News submission
* Notifications
* Bookmarks
* Administrative dashboard

### Mobile View

The interface is fully responsive and adapts to small screens with a collapsible navigation menu and a horizontally scrollable category bar.

<details>
<summary><b>Show mobile screenshots</b></summary>

<br>

<table>
  <tr>
    <td align="center"><img src="screenshots/mobile-home.png" width="200" alt="Mobile Home"><br><sub>Home</sub></td>
    <td align="center"><img src="screenshots/mobile-latest-news-filters.png" width="200" alt="Mobile Latest News"><br><sub>Latest news & filters</sub></td>
    <td align="center"><img src="screenshots/mobile-menu.png" width="200" alt="Mobile Menu"><br><sub>Navigation menu</sub></td>
    <td align="center"><img src="screenshots/mobile-news-detail.png" width="200" alt="Mobile News Details"><br><sub>News details</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/mobile-news-detail-reactions.png" width="200" alt="Mobile News Reactions"><br><sub>Content & reactions</sub></td>
    <td align="center"><img src="screenshots/mobile-comments.png" width="200" alt="Mobile Comments"><br><sub>Comments</sub></td>
    <td align="center"><img src="screenshots/mobile-login.png" width="200" alt="Mobile Login"><br><sub>Login</sub></td>
    <td align="center"><img src="screenshots/mobile-register.png" width="200" alt="Mobile Register"><br><sub>Register</sub></td>
  </tr>
</table>

</details>

## 🔗 Related Documentation

### Backend Documentation

See the [Backend README](../backend/README.md).

### Main Repository

[NewsPortal on GitHub](https://github.com/AliFani1382/NewsPortal)

### Developer

[GitHub Profile](https://github.com/AliFani1382)

## 🎯 Full-Stack Project

NewsPortal is maintained as a single monorepo containing two main applications:

```text
NewsPortal/
│
├── backend/
│   └── ASP.NET Core Web API + .NET 9
│
└── frontend/
    └── React + Vite
```

The frontend provides the user interface while the backend handles business logic, authentication, authorization, data persistence, and API services.

---

Built as a practical full-stack portfolio project using **React, ASP.NET Core, .NET 9, Entity Framework Core, and SQL Server**.