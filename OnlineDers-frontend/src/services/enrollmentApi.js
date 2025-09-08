import api from './apiClient'

export async function enroll(courseId) {
  const res = await api.post(`/api/courses/${courseId}/enroll`)
  return res.data
}

export async function unenroll(courseId) {
  await api.delete(`/api/courses/${courseId}/enroll`)
}

export async function getMyEnrollments(page = 1, pageSize = 500) {
  const res = await api.get('/api/enrollments/my', { params: { page, pageSize } })
  return res.data
}


