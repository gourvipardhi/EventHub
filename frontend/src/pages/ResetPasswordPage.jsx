
import { useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'

import authService from '../services/authService'
import { getErrorMessage } from '../utils/errorHandler'

export default function ResetPasswordPage() {
  const [searchParams] = useSearchParams()

  const [formData, setFormData] = useState({
    email: searchParams.get('email') || '',
    token: searchParams.get('token') || '',
    newPassword: '',
    confirmNewPassword: '',
  })

  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState(false)
  const [showPassword, setShowPassword] = useState(false)

  function handleChange(event) {
    const { name, value } = event.target

    setFormData(previous => ({
      ...previous,
      [name]: value,
    }))

    setError('')
  }

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')

    if (formData.newPassword.length < 6) {
      setError('Password must contain at least 6 characters.')
      return
    }

    if (formData.newPassword !== formData.confirmNewPassword) {
      setError('Passwords do not match.')
      return
    }

    setLoading(true)

    try {
      await authService.resetPassword({
        email: formData.email.trim(),
        token: formData.token.trim(),
        newPassword: formData.newPassword,
        confirmNewPassword: formData.confirmNewPassword,
      })

      setSuccess(true)

      setFormData({
        email: '',
        token: '',
        newPassword: '',
        confirmNewPassword: '',
      })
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
            <div className="auth-icon mx-auto mb-3">
              <i className="bi bi-shield-lock"></i>
            </div>

            <h2 className="fw-bold">
              Reset Password
            </h2>

            <p className="text-secondary">
              Create a new password for your EventHub account.
            </p>
          </div>

          {success ? (
            <>
              <div className="alert alert-success">
                <i className="bi bi-check-circle-fill me-2"></i>
                Your password has been reset successfully.
              </div>

              <Link
                to="/login"
                className="btn btn-eventhub w-100"
              >
                Login with New Password
              </Link>
            </>
          ) : (
            <form onSubmit={handleSubmit}>

              {error && (
                <div className="alert alert-danger" role="alert">
                  {error}
                </div>
              )}

              <div className="mb-3">
                <label
                  htmlFor="resetEmail"
                  className="form-label"
                >
                  Email Address
                </label>

                <input
                  id="resetEmail"
                  type="email"
                  name="email"
                  className="form-control"
                  value={formData.email}
                  onChange={handleChange}
                  placeholder="Enter your registered email"
                  autoComplete="email"
                  required
                />
              </div>

              <div className="mb-3">
                <label
                  htmlFor="resetToken"
                  className="form-label"
                >
                  Reset Token
                </label>

                <textarea
                  id="resetToken"
                  name="token"
                  className="form-control"
                  rows={3}
                  value={formData.token}
                  onChange={handleChange}
                  placeholder="Paste the token received in your email"
                  autoComplete="off"
                  required
                />

                <small className="text-secondary">
                  Copy the complete reset token from your email.
                </small>
              </div>

              <div className="mb-3">
                <label
                  htmlFor="newPassword"
                  className="form-label"
                >
                  New Password
                </label>

                <div className="input-group">
                  <input
                    id="newPassword"
                    type={showPassword ? 'text' : 'password'}
                    name="newPassword"
                    className="form-control"
                    value={formData.newPassword}
                    onChange={handleChange}
                    placeholder="Enter new password"
                    autoComplete="new-password"
                    minLength={6}
                    required
                  />

                  <button
                    type="button"
                    className="btn btn-outline-secondary"
                    aria-label={showPassword ? 'Hide password' : 'Show password'}
                    onClick={() => setShowPassword(!showPassword)}
                  >
                    <i
                      className={
                        showPassword
                          ? 'bi bi-eye-slash'
                          : 'bi bi-eye'
                      }
                    ></i>
                  </button>
                </div>
              </div>

              <div className="mb-4">
                <label
                  htmlFor="confirmNewPassword"
                  className="form-label"
                >
                  Confirm New Password
                </label>

                <input
                  id="confirmNewPassword"
                  type={showPassword ? 'text' : 'password'}
                  name="confirmNewPassword"
                  className="form-control"
                  value={formData.confirmNewPassword}
                  onChange={handleChange}
                  placeholder="Confirm new password"
                  autoComplete="new-password"
                  minLength={6}
                  required
                />
              </div>

              <button
                type="submit"
                className="btn btn-eventhub w-100"
                disabled={loading}
              >
                {loading ? (
                  <>
                    <span className="spinner-border spinner-border-sm me-2"></span>
                    Resetting Password...
                  </>
                ) : (
                  'Reset Password'
                )}
              </button>

              <div className="text-center mt-4">
                <Link to="/forgot-password">
                  Request a New Reset Token
                </Link>
              </div>

              <div className="text-center mt-3">
                <Link to="/login">
                  <i className="bi bi-arrow-left me-2"></i>
                  Back to Login
                </Link>
              </div>

            </form>
          )}

        </div>
      </div>
    </section>
  )
}
