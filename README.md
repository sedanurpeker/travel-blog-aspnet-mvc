# Travel Blog

A travel blog built with ASP.NET MVC 5, Entity Framework 6 and SQL Server. Visitors read posts and leave comments, and an admin panel manages the content. The interface is in Turkish.

![Home page](docs/home.png)

## Features

- Blog list and post pages with comments
- Contact form
- Admin panel to create, edit and delete posts
- Comment and contact message management

## Screenshots

| Recent posts | Post page |
|---|---|
| ![Recent posts](docs/posts.png) | ![Post page](docs/post.png) |

| About page | Admin panel: posts |
|---|---|
| ![About page](docs/about.png) | ![Post list in the admin panel](docs/admin.png) |

| Admin panel: comments |
|---|
| ![Comment list in the admin panel](docs/comments.png) |

## Security

- Admin pages require Forms Authentication
- Passwords are stored as salted PBKDF2 hashes
- Forms use anti-forgery tokens, and deletions accept only POST requests

## Tech stack

C#, ASP.NET MVC 5, .NET Framework 4.7.2, Entity Framework 6 (Code First), SQL Server, Razor

## Run locally

Requires Windows, Visual Studio with the ASP.NET workload, and SQL Server Express.

1. Clone the repository and open `TravelTripProje.sln`.
2. Check the `Context` connection string in `TravelTripProje/Web.config`.
3. Press `F5`. Entity Framework creates the `TravelDb` database when a page first uses it.
4. Add an admin user in SQL Server Management Studio:

```sql
USE TravelDb;
INSERT INTO Admins (Kullanici, Sifre) VALUES ('admin', 'choose-a-password');
```

5. Sign in at `/GirisYap/Login`. The password is replaced with its hash on the first sign-in.

A new database has no posts. Add them from the admin panel.

## Project structure

```text
TravelTripProje/
├── Controllers/     Public pages, sign-in and admin panel
├── Models/Siniflar/ Entities and the database context
├── Security/        Password hashing
└── Views/           Razor pages
```

## Limitations

- There are no automated tests.
- Comments are published without approval.
- Post images are added as links and cannot be uploaded.

## Credits

The visual design is based on free templates by [W3Layouts](http://w3layouts.com), used under [CC BY 3.0](http://creativecommons.org/licenses/by/3.0/).
