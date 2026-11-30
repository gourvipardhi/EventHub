import api from './api'

const categoryService = {
  async getCategories() {
    const response = await api.get('/Categories')

    const data = response.data

    if (Array.isArray(data)) {
      return data
    }

    if (Array.isArray(data?.value)) {
      return data.value
    }

    throw new Error('Invalid categories response.')
  },
}

export default categoryService