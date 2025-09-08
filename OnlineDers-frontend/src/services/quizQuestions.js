import api from './apiClient'

export async function listQuizQuestions(courseId, page = 1, pageSize = 100) {
  const { data } = await api.get(`/api/courses/${courseId}/quiz-questions?page=${page}&pageSize=${pageSize}`)
  return Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
}

export async function createQuizQuestion(courseId, payload) {
  const { data } = await api.post(`/api/courses/${courseId}/quiz-questions`, payload)
  return data
}

export async function updateQuizQuestion(questionId, payload) {
  const { data } = await api.put(`/api/quiz-questions/${questionId}`, payload)
  return data
}

export async function deleteQuizQuestion(questionId) {
  await api.delete(`/api/quiz-questions/${questionId}`)
}



