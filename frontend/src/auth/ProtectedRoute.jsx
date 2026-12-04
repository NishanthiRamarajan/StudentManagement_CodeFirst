import { Navigate } from 'react-router-dom';
import { useAuth } from './AuthContext';

// Wrap any page that needs login
export default function ProtectedRoute({ children }) {
  const { user } = useAuth();
  return user ? children : <Navigate to="/login" replace />;
}
