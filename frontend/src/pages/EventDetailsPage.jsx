
import { useState, useEffect } from 'react'
import { Link, useParams } from 'react-router-dom'

import eventService from '../services/eventService'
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

  const {
    user,
    isAuthenticated,
    loading: authLoading,
  } = useAuth()

  const [event, setEvent] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [retryCount, setRetryCount] = useState(0)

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

    async function loadEvent() {
      setLoading(true)
      setError('')
      setEvent(null)

      try {
        if (!/^[1-9]\d*$/.test(id)) {
          throw new Error('Invalid event ID.')
        }

        const data =
          await eventService.getEventById(id)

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

        {/* Event Banner */}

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

        {/* Event Heading */}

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

          {/* Event Information */}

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

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-calendar3"></i>
                    </div>

                    <div>
                      <small>Start Date</small>
                      <p>{formatDate(event.startDateTime)}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-clock"></i>
                    </div>

                    <div>
                      <small>Start Time</small>
                      <p>{formatTime(event.startDateTime)}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-calendar-check"></i>
                    </div>

                    <div>
                      <small>End Date</small>
                      <p>{formatDate(event.endDateTime)}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-clock-history"></i>
                    </div>

                    <div>
                      <small>End Time</small>
                      <p>{formatTime(event.endDateTime)}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-building"></i>
                    </div>

                    <div>
                      <small>Venue</small>
                      <p>{event.venue}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-geo-alt"></i>
                    </div>

                    <div>
                      <small>Location</small>
                      <p>{event.location}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-tag"></i>
                    </div>

                    <div>
                      <small>Category</small>
                      <p>{event.categoryName}</p>
                    </div>

                  </div>
                </div>

                <div className="col-md-6">

                  <div className="event-detail-item">

                    <div className="event-detail-icon">
                      <i className="bi bi-people"></i>
                    </div>

                    <div>
                      <small>Maximum Capacity</small>
                      <p>
  {event.maxCapacity} {event.maxCapacity === 1 ? 'Participant' : 'Participants'}
</p>
                    </div>

                  </div>
                </div>

              </div>

            </div>
          </div>

          {/* Booking and Availability */}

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

              {!canBook ? (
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
                  ) : user?.role === 'Participant' ? (
                    <>
                      <button
                        type="button"
                        className="btn btn-eventhub w-100"
                        disabled
                      >
                        <i className="bi bi-ticket-perforated me-2"></i>

                        {isFull
                          ? 'Join Waitlist'
                          : 'Book Now'}
                      </button>

                      <p className="text-secondary small text-center mt-3 mb-0">
                        Booking functionality will be available soon.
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
