import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import managementService from '../services/managementService'
import { getErrorMessage } from '../utils/errorHandler'

export default function AttendancePage() {
  const [params, setParams] = useSearchParams()
  const selectedId = params.get('eventId') || ''

  const [events, setEvents] = useState([])
  const [attendance, setAttendance] = useState([])
  const [loading, setLoading] = useState(false)
  const [eventsLoading, setEventsLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [eventsError, setEventsError] = useState('')
  const [success, setSuccess] = useState('')
  const [refresh, setRefresh] = useState(0)

  useEffect(() => {
    let active = true

    async function loadEvents() {
      try {
        const data = await managementService.getReports()
        if (active) setEvents(data)
      } catch (err) {
        if (active) setEventsError(getErrorMessage(err))
      } finally {
        if (active) setEventsLoading(false)
      }
    }

    loadEvents()

    return () => {
      active = false
    }
  }, [])

  useEffect(() => {
    let active = true

    async function loadAttendance() {
      setAttendance([])
      setError('')

      if (!selectedId) {
        setLoading(false)
        return
      }

      setLoading(true)

      try {
        const data = await managementService.getAttendance(selectedId)
        if (active) setAttendance(data)
      } catch (err) {
        if (active) setError(getErrorMessage(err))
      } finally {
        if (active) setLoading(false)
      }
    }

    loadAttendance()

    return () => {
      active = false
    }
  }, [selectedId, refresh])

  async function markAttendance(item) {
    if (busy || item.isAttended) return

    if (!window.confirm(`Mark ${item.participantName} as present?`)) {
      return
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      await managementService.markAttendance(item.bookingId)
      setSuccess('Attendance marked successfully.')
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="container py-5">

      <h1 className="section-title">Attendance Management</h1>

      <p className="text-secondary">
        Select an event and mark participant attendance.
      </p>

      <div className="card border-0 shadow-sm p-4 mb-4">

        <label className="form-label" htmlFor="attendanceEvent">
          Select Event
        </label>

        <select
          id="attendanceEvent"
          className="form-select"
          value={selectedId}
          disabled={busy || eventsLoading}
          onChange={event => {
            setSuccess('')
            setParams(
              event.target.value
                ? { eventId: event.target.value }
                : {}
            )
          }}
        >
          <option value="">Choose an event</option>

          {events.map(item => (
            <option key={item.eventId} value={item.eventId}>
              {item.eventTitle} ({item.status})
            </option>
          ))}
        </select>

        <small className="text-secondary mt-2">
          Attendance can only be marked during an eligible ongoing event.
        </small>

      </div>

      {eventsError && <div className="alert alert-danger">{eventsError}</div>}
      {error && <div className="alert alert-danger">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}

      {selectedId && (
        <>
          <div className="row g-3 mb-4">

            {[
              ['Total Participants', attendance.length],
              ['Present', attendance.filter(item => item.isAttended).length],
              ['Not Marked', attendance.filter(item => !item.isAttended).length],
            ].map(([label, value]) => (
              <div className="col-md-4" key={label}>
                <div className="card border-0 shadow-sm p-4">
                  <span className="text-secondary">{label}</span>
                  <h2 className="fw-bold mt-2">{value}</h2>
                </div>
              </div>
            ))}

          </div>

          {loading ? (
            <div className="text-center py-5">
              <div className="spinner-border" role="status" />
            </div>
          ) : (
            <div className="card border-0 shadow-sm">
              <div className="table-responsive">

                <table className="table table-hover align-middle mb-0">

                  <thead className="table-light">
                    <tr>
                      <th>Participant</th>
                      <th>Ticket Code</th>
                      <th>Attendance</th>
                      <th>Marked At</th>
                      <th>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {attendance.map(item => (
                      <tr key={item.bookingId}>

                        <td>{item.participantName}</td>

                        <td className="text-break">{item.ticketCode}</td>

                        <td>
                          <span className={`badge ${
                            item.isAttended
                              ? 'text-bg-success'
                              : 'text-bg-secondary'
                          }`}>
                            {item.isAttended ? 'Present' : 'Not Marked'}
                          </span>
                        </td>

                        <td>
                          {item.attendedAt
                            ? new Date(item.attendedAt).toLocaleString('en-IN')
                            : '—'}
                        </td>

                        <td>
                          <button
                            className="btn btn-sm btn-success"
                            disabled={busy || item.isAttended}
                            onClick={() => markAttendance(item)}
                          >
                            {item.isAttended ? 'Marked' : 'Mark Present'}
                          </button>
                        </td>

                      </tr>
                    ))}

                    {attendance.length === 0 && (
                      <tr>
                        <td colSpan={5} className="text-center py-4">
                          {error ? 'Unable to load attendance.' : 'No participants found.'}
                        </td>
                      </tr>
                    )}
                  </tbody>

                </table>

              </div>
            </div>
          )}
        </>
      )}

    </div>
  )
}