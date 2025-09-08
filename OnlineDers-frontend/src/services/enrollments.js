import api from './apiClient'

export async function fetchMyEnrollments(page = 1, pageSize = 100) {
  const { data } = await api.get(`/api/enrollments/my?page=${page}&pageSize=${pageSize}`)
  const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
  return items
}

export async function enroll(courseId) {
  const { data } = await api.post(`/api/courses/${courseId}/enroll`)
  return data
}

export async function unenroll(courseId) {
  await api.delete(`/api/courses/${courseId}/enroll`)
}



