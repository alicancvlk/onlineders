import { useNavigate } from 'react-router-dom'
import toast from 'react-hot-toast'
import { enroll, unenroll } from '../services/enrollments'
import { useAuth } from '../context/AuthContext'

export default function EnrollButton({ courseId, isEnrolled, onChanged }) {
  const nav = useNavigate()
  const { isAuthenticated } = useAuth()

  async function onClick() {
    if (!isAuthenticated) {
      try {
        const current = `/courses/${courseId}`
        nav(`/login?returnUrl=${encodeURIComponent(current)}`)
      } catch {
        nav('/login')
      }
      return
    }
    if (!isEnrolled) {
      const res = await enroll(courseId)
      if (res?.enrollmentId) toast.success('Kursa katıldınız')
      onChanged?.()
    } else {
      if (!confirm('Kaydınızı silmek istiyor musunuz?')) return
      await unenroll(courseId)
      toast.success('Kayıt silindi')
      onChanged?.()
    }
  }

  return (
    <button className="btn" onClick={onClick} data-testid={isEnrolled ? 'unenroll-btn' : 'enroll-btn'}>
      {isEnrolled ? 'Kaydı Sil' : 'Kursa Katıl'}
    </button>
  )
}


