import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'

import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler.js'

export default function LoginPage() {
  const navigate = useNavigate()
  const { login } = useAuth()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()

    setError('')
    setLoading(true)

    try {
      await login({
        email: email.trim(),
        password,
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
              <i className="bi bi-person-circle"></i>
            </div>

            <h2 className="section-title mt-3">
              Welcome Back
            </h2>

            <p className="text-secondary">
              Login to your EventHub account
            </p>

          </div>

          {error && (
            <div className="alert alert-danger" role="alert">
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit}>

            <div className="mb-3">

              <label
                htmlFor="email"
                className="form-label"
              >
                Email Address
              </label>

              <input
                id="email"
                type="email"
                className="form-control"
                placeholder="Enter your email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                autoComplete="email"
                required
              />

            </div>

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
                  type={showPassword ? 'text' : 'password'}
                  className="form-control"
                  placeholder="Enter your password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  autoComplete="current-password"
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

            <div className="text-end mb-4">
              <Link
                to="/forgot-password"
                className="auth-link"
              >
                Forgot Password?
              </Link>
            </div>

            <button
              type="submit"
              className="btn btn-eventhub w-100"
              disabled={loading}
            >
              {loading ? (
                <>
                  <span className="spinner-border spinner-border-sm me-2"></span>
                  Logging in...
                </>
              ) : (
                'Login'
              )}
            </button>

          </form>

          <p className="text-center mt-4 mb-0">
            Don't have an account?{' '}

            <Link to="/register" className="auth-link">
              Register
            </Link>
          </p>

        </div>
      </div>
    </section>
  )
}