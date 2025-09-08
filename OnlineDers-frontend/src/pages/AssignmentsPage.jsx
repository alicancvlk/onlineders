import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { listAssignments } from '../services/assignments'

function deadlineBadge(deadline) {
  if (!deadline) return null
  const d = new Date(deadline)
  const now = new Date()
  if (d < now) return <span className="ml-2 rounded bg-gray-200 px-2 py-0.5 text-xs">Süre doldu</span>
  const diffMs = d - now
  const diffH = diffMs / (1000 * 60 * 60)
  if (diffH <= 48) return <span className="ml-2 rounded bg-red-100 px-2 py-0.5 text-xs text-red-700">&lt; 48 saat</span>
  return <span className="ml-2 rounded bg-green-100 px-2 py-0.5 text-xs text-green-700">{d.toLocaleString()}</span>
}

export default function AssignmentsPage() {
  const { id } = useParams()
  const nav = useNavigate()
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    let active = true
    ;(async () => {
      setLoading(true)
      const list = await listAssignments(id, 1, 50)
      if (!active) return
      setItems(list)
      setLoading(false)
    })()
    return () => { active = false }
  }, [id])

  if (loading) return <div>Yükleniyor...</div>
  if (items.length === 0) return <div>Bu kursta henüz ödev yok.</div>

  return (
    <div className="space-y-3">
      {items.map(a => (
        <div key={a.id} className="card" data-testid="assignment-item">
          <div className="mb-2 flex items-center justify-between">
            <div className="text-lg font-semibold">{a.title}</div>
            <div className="text-sm text-gray-600">Max Puan: {a.maxPoint ?? '-'}</div>
          </div>
          <div className="text-sm text-gray-700">
            Deadline: {a.deadline ? new Date(a.deadline).toLocaleString() : '—'}
            {deadlineBadge(a.deadline)}
          </div>
          <div className="mt-2 text-xs text-gray-500">Oluşturulma: {a.createdAt ? new Date(a.createdAt).toLocaleString() : '—'}</div>
          <div className="mt-3">
            <button className="btn" data-testid="assignment-view" onClick={() => nav(`/assignments/${a.id}`)}>Detaya Git</button>
          </div>
        </div>
      ))}
    </div>
  )
}



