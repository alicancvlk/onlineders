import React from 'react'

export default function ErrorDetailsModal({ open, onClose, data }) {
  if (!open) return null
  const pretty = JSON.stringify(data ?? {}, null, 2)
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
      <div className="w-full max-w-3xl rounded-2xl bg-white p-4 shadow-xl">
        <div className="mb-3 flex items-center justify-between">
          <h2 className="text-lg font-semibold">Hata Detayları</h2>
          <div className="flex gap-2">
            <button
              onClick={() => navigator.clipboard.writeText(JSON.stringify(data ?? {}, null, 2))}
              className="rounded-md border px-3 py-1 text-sm hover:bg-gray-50"
            >
              Kopyala
            </button>
            <button onClick={onClose} className="rounded-md border px-3 py-1 text-sm hover:bg-gray-50">Kapat</button>
          </div>
        </div>
        <div className="rounded-lg bg-gray-100 p-3">
          <pre className="max-h-[60vh] overflow-auto text-sm">{pretty}</pre>
        </div>
      </div>
    </div>
  )
}


