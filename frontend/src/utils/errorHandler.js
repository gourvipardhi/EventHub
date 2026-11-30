export function getErrorMessage(error) {
  const data = error?.response?.data

  if (data?.errors) {
    const messages = Object.values(data.errors).flat()

    if (messages.length > 0) {
      return messages.join(' ')
    }
  }

  if (typeof data === 'string' && data.trim()) {
    return data
  }

  if (data?.message) {
    return data.message
  }

  if (error?.response?.status === 401) {
    return 'Invalid credentials or session expired.'
  }

  if (error?.response?.status === 403) {
    return 'You do not have permission to perform this action.'
  }

  if (data?.title) {
    return data.title
  }

  if (error?.code === 'ERR_NETWORK') {
    return 'Unable to connect to the server.'
  }

  return 'Something went wrong. Please try again.'
}