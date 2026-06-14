import { BrowserRouter, Routes, Route } from "react-router-dom";
import UsersPage from "./pages/UsersPage";
import TasksPage from "./pages/TasksPage";
import { Link } from "react-router-dom";

function App() {
  return (
    <BrowserRouter>
<nav className="navbar">

  <h2>Task Manager</h2>

  <div>

    <Link to="/">
      Usuarios
    </Link>

    <Link to="/tasks">
      Tareas
    </Link>

  </div>

</nav>

    <hr />
      <Routes>
        <Route path="/" element={<UsersPage />} />
        <Route path="/tasks" element={<TasksPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;