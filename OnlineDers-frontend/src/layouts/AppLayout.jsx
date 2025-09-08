import Navbar from '../components/Navbar'
import { Outlet } from 'react-router-dom'
import React from 'react'
import ErrorDetailsModal from '../components/ErrorDetailsModal'
import { registerErrorModal } from '../services/errorModal'

export default function AppLayout() {
  const [errOpen, setErrOpen] = React.useState(false)
  const [errData, setErrData] = React.useState(null)

  React.useEffect(() => {
    registerErrorModal((data) => {
      setErrData(data ?? {})
      setErrOpen(true)
    })
  }, [])

  return (
    <div>
      <Navbar />
      <main className="container py-8">
        <Outlet />
      </main>
      <ErrorDetailsModal open={errOpen} data={errData} onClose={() => setErrOpen(false)} />
    </div>
  )
}



