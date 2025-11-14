#  E-Toll Management System (C# Windows Forms)

## 🌟 Overview

This is a **Toll Management System** developed as a desktop application using C# and the **Windows Forms** framework. It provides a graphical interface for administrative tasks, including user management, toll list management, and system settings (e.g., password changes). Data persistence is handled by a **Microsoft SQL Server** database.

## ⚙️ Technologies Used

* **Language:** C#
* **Framework:** .NET Framework (v4.7.2, based on `.csproj` and `App.config`)
* **Application Type:** Windows Forms (WinForms)
* **Database:** Microsoft SQL Server
* **Data Access:** `System.Data.SqlClient` (ADO.NET)

---

## 📸 Screenshots

Here are a few screenshots showcasing the key features and user interface of the application:

| Feature | Screenshot |
| :---: | :---: |
| **Admin Panel** |  |
| **Toll List Management** |  |
| **Admin Settings (Change Password)** |  |
| **User List** |  |

*(Replace the image tags above with actual Markdown links to your uploaded screenshot images, e.g., `![Admin Panel](images/admin_panel.png)`)*

---

## 🚀 Setup and Run Instructions

### Prerequisites

1.  **Windows Operating System:** Required for running Windows Forms applications.
2.  **.NET Framework:** Version 4.7.2 or later must be installed on the machine.
3.  **Microsoft SQL Server:** An instance of SQL Server (Express, LocalDB, etc.) must be running.

### Step 1: Database Setup and Configuration

The application uses SQL Server for data storage.

1.  **Create the Database:** The database name, as seen in `App.config`, is `Toll_Management_System`. Create this database in your SQL Server instance.
    ```sql
    CREATE DATABASE Toll_Management_System;
    ```
2.  **Create Tables:** You will need tables for `Admin`, `Toll`, `User`, and others (like `Employee` or `Vehicle`). You will need to run the necessary table creation scripts for these.
3.  **Update Connection Strings:** Open the **`App.config`** file and update the `connectionString` attribute with your specific SQL Server instance details.

    **Current Config:**
    ```xml
    <add name="connstrng" connectionString="Data Source=DESKTOP-QT6QAPT;Initial Catalog=Toll_Management_System;Integrated Security=True" providerName="System.Data.SqlClient" />
    ```

    * **Change `Data Source=DESKTOP-QT6QAPT`** to the name of your SQL Server instance (e.g., `(localdb)\MSSQLLocalDB` or your computer name).
    * `Integrated Security=True` uses your Windows login credentials to connect. If you use SQL Server Authentication, you'll need to change this to include `User ID` and `Password`.

### Step 2: Compile and Run

1.  **Open in Visual Studio:** The easiest way to compile and run is to open the **`E Toll Management System.csproj`** file in Visual Studio.
2.  **Build the Project:** Select **Build** > **Build Solution** (`Ctrl+Shift+B`).
3.  **Run:** Click the **Start** button (`F5`).

#### **Alternative (Command Line Build)**

You can use the `msbuild` command if you have the .NET Build Tools installed:

```bash
# Navigate to the directory containing the .csproj file
msbuild "E Toll Management System.csproj" /p:Configuration=Debug
