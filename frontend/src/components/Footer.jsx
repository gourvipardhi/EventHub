import { Link } from 'react-router-dom'

const currentYear = new Date().getFullYear()

export default function Footer() {
  return (
    <footer className="eventhub-footer">
      <div className="container py-5">

        <div className="row g-4">

          <div className="col-md-6">
            <h4 className="fw-bold">
              <i className="bi bi-calendar-event-fill me-2"></i>
              EventHub
            </h4>

            <p className="footer-description">
              Discover, book and manage events with ease.
              Your complete event management platform.
            </p>
          </div>

          <div className="col-md-3">
            <h6 className="fw-bold">Quick Links</h6>

            <div className="d-flex flex-column gap-2">
              <Link to="/">Home</Link>
              <Link to="/events">Explore Events</Link>
              <Link to="/login">Login</Link>
              <Link to="/register">Register</Link>
            </div>
          </div>

          <div className="col-md-3">
            <h6 className="fw-bold">About EventHub</h6>

            <p className="footer-description">
              XYZ Events Pvt Ltd
            </p>

            <p className="footer-description">
              Wipro COE .NET Full Stack Capstone Project
            </p>
          </div>

        </div>

        <hr className="my-4" />

        <p className="text-center mb-0 small">
          EventHub &copy; {currentYear}.
          All rights reserved.
        </p>

      </div>
    </footer>
  )
}