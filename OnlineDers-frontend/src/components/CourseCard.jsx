export default function CourseCard({ course, isEnrolled, onView, onEnrollToggle, showEnroll }) {
  return (
    <div className="rounded-2xl border bg-white p-4 shadow transition hover:shadow-lg" data-testid="course-card">
      <div className="mb-2 flex items-center justify-between">
        <h3 className="text-lg font-semibold">{course.title}</h3>
        {course.isPublished && (
          <span className="rounded-full bg-green-100 px-2 py-0.5 text-xs text-green-700">Yayında</span>
        )}
      </div>
      <p className="mb-3 text-sm text-gray-600">{course.category || '—'}</p>
      <div className="flex items-center gap-2">
        <button className="btn" onClick={onView} data-testid="course-view">Görüntüle</button>
        {showEnroll && (
          <button className="btn" onClick={onEnrollToggle}>{isEnrolled ? 'Kaydı Sil' : 'Kursa Katıl'}</button>
        )}
      </div>
    </div>
  )
}


