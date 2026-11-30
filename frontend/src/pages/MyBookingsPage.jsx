import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'

import bookingService from '../services/bookingService'
import { getErrorMessage } from '../utils/errorHandler'

function formatDate(value) {
  return new Date(value).toLocaleString('en-IN', {
    dateStyle: 'medium',
    timeStyle: 'short',
  })
}

function statusClass(status) {
  switch (status) {
    case 'Confirmed':
      return 'text-bg-success'
    case 'Waitlisted':
      return 'text-bg-warning'
    case 'Cancelled':
      return 'text-bg-danger'
    default:
      return 'text-bg-secondary'
  }
}

export default function MyBookingsPage() {
  const [bookings, setBookings] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const [filter, setFilter] = useState('All')
  const [retry, setRetry] = useState(0)
  const [busy, setBusy] = useState(null)
  const [currentTime, setCurrentTime] = useState(
    () => Date.now()
  )

  useEffect(() => {
    const timer = setInterval(() => {
      setCurrentTime(Date.now())
    }, 1000)

    return () => clearInterval(timer)
  }, [])

  useEffect(() => {
    let active = true

    async function loadBookings() {
      setLoading(true)
      setError('')

      try {
        const data = await bookingService.getMyBookings()

        if (active) {
          setBookings(data)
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

    loadBookings()

    return () => {
      active = false
    }
  }, [retry])

  async function cancelBooking(booking) {
    if (busy !== null) return

    const reason = window.prompt(
      'Please enter your cancellation reason:'
    )

    if (reason === null) return

    if (!reason.trim() || reason.trim().length > 500) {
      setError(
        'Please enter a cancellation reason of 1 to 500 characters.'
      )
      return
    }

    if (!window.confirm('Cancel this booking?')) {
      return
    }

    setBusy(booking.id)
    setError('')
    setSuccess('')

    try {
      await bookingService.cancelBooking(
        booking.id,
        reason.trim()
      )

      setSuccess('Booking cancelled successfully.')

      setBookings(previous =>
        previous.map(item =>
          item.id === booking.id
            ? {
                ...item,
                status: 'Cancelled',
                cancellationReason: reason.trim(),
              }
            : item
        )
      )

      setRetry(previous => previous + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(null)
    }
  }

  const filteredBookings = bookings.filter(
    item => filter === 'All' || item.status === filter
  )

  return (
    <div className="container py-5">

      <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">

        <div>
          <h1 className="section-title">My Bookings</h1>
          <p className="text-secondary mb-0">
            Manage your bookings and waitlist entries.
          </p>
        </div>

        <Link to="/events" className="btn btn-eventhub">
          Explore Events
        </Link>

      </div>

      <div className="row g-3 mb-4">

        {['Confirmed', 'Waitlisted', 'Cancelled'].map(status => (
          <div className="col-md-4" key={status}>

            <div className="card border-0 shadow-sm p-4">

              <p className="text-secondary">{status}</p>

              <h2 className="fw-bold mb-0">
                {bookings.filter(
                  item => item.status === status
                ).length}
              </h2>

            </div>

          </div>
        ))}

      </div>

      <div className="d-flex flex-wrap gap-2 mb-4">

        {['All', 'Confirmed', 'Waitlisted', 'Cancelled'].map(status => (
          <button
            key={status}
            className={`btn ${
              filter === status
                ? 'btn-eventhub'
                : 'btn-outline-secondary'
            }`}
            onClick={() => setFilter(status)}
          >
            {status}
          </button>
        ))}

      </div>

      {error && (
        <div className="alert alert-danger">
          {error}

          <button
            className="btn btn-sm btn-outline-danger ms-3"
            disabled={busy !== null}
            onClick={() => setRetry(value => value + 1)}
          >
            Retry
          </button>
        </div>
      )}

      {success && (
        <div className="alert alert-success">
          {success}
        </div>
      )}

      {loading ? (

        <div className="text-center py-5">
          <div className="spinner-border" role="status" />
          <p className="mt-3">Loading bookings...</p>
        </div>

      ) : filteredBookings.length === 0 ? (

        <div className="card border-0 shadow-sm text-center p-5">

          <i className="bi bi-ticket-perforated fs-1"></i>

          <h4 className="mt-3">No bookings found</h4>

          <p className="text-secondary">
            No bookings match the selected filter.
          </p>

          <Link to="/events" className="btn btn-eventhub mx-auto">
            Explore Events
          </Link>

        </div>

      ) : (

        <div className="row g-4">

          {filteredBookings.map(booking => (

            <div className="col-lg-6" key={booking.id}>

              <div className="card border-0 shadow-sm p-4 h-100">

                <div className="d-flex justify-content-between align-items-start gap-3 mb-3">

                  <h5 className="fw-bold">
                    {booking.eventTitle}
                  </h5>

                  <span className={`badge ${statusClass(booking.status)}`}>
                    {booking.status}
                  </span>

                </div>

                <p>
                  <i className="bi bi-calendar-event me-2"></i>
                  {formatDate(booking.eventStartDateTime)}
                </p>

                <p>
                  <i className="bi bi-geo-alt me-2"></i>
                  {booking.venue}, {booking.location}
                </p>

                <p className="text-secondary small">
                  Booked on: {formatDate(booking.bookingDate)}
                </p>

                {booking.status === 'Confirmed' && (

                  <div className="alert alert-success">

                    <small>Ticket Code</small>

                    <div className="fw-bold text-break">
                      {booking.ticketCode}
                    </div>

                  </div>

                )}

                {booking.status === 'Waitlisted' && (

                  <div className="alert alert-warning">
                    Waitlist Position:
                    <strong className="ms-2">
                      {booking.waitlistPosition ?? 'Pending'}
                    </strong>
                  </div>

                )}

                {booking.status === 'Cancelled' && (

                  <div className="alert alert-secondary">
                    Reason: {booking.cancellationReason || 'Not specified'}
                  </div>

                )}

                <div className="d-flex flex-wrap gap-2 mt-auto">

                  <Link
                    to={`/events/${booking.eventId}`}
                    className="btn btn-outline-secondary"
                  >
                    View Event
                  </Link>

                  {booking.status !== 'Cancelled' &&
                    new Date(booking.eventStartDateTime).getTime() > currentTime && (

                    <button
                      className="btn btn-outline-danger"
                      disabled={busy !== null}
                      onClick={() => cancelBooking(booking)}
                    >
                      {busy === booking.id
                        ? 'Cancelling...'
                        : booking.status === 'Waitlisted'
                          ? 'Leave Waitlist'
                          : 'Cancel Booking'}
                    </button>

                  )}

                </div>

              </div>

            </div>

          ))}

        </div>

      )}

    </div>
  )
}