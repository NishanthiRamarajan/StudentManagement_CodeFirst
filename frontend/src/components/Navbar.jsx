import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar navbar-expand navbar-dark bg-dark px-3">
      <span className="navbar-brand">Student Management</span>
      {user && (
        <>
          <div className="navbar-nav me-auto">
            <Link className="nav-link" to="/students">Students</Link>
            <Link className="nav-link" to="/subjects">Subjects</Link>
          </div>
          <span className="navbar-text me-3" data-testid="user-info">
            {user.name} ({user.role})
          </span>
          <button id="logout-button" className="btn btn-outline-light btn-sm" onClick={handleLogout}>
            Logout
          </button>
        </>
      )}
    </nav>
  );
}
