const API_BASE_URL = 'http://localhost:5104/api';

async function request(endpoint, options = {}) {
  const url = `${API_BASE_URL}${endpoint}`;
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers,
  };

  const response = await fetch(url, { ...options, headers });
  
  if (!response.ok) {
    const errorText = await response.text();
    throw new Error(errorText || `HTTP error! status: ${response.status}`);
  }

  // Response has no content for PUT/DELETE requests (204)
  if (response.status === 204) {
    return null;
  }

  return response.json();
}

export const api = {
  // Espacios de Trabajo (Workspaces)
  workspaces: {
    getAll: () => request('/workspaces'),
    getById: (id) => request(`/workspaces/${id}`),
    create: (data) => request('/workspaces', { method: 'POST', body: JSON.stringify(data) }),
    update: (id, data) => request(`/workspaces/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id) => request(`/workspaces/${id}`, { method: 'DELETE' }),
  },

  // Proyectos / Microservicios (Projects)
  projects: {
    getAll: () => request('/projects'),
    getById: (id) => request(`/projects/${id}`),
    create: (data) => request('/projects', { method: 'POST', body: JSON.stringify(data) }),
    update: (id, data) => request(`/projects/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id) => request(`/projects/${id}`, { method: 'DELETE' }),
  },

  // Desarrolladores (Developers)
  developers: {
    getAll: () => request('/developers'),
    getById: (id) => request(`/developers/${id}`),
    create: (data) => request('/developers', { method: 'POST', body: JSON.stringify(data) }),
    update: (id, data) => request(`/developers/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id) => request(`/developers/${id}`, { method: 'DELETE' }),
  },

  // Analistas Funcionales (Analysts)
  analysts: {
    getAll: () => request('/analysts'),
    getById: (id) => request(`/analysts/${id}`),
    create: (data) => request('/analysts', { method: 'POST', body: JSON.stringify(data) }),
    update: (id, data) => request(`/analysts/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id) => request(`/analysts/${id}`, { method: 'DELETE' }),
  },

  // Tickets / Requerimientos (Tickets)
  tickets: {
    getAll: () => request('/tickets'),
    getById: (id) => request(`/tickets/${id}`),
    create: (data) => request('/tickets', { method: 'POST', body: JSON.stringify(data) }),
    update: (id, data) => request(`/tickets/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    delete: (id) => request(`/tickets/${id}`, { method: 'DELETE' }),
  }
};
