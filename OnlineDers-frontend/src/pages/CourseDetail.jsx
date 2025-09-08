import { useEffect, useMemo, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getCourseDetail } from '../services/courseApi'
import { fetchMyEnrollments } from '../services/enrollments'
import EnrollButton from '../components/EnrollButton'
import { useAuth } from '../context/AuthContext'
import { fetchRatingSummary } from '../services/commentApi'
import RatingSummary from '../components/RatingSummary'
import CommentForm from '../components/CommentForm'
import CommentList from '../components/CommentList'

export default function CourseDetail() {
  const { id } = useParams()
  const { isAuthenticated, userId, roles } = useAuth()
  const [detail, setDetail] = useState(null)
  const [myIds, setMyIds] = useState(new Set())
  const [loading, setLoading] = useState(true)
  const [summary, setSummary] = useState({ average: 0, count: 0 })
  const [showForm, setShowForm] = useState(true)

  useEffect(() => {
    let active = true
    ;(async () => {
      setLoading(true)
      const d = await getCourseDetail(id)
      if (!active) return
      setDetail(d)
      setLoading(false)
    })()
    return () => { active = false }
  }, [id])

  async function refreshEnrollments() {
    if (!isAuthenticated) return setMyIds(new Set())
    const items = await fetchMyEnrollments(1, 500)
    setMyIds(new Set(items.map(i => i.courseId ?? i.id)))
  }

  useEffect(() => { refreshEnrollments() }, [isAuthenticated])

  useEffect(() => {
    if (!id) return
    ;(async () => {
      const s = await fetchRatingSummary(id)
      setSummary(s)
    })()
  }, [id])

  const isEnrolled = useMemo(() => myIds.has(detail?.id), [myIds, detail])

  if (loading) return <div>Yükleniyor...</div>
  if (!detail) return null

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold">{detail.title}</h1>
          <p className="text-sm text-gray-600">{detail.category || '—'}</p>
        </div>
        <div className="flex items-center gap-2">
          <Link to={`/courses/${id}/assignments`} className="btn" data-testid="assignments-link">Ödevler</Link>
          <Link to={`/courses/${id}/quiz`} className="btn" data-testid="quiz-link">Quiz</Link>
          {Array.isArray(roles) && (roles.includes('Instructor') || roles.includes('Eğitmen') || roles.includes('Admin')) && (
            <Link to={`/instructor/courses/${id}/quiz-questions`} className="btn">Quiz Soruları (Eğitmen)</Link>
          )}
          <EnrollButton courseId={detail.id} isEnrolled={!!isEnrolled} onChanged={refreshEnrollments} />
        </div>
      </div>

      {detail.description && (
        <div className="card">
          <p className="whitespace-pre-line text-sm text-gray-800">{detail.description}</p>
        </div>
      )}

      <div className="card">
        <div className="mb-3 flex items-center justify-between">
          <h2 className="text-lg font-semibold">Yorumlar</h2>
          <RatingSummary average={summary.average} count={summary.count} />
        </div>
        {isAuthenticated ? (
          isEnrolled ? (
            showForm ? (
              <CommentForm courseId={id} onSubmitted={() => { setShowForm(false); fetchRatingSummary(id).then(setSummary); }} />
            ) : (
              <div className="mb-3 rounded-lg border bg-blue-50 p-3 text-sm text-blue-800">Bu kurs için yorumunuzu gönderdiniz.</div>
            )
          ) : (
            <div className="mb-3 rounded-lg border bg-blue-50 p-3 text-sm text-blue-800">Yorum için önce kursa katılın.</div>
          )
        ) : null}
        <CommentList
          courseId={id}
          currentUser={isAuthenticated ? { id: userId, roles: roles || [] } : null}
          courseInstructorId={detail.instructorId}
          isAdmin={Array.isArray(roles) ? roles.includes('Admin') : false}
        />
      </div>

      <div className="card">
        <h2 className="mb-3 text-lg font-semibold">Dersler</h2>
        {(!detail.lessons || detail.lessons.length === 0) ? (
          <div>Henüz ders yok</div>
        ) : (
          <ul className="space-y-2">
            {[...detail.lessons].sort((a,b)=>a.orderNo-b.orderNo).map(l => (
              <li key={l.id} className="flex items-center justify-between">
                <div>
                  <span className="font-medium">{l.orderNo}) {l.title}</span>
                  {l.durationSeconds ? (
                    <span className="ml-2 text-sm text-gray-500">— {Math.round(l.durationSeconds/60)} dk</span>
                  ) : null}
                </div>
                <div className="flex gap-2">
                  {l.videoUrl && <a className="text-blue-600 underline" href={l.videoUrl} target="_blank" rel="noreferrer">Video</a>}
                  {l.contentUrl && <a className="text-blue-600 underline" href={l.contentUrl} target="_blank" rel="noreferrer">İçerik</a>}
                </div>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  )
}


