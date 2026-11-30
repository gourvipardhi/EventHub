import api from './api'

const eventService = {
  async getEvents(filters = {}) {
    const response = await api.get('/Events', {
      params: filters,
    })

    const data = response.data

    if (Array.isArray(data)) {
      return data
    }

    if (Array.isArray(data?.value)) {
      return data.value
    }

    throw new Error('Invalid events response.')
  },

  async getEventById(id) {
    const response = await api.get(`/Events/${id}`)

    return response.data
  },
}

export default eventService