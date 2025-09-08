import api from './apiClient'

export async function fetchCourse(id) {
  const { data } = await api.get(`/api/courses/${id}`)
  return data
}

export async function fetchRatingSummary(courseId) {
  const { data } = await api.get(`/api/courses/${courseId}/rating`)
  const average = data.average ?? data.averageRating ?? data.avg ?? 0
  const count = data.count ?? data.ratingsCount ?? data.totalReviews ?? 0
  return { average, count }
}



