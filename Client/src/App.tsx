import { Route, Routes } from "react-router-dom";
import HomePage from "./pages/HomePage";
import Data from "./pages/DataPage";
import TeamPage from "./pages/TeamPage";

function App() {
  return (
    <>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/data" element={<Data />} />
        <Route path="/team/:teamId" element={<TeamPage />} />
      </Routes>
    </>
  );
}

export default App;
