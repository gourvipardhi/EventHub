import api from './api'

const authService = {
  async register(userData) {
    const response = await api.post('/Auth/register', userData)
    return response.data
  },

  async login(credentials) {
    const response = await api.post('/Auth/login', credentials)
    return response.data
  },

  async getProfile(token) {
    const response = await api.get('/Auth/profile', {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    })

    return response.data
  },

  async updateProfile(profileData, token) {
    const response = await api.put('/Auth/profile', profileData, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    })

    return response.data
  },

  async changePassword(passwordData, token) {
    const response = await api.post(
      '/Auth/change-password',
      passwordData,
      {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      }
    )

    return response.data
  },

  async forgotPassword(email) {
    const response = await api.post('/Auth/forgot-password', {
      email,
    })

    return response.data
  },

  async resetPassword(resetData) {
    const response = await api.post(
      '/Auth/reset-password',
      resetData
    )

    return response.data
  },
}

export default authService