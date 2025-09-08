import { Toaster } from 'react-hot-toast'
import RoutesConfig from './routes'
import { AuthProvider } from './context/AuthContext'
import { useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { setNavigator } from './router'

function App() {
  const navigate = useNavigate()
  useEffect(() => { setNavigator(navigate) }, [navigate])
  return (
    <AuthProvider>
      <RoutesConfig />
      <Toaster position="top-right" />
    </AuthProvider>
  )
}

export default App


