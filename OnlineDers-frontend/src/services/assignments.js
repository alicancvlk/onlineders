import api from './apiClient'

export async function listAssignments(courseId, page = 1, pageSize = 20) {
  const { data } = await api.get(`/api/courses/${courseId}/assignments?page=${page}&pageSize=${pageSize}`)
  return Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
}

export async function getAssignment(id) {
  const { data } = await api.get(`/api/assignments/${id}`)
  return data
}

export async function getMySubmission(assignmentId) {
  const { data } = await api.get(`/api/assignments/${assignmentId}/my-submission`, { suppressNotFound: true })
  return data
}

export async function createSubmission(assignmentId, payload) {
  const { data } = await api.post(`/api/assignments/${assignmentId}/submissions`, payload)
  return data
}

export async function updateSubmission(submissionId, payload) {
  const { data } = await api.put(`/api/submissions/${submissionId}`, payload)
  return data
}

export async function deleteSubmission(submissionId) {
  await api.delete(`/api/submissions/${submissionId}`)
}



