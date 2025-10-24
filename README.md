🌍 World Cup Predictor Dashboard – Mini Sports Analytics Project

A fullstack sports analytics app that predicts each country’s chance to win the FIFA World Cup 2026.
Built as a personal project to explore data-driven prediction logic, backend API design, and modern frontend development.

⚙️ Tech Stack
🖥️ Frontend

React + TypeScript (Vite)
React Router DOM for navigation
Custom CSS styling
Environment variables via .env
Fetches data dynamically from the backend API

⚙️ Backend

ASP.NET Core 8 Web API (C#)
Clean controller + DTO architecture
SQL-based data storage
Preprocessed CSV datasets for reproducible analytics

🧠 Prediction Logic

Each team’s win probability is calculated using a weighted model:
Factor	Weight	Description
FIFA Rank	40%	Reflects current form and ranking
Form Score	40%	Based on recent match performance
World Cup Titles	20%	Rewards nations with historic success

Scores are normalized between 0–1 and displayed in both list and detailed views.

📊 Data Explanation

This project uses historical World Cup data, gathered and refined from several open sources:
OpenFootball – World Cup datasets
FIFA World Ranking
Wikipedia – List of FIFA World Cup Finals

Each dataset contributes differently:
Form score → Calculated from all past World Cup matches
Ranking → Reflects current team performance
Legacy score → Based on total World Cup titles

🧩 Initially, the goal was to integrate a live football API for real-time updates.
However, since the free endpoints returned limited and inconsistent data,
the project instead uses hardcoded CSV files to ensure relevant and structured analytics.

This guarantees a clean data foundation while keeping the model reproducible and transparent.

🚀 Run Locally
1️⃣ Clone the repository
git clone https://github.com/AdamOhlson1/World-Cup-Predictor-Dashboard-Mini-Sports-Analytics-API-.git

2️⃣ Start the backend
cd WorldCupPredictor.API
dotnet run


Backend runs on:
👉 http://localhost:5049

3️⃣ Start the frontend
cd world-cup-frontend
npm install
npm run dev


Frontend runs on:
👉 http://localhost:5173

Make sure your frontend .env file includes:

VITE_API_BASE_URL=http://localhost:5049

🧭 Features

✅ Real-time fetching from backend
✅ Team probability overview + detailed pages
✅ Search and sorting functionality
✅ Clean, responsive UI built with Vite + TypeScript
✅ Modular structure for scalability
✅ Simple .env setup for local development

💡 Future Improvements

🚀 Integrate a live football data API (e.g. API-Football or FIFA Data Feed)
📈 Add data visualizations (charts, probability graphs, win distribution)
☁️ Deploy backend to Azure and frontend to Vercel or Netlify
⚙️ Automate data updates via scheduled CSV refresh or API calls
