import api from './apiClient'

export async function getCourses({ q, category, instructorId, page = 1, pageSize = 12 } = {}) {
  const res = await api.get('/api/courses', { params: { q, category, instructorId, page, pageSize } })
  return res.data
}

export async function getCourseDetail(id) {
  const res = await api.get(`/api/courses/${id}`)
  return res.data
}


