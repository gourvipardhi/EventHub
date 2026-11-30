import { useState, useEffect } from 'react'
import notificationService from '../services/notificationService'
import { getErrorMessage } from '../utils/errorHandler'

export default function NotificationsPage() {
  const [notifications, setNotifications] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [retry, setRetry] = useState(0)
  const [unreadOnly, setUnreadOnly] = useState(false)

  useEffect(() => {
    let active = true

    async function loadNotifications() {
      setLoading(true)
      setError('')

      try {
        const data = await notificationService.getNotifications()

        if (active) {
          setNotifications(data)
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

    loadNotifications()

    return () => {
      active = false
    }
  }, [retry])

  async function markAsRead(id) {
    if (busy) return

    setBusy(true)
    setError('')

    try {
      await notificationService.markAsRead(id)

      setNotifications(previous =>
        previous.map(item =>
          item.id === id
            ? { ...item, isRead: true }
            : item
        )
      )
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  async function markAllAsRead() {
    if (busy) return

    setBusy(true)
    setError('')

    try {
      await notificationService.markAllAsRead()

      setNotifications(previous =>
        previous.map(item => ({
          ...item,
          isRead: true,
        }))
      )
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  const unreadCount = notifications.filter(
    item => !item.isRead
  ).length

  const visibleNotifications = notifications.filter(
    item => !unreadOnly || !item.isRead
  )

  return (
    <div className="container py-5">

      <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">

        <div>
          <h1 className="section-title">Notifications</h1>

          <p className="text-secondary">
            You have {unreadCount} unread notifications.
          </p>
        </div>

        <button
          className="btn btn-eventhub"
          disabled={busy || loading || unreadCount === 0}
          onClick={markAllAsRead}
        >
          Mark All as Read
        </button>

      </div>

      <div className="d-flex gap-2 mb-4">

        <button
          className={`btn ${
            !unreadOnly
              ? 'btn-eventhub'
              : 'btn-outline-secondary'
          }`}
          onClick={() => setUnreadOnly(false)}
        >
          All
        </button>

        <button
          className={`btn ${
            unreadOnly
              ? 'btn-eventhub'
              : 'btn-outline-secondary'
          }`}
          onClick={() => setUnreadOnly(true)}
        >
          Unread ({unreadCount})
        </button>

      </div>

      {error && (
        <div className="alert alert-danger">
          {error}

          <button
            className="btn btn-sm btn-outline-danger ms-3"
            disabled={busy || loading}
            onClick={() => setRetry(value => value + 1)}
          >
            Retry
          </button>
        </div>
      )}

      {loading ? (

        <div className="text-center py-5">
          <div className="spinner-border" role="status" />
          <p className="mt-3">Loading notifications...</p>
        </div>

      ) : visibleNotifications.length === 0 ? (

        !error && (
          <div className="card border-0 shadow-sm text-center p-5">
            <i className="bi bi-bell fs-1"></i>
            <h4 className="mt-3">No notifications</h4>
            <p className="text-secondary">
              You are all caught up.
            </p>
          </div>
        )

      ) : (

        <div className="d-flex flex-column gap-3">

          {visibleNotifications.map(item => (

            <div
              key={item.id}
              className={`card shadow-sm p-4 ${
                item.isRead ? 'border-0' : 'border-primary'
              }`}
            >

              <div className="d-flex align-items-center gap-2">

                <i className="bi bi-bell fs-4"></i>

                <h5 className="fw-bold mb-0">
                  {item.title}
                </h5>

                {!item.isRead && (
                  <span className="badge text-bg-primary">
                    New
                  </span>
                )}

              </div>

              <p className="mt-3 mb-2">
                {item.message}
              </p>

              <small className="text-secondary">
                {new Date(item.createdAt).toLocaleString(
                  'en-IN'
                )}
              </small>

              {!item.isRead && (
                <div className="mt-3">
                  <button
                    className="btn btn-sm btn-outline-primary"
                    disabled={busy}
                    onClick={() => markAsRead(item.id)}
                  >
                    Mark as Read
                  </button>
                </div>
              )}

            </div>

          ))}

        </div>

      )}

    </div>
  )
}