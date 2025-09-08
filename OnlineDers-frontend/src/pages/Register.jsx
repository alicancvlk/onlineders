import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import api from '../services/apiClient.jsx'

export default function Register() {
  const nav = useNavigate()
  const [fullName, setFullName] = useState('Yeni Kullanıcı')
  const [email, setEmail] = useState('user@example.com')
  const [password, setPassword] = useState('Pass*123')
  const [loading, setLoading] = useState(false)

  async function onSubmit(e) {
    e.preventDefault()
    setLoading(true)
    try {
      const res = await api.post('/api/auth/register', { fullName, email, password })
      setLoading(false)
      if (res.status >= 200 && res.status < 300) nav('/login')
      else console.warn('Register failed')
    } catch (err) {
      setLoading(false)
      console.warn('Register error', err)
    }
  }

  return (
    <div className="mx-auto max-w-md">
      <div className="card">
        <h1 className="mb-4 text-xl font-semibold">Kayıt Ol</h1>
        <form onSubmit={onSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm">Ad Soyad</label>
            <input className="input" value={fullName} onChange={e=>setFullName(e.target.value)} />
          </div>
          <div>
            <label className="mb-1 block text-sm">Email</label>
            <input className="input" value={email} onChange={e=>setEmail(e.target.value)} />
          </div>
          <div>
            <label className="mb-1 block text-sm">Parola</label>
            <input type="password" className="input" value={password} onChange={e=>setPassword(e.target.value)} />
          </div>
          <button className="btn w-full" disabled={loading}>{loading? 'Gönderiliyor...' : 'Kayıt Ol'}</button>
        </form>
      </div>
    </div>
  )
}


