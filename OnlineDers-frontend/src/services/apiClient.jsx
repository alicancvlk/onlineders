import React from 'react'
import axios from 'axios'
import toast from 'react-hot-toast'
import { navigate } from '../router'
import { showErrorDetailsModal } from './errorModal'
import { emitLogout } from './authBus'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || window.location.origin,
  withCredentials: false,
})

api.interceptors.request.use((config) => {
  const t = localStorage.getItem('token')
  const url = config?.url || ''
  if (t && !url.includes('/api/auth/login') && !url.includes('/api/auth/register')) {
    config.headers.Authorization = `Bearer ${t}`
  }
  return config
})

if (!api.__interceptorsAdded) {
  api.__interceptorsAdded = true
  api.interceptors.response.use(
    (res) => res,
    (error) => {
    const { status, data, config } = error.response || {}

    const pd = data || null
    const suppressNotFound = config && config.suppressNotFound
    const traceId = pd?.traceId || pd?.extensions?.traceId
    const baseMessage = (pd && (pd.detail || pd.title)) || error?.message || 'Hata'

    const showCustom = (message) => {
      toast.custom((t) => (
        <div className="pointer-events-auto w-[380px] rounded-xl bg-white p-3 shadow-lg ring-1 ring-black/5">
          <div className="flex items-start gap-3">
            <div className="mt-1 h-2 w-2 shrink-0 rounded-full bg-red-500" />
            <div className="min-w-0 flex-1">
              <div className="text-sm font-medium text-gray-900">
                {message}{traceId ? ` (TraceId: ${traceId})` : ''}
              </div>
              {pd?.errors && (
                <div className="mt-1 text-xs text-gray-600">Form hataları mevcut. “Detay” ile görebilirsiniz.</div>
              )}
            </div>
            <button onClick={() => toast.dismiss(t.id)} className="rounded-md px-2 py-1 text-xs text-gray-500 hover:bg-gray-100">Kapat</button>
          </div>
          <div className="mt-2 flex justify-end gap-2">
            {pd && (
              <button onClick={() => { showErrorDetailsModal(pd); toast.dismiss(t.id) }} className="rounded-md border px-2 py-1 text-xs text-gray-700 hover:bg-gray-50">Detay</button>
            )}
          </div>
        </div>
      ), { duration: 6000 })
    }

    if (status === 400) {
      showCustom(baseMessage || 'Geçersiz istek')
    } else if (status === 401) {
      localStorage.removeItem('token')
      toast.error('Lütfen giriş yapın')
      try {
        const msg = (pd && (pd.detail || pd.title)) || ''
        if (/expire/i.test(msg || '')) emitLogout(true)
      } catch {}
      try {
        const current = window.location.pathname + window.location.search
        const ret = encodeURIComponent(current)
        navigate(`/login?returnUrl=${ret}`)
      } catch {
        navigate('/login')
      }
    } else if (status === 403) {
      showCustom(baseMessage || 'Yetkiniz yok')
    } else if (status === 404) {
      if (config && config.suppressNotFound) {
        // Caller will handle 404 silently
      } else {
        navigate('/not-found')
      }
    } else if (status === 409) {
      showCustom(baseMessage || 'Çakışma hatası')
    } else if (status >= 500) {
      showCustom(baseMessage || `Beklenmeyen hata`)
    } else if (status) {
      showCustom(baseMessage || 'Hata')
    }

      return Promise.reject(error)
    }
  )
}

export default api


