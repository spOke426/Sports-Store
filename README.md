🏀 Sports Store

A simple learning project built with .NET and SQLite

📌 Overview

Sports Store is a lightweight e-commerce web application created for learning purposes. It demonstrates core online-store functionality such as product browsing, cart management, and checkout flow. The project uses .NET for the application layer and SQLite as the database.

🚀 Features

🛒 Product Listing – View available sports products with details.

📦 Shopping Cart – Add, remove, and update product quantities.

💳 Checkout Process – Simple order submission flow.

🔧 More Features Coming Soon… (To be updated)

🛠️ Tech Stack

.NET

SQLite

Optional packages or tools depending on your setup (EF Core, MVC, Razor Pages, etc.)

🧩 Getting Started
1️⃣ Clone the Repository
git clone https://github.com/yourusername/Sports_Store.git
cd Sports_Store

2️⃣ Install Dependencies

Make sure you have:

.NET SDK (version depends on your project, usually .NET 6 or .NET 7)

SQLite installed or packaged with the project

Any required NuGet packages will restore automatically

Run:

dotnet restore

3️⃣ Run the Application
dotnet run


Then open your browser at the URL shown in the console, typically:

http://localhost:5000

📂 Project Structure (Example)
/Sports_Store
  ├── Controllers/
  ├── Models/
  ├── Views/
  ├── Data/
  ├── wwwroot/
  ├── appsettings.json
  └── Program.cs

📌 Database

SQLite is used as the main data store.
You may need to apply migrations:

dotnet ef database update


(If using Entity Framework Core.)

📜 License

No license currently applied.
Feel free to modify or distribute the project as needed.

📌 Status

🟡 Active Learning Project – Features and structure may change over time.
(More updates coming soon!)
