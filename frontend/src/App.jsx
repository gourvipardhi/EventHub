import { Routes, Route, Link } from 'react-router-dom'

import MainLayout from './layouts/MainLayout.jsx'
import ProtectedRoute from './routes/ProtectedRoute.jsx'

import HomePage from './pages/HomePage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import ForgotPasswordPage from './pages/ForgotPasswordPage.jsx'
import ResetPasswordPage from './pages/ResetPasswordPage.jsx'
import ProfilePage from './pages/ProfilePage.jsx'
import EventsPage from './pages/EventsPage.jsx'
import EventDetailsPage from './pages/EventDetailsPage.jsx'
import MyBookingsPage from './pages/MyBookingsPage.jsx'
import NotificationsPage from './pages/NotificationsPage.jsx'
import DashboardPage from './pages/DashboardPage.jsx'
import ManageEventsPage from './pages/ManageEventsPage.jsx'
import ManageUsersPage from './pages/ManageUsersPage.jsx'
import ReportsPage from './pages/ReportsPage.jsx'
import AttendancePage from './pages/AttendancePage.jsx'

import './App.css'

function TemporaryPage({ title }) {
  return (
    <div className="container py-5 text-center">
      <h1 className="section-title">{title}</h1>

      <Link to="/" className="btn btn-eventhub mt-3">
        Back to Home
      </Link>
    </div>
  )
}

export default function App() {
  return (
    <Routes>

      <Route element={<MainLayout />}>

        <Route index element={<HomePage />} />

        <Route path="events" element={<EventsPage />} />

        <Route path="events/:id" element={<EventDetailsPage />} />

        <Route path="login" element={<LoginPage />} />

        <Route path="register" element={<RegisterPage />} />

        <Route
          path="forgot-password"
          element={<ForgotPasswordPage />}
        />

        <Route
          path="reset-password"
          element={<ResetPasswordPage />}
        />

        <Route
          path="unauthorized"
          element={<TemporaryPage title="Access Denied" />}
        />

        {/* All authenticated users */}

        <Route element={<ProtectedRoute />}>

          <Route path="dashboard" element={<DashboardPage />} />

          <Route path="profile" element={<ProfilePage />} />

          <Route
            path="notifications"
            element={<NotificationsPage />}
          />

        </Route>

        {/* Participant */}

        <Route
          element={
            <ProtectedRoute allowedRoles={['Participant']} />
          }
        >

          <Route path="my-bookings" element={<MyBookingsPage />} />

        </Route>

        {/* Organiser and SuperAdmin */}

        <Route
          element={
            <ProtectedRoute
              allowedRoles={['Organiser', 'SuperAdmin']}
            />
          }
        >

          <Route
            path="manage-events"
            element={<ManageEventsPage />}
          />

          <Route path="reports" element={<ReportsPage />} />

          <Route path="attendance" element={<AttendancePage />} />

        </Route>

        {/* SuperAdmin only */}

        <Route
          element={
            <ProtectedRoute allowedRoles={['SuperAdmin']} />
          }
        >

          <Route
            path="manage-users"
            element={<ManageUsersPage />}
          />

        </Route>

        <Route
          path="*"
          element={<TemporaryPage title="Page Not Found" />}
        />

      </Route>

    </Routes>
  )
}