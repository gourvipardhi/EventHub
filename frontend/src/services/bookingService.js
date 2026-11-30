import api from './api'

const bookingService = {
  async createBooking(eventId) {
    const response = await api.post('/Bookings', {
      eventId: Number(eventId),
    })
    return response.data
  },

  async getBookingById(id) {
    const response = await api.get(`/Bookings/${id}`)
    return response.data
  },

  async getMyBookings() {
    const response = await api.get('/Bookings/my-bookings')
    return response.data
  },

  async cancelBooking(id, reason) {
    const response = await api.patch(
      `/Bookings/${id}/cancel`,
      { cancellationReason: reason }
    )
    return response.data
  },
}

export default bookingService