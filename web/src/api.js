const API_BASE = '/api'

export function getToken() {
  return localStorage.getItem('przemienniki_token')
}

export function setToken(token) {
  if (token) {
    localStorage.setItem('przemienniki_token', token)
  } else {
    localStorage.removeItem('przemienniki_token')
  }
}

export function getStoredUser() {
  const userJson = localStorage.getItem('przemienniki_user')
  return userJson ? JSON.parse(userJson) : null
}

export function setStoredUser(user) {
  if (user) {
    localStorage.setItem('przemienniki_user', JSON.stringify(user))
  } else {
    localStorage.removeItem('przemienniki_user')
  }
}

async function request(endpoint, options = {}) {
  const token = getToken()
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {})
  }

  if (token) {
    headers['Authorization'] = `Bearer ${token}`
  }

  const response = await fetch(`${API_BASE}${endpoint}`, {
    ...options,
    headers
  })

  if (response.status === 401) {
    setToken(null)
    setStoredUser(null)
    window.dispatchEvent(new Event('auth-expired'))
  }

  if (!response.ok) {
    let errorMsg = `Błąd ${response.status}`
    try {
      const errorData = await response.json()
      errorMsg = errorData.message || JSON.stringify(errorData)
    } catch {
      // ignore
    }
    throw new Error(errorMsg)
  }

  if (response.status === 204) {
    return null
  }

  return response.json()
}

export const api = {
  // Auth
  login: async (callsign, password) => {
    const data = await request('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ callsign, password })
    })
    setToken(data.token)
    setStoredUser(data)
    return data
  },
  getCurrentUser: () => request('/auth/me'),
  logout: () => {
    setToken(null)
    setStoredUser(null)
  },

  // Repeaters
  getRepeaters: (params = {}) => {
    const query = new URLSearchParams()
    Object.entries(params).forEach(([key, val]) => {
      if (val !== undefined && val !== null && val !== '') {
        query.append(key, val)
      }
    })
    const qs = query.toString()
    return request(`/repeaters${qs ? '?' + qs : ''}`)
  },
  getRepeater: (id) => request(`/repeaters/${id}`),
  createRepeater: (data) => request('/repeaters', {
    method: 'POST',
    body: JSON.stringify(data)
  }),
  updateRepeater: (id, data) => request(`/repeaters/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data)
  }),
  deleteRepeater: (id) => request(`/repeaters/${id}`, {
    method: 'DELETE'
  }),

  // Proposals
  getProposals: (status = '') => {
    const qs = status ? `?status=${encodeURIComponent(status)}` : ''
    return request(`/proposals${qs}`)
  },
  reviewProposal: (id, action, note = '') => request(`/proposals/${id}/review`, {
    method: 'POST',
    body: JSON.stringify({ action, note })
  }),

  // Users
  getUsers: () => request('/users'),
  updateUser: (id, data) => request(`/users/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data)
  }),
  deleteUser: (id) => request(`/users/${id}`, {
    method: 'DELETE'
  })
}
