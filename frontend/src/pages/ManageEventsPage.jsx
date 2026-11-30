import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import managementService from '../services/managementService'
import categoryService from '../services/categoryService'
import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler'

const emptyForm = {
  title: '',
  description: '',
  categoryId: '',
  startDateTime: '',
  endDateTime: '',
  location: '',
  venue: '',
  maxCapacity: '',
}

function localDate(value) {
  const date = new Date(value)
  return new Date(
    date.getTime() - date.getTimezoneOffset() * 60000
  ).toISOString().slice(0, 16)
}

export default function ManageEventsPage() {
  const { user } = useAuth()
  const role = user?.role

  const [events, setEvents] = useState([])
  const [categories, setCategories] = useState([])
  const [form, setForm] = useState(emptyForm)
  const [editingId, setEditingId] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const [refresh, setRefresh] = useState(0)

  useEffect(() => {
    let active = true

    async function load() {
      setLoading(true)
      setError('')

      try {
        const [eventData, categoryData] = await Promise.all([
          managementService.getEvents(role),
          categoryService.getCategories(),
        ])

        if (active) {
          setEvents(eventData)
          setCategories(categoryData)
        }
      } catch (err) {
        if (active) setError(getErrorMessage(err))
      } finally {
        if (active) setLoading(false)
      }
    }

    load()

    return () => {
      active = false
    }
  }, [role, refresh])

  function updateField(event) {
    const { name, value } = event.target

    setForm(previous => ({
      ...previous,
      [name]: value,
    }))
  }

  function openCreateForm() {
    setEditingId(null)
    setForm(emptyForm)
    setShowForm(true)
    setError('')
    setSuccess('')
  }

  function openEditForm(event) {
    setEditingId(event.id)

    setForm({
      title: event.title,
      description: event.description,
      categoryId: event.categoryId,
      startDateTime: localDate(event.startDateTime),
      endDateTime: localDate(event.endDateTime),
      location: event.location,
      venue: event.venue,
      maxCapacity: event.maxCapacity,
    })

    setShowForm(true)
    setError('')
    setSuccess('')
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function saveEvent(event) {
    event.preventDefault()

    if (busy) return

    const start = new Date(form.startDateTime)
    const end = new Date(form.endDateTime)

    if (start.getTime() <= Date.now()) {
      setError('Event start date must be in the future.')
      return
    }

    if (end <= start) {
      setError('End date must be after the start date.')
      return
    }

    if (
      !form.title.trim() ||
      !form.description.trim() ||
      !form.location.trim() ||
      !form.venue.trim()
    ) {
      setError('Please complete all required fields.')
      return
    }

    const payload = {
      title: form.title.trim(),
      description: form.description.trim(),
      categoryId: Number(form.categoryId),
      startDateTime: start.toISOString(),
      endDateTime: end.toISOString(),
      location: form.location.trim(),
      venue: form.venue.trim(),
      maxCapacity: Number(form.maxCapacity),
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      if (editingId !== null) {
        await managementService.updateEvent(editingId, payload)
        setSuccess('Event updated successfully.')
      } else {
        await managementService.createEvent(payload)
        setSuccess('Event created successfully as a draft.')
      }

      setShowForm(false)
      setForm(emptyForm)
      setEditingId(null)
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  async function publishEvent(event) {
    if (busy) return

    if (!window.confirm(`Publish "${event.title}"?`)) {
      return
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      await managementService.publishEvent(event.id)
      setSuccess('Event published successfully.')
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  async function cancelEvent(event) {
    if (busy) return

    const reason = window.prompt('Enter cancellation reason:')

    if (reason === null) return

    if (!reason.trim() || reason.trim().length > 500) {
      setError('Enter a reason of 1 to 500 characters.')
      return
    }

    if (!window.confirm(`Cancel "${event.title}"?`)) {
      return
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      await managementService.cancelEvent(
        event.id,
        reason.trim()
      )

      setSuccess('Event cancelled successfully.')
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="container py-5">

      <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
        <div>
          <h1 className="section-title">Manage Events</h1>
          <p className="text-secondary">
            Create and manage your events.
          </p>
        </div>

        <button
          className="btn btn-eventhub"
          disabled={busy || loading}
          onClick={openCreateForm}
        >
          <i className="bi bi-plus-circle me-2"></i>
          Create Event
        </button>
      </div>

      {error && (
        <div className="alert alert-danger">{error}</div>
      )}

      {success && (
        <div className="alert alert-success">{success}</div>
      )}

      {showForm && (
        <form
          className="card border-0 shadow-sm p-4 mb-5"
          onSubmit={saveEvent}
        >
          <h4 className="fw-bold mb-4">
            {editingId !== null ? 'Edit Event' : 'Create Event'}
          </h4>

          <fieldset disabled={busy}>
            <div className="row g-3">

              <div className="col-12">
                <label className="form-label" htmlFor="title">
                  Event Title
                </label>
                <input
                  id="title"
                  name="title"
                  className="form-control"
                  value={form.title}
                  onChange={updateField}
                  maxLength={200}
                  required
                />
              </div>

              <div className="col-12">
                <label className="form-label" htmlFor="description">
                  Description
                </label>
                <textarea
                  id="description"
                  name="description"
                  className="form-control"
                  rows={4}
                  value={form.description}
                  onChange={updateField}
                  maxLength={2000}
                  required
                />
              </div>

              <div className="col-md-6">
                <label className="form-label" htmlFor="categoryId">
                  Category
                </label>
                <select
                  id="categoryId"
                  name="categoryId"
                  className="form-select"
                  value={form.categoryId}
                  onChange={updateField}
                  required
                >
                  <option value="">Select Category</option>
                  {categories.map(category => (
                    <option key={category.id} value={category.id}>
                      {category.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="col-md-6">
                <label className="form-label" htmlFor="maxCapacity">
                  Maximum Capacity
                </label>
                <input
                  id="maxCapacity"
                  name="maxCapacity"
                  type="number"
                  min="1"
                  max="2147483647"
                  className="form-control"
                  value={form.maxCapacity}
                  onChange={updateField}
                  required
                />
              </div>

              {[
                ['startDateTime', 'Start Date and Time'],
                ['endDateTime', 'End Date and Time'],
              ].map(([name, label]) => (
                <div className="col-md-6" key={name}>
                  <label className="form-label" htmlFor={name}>
                    {label}
                  </label>
                  <input
                    id={name}
                    name={name}
                    type="datetime-local"
                    className="form-control"
                    value={form[name]}
                    onChange={updateField}
                    required
                  />
                </div>
              ))}

              {[
                ['location', 'Location'],
                ['venue', 'Venue'],
              ].map(([name, label]) => (
                <div className="col-md-6" key={name}>
                  <label className="form-label" htmlFor={name}>
                    {label}
                  </label>
                  <input
                    id={name}
                    name={name}
                    className="form-control"
                    value={form[name]}
                    onChange={updateField}
                    maxLength={200}
                    required
                  />
                </div>
              ))}

            </div>

            <div className="d-flex gap-2 mt-4">
              <button type="submit" className="btn btn-eventhub">
                {busy ? 'Saving...' : 'Save Event'}
              </button>

              <button
                type="button"
                className="btn btn-outline-secondary"
                onClick={() => setShowForm(false)}
              >
                Close
              </button>
            </div>
          </fieldset>
        </form>
      )}

      <div className="d-flex justify-content-between mb-3">
        <h4 className="fw-bold">Event List</h4>

        <button
          className="btn btn-sm btn-outline-secondary"
          disabled={loading || busy}
          onClick={() => setRefresh(value => value + 1)}
        >
          Refresh
        </button>
      </div>

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border" role="status" />
        </div>
      ) : events.length === 0 ? (
        !error && <div className="alert alert-info">No events found.</div>
      ) : (
        <div className="card border-0 shadow-sm">
          <div className="table-responsive">

            <table className="table table-hover align-middle mb-0">

              <thead className="table-light">
                <tr>
                  <th>Event</th>
                  <th>Category</th>
                  <th>Start Date</th>
                  <th>Status</th>
                  <th>Seats</th>
                  <th>Actions</th>
                </tr>
              </thead>

              <tbody>
                {events.map(event => (
                  <tr key={event.id}>

                    <td>
                      <strong>{event.title}</strong>
                      <div className="small text-secondary">
                        {event.location}
                      </div>
                    </td>

                    <td>{event.categoryName}</td>

                    <td>
                      {new Date(event.startDateTime).toLocaleString('en-IN')}
                    </td>

                    <td>
                      <span className={`badge ${
                        event.status === 'Published'
                          ? 'text-bg-success'
                          : event.status === 'Cancelled'
                            ? 'text-bg-danger'
                            : 'text-bg-secondary'
                      }`}>
                        {event.status}
                      </span>
                    </td>

                    <td>
                      {event.availableSeats}/{event.maxCapacity}
                    </td>

                    <td>
                      <div className="d-flex flex-wrap gap-2">

                        {['Draft', 'Published'].includes(event.status) && (
                          <button
                            className="btn btn-sm btn-outline-primary"
                            disabled={busy}
                            onClick={() => openEditForm(event)}
                          >
                            Edit
                          </button>
                        )}

                        {event.status === 'Draft' && (
                          <button
                            className="btn btn-sm btn-success"
                            disabled={busy}
                            onClick={() => publishEvent(event)}
                          >
                            Publish
                          </button>
                        )}

                        {['Draft', 'Published'].includes(event.status) && (
                          <button
                            className="btn btn-sm btn-outline-danger"
                            disabled={busy}
                            onClick={() => cancelEvent(event)}
                          >
                            Cancel
                          </button>
                        )}

                        <Link
                          to={`/reports?eventId=${event.id}`}
                          className="btn btn-sm btn-outline-secondary"
                        >
                          Report
                        </Link>

                        <Link
                          to={`/attendance?eventId=${event.id}`}
                          className="btn btn-sm btn-outline-secondary"
                        >
                          Attendance
                        </Link>

                      </div>
                    </td>

                  </tr>
                ))}
              </tbody>

            </table>

          </div>
        </div>
      )}

    </div>
  )
}