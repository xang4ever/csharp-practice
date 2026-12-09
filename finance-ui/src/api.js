const API_BASE = import.meta.env.VITE_API_BASE ?? '';
function extractMessage(data, status) {
  if (data?.detail) {
    return data.detail;
  }

  if (data?.errors) {
    return Object.values(data.errors).flat().join(' ');
  }

  if (data?.title) {
    return data.title;
  }

  return `Ошибка ${status}`;
}

async function request(path, options = {}) {
  let response;

  try {
    response = await fetch(`${API_BASE}${path}`, {
      headers: { 'Content-Type': 'application/json' },
      ...options,
    });
  } catch {
    throw new Error('Не удалось связаться с сервером. Проверьте, что backend запущен.');
  }

  if (response.status === 204) {
    return null;
  }

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    throw new Error(extractMessage(data, response.status));
  }

  return data;
}

function toQuery(params = {}) {
  const query = new URLSearchParams();

  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      query.append(key, value);
    }
  }

  const text = query.toString();

  return text ? `?${text}` : '';
}

function resource(basePath) {
  return {
    getAll: (params) => request(`${basePath}${toQuery(params)}`),
    create: (body) => request(basePath, { method: 'POST', body: JSON.stringify(body) }),
    update: (id, body) => request(`${basePath}/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
    remove: (id) => request(`${basePath}/${id}`, { method: 'DELETE' }),
  };
}

export const categoriesApi = resource('/api/categories');
export const expenseItemsApi = resource('/api/expense-items');

export const transactionsApi = {
  ...resource('/api/transactions'),
  getDaySummary: (date) => request(`/api/transactions/day-summary${toQuery({ date })}`),
};