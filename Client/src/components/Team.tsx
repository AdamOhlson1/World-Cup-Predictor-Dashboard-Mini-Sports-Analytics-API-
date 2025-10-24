import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import "../styles/teamdetail.css";

interface MatchDetail {
  id?: number;
  homeTeamName: string;
  awayTeamName: string;
  homeTeamCode: string;
  awayTeamCode: string;
  homeGoals: number;
  awayGoals: number;
}

interface TournamentDetail {
  year: number;
  name: string;
  host: string;
  matches: MatchDetail[];
}

interface TeamDetail {
  teamId: number;
  teamName: string;
  countryCode: string;
  rank: number;
  probability: number;
  wins?: number;
  draws?: number;
  losses?: number;
  formScore?: number;
  worldCupWins?: number;
  tournaments?: TournamentDetail[];
}

const Team = () => {
  const { teamId } = useParams<{ teamId: string }>();
  const [team, setTeam] = useState<TeamDetail | null>(null);
  const [openTournamentYear, setOpenTournamentYear] = useState<number | null>(
    null
  );
  const navigate = useNavigate();
  const baseUrl = import.meta.env.VITE_API_BASE_URL;

  useEffect(() => {
    const fetchTeam = async () => {
      try {
        if (!teamId) return;
        const res = await fetch(`${baseUrl}/api/teamdetail/${teamId}`);
        if (!res.ok) throw new Error("Failed to fetch team");
        const data: TeamDetail = await res.json();

        const mappedTournaments = data.tournaments?.map((tournament) => ({
          ...tournament,
          matches: tournament.matches.map((match) => ({
            id: (match as any).matchId,
            homeTeamName: (match as any).homeTeam,
            homeTeamCode: (match as any).homeTeamCode,
            awayTeamName: (match as any).awayTeam,
            awayTeamCode: (match as any).awayTeamCode,
            homeGoals: match.homeGoals,
            awayGoals: match.awayGoals,
          })),
        }));

        setTeam({ ...data, tournaments: mappedTournaments });
      } catch (err) {
        console.error(err);
        navigate("/");
      }
    };
    fetchTeam();
  }, [teamId, navigate]);

  if (!team) return <p>Loading...</p>;

  const toggleTournament = (year: number) => {
    setOpenTournamentYear((prev) => (prev === year ? null : year));
  };

  return (
    <div className="team-page-container">
      <h1>
        {team.teamName} ({team.countryCode})
      </h1>
      <div className="top-info">
        <p>FIFA Rank: {team.rank ?? 0}</p>
        <p>
          Probability to win 2026: {((team.probability ?? 0) * 100).toFixed(2)}%
        </p>
      </div>

      <div className="team-stats">
        <div className="stat-box">Wins: {team.wins ?? 0}</div>
        <div className="stat-box">Draws: {team.draws ?? 0}</div>
        <div className="stat-box">Losses: {team.losses ?? 0}</div>
        <div className="stat-box">Form Score: {team.formScore ?? 0}</div>
        <div className="stat-box">World Cup Wins: {team.worldCupWins ?? 0}</div>
      </div>

      {team.tournaments?.length ? (
        <div>
          <h2>Tournaments</h2>
          {team.tournaments.map((tournament) => (
            <div
              key={tournament.year}
              className="tournament-card"
              onClick={() => toggleTournament(tournament.year)}
            >
              <h3 className="tournament-title">
                {tournament.name} ({tournament.year}) - Host: {tournament.host}{" "}
                {openTournamentYear === tournament.year ? "▲" : "▼"}
              </h3>

              {openTournamentYear === tournament.year && (
                <ul className="matches-list">
                  {tournament.matches.map((match, index) => {
                    const matchKey = match.id
                      ? `${tournament.year}-${match.id}`
                      : `${tournament.year}-${match.homeTeamName}-${match.awayTeamName}-${index}`;

                    return (
                      <li key={matchKey} className="match-item">
                        <span className="home-team">
                          {match.homeTeamName} ({match.homeTeamCode})
                        </span>
                        <span>
                          {match.homeGoals} - {match.awayGoals}
                        </span>
                        <span className="away-team">
                          {match.awayTeamName} ({match.awayTeamCode})
                        </span>
                      </li>
                    );
                  })}
                </ul>
              )}
            </div>
          ))}
        </div>
      ) : (
        <p>No tournament data available.</p>
      )}
    </div>
  );
};

export default Team;
