import api from './apiClient'

export async function listSubmissionsByAssignment(assignmentId, page = 1, pageSize = 20) {
  const { data } = await api.get(`/api/assignments/${assignmentId}/submissions?page=${page}&pageSize=${pageSize}`)
  const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
  return { items, total: data?.totalCount ?? items.length }
}

export async function getSubmission(submissionId) {
  const { data } = await api.get(`/api/submissions/${submissionId}`)
  return data
}

export async function updateSubmissionScore(submissionId, { score, feedback }) {
  const { data } = await api.patch(`/api/submissions/${submissionId}/score`, { score, feedback })
  return data
}



