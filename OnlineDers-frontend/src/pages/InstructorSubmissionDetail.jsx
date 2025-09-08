import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getSubmission, updateSubmissionScore } from '../services/submissions'
import toast from 'react-hot-toast'

export default function InstructorSubmissionDetail() {
  const { submissionId } = useParams()
  const nav = useNavigate()
  const [loading, setLoading] = useState(true)
  const [s, setS] = useState(null)

  useEffect(() => {
    let active = true
    ;(async () => {
      setLoading(true)
      try {
        const data = await getSubmission(submissionId)
        if (!active) return
        setS(data)
      } finally {
        if (active) setLoading(false)
      }
    })()
    return () => { active = false }
  }, [submissionId])

  async function onSave(e) {
    e.preventDefault()
    const fd = new FormData(e.currentTarget)
    const score = Number(fd.get('score'))
    const feedback = (fd.get('feedback') || '').toString()
    const updated = await updateSubmissionScore(submissionId, { score, feedback })
    toast.success('Puan güncellendi')
    setS(updated)
  }

  if (loading) return <div>Yükleniyor...</div>
  if (!s) return <div>Gönderim bulunamadı</div>

  const maxPoint = s.assignment?.maxPoint
  return (
    <div className="space-y-4">
      <div className="card">
        <div className="mb-2 text-lg font-semibold">Gönderim</div>
        {s.studentEmail && <div className="text-sm text-gray-600">Öğrenci: {s.studentEmail}</div>}
        {s.createdAt && <div className="text-sm text-gray-600">Tarih: {new Date(s.createdAt).toLocaleString()}</div>}
        {s.textAnswer && <div className="mt-2 whitespace-pre-line">{s.textAnswer}</div>}
        {s.fileUrl && <div className="mt-2"><a className="text-blue-600 underline" href={s.fileUrl} target="_blank" rel="noreferrer">Dosya</a></div>}
        {s.githubUrl && <div className="mt-2"><a className="text-blue-600 underline" href={s.githubUrl} target="_blank" rel="noreferrer">GitHub</a></div>}
      </div>

      <div className="card">
        <div className="mb-2 text-lg font-semibold">Puan Ver</div>
        <form onSubmit={onSave} className="space-y-3">
          <div>
            <div className="mb-1 text-sm">Puan</div>
            <input type="number" name="score" className="input" min={0} max={maxPoint ?? undefined} defaultValue={s.score ?? ''} required />
          </div>
          <div>
            <div className="mb-1 text-sm">Geri Bildirim (opsiyonel)</div>
            <textarea name="feedback" className="input min-h-[80px]" defaultValue={s.feedback || ''} />
          </div>
          <div className="flex items-center gap-2">
            <button className="btn" type="submit">Kaydet</button>
            <button className="btn" type="button" onClick={() => nav(-1)}>Geri</button>
          </div>
        </form>
      </div>
    </div>
  )
}



