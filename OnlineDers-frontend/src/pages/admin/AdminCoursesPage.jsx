import { useEffect, useState } from 'react'
import { listCourses, setCoursePublished } from '../../services/admin'

export default function AdminCoursesPage() {
  const [loading, setLoading] = useState(true)
  const [items, setItems] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [total, setTotal] = useState(0)
  const [q, setQ] = useState('')

  async function load(p = page, ps = pageSize, query = q) {
    setLoading(true)
    const res = await listCourses({ page: p, pageSize: ps, q: query })
    setItems(res.items)
    setTotal(res.total)
    setPage(res.page)
    setPageSize(res.pageSize)
    setLoading(false)
  }

  useEffect(() => { load(1, pageSize, q) }, [])

  const canPrev = page > 1
  const canNext = page * pageSize < total

  async function togglePublish(id, next) {
    const prev = items
    setItems(prev.map(c => c.id === id ? { ...c, isPublished: next } : c))
    try {
      await setCoursePublished(id, next)
    } catch {
      setItems(prev)
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold">Admin · Kurslar</h1>
        <div className="flex items-center gap-2">
          <input className="input w-64" placeholder="Ara (başlık/kategori)" value={q} onChange={e=>setQ(e.target.value)} />
          <button className="btn" onClick={()=>load(1, pageSize, q)}>Ara</button>
          <select className="input w-28" value={pageSize} onChange={e=>{ const v=Number(e.target.value); setPageSize(v); load(1, v, q) }}>
            {[10,20,50].map(v=> <option key={v} value={v}>{v}/sayfa</option>)}
          </select>
        </div>
      </div>

      {loading ? <div>Yükleniyor...</div> : (
        items.length === 0 ? <div>Sonuç yok</div> : (
          <div className="overflow-x-auto">
            <table className="min-w-full border text-sm" data-testid="admin-courses-table">
              <thead className="bg-gray-50">
                <tr>
                  <th className="border px-3 py-2 text-left">Başlık</th>
                  <th className="border px-3 py-2 text-left">Kategori</th>
                  <th className="border px-3 py-2 text-left">Yayında mı</th>
                  <th className="border px-3 py-2 w-48">İşlem</th>
                </tr>
              </thead>
              <tbody>
                {items.map(c => (
                  <tr key={c.id}>
                    <td className="border px-3 py-2">{c.title}</td>
                    <td className="border px-3 py-2">{c.category || '—'}</td>
                    <td className="border px-3 py-2">{c.isPublished ? 'Evet' : 'Hayır'}</td>
                    <td className="border px-3 py-2">
                      <button className="btn" data-testid="publish-toggle" onClick={()=>togglePublish(c.id, !c.isPublished)}>
                        {c.isPublished ? 'Yayından Kaldır' : 'Yayınla'}
                      </button>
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


