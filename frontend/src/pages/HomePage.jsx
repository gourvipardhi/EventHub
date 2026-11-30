import { Link } from 'react-router-dom'
import { useAuth } from '../context/useAuth.js'

const features = [
  {
    icon: 'bi-calendar-check',
    title: 'Discover Events',
    description:
      'Explore upcoming conferences, workshops, seminars and corporate events.',
  },
  {
    icon: 'bi-ticket-perforated',
    title: 'Easy Booking',
    description:
      'Reserve your seats and manage your event bookings in one place.',
  },
  {
    icon: 'bi-bell',
    title: 'Instant Updates',
    description:
      'Receive booking confirmations, event reminders and important notifications.',
  },
  {
    icon: 'bi-people',
    title: 'Event Management',
    description:
      'Create, publish and manage events with simple organiser tools.',
  },
  {
    icon: 'bi-shield-check',
    title: 'Secure Access',
    description:
      'Access your account with secure authentication and role-based permissions.',
  },
  {
    icon: 'bi-bar-chart-line',
    title: 'Smart Reports',
    description:
      'Monitor bookings, attendance and event performance through reports.',
  },
]

export default function HomePage() {
  const { isAuthenticated } = useAuth()

  return (
    <>
      {/* Hero Section */}

      <section className="hero-section text-center">
        <div className="container">

          <p className="hero-label">
            DISCOVER · CONNECT · EXPERIENCE
          </p>

          <h1 className="hero-title">
            Discover Events.
            <br />
            Create Experiences.
          </h1>

          <p className="hero-description">
            Find exciting events, reserve your seats
            and make every moment memorable with
            EventHub.
          </p>

          <div className="d-flex justify-content-center flex-wrap gap-3 mt-4">

            <Link
              to="/events"
              className="btn btn-eventhub btn-lg"
            >
              <i className="bi bi-calendar-event me-2"></i>
              Explore Events
            </Link>

            <Link
              to={
                isAuthenticated
                  ? '/dashboard'
                  : '/register'
              }
              className="btn btn-outline-eventhub btn-lg"
            >
              {isAuthenticated
                ? 'My Dashboard'
                : 'Get Started'}

              <i className="bi bi-arrow-right ms-2"></i>
            </Link>

          </div>

        </div>
      </section>

      {/* Features Section */}

      <section className="py-5 bg-white">
        <div className="container">

          <div className="text-center mb-5">

            <h2 className="section-title">
              Why Choose EventHub?
            </h2>

            <p className="text-secondary">
              Everything you need to discover,
              book and manage events.
            </p>

          </div>

          <div className="row g-4">

            {features.map((feature) => (
              <div
                className="col-12 col-md-6 col-lg-4"
                key={feature.title}
              >
                <div className="feature-card text-center">

                  <i
                    className={`bi ${feature.icon} feature-icon`}
                    aria-hidden="true"
                  ></i>

                  <h4 className="fw-bold mt-3">
                    {feature.title}
                  </h4>

                  <p className="text-secondary mb-0">
                    {feature.description}
                  </p>

                </div>
              </div>
            ))}

          </div>

        </div>
      </section>

      {/* How It Works Section */}

      <section className="py-5">
        <div className="container">

          <h2 className="section-title text-center mb-5">
            How It Works
          </h2>

          <div className="row g-4 text-center">

            <div className="col-md-4">

              <div className="step-number">1</div>

              <h4 className="fw-bold mt-3">
                Create an Account
              </h4>

              <p className="text-secondary">
                Register and start your EventHub journey.
              </p>

            </div>

            <div className="col-md-4">

              <div className="step-number">2</div>

              <h4 className="fw-bold mt-3">
                Explore Events
              </h4>

              <p className="text-secondary">
                Discover events that match your interests.
              </p>

            </div>

            <div className="col-md-4">

              <div className="step-number">3</div>

              <h4 className="fw-bold mt-3">
                Book Your Seat
              </h4>

              <p className="text-secondary">
                Reserve your spot and enjoy the experience.
              </p>

            </div>

          </div>

        </div>
      </section>

      {/* Call To Action Section */}

      <section className="home-cta text-center">
        <div className="container">

          <h2 className="fw-bold">
            Ready to get started?
          </h2>

          <p className="mt-3">
            Join EventHub and discover your next
            experience.
          </p>

          <Link
            to={
              isAuthenticated
                ? '/events'
                : '/register'
            }
            className="btn btn-light btn-lg mt-3 px-4"
          >
            {isAuthenticated
              ? 'Explore Events'
              : 'Create Free Account'}
          </Link>

        </div>
      </section>
    </>
  )
}