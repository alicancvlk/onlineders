import api from './apiClient'

export async function listQuizForCourse(courseId) {
  const { data } = await api.get(`/api/courses/${courseId}/quiz-questions`)
  return Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
}

export async function submitQuiz(courseId, payload) {
  const endpoints = [
    `/api/courses/${courseId}/quiz/submit`,
    `/api/courses/${courseId}/quizzes/submit`,
  ]
  let lastErr
  for (const ep of endpoints) {
    try {
      const { data } = await api.post(ep, payload)
      return data
    } catch (e) {
      lastErr = e
    }
  }
  throw lastErr
}

export async function getMyQuizResult(courseId) {
  const endpoints = [
    `/api/courses/${courseId}/quiz/my-result`,
    `/api/courses/${courseId}/quizzes/my-result`,
  ]
  for (const ep of endpoints) {
    try {
      const { data } = await api.get(ep)
      return data
    } catch (e) {
      if (e?.response?.status === 404) continue
      throw e
    }
  }
  return null
}



