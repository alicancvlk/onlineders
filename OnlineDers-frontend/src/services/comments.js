import api from './apiClient'

export async function listComments(courseId, page = 1, pageSize = 10) {
  const { data } = await api.get(`/api/courses/${courseId}/comments?page=${page}&pageSize=${pageSize}`)
  const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
  const total = data?.totalCount ?? items.length
  return { items, total }
}

export async function addComment(courseId, payload) {
  const { data } = await api.post(`/api/courses/${courseId}/comments`, payload)
  return data
}

export async function deleteComment(courseId, commentId) {
  await api.delete(`/api/courses/${courseId}/comments/${commentId}`)
}



