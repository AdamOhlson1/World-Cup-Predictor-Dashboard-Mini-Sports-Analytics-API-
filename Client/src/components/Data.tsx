import "../styles/data.css";

const Data = () => {
  return (
    <div className="data-container">
      <p>
        This predictor is based on data from previous World Cup tournaments,
        gathered via:{" "}
        <a
          href="https://github.com/openfootball/worldcup"
          target="_blank"
          rel="noopener noreferrer"
        >
          openfootball/worldcup
        </a>
        . A win corresponds to 1 point, a draw to 0.5, and a loss to 0. All
        previous World Cup games together make up 40% of the prediction score,
        to reward countries for consistency and for reaching many tournaments
        over time. The form score is based solely on all previous games a team
        has played.
      </p>

      <p>
        Secondly, the prediction also takes into account the FIFA World Ranking:{" "}
        <a
          href="https://inside.fifa.com/fifa-world-ranking/men"
          target="_blank"
          rel="noopener noreferrer"
        >
          FIFA World Ranking
        </a>
        . This helps reflect a nation’s current form, which naturally plays a
        major role in their chances during the 2026 World Cup. The ranking also
        makes up 40% of the total prediction score, as it is the most relevant
        and up-to-date data available to evaluate recent performance. Although
        friendly matches and less important games might slightly affect
        accuracy, this remains the most logical and balanced approach in my
        opinion.
      </p>

      <p>
        Thirdly, previous gold medalists are taken into account using data from:{" "}
        <a
          href="https://en.wikipedia.org/wiki/List_of_FIFA_World_Cup_finals"
          target="_blank"
          rel="noopener noreferrer"
        >
          Wikipedia – List of FIFA World Cup Finals
        </a>
        . I believe this has some value and correlation to a nation’s overall
        football culture and long-term success. It can reflect a country’s
        football heritage, development of young players, and willingness to
        invest in its national team. However, this only contributes 20% of the
        total score, since past success doesn’t always translate to present-day
        strength. For example, Uruguay has two trophies but hasn’t replicated
        the same level of success in recent tournaments.
      </p>
    </div>
  );
};

export default Data;
