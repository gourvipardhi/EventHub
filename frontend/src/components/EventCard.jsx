
import { Link } from 'react-router-dom'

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

export default function EventCard({ event }) {
  const isFull = event.availableSeats <= 0

  const eventDate = new Date(
    event.startDateTime
  ).toLocaleDateString('en-IN', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })

  const eventTime = new Date(
    event.startDateTime
  ).toLocaleTimeString('en-IN', {
    hour: '2-digit',
    minute: '2-digit',
  })

  return (
    <article className="event-card">

      <div className="event-card-banner">

        <i
          className={`bi ${getCategoryIcon(
            event.categoryName
          )}`}
        ></i>

        <span className="event-category-badge">
          {event.categoryName}
        </span>

      </div>

      <div className="event-card-body">

        <h4 className="event-card-title">
          {event.title}
        </h4>

        <p className="event-card-description">
          {event.description}
        </p>

        <div className="event-card-info">

          <div>
            <i className="bi bi-calendar3"></i>
            <span>{eventDate}</span>
          </div>

          <div>
            <i className="bi bi-clock"></i>
            <span>{eventTime}</span>
          </div>

          <div>
            <i className="bi bi-geo-alt"></i>
            <span>
              {event.venue}, {event.location}
            </span>
          </div>

          <div>
            <i className="bi bi-person"></i>
            <span>{event.organiserName}</span>
          </div>

        </div>

        <div className="event-card-bottom">

          <div className="mb-3">

            {isFull ? (
              <span className="badge text-bg-warning">
                Fully Booked - Waitlist Available
              </span>
            ) : (
              <span className="badge text-bg-success">
                {event.availableSeats} Seats Available
              </span>
            )}

          </div>

          <Link
            to={`/events/${event.id}`}
            className="btn btn-eventhub w-100"
          >
            View Details
            <i className="bi bi-arrow-right ms-2"></i>
          </Link>

        </div>

      </div>
    </article>
  )
}
