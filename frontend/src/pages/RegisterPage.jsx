import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'

import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler.js'

export default function RegisterPage() {
  const navigate = useNavigate()
  const { register } = useAuth()

  const [formData, setFormData] = useState({
    fullName: '',
    email: '',
    password: '',
    confirmPassword: '',
  })

  const [showPassword, setShowPassword] = useState(false)
  const [showConfirmPassword, setShowConfirmPassword] =
    useState(false)

  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  function handleChange(event) {
    const { name, value } = event.target

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }))
  }

  async function handleSubmit(event) {
    event.preventDefault()

    setError('')

    if (!formData.fullName.trim()) {
      setError('Please enter your full name.')
      return
    }

    if (formData.password.length < 6) {
      setError('Password must contain at least 6 characters.')
      return
    }

    if (formData.password !== formData.confirmPassword) {
      setError('Passwords do not match.')
      return
    }

    setLoading(true)

    try {
      await register({
        fullName: formData.fullName.trim(),
        email: formData.email.trim(),
        password: formData.password,
        confirmPassword: formData.confirmPassword,
      })

      navigate('/dashboard', { replace: true })
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="auth-section">
      <div className="container">
        <div className="auth-card">

          <div className="text-center mb-4">

            <div className="auth-icon">
              <i className="bi bi-person-plus"></i>
            </div>

            <h2 className="section-title mt-3">
              Create Account
            </h2>

            <p className="text-secondary">
              Join EventHub and discover exciting events.
            </p>

          </div>

          {error && (
            <div className="alert alert-danger" role="alert">
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit}>

            {/* Full Name */}

            <div className="mb-3">

              <label
                htmlFor="fullName"
                className="form-label"
              >
                Full Name
              </label>

              <input
                id="fullName"
                name="fullName"
                type="text"
                className="form-control"
                placeholder="Enter your full name"
                value={formData.fullName}
                onChange={handleChange}
                autoComplete="name"
                maxLength={100}
                required
              />

            </div>

            {/* Email Address */}

            <div className="mb-3">

              <label
                htmlFor="email"
                className="form-label"
              >
                Email Address
              </label>

              <input
                id="email"
                name="email"
                type="email"
                className="form-control"
                placeholder="Enter your email"
                value={formData.email}
                onChange={handleChange}
                autoComplete="email"
                required
              />

            </div>

            {/* Password */}

            <div className="mb-3">

              <label
                htmlFor="password"
                className="form-label"
              >
                Password
              </label>

              <div className="input-group">

                <input
                  id="password"
                  name="password"
                  type={showPassword ? 'text' : 'password'}
                  className="form-control"
                  placeholder="Create a password"
                  value={formData.password}
                  onChange={handleChange}
                  autoComplete="new-password"
                  minLength={6}
                  required
                />

                <button
                  type="button"
                  className="btn btn-outline-secondary"
                  aria-label={
                    showPassword
                      ? 'Hide password'
                      : 'Show password'
                  }
                  onClick={() =>
                    setShowPassword(!showPassword)
                  }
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

              <div className="form-text">
                Use at least 6 characters and a strong
                combination of letters, numbers and symbols.
              </div>

            </div>

            {/* Confirm Password */}

            <div className="mb-4">

              <label
                htmlFor="confirmPassword"
                className="form-label"
              >
                Confirm Password
              </label>

              <div className="input-group">

                <input
                  id="confirmPassword"
                  name="confirmPassword"
                  type={
                    showConfirmPassword
                      ? 'text'
                      : 'password'
                  }
                  className="form-control"
                  placeholder="Confirm your password"
                  value={formData.confirmPassword}
                  onChange={handleChange}
                  autoComplete="new-password"
                  required
                />

                <button
                  type="button"
                  className="btn btn-outline-secondary"
                  aria-label={
                    showConfirmPassword
                      ? 'Hide confirm password'
                      : 'Show confirm password'
                  }
                  onClick={() =>
                    setShowConfirmPassword(
                      !showConfirmPassword
                    )
                  }
                >
                  <i
                    className={
                      showConfirmPassword
                        ? 'bi bi-eye-slash'
                        : 'bi bi-eye'
                    }
                  ></i>
                </button>

              </div>

            </div>

            <button
              type="submit"
              className="btn btn-eventhub w-100"
              disabled={loading}
            >
              {loading ? (
                <>
                  <span className="spinner-border spinner-border-sm me-2"></span>
                  Creating account...
                </>
              ) : (
                'Create Account'
              )}
            </button>

          </form>

          <p className="text-center mt-4 mb-0">
            Already have an account?{' '}

            <Link to="/login" className="auth-link">
              Login
            </Link>
          </p>

        </div>
      </div>
    </section>
  )
}