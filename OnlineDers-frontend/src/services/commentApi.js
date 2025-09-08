import api from './apiClient'

export async function fetchRatingSummary(courseId) {
  const res = await api.get(`/api/courses/${courseId}/rating`)
  return res.data
}

export async function fetchComments(courseId, page = 1, pageSize = 10) {
  const res = await api.get(`/api/courses/${courseId}/comments`, { params: { page, pageSize } })
  return res.data
}

export async function createComment(courseId, payload) {
  const res = await api.post(`/api/courses/${courseId}/comments`, payload)
  return res.data
}

export async function deleteComment(courseId, commentId) {
  await api.delete(`/api/courses/${courseId}/comments/${commentId}`)
}


