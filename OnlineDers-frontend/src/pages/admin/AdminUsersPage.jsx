import { useEffect, useMemo, useState } from 'react'
import { listUsers, addUserRole, removeUserRole, listRoles } from '../../services/admin'

const ALL_ROLES = ['Admin', 'Eğitmen', 'Öğrenci']

export default function AdminUsersPage() {
  const [loading, setLoading] = useState(true)
  const [items, setItems] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [total, setTotal] = useState(0)
  const [q, setQ] = useState('')
  const [roleDefs, setRoleDefs] = useState([])

  async function load(p = page, ps = pageSize, query = q) {
    setLoading(true)
    const [res, defs] = await Promise.all([
      listUsers({ page: p, pageSize: ps, q: query }),
      roledefsOnce()
    ])
    setItems(res.items)
    setTotal(res.total)
    setPage(res.page)
    setPageSize(res.pageSize)
    setRoleDefs(defs)
    setLoading(false)
  }

  let __rolesCache = null
  async function roledefsOnce() {
    if (__rolesCache) return __rolesCache
    __rolesCache = await listRoles()
    return __rolesCache
  }

  useEffect(() => { load(1, pageSize, q) }, [])

  const canPrev = page > 1
  const canNext = page * pageSize < total

  async function onAddRole(userId, role) {
    const prev = items
    setItems(prev.map(u => u.id === userId ? { ...u, roles: Array.from(new Set([...(u.roles||[]), role])) } : u))
    try {
      await addUserRole(userId, role)
    } catch {
      setItems(prev)
    }
  }

  async function onRemoveRole(userId, role) {
    const prev = items
    setItems(prev.map(u => u.id === userId ? { ...u, roles: (u.roles||[]).filter(r => r !== role) } : u))
    try {
      await removeUserRole(userId, role)
    } catch {
      setItems(prev)
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold">Admin · Kullanıcılar</h1>
        <div className="flex items-center gap-2">
          <input className="input w-64" placeholder="Ara (email)" value={q} onChange={e=>setQ(e.target.value)} />
          <button className="btn" onClick={()=>load(1, pageSize, q)}>Ara</button>
          <select className="input w-28" value={pageSize} onChange={e=>{ const v=Number(e.target.value); setPageSize(v); load(1, v, q) }}>
            {[10,20,50].map(v=> <option key={v} value={v}>{v}/sayfa</option>)}
          </select>
        </div>
      </div>

      {loading ? <div>Yükleniyor...</div> : (
        items.length === 0 ? <div>Sonuç yok</div> : (
          <div className="overflow-x-auto">
            <table className="min-w-full border text-sm" data-testid="admin-users-table">
              <thead className="bg-gray-50">
                <tr>
                  <th className="border px-3 py-2 text-left">Email</th>
                  <th className="border px-3 py-2 text-left">Roller</th>
                  <th className="border px-3 py-2 w-64">İşlemler</th>
                </tr>
              </thead>
              <tbody>
                {items.map(u => (
                  <tr key={u.id}>
                    <td className="border px-3 py-2">{u.email}</td>
                    <td className="border px-3 py-2">{(u.roles||[]).join(', ')}</td>
                    <td className="border px-3 py-2">
                      <div className="flex flex-wrap gap-2">
                        <select className="input" onChange={e=>{ const r=e.target.value; if(!r) return; onAddRole(u.id, r); e.target.value=''; }}>
                          <option value="">Rol Ekle</option>
                          {ALL_ROLES.map(r => <option key={r} value={r} disabled={(u.roles||[]).includes(r)}>{r}</option>)}
                        </select>
                        {(u.roles||[]).map(r => (
                          <button key={r} className="rounded border px-2 py-1 text-xs" onClick={()=>onRemoveRole(u.id, r)}>Kaldır: {r}</button>
                        ))}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}

      <div className="flex items-center justify-between">
        <div>Toplam: {total}</div>
        <div className="flex gap-2">
          <button className="btn" disabled={!canPrev} onClick={()=>load(page-1, pageSize, q)}>Önceki</button>
          <button className="btn" disabled={!canNext} onClick={()=>load(page+1, pageSize, q)}>Sonraki</button>
        </div>
      </div>
    </div>
  )
}


