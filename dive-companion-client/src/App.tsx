import { useEffect, useState } from "react";
import type { DiveSite } from "./types/DiveSite";
import "./App.css";
import type { DiveConditionRequest, DiveSiteSuggestion } from "./types/DivePlanner";

function App() {
  // Dive sites loaded from the backend API and displayed in the site cards.
  const [diveSites, setDiveSites] = useState<DiveSite[]>([]);

  // Loading / error state for the initial dive site fetch.
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // Current conditions used to request dive site suggestions.
  const [conditions, setConditions] = useState<DiveConditionRequest>({
    windDirection: "N",
    windSpeedKnots: 10,
    currentDirection: "E",
    currentSpeedKnots: 0.5,
    tideState: "Falling",
    airTemperatureC: 25,
    waterTemperatureC: 23,
  });

  // Suggestions returned from the dive planner API.
  const [suggestions, setSuggestions] = useState<DiveSiteSuggestion[]>([]);
  const [suggestionError, setSuggestionError] = useState<string | null>(null);

  // Base URL for the local API server.
  const apiBaseUrl = "https://localhost:7034";

  // Load dive site data once when the component mounts.
  // This populates the cards shown to the user.
  useEffect(() => {
    async function loadDiveSites() {
      try {
        const response = await fetch(`${apiBaseUrl}/api/DiveSites`);

        if (!response.ok) {
          throw new Error(`API returned ${response.status}`);
        }

        const data: DiveSite[] = await response.json();
        setDiveSites(data);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Unknown error");
      } finally {
        setLoading(false);
      }
    }

    loadDiveSites();
  }, []);

  // Fetch dive site suggestions based on the current conditions.
  // This is triggered when the user clicks the Suggest Dive Sites button.
  async function getSuggestions() {
    setSuggestionError(null);

    try {
      const response = await fetch(`${apiBaseUrl}/api/DivePlanner/suggest`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(conditions),
      });

      if (!response.ok) {
        throw new Error(`API returned ${response.status}`);
      }

      const data: DiveSiteSuggestion[] = await response.json();
      setSuggestions(data);
    } catch (err) {
      setSuggestionError(err instanceof Error ? err.message : "Unknown error");
    }
  }

  // Render loading or error states before showing the main application UI.
  if (loading) {
    return <main className="page">Loading dive sites...</main>;
  }

  if (error) {
    return (
      <main className="page">
        <h1>BSAC Dive Companion</h1>
        <p className="error">Could not load dive sites: {error}</p>
      </main>
    );
  }

  // Main application UI
  return (
    <main className="page">
      <header className="header">
        <h1>BSAC Dive Companion</h1>
        <p>Plan safer dives using site information, conditions, and briefing tools.</p>
      </header>

      {/* Dive site suggester section */}
      <section className="planner">
  <h2>Dive Site Suggester</h2>

  <div className="form-grid">
    <label>
      Wind Direction
      <select
        value={conditions.windDirection}
        onChange={(e) =>
          setConditions({ ...conditions, windDirection: e.target.value })
        }
      >
        <option value="N">N</option>
        <option value="NE">NE</option>
        <option value="E">E</option>
        <option value="SE">SE</option>
        <option value="S">S</option>
        <option value="SW">SW</option>
        <option value="W">W</option>
        <option value="NW">NW</option>
      </select>
    </label>

    <label>
      Wind Speed, knots
      <input
        type="number"
        value={conditions.windSpeedKnots}
        onChange={(e) =>
          setConditions({
            ...conditions,
            windSpeedKnots: Number(e.target.value),
          })
        }
      />
    </label>

    <label>
      Current Direction
      <select
        value={conditions.currentDirection}
        onChange={(e) =>
          setConditions({ ...conditions, currentDirection: e.target.value })
        }
      >
        <option value="N">N</option>
        <option value="NE">NE</option>
        <option value="E">E</option>
        <option value="SE">SE</option>
        <option value="S">S</option>
        <option value="SW">SW</option>
        <option value="W">W</option>
        <option value="NW">NW</option>
      </select>
    </label>

    <label>
      Current Speed, knots
      <input
        type="number"
        step="0.1"
        value={conditions.currentSpeedKnots}
        onChange={(e) =>
          setConditions({
            ...conditions,
            currentSpeedKnots: Number(e.target.value),
          })
        }
      />
    </label>

    <label>
      Tide State
      <select
        value={conditions.tideState}
        onChange={(e) =>
          setConditions({ ...conditions, tideState: e.target.value })
        }
      >
        <option value="Rising">Rising</option>
        <option value="Falling">Falling</option>
        <option value="High">High</option>
        <option value="Low">Low</option>
        <option value="Slack">Slack</option>
      </select>
    </label>

    <label>
      Air Temp °C
      <input
        type="number"
        value={conditions.airTemperatureC}
        onChange={(e) =>
          setConditions({
            ...conditions,
            airTemperatureC: Number(e.target.value),
          })
        }
      />
    </label>

    <label>
      Water Temp °C
      <input
        type="number"
        value={conditions.waterTemperatureC}
        onChange={(e) =>
          setConditions({
            ...conditions,
            waterTemperatureC: Number(e.target.value),
          })
        }
      />
    </label>
  </div>

  <button onClick={getSuggestions}>Suggest Dive Sites</button>

  {suggestionError && (
    <p className="error">Could not load suggestions: {suggestionError}</p>
  )}

  {suggestions.length > 0 && (
    <div className="suggestions">
      <h3>Suggestions</h3>

      {suggestions.map((suggestion) => (
        <article className="suggestion-card" key={suggestion.diveSiteId}>
          <h4>
            {suggestion.name} — {suggestion.suitabilityScore}/100
          </h4>
          <p>{suggestion.summary}</p>
          <p>Difficulty: {suggestion.difficultyRating}/5</p>

          {suggestion.warnings.length > 0 && (
            <ul>
              {suggestion.warnings.map((warning) => (
                <li key={warning}>{warning}</li>
              ))}
            </ul>
          )}
        </article>
      ))}
    </div>
  )}
</section>

{/* dive site cards section */}
      <section className="grid">
        {diveSites.map((site) => (
          <article className="card" key={site.id}>
            <h2>{site.name}</h2>
            <p className="area">{site.area}</p>
            <p>{site.description}</p>

            <dl>
              <div>
                <dt>Depth</dt>
                <dd>
                  {site.typicalDepthMinMeters}–{site.typicalDepthMaxMeters}m
                </dd>
              </div>

              <div>
                <dt>Entry</dt>
                <dd>{site.entryType}</dd>
              </div>

              <div>
                <dt>Ideal wind</dt>
                <dd>{site.idealWindDirections}</dd>
              </div>

              <div>
                <dt>Avoid wind</dt>
                <dd>{site.avoidWindDirections}</dd>
              </div>

              <div>
                <dt>Base difficulty</dt>
                <dd>{site.baseDifficultyRating}/5</dd>
              </div>
            </dl>
          </article>
        ))}
      </section>
    </main>
  );
}

export default App;

