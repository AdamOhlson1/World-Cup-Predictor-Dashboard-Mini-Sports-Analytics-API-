import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

interface TeamPrediction {
  teamId: number;
  teamName: string;
  countryCode: string;
  probability: number;
  rank: number;
}

const Home = () => {
  const [teams, setTeams] = useState<TeamPrediction[]>([]);
  const [search, setSearch] = useState("");
  const navigate = useNavigate();
  const baseUrl = import.meta.env.VITE_API_BASE_URL;

  useEffect(() => {
    const fetchPredictions = async () => {
      try {
        const res = await fetch(`${baseUrl}/api/prediction`);
        if (!res.ok) throw new Error("Failed to fetch data");
        const data: TeamPrediction[] = await res.json();
        setTeams(data);
      } catch (err) {
        console.error("Error fetching predictions:", err);
      }
    };

    fetchPredictions();
  }, []);

  const filteredTeams = teams.filter((t) =>
    t.teamName.toLowerCase().includes(search.toLowerCase())
  );

  const displayedTeams = search
    ? filteredTeams
    : teams
        .slice()
        .sort((a, b) => b.probability - a.probability)
        .slice(0, 10);

  return (
    <div className="home-container">
      <h1 className="home-title">🏆 World Cup 2026 Predictor</h1>

      <input
        type="text"
        placeholder="Search for a team..."
        value={search}
        onChange={(e) => setSearch(e.target.value)}
        className="search-input"
      />

      {/* Visa titeln bara när search är tom */}
      {!search && (
        <p>Top 10 teams with highest probability to win World Cup 2026</p>
      )}

      <div className="teams-grid">
        {displayedTeams.map((team, index) => (
          <div
            key={team.teamId ?? index}
            onClick={() => navigate(`/team/${team.teamId}`)}
            className="team-card"
          >
            <h2 className="team-name">
              {team.teamName}{" "}
              <span className="team-code">({team.countryCode})</span>
            </h2>
            <p className="team-rank">FIFA rank: {team.rank}</p>
            <p className="team-probability">
              Probability: {(team.probability * 100).toFixed(2)}%
            </p>
          </div>
        ))}
      </div>

      <div className="explanation-button-container">
        <button
          onClick={() => navigate("/data")}
          className="explanation-button"
        >
          Explanation for Prediction
        </button>
      </div>
    </div>
  );
};

export default Home;
