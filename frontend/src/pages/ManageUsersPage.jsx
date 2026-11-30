import { useEffect, useState } from 'react'
import managementService from '../services/managementService'
import { useAuth } from '../context/useAuth.js'
import { getErrorMessage } from '../utils/errorHandler'

export default function ManageUsersPage() {
  const { user } = useAuth()

  const [users, setUsers] = useState([])
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const [refresh, setRefresh] = useState(0)

  useEffect(() => {
    let active = true

    async function loadUsers() {
      setLoading(true)
      setError('')

      try {
        const data = await managementService.getUsers()
        if (active) setUsers(data)
      } catch (err) {
        if (active) setError(getErrorMessage(err))
      } finally {
        if (active) setLoading(false)
      }
    }

    loadUsers()

    return () => {
      active = false
    }
  }, [refresh])

  async function changeRole(account, role) {
    if (busy || role === account.role) return

    if (!window.confirm(`Change ${account.fullName}'s role to ${role}?`)) {
      return
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      await managementService.assignRole(account.id, role)
      setSuccess('User role updated successfully.')
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  async function toggleStatus(account) {
    if (busy) return

    const action = account.isActive ? 'Deactivate' : 'Activate'

    if (!window.confirm(`${action} ${account.fullName}?`)) {
      return
    }

    setBusy(true)
    setError('')
    setSuccess('')

    try {
      await managementService.toggleUserStatus(account.id)
      setSuccess('User status updated successfully.')
      setRefresh(value => value + 1)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setBusy(false)
    }
  }

  const filteredUsers = users.filter(account =>
    `${account.fullName} ${account.email} ${account.role}`
      .toLowerCase()
      .includes(search.toLowerCase())
  )

  return (
    <div className="container py-5">

      <h1 className="section-title">Manage Users</h1>

      <p className="text-secondary">
        Manage user roles and account access.
      </p>

      <div className="row g-3 mb-4">
        {[
          ['Total Users', users.length],
          ['Active Users', users.filter(item => item.isActive).length],
          ['Inactive Users', users.filter(item => !item.isActive).length],
        ].map(([label, value]) => (
          <div className="col-md-4" key={label}>
            <div className="card border-0 shadow-sm p-4">
              <span className="text-secondary">{label}</span>
              <h2 className="fw-bold mt-2">{value}</h2>
            </div>
          </div>
        ))}
      </div>

      <div className="d-flex gap-2 mb-4">
        <input
          className="form-control"
          placeholder="Search by name, email or role"
          value={search}
          onChange={event => setSearch(event.target.value)}
        />

        <button
          className="btn btn-outline-secondary"
          disabled={busy || loading}
          onClick={() => setRefresh(value => value + 1)}
        >
          Refresh
        </button>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      {success && <div className="alert alert-success">{success}</div>}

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
                  <th>Name</th>
                  <th>Email</th>
                  <th>Role</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>

              <tbody>
                {filteredUsers.map(account => (
                  <tr key={account.id}>

                    <td>{account.fullName}</td>
                    <td>{account.email}</td>

                    <td>
                      <select
                        className="form-select form-select-sm"
                        value={account.role}
                        disabled={busy || account.id === user?.id}
                        onChange={event =>
                          changeRole(account, event.target.value)
                        }
                      >
                        {!['Participant', 'Organiser', 'SuperAdmin'].includes(account.role) && (
                          <option value={account.role}>{account.role}</option>
                        )}
                        <option value="Participant">Participant</option>
                        <option value="Organiser">Organiser</option>
                        <option value="SuperAdmin">SuperAdmin</option>
                      </select>
                    </td>

                    <td>
                      <span className={`badge ${
                        account.isActive
                          ? 'text-bg-success'
                          : 'text-bg-danger'
                      }`}>
                        {account.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>

                    <td>
                      <button
                        className={`btn btn-sm ${
                          account.isActive
                            ? 'btn-outline-danger'
                            : 'btn-outline-success'
                        }`}
                        disabled={busy || account.id === user?.id}
                        onClick={() => toggleStatus(account)}
                      >
                        {account.isActive ? 'Deactivate' : 'Activate'}
                      </button>
                    </td>

                  </tr>
                ))}

                {filteredUsers.length === 0 && (
                  <tr>
                    <td colSpan={5} className="text-center py-4">
                      {error ? 'Unable to load users.' : 'No users found.'}
                    </td>
                  </tr>
                )}
              </tbody>

            </table>

          </div>
        </div>
      )}

    </div>
  )
}