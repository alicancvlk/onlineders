import { useEffect, useMemo, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { listQuizForCourse, submitQuiz, getMyQuizResult } from '../services/quiz'
import { useAuth } from '../context/AuthContext'
import toast from 'react-hot-toast'

function normalizeQuestion(q) {
  const id = q.id ?? q.questionId
  const text = q.text ?? q.questionText ?? ''
  const options = (q.options ?? q.choices ?? []).map(o => ({
    id: o.id ?? o.optionId,
    text: o.text ?? o.optionText ?? '',
  }))
  return { id, text, options }
}

export default function CourseQuizPage() {
  const { courseId } = useParams()
  const nav = useNavigate()
  const { isAuthenticated } = useAuth()
  const [loading, setLoading] = useState(true)
  const [questions, setQuestions] = useState([])
  const [answers, setAnswers] = useState({})
  const [result, setResult] = useState(null)

  useEffect(() => {
    if (!isAuthenticated) {
      const ret = encodeURIComponent(`/courses/${courseId}/quiz`)
      nav(`/login?returnUrl=${ret}`)
      return
    }
    let active = true
    ;(async () => {
      setLoading(true)
      try {
        const list = await listQuizForCourse(courseId)
        const normalized = list.map(normalizeQuestion)
        if (!active) return
        setQuestions(normalized)
        const my = await getMyQuizResult(courseId)
        if (!active) return
        setResult(my)
      } catch (e) {
        // 403 enrolled değil ise interceptor yönetecek
      } finally {
        if (active) setLoading(false)
      }
    })()
    return () => { active = false }
  }, [courseId, isAuthenticated, nav])

  function toggleOption(qid, oid) {
    setAnswers(prev => {
      const curr = new Set(prev[qid] || [])
      if (curr.has(oid)) curr.delete(oid)
      else curr.add(oid)
      return { ...prev, [qid]: [...curr] }
    })
  }

  async function onSubmit(e) {
    e.preventDefault()
    // basit validasyon: her soru için en az bir seçenek
    for (const q of questions) {
      if (!answers[q.id] || answers[q.id].length === 0) {
        toast.error('Tüm sorular için en az bir seçenek seçin')
        return
      }
    }
    const payload = { answers: questions.map(q => ({ questionId: q.id, selectedOptionIds: answers[q.id] || [] })) }
    const data = await submitQuiz(courseId, payload)
    setResult(data)
    toast.success('Quiz gönderildi')
  }

  const scoreValue = useMemo(() => {
    if (!result) return null
    return result.score ?? result.totalCorrect ?? result.points ?? null
  }, [result])

  if (loading) return <div>Yükleniyor...</div>
  if (questions.length === 0) return <div>Bu kursta quiz bulunmuyor.</div>

  return (
    <div className="space-y-4">
      {result && (
        <div className="card text-sm">
          <div><span className="font-semibold">Skor:</span> {scoreValue ?? '-'} / {result.totalQuestions ?? questions.length}</div>
          {Array.isArray(result.details) && result.details.length > 0 && (
            <div className="mt-2 space-y-2">
              {result.details.map((d, idx) => (
                <div key={idx} className="rounded bg-gray-50 p-2">
                  {d.explanation && <div className="text-xs text-gray-700">Açıklama: {d.explanation}</div>}
                </div>
              ))}
            </div>
          )}
        </div>
      )}

      <form onSubmit={onSubmit} className="space-y-3">
        {questions.map(q => (
          <div key={q.id} className="card">
            <div className="mb-2 font-medium">{q.text}</div>
            <div className="space-y-2">
              {q.options.map(o => (
                <label key={o.id} className="flex items-center gap-2 text-sm">
                  <input
                    type="checkbox"
                    checked={(answers[q.id] || []).includes(o.id)}
                    onChange={() => toggleOption(q.id, o.id)}
                  />
                  <span>{o.text}</span>
                </label>
              ))}
            </div>
          </div>
        ))}
        <button className="btn">Quiz'i Gönder</button>
      </form>
    </div>
  )
}



