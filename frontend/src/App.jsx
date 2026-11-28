import { useState } from 'react'

export default function App() {
  const [healthStatus, setHealthStatus] = useState(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const checkBackendHealth = async () => {
    setLoading(true)
    setError(null)
    try {
      // Connect to ASP.NET Core API health endpoint
      const response = await fetch('http://localhost:5298/api/health')
      if (!response.ok) {
        throw new Error(`HTTP Error ${response.status}`)
      }
      const data = await response.json()
      setHealthStatus(data)
    } catch (err) {
      setError(err.message || 'Failed to reach backend API. Ensure EventHub.API is running.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="d-flex flex-column min-vh-100 bg-light">
      {/* Navigation Header */}
      <nav className="navbar navbar-expand-lg navbar-dark bg-primary shadow-sm">
        <div className="container">
          <a className="navbar-brand fw-bold d-flex align-items-center" href="#!">
            <i className="bi bi-calendar2-event-fill me-2 fs-4"></i>
            EventHub
          </a>
          <span className="badge bg-light text-primary fw-semibold px-3 py-2 rounded-pill">
            XYZ Events Pvt Ltd
          </span>
        </div>
      </nav>

      {/* Hero Welcome Section */}
      <header className="py-5 bg-white border-bottom shadow-sm">
        <div className="container text-center">
          <span className="badge bg-success-subtle text-success border border-success-subtle px-3 py-2 rounded-pill mb-3">
            <i className="bi bi-check-circle-fill me-1"></i> Phase 1: Environment & Project Setup Verified
          </span>
          <h1 className="display-5 fw-bold text-dark mb-3">
            Welcome to <span className="text-primary">EventHub</span>
          </h1>
          <p className="lead text-secondary mx-auto mb-4" style={{ maxWidth: '720px' }}>
            Enterprise Event Management System for <strong>XYZ Events Pvt Ltd</strong>.
            Streamlining event scheduling, capacity-constrained booking, automatic waitlists, and executive reporting.
          </p>
          <div className="d-flex justify-content-center gap-3">
            <button
              onClick={checkBackendHealth}
              disabled={loading}
              className="btn btn-primary btn-lg px-4 d-flex align-items-center"
            >
              <i className={`bi ${loading ? 'bi-arrow-repeat spin me-2' : 'bi-activity me-2'}`}></i>
              {loading ? 'Checking API...' : 'Test Backend Health API'}
            </button>
            <a
              href="http://localhost:5298/swagger"
              target="_blank"
              rel="noreferrer"
              className="btn btn-outline-secondary btn-lg px-4 d-flex align-items-center"
            >
              <i className="bi bi-file-earmark-code me-2"></i>
              Open Swagger Docs
            </a>
          </div>

          {/* Health Check Response Card */}
          {healthStatus && (
            <div className="card border-success mx-auto mt-4 text-start shadow-sm" style={{ maxWidth: '580px' }}>
              <div className="card-header bg-success text-white fw-bold d-flex align-items-center justify-content-between">
                <span><i className="bi bi-shield-check me-2"></i>Backend API Response</span>
                <span className="badge bg-light text-success">200 OK</span>
              </div>
              <div className="card-body">
                <p className="mb-1"><strong>Service:</strong> {healthStatus.service}</p>
                <p className="mb-1"><strong>Status:</strong> <span className="badge bg-success">{healthStatus.status}</span></p>
                <p className="mb-1"><strong>Environment:</strong> {healthStatus.environment}</p>
                <p className="mb-0 text-muted small"><strong>Timestamp:</strong> {healthStatus.timestamp}</p>
              </div>
            </div>
          )}

          {error && (
            <div className="alert alert-warning mx-auto mt-4 text-start shadow-sm" style={{ maxWidth: '580px' }}>
              <i className="bi bi-exclamation-triangle-fill me-2"></i>
              <strong>Notice:</strong> {error}
              <div className="small text-muted mt-1">
                Tip: Start the backend using <code>dotnet run --project backend/EventHub.API</code>.
              </div>
            </div>
          )}
        </div>
      </header>

      {/* System Highlights / User Roles Overview */}
      <main className="container my-5 flex-grow-1">
        <h2 className="h4 fw-bold text-center mb-4 text-dark">System Architecture & User Roles</h2>
        <div className="row g-4">
          <div className="col-md-4">
            <div className="card h-100 shadow-sm border-0">
              <div className="card-body text-center p-4">
                <div className="rounded-circle bg-primary-subtle text-primary d-inline-flex p-3 mb-3">
                  <i className="bi bi-shield-lock-fill fs-2"></i>
                </div>
                <h5 className="card-title fw-bold">Super Admin</h5>
                <p className="card-text text-muted small">
                  Complete platform governance, user management, privileged role assignment, and organization-wide analytics reports.
                </p>
                <span className="badge bg-primary">Privileged Access</span>
              </div>
            </div>
          </div>

          <div className="col-md-4">
            <div className="card h-100 shadow-sm border-0">
              <div className="card-body text-center p-4">
                <div className="rounded-circle bg-info-subtle text-info d-inline-flex p-3 mb-3">
                  <i className="bi bi-calendar-check-fill fs-2"></i>
                </div>
                <h5 className="card-title fw-bold">Event Organiser</h5>
                <p className="card-text text-muted small">
                  Create, update, publish and cancel events. Monitor real-time attendee lists, manage capacities, and export event reports.
                </p>
                <span className="badge bg-info text-dark">Organiser Portal</span>
              </div>
            </div>
          </div>

          <div className="col-md-4">
            <div className="card h-100 shadow-sm border-0">
              <div className="card-body text-center p-4">
                <div className="rounded-circle bg-success-subtle text-success d-inline-flex p-3 mb-3">
                  <i className="bi bi-ticket-perforated-fill fs-2"></i>
                </div>
                <h5 className="card-title fw-bold">Participant</h5>
                <p className="card-text text-muted small">
                  Discover published events, book seat reservations with unique ticket codes, join waitlists, and view booking history.
                </p>
                <span className="badge bg-success">Public Registration</span>
              </div>
            </div>
          </div>
        </div>

        {/* Technology Stack Grid */}
        <div className="mt-5 p-4 bg-white rounded shadow-sm border">
          <h3 className="h5 fw-bold mb-3 text-dark">Technology Stack</h3>
          <div className="row row-cols-2 row-cols-md-4 g-3 text-center">
            <div className="col">
              <div className="p-3 bg-light rounded border">
                <i className="bi bi-code-slash text-primary fs-3"></i>
                <div className="fw-semibold mt-2">ASP.NET Core 8</div>
                <small className="text-muted">C# Web API</small>
              </div>
            </div>
            <div className="col">
              <div className="p-3 bg-light rounded border">
                <i className="bi bi-database text-primary fs-3"></i>
                <div className="fw-semibold mt-2">SQL Server LocalDB</div>
                <small className="text-muted">EF Core 8</small>
              </div>
            </div>
            <div className="col">
              <div className="p-3 bg-light rounded border">
                <i className="bi bi-window-stack text-primary fs-3"></i>
                <div className="fw-semibold mt-2">React 18 + Vite</div>
                <small className="text-muted">Single Page App</small>
              </div>
            </div>
            <div className="col">
              <div className="p-3 bg-light rounded border">
                <i className="bi bi-bootstrap text-primary fs-3"></i>
                <div className="fw-semibold mt-2">Bootstrap 5</div>
                <small className="text-muted">Responsive UI</small>
              </div>
            </div>
          </div>
        </div>
      </main>

      {/* Footer */}
      <footer className="py-3 bg-white border-top text-center text-muted small">
        <div className="container">
          <p className="mb-0">
            EventHub &copy; {new Date().getFullYear()} – XYZ Events Pvt Ltd. Wipro COE .NET Full Stack Capstone Project.
          </p>
        </div>
      </footer>
    </div>
  )
}
