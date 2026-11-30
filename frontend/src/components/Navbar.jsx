import { useState, useEffect } from 'react'
import {
  Link,
  NavLink,
  useNavigate,
  useLocation,
} from 'react-router-dom'

import { useAuth } from '../context/useAuth.js'
import notificationService from '../services/notificationService'

export default function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false)
  const [unreadCount, setUnreadCount] = useState(0)

  const {
    user,
    isAuthenticated,
    loading,
    logout,
  } = useAuth()

  const navigate = useNavigate()
  const location = useLocation()

  useEffect(() => {
    let active = true

    async function loadUnreadCount() {
      if (!isAuthenticated) {
        if (active) setUnreadCount(0)
        return
      }

      try {
        const count = await notificationService.getUnreadCount()

        if (active) setUnreadCount(count)
      } catch {
        if (active) setUnreadCount(0)
      }
    }

    loadUnreadCount()

    const timer = setInterval(loadUnreadCount, 15000)

    return () => {
      active = false
      clearInterval(timer)
    }
  }, [isAuthenticated, user?.id, location.pathname])

  function closeMenu() {
    setMenuOpen(false)
  }

  function handleLogout() {
    logout()
    setUnreadCount(0)
    closeMenu()
    navigate('/login', { replace: true })
  }

  const links = [
    ['/', 'Home'],
    ['/events', 'Events'],
  ]

  if (isAuthenticated) {
    links.push(['/dashboard', 'Dashboard'])

    if (user?.role === 'Participant') {
      links.push(['/my-bookings', 'My Bookings'])
    }

    if (['Organiser', 'SuperAdmin'].includes(user?.role)) {
      links.push(
        ['/manage-events', 'Manage Events'],
        ['/reports', 'Reports'],
        ['/attendance', 'Attendance']
      )
    }

    if (user?.role === 'SuperAdmin') {
      links.push(['/manage-users', 'Manage Users'])
    }
  }

  return (
    <nav className="navbar navbar-expand-xl eventhub-navbar sticky-top">

      <div className="container-fluid px-lg-4">

        <Link
          className="navbar-brand eventhub-brand"
          to="/"
          onClick={closeMenu}
        >
          <i className="bi bi-calendar-event-fill me-2"></i>
          EventHub
        </Link>

        <button
          className="navbar-toggler"
          type="button"
          aria-label="Toggle navigation"
          aria-expanded={menuOpen}
          aria-controls="eventhubNavigation"
          onClick={() => setMenuOpen(!menuOpen)}
        >
          <span className="navbar-toggler-icon"></span>
        </button>

        <div
          id="eventhubNavigation"
          className={`collapse navbar-collapse ${
            menuOpen ? 'show' : ''
          }`}
        >

          <ul className="navbar-nav mx-auto">

            {links.map(([path, label]) => (
              <li className="nav-item" key={path}>
                <NavLink
                  className="nav-link"
                  to={path}
                  end={path === '/'}
                  onClick={closeMenu}
                >
                  {label}
                </NavLink>
              </li>
            ))}

          </ul>

          {!loading && (
            <div className="d-flex flex-wrap align-items-center gap-2">

              {isAuthenticated ? (
                <>

                  <Link
                    to="/notifications"
                    className="btn btn-outline-secondary position-relative"
                    aria-label={`Notifications, ${unreadCount} unread`}
                    onClick={closeMenu}
                  >
                    <i className="bi bi-bell"></i>

                    {unreadCount > 0 && (
                      <span className="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">
                        {unreadCount > 99 ? '99+' : unreadCount}
                      </span>
                    )}
                  </Link>

                  <Link
                    to="/profile"
                    className="btn btn-outline-secondary"
                    onClick={closeMenu}
                  >
                    <i className="bi bi-person-circle me-2"></i>
                    {user?.fullName || 'Profile'}
                  </Link>

                  <button
                    className="btn btn-eventhub"
                    onClick={handleLogout}
                  >
                    <i className="bi bi-box-arrow-right me-2"></i>
                    Logout
                  </button>

                </>
              ) : (
                <>

                  <Link
                    to="/login"
                    className="btn btn-outline-eventhub"
                    onClick={closeMenu}
                  >
                    Login
                  </Link>

                  <Link
                    to="/register"
                    className="btn btn-eventhub"
                    onClick={closeMenu}
                  >
                    Register
                  </Link>

                </>
              )}

            </div>
          )}

        </div>

      </div>

    </nav>
  )
}