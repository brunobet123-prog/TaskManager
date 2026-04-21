import { httpClient } from './httpClient'

export const taskService = {
  async list({ status, text, page, pageSize } = {}) {
    const params = {}

    if (status) params.status = status
    if (text) params.text = text
    if (page) params.page = page
    if (pageSize) params.pageSize = pageSize

    const response = await httpClient.get('/api/tasks', { params })
    return response.data
  },

  async getById(id) {
    if (!id) throw new Error('Id é obrigatório.')

    const response = await httpClient.get(`/api/tasks/${id}`)
    return response.data
  },

  async create({ title, description }) {
    const payload = {
      title: title?.trim(),
      description: description?.trim() || null,
    }

    const response = await httpClient.post('/api/tasks', payload)
    return response.data
  },

  async update(id, { title, description, status }) {
    if (!id) throw new Error('Id é obrigatório.')

    const payload = {
      title: title?.trim(),
      description: description?.trim() || null,
      status,
    }

    const response = await httpClient.put(`/api/tasks/${id}`, payload)
    return response.data
  },

  async remove(id) {
    if (!id) throw new Error('Id é obrigatório.')

    const response = await httpClient.delete(`/api/tasks/${id}`)
    return response.data
  },
}
