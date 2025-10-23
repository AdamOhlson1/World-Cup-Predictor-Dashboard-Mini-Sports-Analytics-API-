
# 🌍 World Cup Predictor Dashboard - Mini Sports Analytics API

A .NET 8 Web API that analyzes World Cup match data and predicts each team's chance of success based on ranking, historical form, and World Cup titles.  
Built as part of a personal analytics project to demonstrate backend architecture, data processing, and clean API design.

---

## ⚙️ Tech Stack
- **Backend:** ASP.NET Core 8, C#
- **Database:** SQL Server (LocalDB)
- **ORM:** Entity Framework Core
- **Data Sources:** Historical match data from OpenFootball
- **Hosting Ready:** Azure / Render / Local IIS Express

---

## 🧠 Prediction Logic
Each team’s win probability is calculated using:
- **40% Rank score** – lower FIFA ranking = higher score  
- **40% Form score** – recent match performance (last 2 years)  
- **20% World Cup titles** – historic success weighting  

Results are stored in the `TeamStats` table, normalized (0–1).

---

## 🔐 Security
- Connection string is stored in **environment variables** (`WCP_DB_CONNECTION`).
- `appsettings.json` and other secrets are excluded via `.gitignore`.
- CORS is restricted to frontend origin (`http://localhost:5173`).

---

## 🚀 Run Locally
1. Clone the repository:
   ```bash
   git clone https://github.com/AdamOhlson1/World-Cup-Predictor-Dashboard-Mini-Sports-Analytics-API-.git
   cd WorldCupPredictor.API
