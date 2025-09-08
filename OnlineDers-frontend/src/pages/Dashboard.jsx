import { useAuth } from '../context/AuthContext'

export default function Dashboard() {
  const { email, roles } = useAuth()
  const has = (r) => roles.includes(r)
  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold">Hoş geldin {email}</h1>
      <div className="card">
        <h2 className="mb-2 font-medium">Roller</h2>
        <p className="text-sm text-gray-700">{roles.join(', ') || '—'}</p>
      </div>
      <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
        {has('Öğrenci') && (
          <div className="card">
            <h3 className="font-semibold">Öğrenci</h3>
            <ul className="list-disc pl-5 text-sm text-gray-700">
              <li>Courses</li>
              <li>My Courses</li>
            </ul>
          </div>
        )}
        {has('Eğitmen') && (
          <div className="card">
            <h3 className="font-semibold">Eğitmen</h3>
            <ul className="list-disc pl-5 text-sm text-gray-700">
              <li>My Courses (manage)</li>
              <li>Assignments</li>
              <li>Quiz</li>
            </ul>
          </div>
        )}
        {has('Admin') && (
          <div className="card">
            <h3 className="font-semibold">Admin</h3>
            <ul className="list-disc pl-5 text-sm text-gray-700">
              <li>Users</li>
              <li>Roles</li>
            </ul>
          </div>
        )}
      </div>
    </div>
  )
}


