import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import managementService from '../services/managementService'
import { getErrorMessage } from '../utils/errorHandler'

export default function ReportsPage() {
  const [params, setParams] = useSearchParams()
  const selectedId = params.get('eventId') || ''

  const [reports, setReports] = useState([])
  const [participants, setParticipants] = useState([])
  const [loading, setLoading] = useState(true)
  const [detailLoading, setDetailLoading] = useState(false)
  const [error, setError] = useState('')
  const [detailError, setDetailError] = useState('')

  useEffect(() => {
    let active = true

    async function load() {
      try {
        const data = await managementService.getReports()
        if (active) setReports(data)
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
  }, [])

  useEffect(() => {
    let active = true

    async function loadParticipants() {
      setParticipants([])
      setDetailError('')

      if (!selectedId) {
        setDetailLoading(false)
        return
      }

      setDetailLoading(true)

      try {
        const data = await managementService.getParticipants(selectedId)
        if (active) setParticipants(data)
      } catch (err) {
        if (active) setDetailError(getErrorMessage(err))
      } finally {
        if (active) setDetailLoading(false)
      }
    }

    loadParticipants()

    return () => {
      active = false
    }
  }, [selectedId])

  const selectedReport = reports.find(
    item => String(item.eventId) === selectedId
  )

  return (
    <div className="container py-5">

      <h1 className="section-title">Event Reports</h1>

      <p className="text-secondary">
        View bookings, occupancy and attendance statistics.
      </p>

      {error && <div className="alert alert-danger">{error}</div>}

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border" role="status" />
        </div>
      ) : (
        <>
          <div className="card border-0 shadow-sm mb-4">
            <div className="table-responsive">

              <table className="table table-hover align-middle mb-0">

                <thead className="table-light">
                  <tr>
                    <th>Event</th>
                    <th>Status</th>
                    <th>Capacity</th>
                    <th>Bookings</th>
                    <th>Confirmed</th>
                    <th>Waitlisted</th>
                    <th>Cancelled</th>
                    <th>Occupancy</th>
                    <th>Attendance</th>
                    <th>Action</th>
                  </tr>
                </thead>

                <tbody>
                  {reports.map(item => (
                    <tr key={item.eventId}>
                      <td>{item.eventTitle}</td>
                      <td>{item.status}</td>
                      <td>{item.maxCapacity}</td>
                      <td>{item.totalBookings}</td>
                      <td>{item.confirmedBookings}</td>
                      <td>{item.waitlistedBookings}</td>
                      <td>{item.cancelledBookings}</td>
                      <td>{item.occupancyPercentage}%</td>
                      <td>{item.attendancePercentage}%</td>
                      <td>
                        <button
                          className="btn btn-sm btn-outline-primary"
                          onClick={() =>
                            setParams({ eventId: String(item.eventId) })
                          }
                        >
                          Participants
                        </button>
                      </td>
                    </tr>
                  ))}

                  {reports.length === 0 && (
                    <tr>
                      <td colSpan={10} className="text-center py-4">
                        No reports available.
                      </td>
                    </tr>
                  )}
                </tbody>

              </table>

            </div>
          </div>

          {selectedId && (
            <div className="card border-0 shadow-sm p-4">

              <h4 className="fw-bold">Participant Report</h4>

              <p className="text-secondary">
                {selectedReport?.eventTitle || 'Selected Event'}
              </p>

              {detailError && (
                <div className="alert alert-danger">{detailError}</div>
              )}

              {detailLoading ? (
                <div className="spinner-border" role="status" />
              ) : (
                <div className="table-responsive">

                  <table className="table table-hover align-middle">

                    <thead>
                      <tr>
                        <th>Participant</th>
                        <th>Email</th>
                        <th>Booking Status</th>
                        <th>Ticket</th>
                        <th>Attended</th>
                      </tr>
                    </thead>

                    <tbody>
                      {participants.map(item => (
                        <tr key={item.bookingId}>
                          <td>{item.participantName}</td>
                          <td>{item.email}</td>
                          <td>{item.bookingStatus}</td>
                          <td className="text-break">
                            {item.ticketCode || '—'}
                          </td>
                          <td>{item.isAttended ? 'Yes' : 'No'}</td>
                        </tr>
                      ))}

                      {participants.length === 0 && !detailError && (
                        <tr>
                          <td colSpan={5} className="text-center">
                            No participant records.
                          </td>
                        </tr>
                      )}
                    </tbody>

                  </table>

                </div>
              )}

            </div>
          )}
        </>
      )}

    </div>
  )
}