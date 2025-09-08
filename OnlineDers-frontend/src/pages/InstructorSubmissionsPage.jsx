import { useEffect, useMemo, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { listSubmissionsByAssignment } from '../services/submissions'

export default function InstructorSubmissionsPage() {
  const { assignmentId } = useParams()
  const nav = useNavigate()
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [onlyUngraded, setOnlyUngraded] = useState(false)

  useEffect(() => {
    let active = true
    ;(async () => {
      setLoading(true)
      const { items } = await listSubmissionsByAssignment(assignmentId, 1, 100)
      if (!active) return
      setItems(items)
      setLoading(false)
    })()
    return () => { active = false }
  }, [assignmentId])

  const filtered = useMemo(() => items.filter(i => !onlyUngraded || i.score == null), [items, onlyUngraded])

  if (loading) return <div>Yükleniyor...</div>
  if (filtered.length === 0) return (
    <div>
      <div className="mb-3 flex items-center justify-between">
        <h1 className="text-xl font-semibold">Gönderimler</h1>
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={onlyUngraded} onChange={e=>setOnlyUngraded(e.target.checked)} /> Sadece not verilmemişler
        </label>
      </div>
      <div>Bu ödeve henüz gönderim yok.</div>
    </div>
  )

  return (
    <div>
      <div className="mb-3 flex items-center justify-between">
        <h1 className="text-xl font-semibold">Gönderimler</h1>
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={onlyUngraded} onChange={e=>setOnlyUngraded(e.target.checked)} /> Sadece not verilmemişler
        </label>
      </div>
      <div className="overflow-x-auto">
        <table className="min-w-full border">
          <thead>
            <tr className="bg-gray-50 text-left text-sm">
              <th className="border px-3 py-2">Öğrenci</th>
              <th className="border px-3 py-2">Oluşturulma</th>
              <th className="border px-3 py-2">Durum</th>
              <th className="border px-3 py-2">Puan</th>
              <th className="border px-3 py-2"></th>
            </tr>
          </thead>
          <tbody>
            {filtered.map(row => {
              const student = row.studentEmail || row.studentName || row.ownerEmail || '-'
              const graded = row.score != null
              return (
                <tr key={row.id} className="text-sm">
                  <td className="border px-3 py-2">{student}</td>
                  <td className="border px-3 py-2">{row.createdAt ? new Date(row.createdAt).toLocaleString() : '—'}</td>
                  <td className="border px-3 py-2">
                    {graded ? <span className="rounded bg-green-100 px-2 py-0.5 text-green-700">Not Verildi</span> : <span className="rounded bg-yellow-100 px-2 py-0.5 text-yellow-700">Bekliyor</span>}
                  </td>
                  <td className="border px-3 py-2">{row.score ?? '-'}</td>
                  <td className="border px-3 py-2 text-right">
                    <button className="btn" onClick={() => nav(`/instructor/submissions/${row.id}`)}>
                      {graded ? 'Güncelle' : 'Puan Ver'}
                    </button>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </div>
  )
}



