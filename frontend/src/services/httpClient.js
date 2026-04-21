import axios from 'axios'

const baseURL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7042'

export const httpClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
})

function getApiErrorMessage(error) {
  const data = error?.response?.data
  if (!data) return null

  if (typeof data === 'string') return data

  const title = typeof data?.title === 'string' ? data.title : null
  const errors = data?.errors

  if (errors && typeof errors === 'object') {
    const fields = Object.keys(errors)
    for (const field of fields) {
      const messages = errors?.[field]
      const first = Array.isArray(messages) ? messages[0] : null
      if (first) return first
    }
  }

  return title
}

httpClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const message = getApiErrorMessage(error)
    if (message) error.userMessage = message
    return Promise.reject(error)
  }
)
