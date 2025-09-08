import { Link, NavLink, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function Navbar() {
  const { isAuthenticated, email, roles, logout } = useAuth()
  const navigate = useNavigate()

  const isInstructorOrAdmin = Array.isArray(roles) && (roles.includes('Instructor') || roles.includes('Admin'))
  const isAdmin = Array.isArray(roles) && roles.includes('Admin')

  const linkCls = ({ isActive }) =>
    `text-sm ${isActive ? 'text-blue-600 font-semibold' : 'text-gray-700 hover:text-gray-900'}`

  return (
    <nav className="border-b bg-white">
      <div className="container flex h-14 items-center justify-between">
        <div className="flex items-center gap-4">
          <Link to="/courses" className="font-semibold">OnlineDers</Link>
          <NavLink to="/courses" className={linkCls} data-testid="nav-courses">Kurslar</NavLink>
          <NavLink to="/my-courses" className={linkCls} data-testid="nav-my-courses">Benim Kurslarım</NavLink>
          {isInstructorOrAdmin && (
            <NavLink to="/instructor" className={linkCls}>Eğitmen Paneli</NavLink>
          )}
          {isAdmin && (
            <div className="relative group">
              <NavLink to="/admin/users" className={linkCls} data-testid="nav-admin">Admin</NavLink>
              <div className="absolute hidden group-hover:block bg-white border rounded shadow p-2 mt-1">
                <div>
                  <NavLink to="/admin/users" data-testid="nav-admin-users" className={({isActive})=>`block whitespace-nowrap px-3 py-1 text-sm ${isActive?'text-blue-600':'text-gray-700 hover:text-gray-900'}`}>Kullanıcılar</NavLink>
                  <NavLink to="/admin/courses" data-testid="nav-admin-courses" className={({isActive})=>`block whitespace-nowrap px-3 py-1 text-sm ${isActive?'text-blue-600':'text-gray-700 hover:text-gray-900'}`}>Kurslar</NavLink>
                </div>
              </div>
            </div>
          )}
        </div>
        <div className="flex items-center gap-3">
          {isAuthenticated ? (
            <>
              <span className="text-sm text-gray-600">{email}</span>
              <button
                className="btn"
                onClick={() => { logout(); navigate('/login') }}
              >Çıkış</button>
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
  )
}



