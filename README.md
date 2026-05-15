# School Voting System (VB.NET & SQL Server)

This is a complete Windows Forms Application for managing school elections.

## 🚀 Features
- **Dual Portals**: Admin and Voter interfaces.
- **Secure Login**: Password hashing using SHA-256.
- **Election Management**: Create, activate, and close elections.
- **Voter Management**: Add/edit/search voters.
- **Candidate Management**: Manage candidates per position.
- **One-Vote Rule**: Transactions ensure voters can only vote once.
- **Results Tally**: Real-time vote counts and result viewing.

## 🛠️ Setup Instructions
1. **Database Setup**:
   - Open SQL Server Management Studio (SSMS).
   - Create a new database named `SchoolVotingDB`.
   - Execute the provided `DatabaseSetup.sql` script to create tables and a default admin.
   - Default Admin Credentials:
     - **Username**: `admin`
     - **Password**: `admin123`
     - **Role**: `Admin`

2. **Connection String**:
   - Open `Modules/DatabaseModule.vb`.
   - Update `connStr` with your SQL Server instance name (default is `.\SQLEXPRESS`).

3. **Open Project**:
   - Open `SchoolVotingSystem.sln` in Visual Studio.
   - Build and Run.

## 📁 Project Structure
- `Forms/`: Contains all UI forms.
- `Modules/`: Contains database and session helpers.
- `Helpers/`: Contains validation and hashing logic.
- `Resources/`: Placeholder for candidate photos.

## ⚖️ Business Rules
- Voters can only vote once per election.
- Only "Active" elections appear for voters.
- Admin cannot vote (Voter portal hidden).
- Candidates must belong to a specific position in an election.
