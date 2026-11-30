import api from './api'

const managementService = {
  async getEvents(role) {
    const response = await api.get(
      role === 'SuperAdmin'
        ? '/Events/all'
        : '/Events/my-events'
    )
    return response.data
  },

  async createEvent(data) {
    const response = await api.post('/Events', data)
    return response.data
  },

  async updateEvent(id, data) {
    const response = await api.put(`/Events/${id}`, data)
    return response.data
  },

  async publishEvent(id) {
    const response = await api.patch(`/Events/${id}/publish`)
    return response.data
  },

  async cancelEvent(id, reason) {
    const response = await api.patch(
      `/Events/${id}/cancel`,
      { cancellationReason: reason }
    )
    return response.data
  },

  async getUsers() {
    const response = await api.get('/Users')
    return response.data
  },

  async assignRole(id, role) {
    const response = await api.patch(
      `/Users/${id}/role`,
      { userId: id, role }
    )
    return response.data
  },

  async toggleUserStatus(id) {
    const response = await api.patch(`/Users/${id}/status`)
    return response.data
  },

  async getReports() {
    const response = await api.get('/Reports/events')
    return response.data
  },

  async getParticipants(id) {
    const response = await api.get(
      `/Reports/events/${id}/participants`
    )
    return response.data
  },

  async getAttendance(id) {
    const response = await api.get(
      `/Attendance/events/${id}`
    )
    return response.data
  },

  async markAttendance(id) {
    const response = await api.patch(
      `/Attendance/bookings/${id}/mark`
    )
    return response.data
  },
}

export default managementService