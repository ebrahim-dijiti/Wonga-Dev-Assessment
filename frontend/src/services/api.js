/**
 * Centralised API helper.
 *
 * All calls go through this module so the base URL, headers, and
 * authentication token are managed in one place.
 *
 * The base URL is read from the REACT_APP_API_URL environment variable
 * and falls back to "/api" (works when the frontend is served by a
 * reverse proxy that forwards /api to the backend).
 */

const BASE_URL = process.env.REACT_APP_API_URL || '/api';

/**
 * Returns standard headers, including the Authorization header when a
 * JWT token is present in localStorage.
 */
function getHeaders() {
  const headers = { 'Content-Type': 'application/json' };
  const token = localStorage.getItem('token');
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }
  return headers;
}

/**
 * Generic request wrapper. Throws an error object that always contains
 * a human-readable `message` property.
 */
async function request(method, path, body) {
  const options = {
    method,
    headers: getHeaders(),
  };

  if (body) {
    options.body = JSON.stringify(body);
  }

  const response = await fetch(`${BASE_URL}${path}`, options);

  // No-content responses (e.g. 204).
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

// ---- Public API ----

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
  return request('GET', '/auth/me');
}
