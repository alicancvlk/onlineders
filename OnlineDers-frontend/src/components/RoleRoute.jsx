import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function RoleRoute({ children, roles = [] }) {
  const { isAuthenticated, roles: userRoles } = useAuth()
  const location = useLocation()
  const hasRole = Array.isArray(userRoles) && userRoles.some(r => roles.includes(r))

  if (!isAuthenticated) {
    const ret = encodeURIComponent(location.pathname + location.search)
    return <Navigate to={`/login?returnUrl=${ret}`} replace />
  }
  if (!hasRole) {
    return <Navigate to="/dashboard" replace />
  }
  return children
}



