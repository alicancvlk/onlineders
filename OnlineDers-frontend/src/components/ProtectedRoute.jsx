import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function ProtectedRoute({ children, roleGuard }) {
  const { isAuthenticated, roles } = useAuth()
  const location = useLocation()
  if (!isAuthenticated) {
    const returnUrl = encodeURIComponent(location.pathname + location.search)
    return <Navigate to={`/login?returnUrl=${returnUrl}`} replace />
  }
  if (roleGuard && roleGuard.length > 0) {
    const ok = roles.some(r => roleGuard.includes(r))
    if (!ok) return <Navigate to="/" replace />
  }
  return children
}


