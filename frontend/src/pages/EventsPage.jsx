
import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'

import eventService from '../services/eventService'
import categoryService from '../services/categoryService'
import { getErrorMessage } from '../utils/errorHandler'

const PAGE_SIZE = 6

const emptyFilters = {
  search: '',
  categoryId: '',
  location: '',
}

function formatDate(value) {
  return new Date(value).toLocaleDateString('en-IN', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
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

export default function EventsPage() {
  const [events, setEvents] = useState([])
  const [categories, setCategories] = useState([])
  const [filters, setFilters] = useState(emptyFilters)
  const [appliedFilters, setAppliedFilters] = useState(emptyFilters)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [page, setPage] = useState(1)
  const [hasNextPage, setHasNextPage] = useState(false)
  const [retry, setRetry] = useState(0)

  useEffect(() => {
    let active = true

    async function loadCategories() {
      try {
        const data = await categoryService.getCategories()

        if (active) {
          setCategories(data)
        }
      } catch {
        if (active) {
          setCategories([])
        }
      }
    }

    loadCategories()

    return () => {
      active = false
    }
  }, [retry])

  useEffect(() => {
    let active = true

    async function loadEvents() {
      setLoading(true)
      setError('')
      setHasNextPage(false)

      try {
        const params = {
          page,
          pageSize: PAGE_SIZE,
        }

        if (appliedFilters.search.trim()) {
          params.search = appliedFilters.search.trim()
        }

        if (appliedFilters.categoryId) {
          params.categoryId = Number(appliedFilters.categoryId)
        }

        if (appliedFilters.location.trim()) {
          params.location = appliedFilters.location.trim()
        }

        const data = await eventService.getEvents(params)

        let nextPageAvailable = false

        if (data.length === PAGE_SIZE) {
          const nextPage = await eventService.getEvents({
            ...params,
            page: page + 1,
          })

          nextPageAvailable = nextPage.length > 0
        }

        if (active) {
          setEvents(data)
          setHasNextPage(nextPageAvailable)
        }
      } catch (err) {
        if (active) {
          setError(getErrorMessage(err))
          setEvents([])
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadEvents()

    return () => {
      active = false
    }
  }, [appliedFilters, page, retry])

  function handleChange(e) {
    const { name, value } = e.target

    setFilters(previous => ({
      ...previous,
      [name]: value,
    }))
  }

  function handleSearch(e) {
    e.preventDefault()
    setPage(1)
    setAppliedFilters({ ...filters })
  }

  function clearFilters() {
    setFilters({ ...emptyFilters })
    setAppliedFilters({ ...emptyFilters })
    setPage(1)
  }

  return (
    <section className="events-section">
      <div className="container">

        <div className="events-heading text-center">
          <span className="events-heading-label">
            <i className="bi bi-calendar-event me-2"></i>
            Discover Experiences
          </span>

          <h1 className="fw-bold mt-3">
            Explore Events
          </h1>

          <p className="text-secondary">
            Discover exciting events, workshops and seminars.
            Find your next experience with EventHub.
          </p>
        </div>

        <form
          className="event-filter-card mb-5"
          onSubmit={handleSearch}
        >
          <div className="row g-3 align-items-end">

            <div className="col-lg-4 col-md-6">
              <label className="form-label fw-semibold">
                Search Events
              </label>

              <div className="input-group">
                <span className="input-group-text">
                  <i className="bi bi-search"></i>
                </span>

                <input
                  type="text"
                  name="search"
                  className="form-control"
                  placeholder="Search by event name"
                  value={filters.search}
                  onChange={handleChange}
                />
              </div>
            </div>

            <div className="col-lg-3 col-md-6">
              <label className="form-label fw-semibold">
                Category
              </label>

              <select
                name="categoryId"
                className="form-select"
                value={filters.categoryId}
                onChange={handleChange}
              >
                <option value="">All Categories</option>

                {categories.map(category => (
                  <option
                    key={category.id}
                    value={category.id}
                  >
                    {category.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="col-lg-3 col-md-6">
              <label className="form-label fw-semibold">
                Location
              </label>

              <input
                type="text"
                name="location"
                className="form-control"
                placeholder="Enter city"
                value={filters.location}
                onChange={handleChange}
              />
            </div>

            <div className="col-lg-2 col-md-6">
              <button
                type="submit"
                className="btn btn-eventhub w-100"
              >
                <i className="bi bi-search me-2"></i>
                Search
              </button>
            </div>

          </div>

          <button
            type="button"
            className="btn btn-sm btn-outline-secondary mt-3"
            onClick={clearFilters}
          >
            <i className="bi bi-arrow-counterclockwise me-2"></i>
            Clear Filters
          </button>
        </form>

        {loading ? (

          <div className="text-center py-5">
            <div
              className="spinner-border event-spinner"
              role="status"
            >
              <span className="visually-hidden">
                Loading...
              </span>
            </div>

            <p className="text-secondary mt-3">
              Loading events...
            </p>
          </div>

        ) : error ? (

          <div className="events-empty-state">
            <i className="bi bi-exclamation-circle"></i>

            <h3 className="mt-3">
              Unable to Load Events
            </h3>

            <p className="text-secondary">{error}</p>

            <button
              className="btn btn-eventhub"
              onClick={() => setRetry(value => value + 1)}
            >
              Try Again
            </button>
          </div>

        ) : events.length === 0 ? (

          <div className="events-empty-state">
            <i className="bi bi-calendar-x"></i>

            <h3 className="mt-3">No Events Found</h3>

            <p className="text-secondary">
              Try changing your search or filters.
            </p>

            <button
              className="btn btn-eventhub"
              onClick={clearFilters}
            >
              Clear Filters
            </button>
          </div>

        ) : (

          <>
            <div className="d-flex justify-content-between align-items-center mb-4">
              <h4 className="fw-bold mb-0">
                Upcoming Events
              </h4>

              <span className="text-secondary small">
                Showing {events.length} events
              </span>
            </div>

            <div className="row g-4">

              {events.map(event => (

                <div
                  className="col-lg-4 col-md-6"
                  key={event.id}
                >
                  <div className="event-card">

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

                      <h3 className="event-card-title">
                        {event.title}
                      </h3>

                      <p className="event-card-description">
                        {event.description}
                      </p>

                      <div className="event-card-info">

                        <div>
                          <i className="bi bi-calendar3"></i>
                          <span>
                            {formatDate(event.startDateTime)}
                          </span>
                        </div>

                        <div>
                          <i className="bi bi-geo-alt"></i>
                          <span>{event.location}</span>
                        </div>

                        <div>
                          <i className="bi bi-building"></i>
                          <span>{event.venue}</span>
                        </div>

                        <div>
                          <i className="bi bi-people"></i>
                          <span>
                            {event.availableSeats} of{' '}
                            {event.maxCapacity} seats available
                          </span>
                        </div>

                      </div>

                      <div className="event-card-bottom">

                        <span
                          className={`badge mb-3 ${
                            event.availableSeats > 0
                              ? 'text-bg-success'
                              : 'text-bg-warning'
                          }`}
                        >
                          {event.availableSeats > 0
                            ? 'Seats Available'
                            : 'Fully Booked - Waitlist Open'}
                        </span>

                        <Link
                          to={`/events/${event.id}`}
                          className="btn btn-eventhub w-100"
                        >
                          View Details
                          <i className="bi bi-arrow-right ms-2"></i>
                        </Link>

                      </div>
                    </div>
                  </div>
                </div>

              ))}

            </div>

            <div className="event-pagination mt-5">

              <button
                className="btn btn-outline-eventhub"
                disabled={page === 1}
                onClick={() => setPage(value => value - 1)}
              >
                Previous
              </button>

              <span className="event-page-number">
                {page}
              </span>

              <button
                className="btn btn-outline-eventhub"
                disabled={!hasNextPage}
                onClick={() => setPage(value => value + 1)}
              >
                Next
              </button>

            </div>
          </>
        )}

      </div>
    </section>
  )
}
