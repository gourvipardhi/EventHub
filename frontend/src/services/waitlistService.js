import api from './api'

const waitlistService = {
  async getMyWaitlist() {
    const response = await api.get('/Waitlist/my-waitlist')
    return response.data
  },

  async cancelWaitlist(id) {
    const response = await api.patch(
      `/Waitlist/${id}/cancel`
    )

    return response.data
  },
}

export default waitlistService