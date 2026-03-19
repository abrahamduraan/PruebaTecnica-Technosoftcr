import api from './api'

// PERSONAS

export const getPersonas = async (search = '', page = 1, pageSize = 10) => {
  const response = await api.get('/Personas', {
    params: { search, page, pageSize }
  })
  return response.data
}

export const getPersonaById = async (id) => {
  const response = await api.get(`/Personas/${id}`)
  return response.data
}

export const createPersona = async (data) => {
  const response = await api.post('/Personas', data)
  return response.data
}

export const updatePersona = async (id, data) => {
  const response = await api.put(`/Personas/${id}`, data)
  return response.data
}

export const changePersonaEstado = async (id, activo) => {
  const response = await api.patch(`/Personas/${id}/estado`, { activo })
  return response.data
}

// DIRECCIONES

export const addDireccionToPersona = async (personaId, data) => {
  const response = await api.post(`/Personas/${personaId}/direcciones`, data)
  return response.data
}

export const updateDireccion = async (direccionId, data) => {
  const response = await api.put(`/Direcciones/${direccionId}`, data)
  return response.data
}

export const deleteDireccion = async (direccionId) => {
  const response = await api.delete(`/Direcciones/${direccionId}`)
  return response.data
}