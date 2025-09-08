import { useEffect, useState } from 'react'
import { fetchComments, deleteComment } from '../services/commentApi'
import CommentItem from './CommentItem'
import toast from 'react-hot-toast'

export default function CommentList({ courseId, currentUser, courseInstructorId, isAdmin }) {
  const [loading, setLoading] = useState(true)
  const [items, setItems] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize] = useState(10)
  const [total, setTotal] = useState(0)

  async function load(p = 1, append = false) {
    setLoading(true)
    const res = await fetchComments(courseId, p, pageSize)
    setLoading(false)
    setTotal(res.total)
    setPage(res.page)
    setItems(append ? [...items, ...res.items] : res.items)
  }

  useEffect(() => { load(1, false) }, [courseId])

  function canDeleteComment(c) {
    if (!currentUser) return false
    if (isAdmin) return true
    const isInstructorOwner = currentUser?.id === courseInstructorId && (currentUser.roles || []).includes('Eğitmen')
    if (isInstructorOwner) return true
    return currentUser?.id === c.studentId
  }

  async function onDelete(id) {
    if (!confirm('Yorumu silmek istiyor musunuz?')) return
    await deleteComment(courseId, id)
    toast.success('Yorum silindi')
    setItems(items.filter(i => i.id !== id))
    setTotal(t => Math.max(0, t - 1))
  }

  if (loading && items.length === 0) return <div>Yükleniyor...</div>
  if (items.length === 0) return <div>İlk yorumu siz yazın!</div>

  return (
    <div>
      <div>
        {items.map(c => (
          <CommentItem key={c.id} comment={c} canDelete={canDeleteComment(c)} onDelete={onDelete} />
        ))}
      </div>
      {total > page * pageSize && (
        <div className="mt-3 text-center">
          <button className="btn" onClick={() => load(page + 1, true)}>Daha Fazla</button>
        </div>
      )}
    </div>
  )
}


