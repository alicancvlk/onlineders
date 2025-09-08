import { useState } from 'react'
import toast from 'react-hot-toast'
import RatingStars from './RatingStars'
import { createComment } from '../services/commentApi'

export default function CommentForm({ courseId, onSubmitted }) {
  const [rating, setRating] = useState(5)
  const [text, setText] = useState('')
  const [loading, setLoading] = useState(false)
  const remaining = 1000 - text.length

  async function submit(e) {
    e.preventDefault()
    if (rating < 1 || rating > 5) return toast.error('Puan 1..5 olmalı')
    if (text.length < 1 || text.length > 1000) return toast.error('Yorum 1..1000 karakter')
    setLoading(true)
    try {
      const id = await createComment(courseId, { rating, commentText: text })
      toast.success('Yorum eklendi')
      onSubmitted?.(id)
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={submit} className="space-y-3">
      <div>
        <div className="mb-1 text-sm font-medium">Puan</div>
        <RatingStars value={rating} editable={true} onChange={setRating} />
      </div>
      <div>
        <div className="mb-1 text-sm font-medium">Yorum</div>
        <textarea className="input min-h-[100px]" value={text} onChange={e=>setText(e.target.value)} maxLength={1000} />
        <div className="mt-1 text-right text-xs text-gray-500">{remaining}</div>
      </div>
      <button className="btn" disabled={loading}>{loading ? 'Gönderiliyor...' : 'Gönder'}</button>
    </form>
  )
}


