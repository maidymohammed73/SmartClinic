# Smart Clinic Management System

A premium "Visual Programming" C# project for managing patient records using Windows Forms and Microsoft Access.

## 1. Setup Instructions (Important!)

Since this project requires a Microsoft Access database, you must create the database file manually (takes 1 minute).

### Step A: Create the Database
1.  Open **Microsoft Access**.
2.  Create a **Blank Database** and name it `ClinicDB.accdb`.
3.  Create a new Table named `Patients`.
4.  Add the following columns (fields) **exactly**:

| Field Name | Data Type | Notes |
| :--- | :--- | :--- |
| **ID** | **AutoNumber** | Make this Primary Key |
| **FullName** | Short Text | |
| **Gender** | Short Text | |
| **Phone** | Short Text | |
| **BirthDate** | Date/Time | |
| **Weight** | Number | |
| **BloodType** | Short Text | |
| **HasChronicDisease** | Yes/No | (or bit/boolean) |

5.  Save the table and close Access.
6.  **Copy** the `ClinicDB.accdb` file into the `bin\Debug\net6.0-windows` folder of your project after you build it (or just place it in the project root and copy it to output).

### Step B: Open in Visual Studio
1.  Open `SmartClinic.sln`.
2.  If you see errors about "Forms design", rebuild the solution first.
3.  Press **Start** to run.

## 2. Admin Credentials
-   **Username**: `admin`
-   **Password**: `admin`

## 3. Project Features (Checklist for submission)
-   **Forms**: 3 Forms (Login, Dashboard, Patients).
-   **Controls**: Uses `TextBox`, `ComboBox`, `RadioButton`, `CheckBox`, `DateTimePicker`, `NumericUpDown`, `DataGridView`, `MaskedTextBox`.
-   **Database**: Full CRUD (Create, Read, Update, Delete) + Search functionality.
-   **Validation**: Prevents empty fields and invalid inputs.
-   **Design**: Professional Flat UI with custom `ThemeHelper`.

## 4. Code Structure
-   `Forms/`: Contains all UI screens.
-   `Classes/DbHelper.cs`: Handles all database connections.
-   `Classes/ThemeHelper.cs`: Applies the blue/teal luxury theme.

---
**Good Luck!**
