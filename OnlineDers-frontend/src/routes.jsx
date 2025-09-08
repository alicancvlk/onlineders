import { Routes, Route, Navigate } from 'react-router-dom'
import AppLayout from './layouts/AppLayout'
import ProtectedRoute from './components/ProtectedRoute'
import Login from './pages/Login'
import Register from './pages/Register'
import Dashboard from './pages/Dashboard'
import NotFound from './pages/NotFound'
import Courses from './pages/Courses'
import CourseDetail from './pages/CourseDetail'
import MyCourses from './pages/MyCourses'
import AssignmentsPage from './pages/AssignmentsPage'
import AssignmentDetail from './pages/AssignmentDetail'
import RoleRoute from './components/RoleRoute'
import InstructorSubmissionsPage from './pages/InstructorSubmissionsPage'
import InstructorSubmissionDetail from './pages/InstructorSubmissionDetail'
import CourseQuizPage from './pages/CourseQuizPage'
import InstructorQuizQuestionsPage from './pages/InstructorQuizQuestionsPage'
import AdminUsersPage from './pages/admin/AdminUsersPage'
import AdminCoursesPage from './pages/admin/AdminCoursesPage'

export default function RoutesConfig() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/courses" replace />} />
      <Route element={<AppLayout />}> 
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/dashboard" element={
          <ProtectedRoute>
            <Dashboard />
          </ProtectedRoute>
        } />
        <Route path="/courses" element={<Courses />} />
        <Route path="/courses/:id" element={<CourseDetail />} />
        <Route path="/courses/:courseId/quiz" element={<CourseQuizPage />} />
        <Route path="/courses/:id/assignments" element={<AssignmentsPage />} />
        <Route path="/assignments/:assignmentId" element={<AssignmentDetail />} />
        <Route path="/my-courses" element={
          <ProtectedRoute>
            <MyCourses />
          </ProtectedRoute>
        } />
        <Route path="/instructor" element={
          <ProtectedRoute roleGuard={["Instructor", "Admin"]}>
            <div className="container py-8">Eğitmen Paneli (placeholder)</div>
          </ProtectedRoute>
        } />
        <Route path="/admin/*" element={
          <ProtectedRoute roleGuard={["Admin"]}>
            <div className="container py-8">Admin area (placeholder)</div>
          </ProtectedRoute>
        } />
        <Route path="/admin" element={<RoleRoute roles={["Admin"]}><Navigate to="/admin/users" replace /></RoleRoute>} />
        <Route path="/admin/users" element={<RoleRoute roles={["Admin"]}><AdminUsersPage /></RoleRoute>} />
        <Route path="/admin/courses" element={<RoleRoute roles={["Admin"]}><AdminCoursesPage /></RoleRoute>} />
        <Route path="/instructor/assignments/:assignmentId/submissions" element={
          <RoleRoute roles={["Instructor","Eğitmen","Admin"]}>
            <InstructorSubmissionsPage />
          </RoleRoute>
        } />
        <Route path="/instructor/submissions/:submissionId" element={
          <RoleRoute roles={["Instructor","Eğitmen","Admin"]}>
            <InstructorSubmissionDetail />
          </RoleRoute>
        } />
        <Route path="/instructor/courses/:courseId/quiz-questions" element={
          <RoleRoute roles={["Instructor","Eğitmen","Admin"]}>
            <InstructorQuizQuestionsPage />
          </RoleRoute>
        } />
        <Route path="/not-found" element={<NotFound />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  )
}


