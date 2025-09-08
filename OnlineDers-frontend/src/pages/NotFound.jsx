import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function NotFound() {
  const { isAuthenticated } = useAuth()
  const navigate = useNavigate()
  return (
    <div className="text-center">
      <h1 className="mb-2 text-3xl font-bold">404</h1>
      <p className="mb-4 text-gray-600">Sayfa bulunamadı.</p>
      <button className="btn" onClick={() => navigate(isAuthenticated ? '/dashboard' : '/courses')}>Ana sayfaya dön</button>
    </div>
  )
}


