import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { listQuizQuestions, createQuizQuestion, updateQuizQuestion, deleteQuizQuestion } from '../services/quizQuestions'
import toast from 'react-hot-toast'

function normalize(q) {
  return {
    id: q.id ?? q.questionId,
    text: q.text ?? q.questionText ?? '',
    options: (q.options ?? q.choices ?? []).map(o => ({ id: o.id ?? o.optionId, text: o.text ?? o.optionText ?? '', isCorrect: o.isCorrect ?? o.correct ?? false })),
    createdAt: q.createdAt,
  }
}

export default function InstructorQuizQuestionsPage() {
  const { courseId } = useParams()
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [editing, setEditing] = useState(null) // question or null

  async function load() {
    setLoading(true)
    const list = await listQuizQuestions(courseId)
    setItems(list.map(normalize))
    setLoading(false)
  }

  useEffect(() => { load() }, [courseId])

  function startCreate() {
    setEditing({ id: null, text: '', options: [ { id: 'o1', text: '', isCorrect: false }, { id: 'o2', text: '', isCorrect: false } ] })
  }

  function startEdit(q) { setEditing(JSON.parse(JSON.stringify(q))) }
  function cancelEdit() { setEditing(null) }

  function addOption() {
    setEditing(prev => ({ ...prev, options: [...prev.options, { id: 'o' + (prev.options.length + 1), text: '', isCorrect: false }] }))
  }

  function updateOption(idx, patch) {
    setEditing(prev => ({ ...prev, options: prev.options.map((o, i) => i === idx ? { ...o, ...patch } : o) }))
  }

  async function onSave(e) {
    e.preventDefault()
    const q = editing
    if (!q.text || q.text.length < 5 || q.text.length > 500) return toast.error('Soru 5-500 karakter olmalı')
    if (q.options.length < 2) return toast.error('En az 2 seçenek')
    if (!q.options.some(o => o.isCorrect)) return toast.error('En az 1 doğru seçenek')
    const payload = { text: q.text, options: q.options.map(o => ({ text: o.text, isCorrect: !!o.isCorrect })) }
    if (!q.id) await createQuizQuestion(courseId, payload)
    else await updateQuizQuestion(q.id, payload)
    toast.success('Kaydedildi')
    setEditing(null)
    load()
  }

  async function onDelete(id) {
    if (!confirm('Soru silinsin mi?')) return
    await deleteQuizQuestion(id)
    toast.success('Silindi')
    load()
  }

  if (loading) return <div>Yükleniyor...</div>

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold">Quiz Soruları</h1>
        <button className="btn" onClick={startCreate}>Yeni Soru</button>
      </div>

      {items.length === 0 ? (
        <div>Henüz soru yok.</div>
      ) : (
        <div className="space-y-2">
          {items.map(q => (
            <div key={q.id} className="card">
              <div className="mb-2 flex items-center justify-between">
                <div className="font-medium">{q.text.slice(0, 120)}</div>
                <div className="text-sm text-gray-600">Seçenek: {q.options.length} — Doğru: {q.options.filter(o=>o.isCorrect).length}</div>
              </div>
              <div className="flex items-center gap-2">
                <button className="btn" onClick={() => startEdit(q)}>Düzenle</button>
                <button className="btn" onClick={() => onDelete(q.id)}>Sil</button>
              </div>
            </div>
          ))}
        </div>
      )}

      {editing && (
        <div className="card">
          <form onSubmit={onSave} className="space-y-3">
            <div>
              <div className="mb-1 text-sm">Soru</div>
              <textarea className="input min-h-[80px]" value={editing.text} onChange={e=>setEditing({...editing, text: e.target.value})} />
            </div>
            <div className="space-y-2">
              <div className="text-sm font-medium">Seçenekler</div>
              {editing.options.map((o, idx) => (
                <div key={idx} className="flex items-center gap-2">
                  <input className="input" value={o.text} onChange={e=>updateOption(idx, { text: e.target.value })} placeholder={`Seçenek ${idx+1}`} />
                  <label className="flex items-center gap-1 text-sm">
                    <input type="checkbox" checked={!!o.isCorrect} onChange={e=>updateOption(idx, { isCorrect: e.target.checked })} /> Doğru
                  </label>
                </div>
              ))}
              <button type="button" className="btn" onClick={addOption}>Seçenek Ekle</button>
            </div>
            <div className="flex items-center gap-2">
              <button className="btn" type="submit">Kaydet</button>
              <button className="btn" type="button" onClick={cancelEdit}>Vazgeç</button>
            </div>
          </form>
        </div>
      )}
    </div>
  )
}



