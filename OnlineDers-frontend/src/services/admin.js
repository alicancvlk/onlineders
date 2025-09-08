import api from './apiClient'

export async function listRoles() {
  const { data } = await api.get('/api/admin/roles')
  return Array.isArray(data) ? data : []
}

export async function listUsers({ page = 1, pageSize = 10, q = '' } = {}) {
  const { data } = await api.get('/api/admin/users', { params: { page, pageSize, q } })
  const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
  const total = data?.total ?? items.length
  return { items, total, page: data?.page ?? page, pageSize: data?.pageSize ?? pageSize }
}

export async function getUser(userId) {
  const { data } = await api.get(`/api/admin/users/${userId}`)
  return data
}

export async function addUserRole(userId, roleName) {
  const [user, roles] = await Promise.all([getUser(userId), listRoles()])
  const currentRoleNames = Array.isArray(user?.roles) ? user.roles : []
  if (currentRoleNames.includes(roleName)) return
  const role = roles.find(r => r.name === roleName)
  if (!role) throw new Error('ROLE_NOT_FOUND')
  const currentRoleIds = roles.filter(r => currentRoleNames.includes(r.name)).map(r => r.id)
  const nextRoleIds = Array.from(new Set([...currentRoleIds, role.id]))
  await api.patch(`/api/admin/users/${userId}/roles`, { roleIds: nextRoleIds })
}

export async function removeUserRole(userId, roleName) {
  const [user, roles] = await Promise.all([getUser(userId), listRoles()])
  const currentRoleNames = Array.isArray(user?.roles) ? user.roles : []
  if (!currentRoleNames.includes(roleName)) return
  const currentRoleIds = roles.filter(r => currentRoleNames.includes(r.name)).map(r => r.id)
  const remove = roles.find(r => r.name === roleName)
  const nextRoleIds = currentRoleIds.filter(id => id !== remove?.id)
  await api.patch(`/api/admin/users/${userId}/roles`, { roleIds: nextRoleIds })
}

export async function listCourses({ page = 1, pageSize = 10, q = '' } = {}) {
  const { data } = await api.get('/api/courses', { params: { page, pageSize, q } })
  const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : [])
  const total = data?.total ?? items.length
  return { items, total, page: data?.page ?? page, pageSize: data?.pageSize ?? pageSize }
}

export async function setCoursePublished(courseId, isPublished) {
  await api.put(`/api/courses/${courseId}`, { isPublished })
}


