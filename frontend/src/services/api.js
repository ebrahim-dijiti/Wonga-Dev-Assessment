const BASE_URL = process.env.REACT_APP_API_URL || '/api';

function getHeaders() {
  const headers = { 'Content-Type': 'application/json' };
  const token = localStorage.getItem('token');
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }
  return headers;
}

async function request(method, path, body) {
  const options = {
    method,
    headers: getHeaders(),
  };

  if (body) {
    options.body = JSON.stringify(body);
  }

  const response = await fetch(`${BASE_URL}${path}`, options);

  // 204 = no content
  if (response.status === 204) {
    return null;
  }

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    const message =
      (data && data.message) ||
      `Request failed with status ${response.status}`;
    throw new Error(message);
  }

  return data;
}


export function registerUser(firstName, lastName, email, password) {
  return request('POST', '/auth/register', {
    firstName,
    lastName,
    email,
    password,
  });
}

export function loginUser(email, password) {
  return request('POST', '/auth/login', { email, password });
}

export function getUserDetails() {
  return request('GET', '/users/me');
}
