import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { fetchMyEnrollments, unenroll } from '../services/enrollments'
import toast from 'react-hot-toast'

export default function MyCourses() {
  const nav = useNavigate()
  const [loading, setLoading] = useState(true)
  const [items, setItems] = useState([])

  async function load() {
    setLoading(true)
    const res = await fetchMyEnrollments(1, 500)
    setItems(res.items || res || [])
    setLoading(false)
  }

  useEffect(() => { load() }, [])

  async function remove(courseId) {
    if (!confirm('Kayıttan çıkmak istiyor musunuz?')) return
    // optimistic update
    setItems(prev => prev.filter(x => x.courseId !== courseId))
    try {
      await unenroll(courseId)
      toast.success('Kayıttan çıkıldı')
    } catch {
      // rollback if needed
      await load()
    }
  }

  if (loading) return <div>Yükleniyor...</div>
  if (items.length === 0) return (
    <div className="card">
      <div className="mb-3">Herhangi bir kursa kayıtlı değilsiniz.</div>
      <button className="btn" onClick={() => nav('/courses')}>Kurslara Git</button>
    </div>
  )

  return (
    <div className="space-y-3">
      {items.map(i => (
        <div key={`${i.courseId}`} className="flex items-center justify-between rounded border bg-white p-3">
          <div>
            <div className="font-medium">{i.courseTitle}</div>
            <div className="text-xs text-gray-500">{new Date(i.enrolledAt).toLocaleString()}</div>
          </div>
          <div className="flex items-center gap-2">
            <button className="btn" onClick={() => nav(`/courses/${i.courseId}`)}>Kursa Git</button>
            <button className="btn" onClick={() => remove(i.courseId)}>Kayıttan Çık</button>
          </div>
        </div>
      ))}
    </div>
  )
}


