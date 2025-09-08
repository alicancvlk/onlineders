import React, { createContext, useContext, useEffect, useMemo, useRef, useState } from 'react'
import toast from 'react-hot-toast'
import api from '../services/apiClient.jsx'
import { registerLogout } from '../services/authBus'
import { navigate } from '../router'

const AuthContext = createContext(null)

function decodeJwt(token) {
  try {
    const payload = token.split('.')[1]
    const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'))
    return JSON.parse(decodeURIComponent(escape(json)))
  } catch {
    return null
  }
}

function decodeRoles(payload) {
  const ms = payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]
  const std = payload.role
  const arr = payload.roles
  let roles = []
  const push = (v) => {
    if (Array.isArray(v)) roles.push(...v)
    else if (v) roles.push(v)
  }
  push(ms)
  push(std)
  push(arr)
  return [...new Set(roles)]
}

function decodeToken(token) {
  const payload = decodeJwt(token)
  if (!payload) return null
  const userId = payload.sub
    || payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"]
    || null
  const email = payload.email
    || payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"]
    || null
  const roles = decodeRoles(payload)
  const exp = payload.exp ? Number(payload.exp) : null
  const expiresAt = exp ? exp * 1000 : null
  return { userId, email, roles, expiresAt }
}

export function AuthProvider({ children }) {
  const [token, setToken] = useState(null)
  const [email, setEmail] = useState(null)
  const [userId, setUserId] = useState(null)
  const [roles, setRoles] = useState([])
  const [expiresAt, setExpiresAt] = useState(null)
  const sessionTimerRef = useRef({ warn: null, logout: null })

  useEffect(() => {
    const t = localStorage.getItem('token')
    if (t) applyToken(t)
  }, [])

  useEffect(() => {
    registerLogout((silent) => logout(silent))
  }, [])

  function clearTimers() {
    try { if (sessionTimerRef.current.warn) clearTimeout(sessionTimerRef.current.warn) } catch {}
    try { if (sessionTimerRef.current.logout) clearTimeout(sessionTimerRef.current.logout) } catch {}
    sessionTimerRef.current.warn = null
    sessionTimerRef.current.logout = null
  }

  function applyToken(t) {
    setToken(t)
    localStorage.setItem('token', t)
    const info = decodeToken(t)
    if (info) {
      setEmail(info.email)
      setUserId(info.userId)
      setRoles(Array.isArray(info.roles) ? info.roles : [])
      setExpiresAt(info.expiresAt)

      clearTimers()
      if (info.expiresAt && Number.isFinite(info.expiresAt)) {
        const now = Date.now()
        if (now >= info.expiresAt) {
          logout(true)
          try {
            const ret = encodeURIComponent(window.location.pathname + window.location.search)
            navigate(`/login?returnUrl=${ret}`)
          } catch {}
          toast.error('Oturum süresi dolmuş')
        } else {
          const warnMs = Math.max(0, info.expiresAt - 60_000 - now)
          const logoutMs = Math.max(0, info.expiresAt - now)
          sessionTimerRef.current.warn = setTimeout(() => {
            toast('Oturum 1 dk içinde sona erecek.')
          }, warnMs)
          sessionTimerRef.current.logout = setTimeout(() => {
            logout()
          }, logoutMs)
        }
      }
    } else {
      setEmail(null)
      setUserId(null)
      setRoles([])
      setExpiresAt(null)
      clearTimers()
    }
  }

  async function login(email, password) {
    try {
      const { data } = await api.post('/api/auth/login', { email, password })
      const t = data?.token || data?.accessToken || data?.jwt
      if (!t) throw new Error('TOKEN_MISSING')
      applyToken(t)
      toast.success('Giriş başarılı')
      return true
    } catch (err) {
      toast.error('Giriş başarısız')
      return false
    }
  }

  function logout(silent = false) {
    localStorage.removeItem('token')
    setToken(null)
    setEmail(null)
    setUserId(null)
    setRoles([])
    setExpiresAt(null)
    clearTimers()
    if (!silent) {
      toast('Oturum kapatıldı')
      try {
        const ret = encodeURIComponent(window.location.pathname + window.location.search)
        navigate(`/login?returnUrl=${ret}`)
      } catch {}
    }
  }

  const value = useMemo(() => ({
    token, email, userId, roles, expiresAt,
    isAuthenticated: !!token,
    login, logout,
    setTokenExternal: applyToken,
  }), [token, email, userId, roles, expiresAt])

  useEffect(() => {
    function onVis() {
      if (document.visibilityState === 'visible' && expiresAt && Date.now() > expiresAt) {
        logout(true)
        try {
          const ret = encodeURIComponent(window.location.pathname + window.location.search)
          navigate(`/login?returnUrl=${ret}`)
        } catch {}
      }
    }
    document.addEventListener('visibilitychange', onVis)
    return () => document.removeEventListener('visibilitychange', onVis)
  }, [expiresAt])

  return (
    <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
  )
}

export function useAuth() {
  return useContext(AuthContext)
}


