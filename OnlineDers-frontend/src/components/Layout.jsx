import { Link, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function Layout() {
  const { isAuthenticated, email, roles, logout } = useAuth()
  const navigate = useNavigate()
  return (
    <div>
      <nav className="border-b bg-white">
        <div className="container flex h-14 items-center justify-between">
          <div className="flex items-center gap-4">
            <Link to="/courses" className="font-semibold">OnlineDers</Link>
            <Link to="/courses" className="text-sm text-gray-700">Kurslar</Link>
            {isAuthenticated && <Link to="/my-courses" className="text-sm text-gray-700">Benim Kurslarım</Link>}
          </div>
          <div className="flex items-center gap-3">
            {isAuthenticated ? (
              <>
                <span className="text-sm text-gray-600">{email} ({roles.join(', ')})</span>
                <button className="btn" onClick={() => { logout(); navigate('/login') }}>Çıkış</button>
              </>
            ) : (
              <>
                <Link to="/login" className="btn">Giriş</Link>
                <Link to="/register" className="btn">Kayıt Ol</Link>
              </>
            )}
          </div>
        </div>
      </nav>
      <main className="container py-8">
        <Outlet />
      </main>
    </div>
  )
}


