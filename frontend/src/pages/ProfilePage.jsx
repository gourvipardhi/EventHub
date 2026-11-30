
import { useState, useContext } from 'react'
import { useNavigate } from 'react-router-dom'

import { AuthContext } from '../context/authContextBase.js'
import { getErrorMessage } from '../utils/errorHandler'

export default function ProfilePage() {
  const { user, updateProfile, changePassword } =
    useContext(AuthContext)

  const navigate = useNavigate()

  const [fullName, setFullName] = useState(
    user?.fullName || ''
  )

  const [passwordData, setPasswordData] = useState({
    currentPassword: '',
    newPassword: '',
    confirmNewPassword: '',
  })

  const [profileLoading, setProfileLoading] = useState(false)
  const [passwordLoading, setPasswordLoading] = useState(false)

  const [profileError, setProfileError] = useState('')
  const [profileSuccess, setProfileSuccess] = useState('')
  const [passwordError, setPasswordError] = useState('')
  const [showPassword, setShowPassword] = useState(false)

  async function handleProfileSubmit(event) {
    event.preventDefault()

    setProfileError('')
    setProfileSuccess('')

    if (!fullName.trim()) {
      setProfileError('Full name is required.')
      return
    }

    setProfileLoading(true)

    try {
      const updatedUser = await updateProfile({
        fullName: fullName.trim(),
      })

      setFullName(updatedUser.fullName)
      setProfileSuccess('Profile updated successfully.')
    } catch (err) {
      setProfileError(getErrorMessage(err))
    } finally {
      setProfileLoading(false)
    }
  }

  function handlePasswordChange(event) {
    const { name, value } = event.target

    setPasswordData(previous => ({
      ...previous,
      [name]: value,
    }))
  }

  async function handlePasswordSubmit(event) {
    event.preventDefault()

    setPasswordError('')

    if (passwordData.newPassword.length < 6) {
      setPasswordError(
        'New password must contain at least 6 characters.'
      )
      return
    }

    if (
      passwordData.newPassword !==
      passwordData.confirmNewPassword
    ) {
      setPasswordError('New passwords do not match.')
      return
    }

    if (
      passwordData.currentPassword ===
      passwordData.newPassword
    ) {
      setPasswordError(
        'New password must be different from current password.'
      )
      return
    }

    setPasswordLoading(true)

    try {
      await changePassword(passwordData)

      navigate('/login', { replace: true })
    } catch (err) {
      setPasswordError(getErrorMessage(err))
    } finally {
      setPasswordLoading(false)
    }
  }

  if (!user) {
    return (
      <div className="container py-5 text-center">
        Loading profile...
      </div>
    )
  }

  return (
    <section className="profile-section">
      <div className="container">

        <div className="mb-4">
          <h1 className="section-title">My Profile</h1>

          <p className="text-secondary">
            Manage your account information and security.
          </p>
        </div>

        <div className="row g-4">

          {/* Account Summary */}

          <div className="col-lg-4">
            <div className="profile-card text-center">

              <div className="profile-avatar mx-auto mb-3">
                <i className="bi bi-person-fill"></i>
              </div>

              <h4 className="fw-bold">
                {user.fullName}
              </h4>

              <p className="text-secondary text-break">
                {user.email}
              </p>

              <span className="profile-role">
                {user.role}
              </span>

              <hr className="my-4" />

              <div className="text-start">

                <p className="text-secondary mb-1">
                  Account Status
                </p>

                <span
                  className={`badge ${
                    user.isActive
                      ? 'text-bg-success'
                      : 'text-bg-danger'
                  }`}
                >
                  {user.isActive ? 'Active' : 'Inactive'}
                </span>

                <p className="text-secondary mt-3 mb-1">
                  Member Since
                </p>

                <p className="fw-semibold mb-0">
                  {user.createdAt
                    ? new Date(
                        user.createdAt
                      ).toLocaleDateString('en-IN', {
                        day: 'numeric',
                        month: 'long',
                        year: 'numeric',
                      })
                    : 'Not available'}
                </p>

              </div>

            </div>
          </div>

          <div className="col-lg-8">

            {/* Personal Information */}

            <div className="profile-card mb-4">

              <h4 className="fw-bold mb-2">
                <i className="bi bi-person-lines-fill me-2"></i>
                Personal Information
              </h4>

              <p className="text-secondary mb-4">
                View and update your personal details.
              </p>

              {profileError && (
                <div className="alert alert-danger" role="alert">
                  {profileError}
                </div>
              )}

              {profileSuccess && (
                <div className="alert alert-success" role="status">
                  {profileSuccess}
                </div>
              )}

              <form onSubmit={handleProfileSubmit}>

                <div className="mb-3">
                  <label
                    htmlFor="fullName"
                    className="form-label fw-semibold"
                  >
                    Full Name
                  </label>

                  <input
                    id="fullName"
                    type="text"
                    className="form-control"
                    value={fullName}
                    onChange={event =>
                      setFullName(event.target.value)
                    }
                    maxLength={100}
                    autoComplete="name"
                    required
                  />
                </div>

                <div className="mb-3">
                  <label
                    htmlFor="profileEmail"
                    className="form-label fw-semibold"
                  >
                    Email Address
                  </label>

                  <input
                    id="profileEmail"
                    type="email"
                    className="form-control"
                    value={user.email}
                    readOnly
                  />

                  <div className="form-text">
                    Email address cannot be changed.
                  </div>
                </div>

                <div className="mb-4">
                  <label
                    htmlFor="accountRole"
                    className="form-label fw-semibold"
                  >
                    Account Role
                  </label>

                  <input
                    id="accountRole"
                    type="text"
                    className="form-control"
                    value={user.role}
                    readOnly
                  />
                </div>

                <button
                  type="submit"
                  className="btn btn-eventhub"
                  disabled={profileLoading || passwordLoading}
                >
                  <i className="bi bi-check-lg me-2"></i>

                  {profileLoading
                    ? 'Saving...'
                    : 'Save Changes'}
                </button>

              </form>
            </div>

            {/* Change Password */}

            <div className="profile-card">

              <h4 className="fw-bold mb-2">
                <i className="bi bi-shield-lock me-2"></i>
                Change Password
              </h4>

              <p className="text-secondary mb-4">
                Keep your account secure with a strong password.
              </p>

              {passwordError && (
                <div className="alert alert-danger" role="alert">
                  {passwordError}
                </div>
              )}

              <form onSubmit={handlePasswordSubmit}>

                <div className="mb-3">
                  <label
                    htmlFor="currentPassword"
                    className="form-label fw-semibold"
                  >
                    Current Password
                  </label>

                  <input
                    id="currentPassword"
                    name="currentPassword"
                    type={showPassword ? 'text' : 'password'}
                    className="form-control"
                    value={passwordData.currentPassword}
                    onChange={handlePasswordChange}
                    autoComplete="current-password"
                    placeholder="Enter current password"
                    required
                  />
                </div>

                <div className="mb-3">
                  <label
                    htmlFor="newPassword"
                    className="form-label fw-semibold"
                  >
                    New Password
                  </label>

                  <input
                    id="newPassword"
                    name="newPassword"
                    type={showPassword ? 'text' : 'password'}
                    className="form-control"
                    value={passwordData.newPassword}
                    onChange={handlePasswordChange}
                    autoComplete="new-password"
                    placeholder="Enter new password"
                    minLength={6}
                    required
                  />

                  <div className="form-text">
                    Use uppercase, lowercase, numbers
                    and special characters.
                  </div>
                </div>

                <div className="mb-3">
                  <label
                    htmlFor="confirmNewPassword"
                    className="form-label fw-semibold"
                  >
                    Confirm New Password
                  </label>

                  <input
                    id="confirmNewPassword"
                    name="confirmNewPassword"
                    type={showPassword ? 'text' : 'password'}
                    className="form-control"
                    value={passwordData.confirmNewPassword}
                    onChange={handlePasswordChange}
                    autoComplete="new-password"
                    placeholder="Confirm new password"
                    minLength={6}
                    required
                  />
                </div>

                <div className="form-check mb-4">
                  <input
                    id="showPasswords"
                    type="checkbox"
                    className="form-check-input"
                    checked={showPassword}
                    onChange={event =>
                      setShowPassword(event.target.checked)
                    }
                  />

                  <label
                    htmlFor="showPasswords"
                    className="form-check-label"
                  >
                    Show passwords
                  </label>
                </div>

                <div className="alert alert-info small">
                  <i className="bi bi-info-circle me-2"></i>
                  You will need to login again after changing
                  your password.
                </div>

                <button
                  type="submit"
                  className="btn btn-eventhub"
                  disabled={passwordLoading || profileLoading}
                >
                  <i className="bi bi-key me-2"></i>

                  {passwordLoading
                    ? 'Changing Password...'
                    : 'Change Password'}
                </button>

              </form>

            </div>
          </div>
        </div>
      </div>
    </section>
  )
}
