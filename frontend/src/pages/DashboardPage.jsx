import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'

import api from '../services/api'
import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler'

function StatCard({ label, value, icon }) {
  return (
    <div className="col-sm-6 col-lg-3">

      <div className="card border-0 shadow-sm p-4 h-100">

        <div className="d-flex justify-content-between align-items-center">

          <span className="text-secondary">
            {label}
          </span>

          <i
            className={`bi ${icon} fs-3`}
            style={{ color: '#806039' }}
          ></i>

        </div>

        <h2 className="fw-bold mt-3 mb-0">
          {value ?? 0}
        </h2>

      </div>

    </div>
  )
}

export default function DashboardPage() {
  const { user } = useAuth()

  const [stats, setStats] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [retry, setRetry] = useState(0)

  useEffect(() => {
    let active = true

    async function loadDashboard() {
      setLoading(true)
      setError('')

      try {
        const response = await api.get('/Dashboard/stats')

        if (active) {
          setStats(response.data)
        }
      } catch (err) {
        if (active) {
          setError(getErrorMessage(err))
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadDashboard()

    return () => {
      active = false
    }
  }, [retry])

  const role = user?.role

  const isParticipant = role === 'Participant'
  const isAdmin = role === 'SuperAdmin'

  const cards = []

  if (stats) {
    if (isAdmin) {
      cards.push(
        ['Total Users', stats.totalUsers, 'bi-people'],
        ['Active Users', stats.activeUsers, 'bi-person-check'],
        ['Organisers', stats.totalOrganisers, 'bi-person-workspace'],
        ['Participants', stats.totalParticipants, 'bi-person']
      )
    }

    if (!isParticipant) {
      cards.push(
        ['Total Events', stats.totalEvents, 'bi-calendar3'],
        ['Published Events', stats.publishedEvents, 'bi-calendar-check'],
        ['Draft Events', stats.draftEvents, 'bi-pencil-square'],
        ['Cancelled Events', stats.cancelledEvents, 'bi-calendar-x'],
        ['Completed Events', stats.completedEvents, 'bi-check2-circle'],
        ['Total Capacity', stats.totalCapacity, 'bi-people-fill'],
        ['Available Seats', stats.availableSeats, 'bi-grid'],
        ['Total Attendance', stats.totalAttendance, 'bi-person-check-fill']
      )
    }

    cards.push(
      ['Total Bookings', stats.totalBookings, 'bi-ticket-perforated'],
      ['Confirmed Bookings', stats.confirmedBookings, 'bi-check-circle'],
      ['Waitlisted Bookings', stats.waitlistedBookings, 'bi-hourglass-split'],
      ['Cancelled Bookings', stats.cancelledBookings, 'bi-x-circle'],
      ['Upcoming Events', stats.upcomingEvents, 'bi-calendar-event'],
      ['Unread Notifications', stats.unreadNotifications, 'bi-bell']
    )

    if (isParticipant) {
      cards.push(
        ['Events Attended', stats.totalAttendance, 'bi-person-check']
      )
    }
  }

  return (
    <div className="container py-5">

      <div className="card border-0 shadow-sm p-4 mb-4">

        <div className="d-flex flex-wrap justify-content-between align-items-center gap-3">

          <div>

            <span className="badge text-bg-light border mb-3">
              {role}
            </span>

            <h1 className="section-title">
              Welcome, {user?.fullName || 'User'}!
            </h1>

            <p className="text-secondary mb-0">
              Here is your EventHub dashboard.
            </p>

          </div>

          <i
            className="bi bi-speedometer2 display-4"
            style={{ color: '#806039' }}
          ></i>

        </div>

      </div>

      {error && (

        <div className="alert alert-danger">

          {error}

          <button
            className="btn btn-sm btn-outline-danger ms-3"
            onClick={() => setRetry(value => value + 1)}
          >
            Retry
          </button>

        </div>

      )}

      {loading ? (

        <div className="text-center py-5">
          <div className="spinner-border" role="status" />
          <p className="mt-3">Loading dashboard...</p>
        </div>

      ) : stats && (

        <>

          <h4 className="fw-bold mb-3">
            Overview
          </h4>

          <div className="row g-3 mb-5">

            {cards.map(([label, value, icon]) => (

              <StatCard
                key={label}
                label={label}
                value={value}
                icon={icon}
              />

            ))}

          </div>

        </>

      )}

      <h4 className="fw-bold mb-3">
        Quick Actions
      </h4>

      <div className="d-flex flex-wrap gap-3">

        <Link
          to="/events"
          className="btn btn-eventhub"
        >
          <i className="bi bi-calendar-event me-2"></i>
          Explore Events
        </Link>

        {isParticipant && (

          <Link
            to="/my-bookings"
            className="btn btn-outline-secondary"
          >
            <i className="bi bi-ticket me-2"></i>
            My Bookings
          </Link>

        )}

        <Link
          to="/notifications"
          className="btn btn-outline-secondary"
        >
          <i className="bi bi-bell me-2"></i>
          Notifications
        </Link>

        <Link
          to="/profile"
          className="btn btn-outline-secondary"
        >
          <i className="bi bi-person me-2"></i>
          My Profile
        </Link>

      </div>

    </div>
  )
}


