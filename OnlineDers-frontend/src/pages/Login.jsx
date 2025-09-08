import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function Login() {
  const { login } = useAuth()
  const nav = useNavigate()
  const [email, setEmail] = useState('admin@onlineders.local')
  const [password, setPassword] = useState('Admin*123')
  const [loading, setLoading] = useState(false)

  async function onSubmit(e) {
    e.preventDefault()
    setLoading(true)
    try {
      console.log('API =', import.meta.env.VITE_API_URL)
      const ok = await login(email, password)
      if (ok) return nav('/dashboard')
    } catch {
      // handled by interceptor
    }
    setLoading(false)
  }

  return (
    <div className="mx-auto max-w-md">
      <div className="card">
        <h1 className="mb-4 text-xl font-semibold">Giriş Yap</h1>
        <form onSubmit={onSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm">Email</label>
            <input className="input" value={email} onChange={e=>setEmail(e.target.value)} />
          </div>
          <div>
            <label className="mb-1 block text-sm">Parola</label>
            <input type="password" className="input" value={password} onChange={e=>setPassword(e.target.value)} />
          </div>
          <button className="btn w-full" disabled={loading}>{loading? 'Gönderiliyor...' : 'Giriş'}</button>
        </form>
      </div>
    </div>
  )
}


