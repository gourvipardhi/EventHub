import api from './api'

const notificationService = {
  async getNotifications() {
    const response = await api.get('/Notifications')
    return response.data
  },

  async getUnreadCount() {
    const response = await api.get(
      '/Notifications/unread-count'
    )
    return response.data.unreadCount
  },

  async markAsRead(id) {
    const response = await api.patch(
      `/Notifications/${id}/read`
    )
    return response.data
  },

  async markAllAsRead() {
    const response = await api.patch(
      '/Notifications/read-all'
    )
    return response.data
  },
}

export default notificationService