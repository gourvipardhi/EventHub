import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api',

  headers: {
    'Content-Type': 'application/json',
  },

  timeout: 30000,
})

api.interceptors.request.use(
  (config) => {
    const token = sessionStorage.getItem('eventhub_token')

    if (token && !config.headers.Authorization) {
      config.headers.Authorization = `Bearer ${token}`
    }

    return config
  },

  (error) => {
    return Promise.reject(error)
  }
)

export default api