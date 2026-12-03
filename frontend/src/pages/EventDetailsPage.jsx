
import { useState, useEffect, useRef } from 'react'
import { Link, useParams } from 'react-router-dom'

import eventService from '../services/eventService'
import bookingService from '../services/bookingService'
import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler'

function formatDate(value) {
  return new Date(value).toLocaleDateString('en-IN', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })
}

function formatTime(value) {
  return new Date(value).toLocaleTimeString('en-IN', {
    hour: '2-digit',
    minute: '2-digit',
  })
}

function getCategoryIcon(category) {
  switch (category?.toLowerCase()) {
    case 'technology':
      return 'bi-laptop'
    case 'workshop':
      return 'bi-tools'
    case 'seminar':
      return 'bi-mic'
    case 'corporate':
      return 'bi-buildings'
    default:
      return 'bi-calendar-event'
  }
}

export default function EventDetailsPage() {
  const { id } = useParams()
  const { user, isAuthenticated, loading } = useAuth()

  return (
    <EventDetailsContent
      key={`${id}-${user?.id || 'guest'}`}
      id={id}
      user={user}
      isAuthenticated={isAuthenticated}
      authLoading={loading}
    />
  )
}

function EventDetailsContent({
  id,
  user,
  isAuthenticated,
  authLoading,
}) {
  const [event, setEvent] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [retryCount, setRetryCount] = useState(0)

  const [booking, setBooking] = useState(null)
  const [bookingLoading, setBookingLoading] = useState(true)
  const [bookingError, setBookingError] = useState('')
  const [bookingCheckError, setBookingCheckError] = useState('')
  const [bookingRetry, setBookingRetry] = useState(0)
  const [success, setSuccess] = useState('')
  const [refreshWarning, setRefreshWarning] = useState('')
  const [busy, setBusy] = useState(false)

  const submitting = useRef(false)

  const [currentTime, setCurrentTime] = useState(
    () => Date.now()
  )

  const isParticipant =
    isAuthenticated && user?.role === 'Participant'

  useEffect(() => {
    const timer = setInterval(() => {
      setCurrentTime(Date.now())
    }, 1000)

    return () => clearInterval(timer)
  }, [])

  useEffect(() => {
    let active = true

    async function loadEvent() {
      setLoading(true)
      setError('')

      try {
        if (!/^[1-9]\d*$/.test(id)) {
          throw new Error('Invalid event ID.')
        }

        const data = await eventService.getEventById(id)

        if (active) {
          setEvent(data)
        }
      } catch (err) {
        if (active) {
          setError(
            err.response?.status === 404
              ? 'Event not found or no longer available.'
              : getErrorMessage(err)
          )
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadEvent()

    return () => {
      active = false
    }
  }, [id, retryCount])

  useEffect(() => {
    let active = true

    async function loadExistingBooking() {
      if (authLoading || !isParticipant) {
        return
      }

      setBookingLoading(true)
      setBookingCheckError('')

      try {
        const bookings = await bookingService.getMyBookings()

        const existing = bookings.find(
          item =>
            Number(item.eventId) === Number(id) &&
            (
              item.status === 'Confirmed' ||
              item.status === 'Waitlisted'
            )
        )

        if (active) {
          setBooking(existing || null)
        }
      } catch (err) {
        if (active) {
          setBookingCheckError(getErrorMessage(err))
        }
      } finally {
        if (active) {
          setBookingLoading(false)
        }
      }
    }

    loadExistingBooking()

    return () => {
      active = false
    }
  }, [id, isParticipant, authLoading, bookingRetry])

  async function handleBooking() {
    if (
      submitting.current ||
      busy ||
      !event ||
      !isParticipant ||
      booking ||
      bookingLoading ||
      bookingCheckError ||
      event.status !== 'Published' ||
      new Date(event.startDateTime).getTime() <= Date.now()
    ) {
      return
    }

    const isFull = event.availableSeats <= 0

    const confirmed = window.confirm(
      isFull
        ? 'Do you want to join the waitlist?'
        : 'Do you want to book this event?'
    )

    if (!confirmed) return

    submitting.current = true
    setBusy(true)
    setBookingError('')
    setSuccess('')
    setRefreshWarning('')

    try {
      const result = await bookingService.createBooking(id)

      setBooking(result)

      if (result.status === 'Waitlisted') {
        setSuccess('You have successfully joined the waitlist!')
      } else {
        setSuccess('Your booking has been confirmed successfully!')
      }

      try {
        const updatedEvent =
          await eventService.getEventById(id)

        setEvent(updatedEvent)
      } catch {
        setRefreshWarning(
          'Booking saved. Refresh the page to update seat availability.'
        )
      }
    } catch (err) {
      setBookingError(getErrorMessage(err))
      setBookingLoading(true)
      setBookingRetry(previous => previous + 1)
    } finally {
      submitting.current = false
      setBusy(false)
    }
  }

  if (loading) {
    return (
      <div className="container py-5 text-center">
        <div
          className="spinner-border event-spinner"
          role="status"
        >
          <span className="visually-hidden">
            Loading...
          </span>
        </div>

        <p className="text-secondary mt-3">
          Loading event details...
        </p>
      </div>
    )
  }

  if (error || !event) {
    return (
      <div className="container py-5">
        <div className="events-empty-state">
          <i className="bi bi-calendar-x"></i>

          <h3 className="mt-3">
            Event Unavailable
          </h3>

          <p className="text-secondary">
            {error || 'Event details are unavailable.'}
          </p>

          <div className="d-flex flex-wrap justify-content-center gap-3">
            <Link
              to="/events"
              className="btn btn-eventhub"
            >
              Back to Events
            </Link>

            <button
              className="btn btn-outline-secondary"
              onClick={() =>
                setRetryCount(previous => previous + 1)
              }
            >
              Try Again
            </button>
          </div>
        </div>
      </div>
    )
  }

  const isFull = event.availableSeats <= 0

  const isPublished = event.status === 'Published'

  const hasStarted =
    new Date(event.startDateTime).getTime() <= currentTime

  const canBook = isPublished && !hasStarted

  const bookedSeats = Math.max(
    0,
    event.maxCapacity - event.availableSeats
  )

  const occupancy = event.maxCapacity > 0
    ? Math.min(
        100,
        Math.round(
          (bookedSeats / event.maxCapacity) * 100
        )
      )
    : 0

  const details = [
    {
      icon: 'bi-calendar3',
      label: 'Start Date',
      value: formatDate(event.startDateTime),
    },
    {
      icon: 'bi-clock',
      label: 'Start Time',
      value: formatTime(event.startDateTime),
    },
    {
      icon: 'bi-calendar-check',
      label: 'End Date',
      value: formatDate(event.endDateTime),
    },
    {
      icon: 'bi-clock-history',
      label: 'End Time',
      value: formatTime(event.endDateTime),
    },
    {
      icon: 'bi-building',
      label: 'Venue',
      value: event.venue,
    },
    {
      icon: 'bi-geo-alt',
      label: 'Location',
      value: event.location,
    },
    {
      icon: 'bi-tag',
      label: 'Category',
      value: event.categoryName,
    },
    {
      icon: 'bi-people',
      label: 'Maximum Capacity',
      value: `${event.maxCapacity} ${
        event.maxCapacity === 1
          ? 'Participant'
          : 'Participants'
      }`,
    },
  ]

  return (
    <section className="event-details-section">
      <div className="container">

        <Link
          to="/events"
          className="event-back-link"
        >
          <i className="bi bi-arrow-left me-2"></i>
          Back to Events
        </Link>

        <div className="event-details-banner mt-4 mb-4">
          <i
            className={`bi ${getCategoryIcon(
              event.categoryName
            )}`}
          ></i>

          <span className="event-details-category">
            {event.categoryName}
          </span>
        </div>

        <div className="mb-4">
          <span className="badge text-bg-light border mb-3">
            {event.status}
          </span>

          <h1 className="event-details-title">
            {event.title}
          </h1>

          <p className="text-secondary">
            <i className="bi bi-person me-2"></i>
            Organised by {event.organiserName}
          </p>
        </div>

        <div className="row g-4">

          <div className="col-lg-8">

            <div className="event-details-card mb-4">
              <h4 className="fw-bold mb-3">
                About This Event
              </h4>

              <p className="event-details-description">
                {event.description}
              </p>
            </div>

            <div className="event-details-card">
              <h4 className="fw-bold mb-4">
                Event Information
              </h4>

              <div className="row g-4">
                {details.map(detail => (
                  <div
                    className="col-md-6"
                    key={detail.label}
                  >
                    <div className="event-detail-item">

                      <div className="event-detail-icon">
                        <i
                          className={`bi ${detail.icon}`}
                        ></i>
                      </div>

                      <div>
                        <small>{detail.label}</small>
                        <p>{detail.value}</p>
                      </div>

                    </div>
                  </div>
                ))}
              </div>
            </div>

          </div>

          <div className="col-lg-4">

            <div className="event-details-card">

              <h4 className="fw-bold mb-4">
                Event Availability
              </h4>

              <div className="availability-row">
                <span>Total Capacity</span>
                <strong>{event.maxCapacity}</strong>
              </div>

              <div className="availability-row">
                <span>Available Seats</span>
                <strong>{event.availableSeats}</strong>
              </div>

              {canBook && (
                <>
                  <div className="availability-row">
                    <span>Booked Seats</span>
                    <strong>{bookedSeats}</strong>
                  </div>

                  <div
                    className="progress mt-3"
                    role="progressbar"
                    aria-label="Event occupancy"
                    aria-valuenow={occupancy}
                    aria-valuemin={0}
                    aria-valuemax={100}
                  >
                    <div
                      className="progress-bar event-occupancy-bar"
                      style={{
                        width: `${occupancy}%`,
                      }}
                    ></div>
                  </div>

                  <p className="text-secondary small mt-2">
                    {occupancy}% seats booked
                  </p>
                </>
              )}

              <hr />

              {success && (
                <div
                  className="alert alert-success"
                  role="status"
                >
                  <i className="bi bi-check-circle me-2"></i>
                  {success}
                </div>
              )}

              {bookingError && (
                <div className="alert alert-danger">
                  {bookingError}
                </div>
              )}

              {refreshWarning && (
                <div className="alert alert-warning">
                  {refreshWarning}
                </div>
              )}

              {booking && isParticipant ? (
                <>
                  {booking.status === 'Confirmed' ? (
                    <div className="alert alert-success">
                      <h6 className="fw-bold">
                        <i className="bi bi-check-circle me-2"></i>
                        Booking Confirmed
                      </h6>

                      <p className="mb-2">
                        You have booked this event.
                      </p>

                      {booking.ticketCode && (
                        <>
                          <small>Ticket Code</small>

                          <div className="fw-bold text-break">
                            {booking.ticketCode}
                          </div>
                        </>
                      )}
                    </div>
                  ) : (
                    <div className="alert alert-warning">
                      <h6 className="fw-bold">
                        Waitlist Joined
                      </h6>

                      <p className="mb-1">
                        You are on the waiting list.
                      </p>

                      {booking.waitlistPosition != null && (
                        <strong>
                          Position: {booking.waitlistPosition}
                        </strong>
                      )}
                    </div>
                  )}

                  <Link
                    to="/my-bookings"
                    className="btn btn-eventhub w-100"
                  >
                    <i className="bi bi-ticket-perforated me-2"></i>
                    View My Bookings
                  </Link>
                </>
              ) : !canBook ? (
                <div className="alert alert-secondary mb-0">
                  Booking is closed for this event.
                </div>
              ) : (
                <>
                  {isFull ? (
                    <div className="alert alert-warning">
                      <i className="bi bi-info-circle me-2"></i>
                      This event is fully booked.
                      You can join the waitlist.
                    </div>
                  ) : (
                    <div className="alert alert-success">
                      <i className="bi bi-check-circle me-2"></i>
                      Seats are available.
                    </div>
                  )}

                  {authLoading ? (
                    <p className="text-secondary small">
                      Checking login status...
                    </p>
                  ) : !isAuthenticated ? (
                    <>
                      <Link
                        to="/login"
                        className="btn btn-eventhub w-100"
                      >
                        Login to Book
                      </Link>

                      <p className="text-secondary small text-center mt-3 mb-0">
                        Please login as a participant.
                      </p>
                    </>
                  ) : isParticipant ? (
                    <>
                      {bookingCheckError && (
                        <div className="alert alert-danger">
                          <p>{bookingCheckError}</p>

                          <button
                            type="button"
                            className="btn btn-outline-danger btn-sm"
                            disabled={bookingLoading}
                            onClick={() => {
                              setBookingLoading(true)
                              setBookingRetry(
                                previous => previous + 1
                              )
                            }}
                          >
                            Retry Booking Check
                          </button>
                        </div>
                      )}

                      <button
                        type="button"
                        className="btn btn-eventhub w-100"
                        disabled={
                          busy ||
                          bookingLoading ||
                          Boolean(bookingCheckError)
                        }
                        onClick={handleBooking}
                      >
                        <i className="bi bi-ticket-perforated me-2"></i>

                        {busy
                          ? 'Processing...'
                          : bookingLoading
                            ? 'Checking booking...'
                            : isFull
                              ? 'Join Waitlist'
                              : 'Book Now'}
                      </button>

                      <p className="text-secondary small text-center mt-3 mb-0">
                        {isFull
                          ? 'You will be notified if a seat becomes available.'
                          : 'Book your seat to receive a confirmation ticket.'}
                      </p>
                    </>
                  ) : (
                    <div className="alert alert-info mb-0">
                      Only participants can book events.
                    </div>
                  )}
                </>
              )}

            </div>
          </div>

        </div>
      </div>
    </section>
  )
}
