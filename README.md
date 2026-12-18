# NotesApp 

This is a complete notes app using MVC, Razor, and API. Users can create, edit, update, and delete notes, access a dashboard, and can sign in and out.

# How to Use

Log in with the following credentials
Username: admin | Password: Password123

# Installing and Running the Application

1.) Click on the green code button in the right-hand corner.
2.) Select Download ZIP.
3.) Extract all contents.
4.) Right-click on the root folder within File Explorer and select Open in Terminal.
5.) Type `dotnet run`
6.) Open a new tab in your browser and enter localhost:####

# API Endpoint, Health, and Feature Flag
- API: `GET /api/notes`, `GET /api/notes/{id}`, `POST /api/notes` (login required)
- Health: `/health`  Request log: `Logs/app.log`
- Feature flag: `SiteOptions:EnableImageUploads` in appsettings.json (restart after changing)

# Screenshots

Login Screen

<img width="975" height="466" alt="image" src="https://github.com/user-attachments/assets/7075d521-1471-4d21-803f-64cdb7b310cb" />

Admin Area

<img width="975" height="466" alt="image" src="https://github.com/user-attachments/assets/57f7dc56-f543-4190-80a0-66316ac28efe" />

Notes Page

<img width="975" height="387" alt="image" src="https://github.com/user-attachments/assets/6975e58a-ecec-45b4-96f4-956f3d28ca36" />

New Note Creation

<img width="975" height="736" alt="image" src="https://github.com/user-attachments/assets/94a44a7d-8bdd-4308-856c-561750a00ec6" />

Populated Notes Page

<img width="975" height="417" alt="image" src="https://github.com/user-attachments/assets/139583ab-da5c-428e-990d-9a34ae4c55f3" />

Notes Dashboard

<img width="975" height="350" alt="image" src="https://github.com/user-attachments/assets/55b7d80e-a0f3-4fd8-a732-0561a2064bbd" />

View Note

<img width="820" height="780" alt="image" src="https://github.com/user-attachments/assets/84d5f94c-d966-4e69-8806-37cd6657fa35" />

Delete Note

<img width="878" height="370" alt="image" src="https://github.com/user-attachments/assets/8492904f-e6a9-491a-b78f-9e790e81e018" />

Logout

<img width="759" height="402" alt="image" src="https://github.com/user-attachments/assets/4f0c5a1c-86be-48a3-b106-24f9c5b65206" />
