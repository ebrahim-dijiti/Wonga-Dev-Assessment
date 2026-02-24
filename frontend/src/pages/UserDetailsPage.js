import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { getUserDetails } from '../services/api';

/**
 * User details page.
 *
 * Fetches the authenticated user's profile from the API and
 * displays their first name, last name, and email.
 * This page is wrapped by <ProtectedRoute> and is therefore
 * only reachable when the user holds a valid JWT token.
 */
function UserDetailsPage() {
  const { logout } = useAuth();
  const navigate = useNavigate();

  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;

    async function fetchProfile() {
      try {
        const data = await getUserDetails();
        if (!cancelled) {
          setUser(data);
        }
      } catch (err) {
        if (!cancelled) {
          setError(err.message || 'Failed to load profile.');
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    fetchProfile();

    return () => {
      cancelled = true;
    };
  }, []);

  function handleLogout() {
    logout();
    navigate('/login');
  }

  if (loading) {
    return (
      <div className="card">
        <h1>Profile</h1>
        <p style={{ textAlign: 'center', color: '#64748b' }}>Loading...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="card">
        <h1>Profile</h1>
        <div className="error-message">{error}</div>
        <button className="btn btn-danger" onClick={handleLogout}>
          Sign Out
        </button>
      </div>
    );
  }

  return (
    <div className="card">
      <h1>Profile</h1>

      <div className="profile-field">
        <div className="label">First Name</div>
        <div className="value">{user.firstName}</div>
      </div>

      <div className="profile-field">
        <div className="label">Last Name</div>
        <div className="value">{user.lastName}</div>
      </div>

      <div className="profile-field">
        <div className="label">Email</div>
        <div className="value">{user.email}</div>
      </div>

      <button className="btn btn-danger" onClick={handleLogout}>
        Sign Out
      </button>
    </div>
  );
}

export default UserDetailsPage;
