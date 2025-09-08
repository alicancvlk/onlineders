import { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { getAssignment, getMySubmission, createSubmission, updateSubmission, deleteSubmission } from '../services/assignments'
import { useAuth } from '../context/AuthContext'
import toast from 'react-hot-toast'

export default function AssignmentDetail() {
  const { assignmentId } = useParams()
  const nav = useNavigate()
  const { isAuthenticated, roles } = useAuth()
  const [loading, setLoading] = useState(true)
  const [a, setA] = useState(null)
  const [my, setMy] = useState(null)

  const isPastDeadline = useMemo(() => a?.deadline ? new Date(a.deadline) < new Date() : false, [a])
  const isGraded = useMemo(() => !!(my?.score), [my])

  useEffect(() => {
    let active = true
    ;(async () => {
      setLoading(true)
      try {
        const [aa, mm] = await Promise.all([
          getAssignment(assignmentId),
          getMySubmission(assignmentId).catch(() => null),
        ])
        if (!active) return
        setA(aa)
        setMy(mm)
      } finally {
        if (active) setLoading(false)
      }
    })()
    return () => { active = false }
  }, [assignmentId])

  async function onCreate(e) {
    e.preventDefault()
    if (!isAuthenticated) return nav(`/login?returnUrl=${encodeURIComponent(`/assignments/${assignmentId}`)}`)
    if (isPastDeadline) return toast.error('Süre dolmuş')
    const fd = new FormData(e.currentTarget)
    const payload = {
      textAnswer: fd.get('textAnswer') || undefined,
      fileUrl: fd.get('fileUrl') || undefined,
      githubUrl: fd.get('githubUrl') || undefined,
    }
    if (!payload.textAnswer && !payload.fileUrl && !payload.githubUrl) return toast.error('En az bir alan girin')
    const created = await createSubmission(assignmentId, payload)
    toast.success('Gönderim oluşturuldu')
    setMy(created)
  }

  async function onUpdate(e) {
    e.preventDefault()
    if (isPastDeadline || isGraded) return
    const fd = new FormData(e.currentTarget)
    const payload = {
      textAnswer: fd.get('textAnswer') || undefined,
      fileUrl: fd.get('fileUrl') || undefined,
      githubUrl: fd.get('githubUrl') || undefined,
    }
    const updated = await updateSubmission(my.id, payload)
    toast.success('Gönderim güncellendi')
    setMy(updated)
  }

  async function onDelete() {
    if (isPastDeadline || isGraded) return
    if (!confirm('Gönderimi silmek istiyor musunuz?')) return
    await deleteSubmission(my.id)
    toast.success('Gönderim silindi')
    setMy(null)
  }

  if (loading) return <div>Yükleniyor...</div>
  if (!a) return <div>Ödev bulunamadı</div>

  return (
    <div className="space-y-4">
      <div className="card">
        <div className="mb-2 flex items-center justify-between">
          <div className="text-lg font-semibold">{a.title}</div>
          <div className="flex items-center gap-2">
            {(Array.isArray(roles) && (roles.includes('Instructor') || roles.includes('Eğitmen') || roles.includes('Admin'))) && (
              <Link to={`/instructor/assignments/${assignmentId}/submissions`} className="btn" data-testid="instructor-submissions-link">Gönderimler (Eğitmen)</Link>
            )}
            <div className="text-sm text-gray-600">Max Puan: {a.maxPoint ?? '-'}</div>
          </div>
        </div>
        <div className="text-sm text-gray-700">
          Deadline: {a.deadline ? new Date(a.deadline).toLocaleString() : '—'}
          {isPastDeadline ? (
            <span className="ml-2 rounded bg-gray-200 px-2 py-0.5 text-xs">Süre doldu</span>
          ) : null}
        </div>
        {my?.score != null && (
          <div className="mt-2 rounded bg-green-50 p-2 text-sm text-green-700">Not: {my.score} / {a.maxPoint ?? '-'}
          </div>
        )}
        {a.description && (
          <div className="mt-3 whitespace-pre-line text-sm text-gray-800">{a.description}</div>
        )}
      </div>

      {/* Submission area */}
      {!my ? (
        <div className="card">
          <div className="mb-2 text-lg font-semibold">Gönderim Yap</div>
          <form onSubmit={onCreate} className="space-y-3">
            <div>
              <div className="mb-1 text-sm">Metin Cevabı</div>
              <textarea name="textAnswer" className="input min-h-[100px]" />
            </div>
            <div>
              <div className="mb-1 text-sm">Dosya URL</div>
              <input name="fileUrl" className="input" placeholder="https://..." />
            </div>
            <div>
              <div className="mb-1 text-sm">GitHub URL</div>
              <input name="githubUrl" className="input" placeholder="https://github.com/..." />
            </div>
            <button className="btn" disabled={isPastDeadline}>Gönder</button>
          </form>
        </div>
      ) : (
        <div className="card space-y-3">
          <div className="text-lg font-semibold">Gönderimi Gör</div>
          {my.textAnswer && <div><div className="mb-1 text-sm">Metin</div><div className="whitespace-pre-line">{my.textAnswer}</div></div>}
          {my.fileUrl && <div><a className="text-blue-600 underline" href={my.fileUrl} target="_blank" rel="noreferrer">Dosya</a></div>}
          {my.githubUrl && <div><a className="text-blue-600 underline" href={my.githubUrl} target="_blank" rel="noreferrer">GitHub</a></div>}

          <div className="pt-2">
            <div className="mb-2 text-sm text-gray-600">Güncelle</div>
            <form onSubmit={onUpdate} className="space-y-3">
              <div>
                <div className="mb-1 text-sm">Metin Cevabı</div>
                <textarea name="textAnswer" className="input min-h-[100px]" defaultValue={my.textAnswer || ''} />
              </div>
              <div>
                <div className="mb-1 text-sm">Dosya URL</div>
                <input name="fileUrl" className="input" defaultValue={my.fileUrl || ''} />
              </div>
              <div>
                <div className="mb-1 text-sm">GitHub URL</div>
                <input name="githubUrl" className="input" defaultValue={my.githubUrl || ''} />
              </div>
              <div className="flex items-center gap-2">
                <button className="btn" disabled={isPastDeadline || isGraded} title={(isPastDeadline || isGraded) ? 'Süre doldu veya not verilmiş' : ''}>Kaydet</button>
                <button type="button" className="btn" onClick={onDelete} disabled={isPastDeadline || isGraded} title={(isPastDeadline || isGraded) ? 'Süre doldu veya not verilmiş' : ''}>Sil</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  )
}



