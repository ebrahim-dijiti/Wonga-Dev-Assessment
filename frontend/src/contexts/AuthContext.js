import React, { createContext, useContext, useState, useCallback } from 'react';

/**
 * Authentication context.
 *
 * Provides the current authentication state and helper functions
 * (login / logout) to any component in the tree.
 *
 * The JWT token is persisted in localStorage so sessions survive
 * page reloads.
 */
const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => localStorage.getItem('token'));

  /** Store the token and update state. */
  const login = useCallback((jwt) => {
    localStorage.setItem('token', jwt);
    setToken(jwt);
  }, []);

  /** Clear the token and update state. */
  const logout = useCallback(() => {
    localStorage.removeItem('token');
    setToken(null);
  }, []);

  const isAuthenticated = Boolean(token);

  return (
    <AuthContext.Provider value={{ token, isAuthenticated, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

/**
 * Hook for consuming authentication state.
 * Must be used inside an <AuthProvider>.
 */
export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
