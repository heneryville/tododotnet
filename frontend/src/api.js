const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5220/api'

async function request(method, path, body, extraHeaders = {}) {
  const headers = { ...extraHeaders }
  if (body) headers['Content-Type'] = 'application/json'

  const res = await fetch(`${BASE_URL}${path}`, {
    method,
    credentials: 'include',
    headers,
    body: body ? JSON.stringify(body) : undefined,
  })

  if (res.status === 204) return null

  const data = await res.json().catch(() => ({ error: 'Request failed' }))

  if (!res.ok) {
    const err = new Error(data.error ?? 'Request failed')
    err.status = res.status
    err.details = data.details ?? []
    throw err
  }

  return data
}

export const authApi = {
  register: (data) => request('POST', '/auth/register', data),
  login: (data) => request('POST', '/auth/login', data),
  logout: () => request('POST', '/auth/logout'),
  me: () => request('GET', '/auth/me'),
}

export const todosApi = {
  getAll: () => request('GET', '/todos/'),
  create: (data) => request('POST', '/todos/', data),
  update: (id, data, updatedAt) => {
    const headers = updatedAt
      ? { 'If-Unmodified-Since': new Date(updatedAt).toUTCString() }
      : {}
    return request('PATCH', `/todos/${id}`, data, headers)
  },
  remove: (id, updatedAt) => {
    const headers = updatedAt
      ? { 'If-Unmodified-Since': new Date(updatedAt).toUTCString() }
      : {}
    return request('DELETE', `/todos/${id}`, undefined, headers)
  },
}
