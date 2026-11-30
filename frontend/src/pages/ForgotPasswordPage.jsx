import { useState } from 'react'
import { Link } from 'react-router-dom'

import authService from '../services/authService'
import { getErrorMessage } from '../utils/errorHandler'

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()

    setError('')
    setSuccess('')
    setLoading(true)

    try {
      await authService.forgotPassword(email.trim())

      setSuccess(
        'If an account exists with this email, password reset instructions have been sent.'
      )
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="auth-section">
      <div className="container">
        <div className="auth-card mx-auto">

          <div className="text-center mb-4">

            <i className="bi bi-shield-lock display-5 text-primary"></i>

            <h2 className="fw-bold mt-3">
              Forgot Password?
            </h2>

            <p className="text-secondary">
              Enter your registered email address
              to reset your password.
            </p>

          </div>

          {error && (
            <div className="alert alert-danger" role="alert">
              {error}
            </div>
          )}

          {success && (
            <div className="alert alert-success" role="status">
              {success}
            </div>
          )}

          <form onSubmit={handleSubmit}>

            <div className="mb-4">

              <label
                htmlFor="email"
                className="form-label fw-semibold"
              >
                Email Address
              </label>

              <input
                id="email"
                type="email"
                className="form-control"
                placeholder="Enter your registered email"
                value={email}
                onChange={(event) =>
                  setEmail(event.target.value)
                }
                autoComplete="email"
                required
              />

            </div>

            <button
              type="submit"
              className="btn btn-eventhub w-100"
              disabled={loading}
            >
              {loading
                ? 'Sending...'
                : 'Send Reset Instructions'}
            </button>

          </form>

          {success && (
            <div className="text-center mt-3">

              <Link
                to="/reset-password"
                state={{ email: email.trim() }}
                className="btn btn-outline-primary w-100"
              >
                Reset Password
              </Link>

            </div>
          )}

          <div className="text-center mt-4">

            <Link
              to="/login"
              className="text-decoration-none"
            >
              <i className="bi bi-arrow-left me-2"></i>
              Back to Login
            </Link>

          </div>

        </div>
      </div>
    </section>
  )
}