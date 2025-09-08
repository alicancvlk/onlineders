import { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getCourses } from '../services/courseApi'
import { getMyEnrollments } from '../services/enrollmentApi'
import CourseCard from '../components/CourseCard'
import { useAuth } from '../context/AuthContext'

export default function Courses() {
  const nav = useNavigate()
  const { isAuthenticated } = useAuth()
  const [q, setQ] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize] = useState(12)
  const [loading, setLoading] = useState(true)
  const [list, setList] = useState({ items: [], total: 0, page: 1, pageSize: 12 })
  const [enrolledIds, setEnrolledIds] = useState(new Set())

  useEffect(() => {
    let active = true
    async function load() {
      setLoading(true)
      const res = await getCourses({ q, page, pageSize })
      if (!active) return
      setList(res)
      setLoading(false)
    }
    const t = setTimeout(load, 300)
    return () => { active = false; clearTimeout(t) }
  }, [q, page, pageSize])

  useEffect(() => {
    if (!isAuthenticated) return setEnrolledIds(new Set())
    let active = true
    ;(async () => {
      const res = await getMyEnrollments(1, 500)
      if (!active) return
      const ids = new Set(res.items.map(i => i.courseId))
      setEnrolledIds(ids)
    })()
    return () => { active = false }
  }, [isAuthenticated])

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-3">
        <input className="input" placeholder="Kurs ara..." value={q} onChange={e=>{ setQ(e.target.value); setPage(1) }} />
      </div>
      {loading ? (
        <div>Yükleniyor...</div>
      ) : list.items.length === 0 ? (
        <div>Kurs bulunamadı</div>
      ) : (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
          {list.items.map(c => (
            <CourseCard
              key={c.id}
              course={c}
              isEnrolled={enrolledIds.has(c.id)}
              showEnroll={true}
              onView={() => nav(`/courses/${c.id}`)}
              onEnrollToggle={() => nav(`/courses/${c.id}`)}
            />
          ))}
        </div>
      )}
      {list.total > list.page * list.pageSize && (
        <div className="flex justify-center">
          <button className="btn" onClick={() => setPage(p => p + 1)}>Daha Fazla</button>
        </div>
      )}
    </div>
  )
}


