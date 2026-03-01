import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { getUserDetails } from '../services/api';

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

  function getInitials() {
    if (!user) return '';
    return (
      (user.firstName?.[0] || '') + (user.lastName?.[0] || '')
    ).toUpperCase();
  }

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p style={{ marginTop: '1rem' }}>Loading your profile...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="profile-layout">
        <div className="profile-card">
          <div className="profile-header">
            <h1>Profile</h1>
          </div>
          <div className="error-message">{error}</div>
          <button className="btn btn-danger" onClick={handleLogout}>
            Sign Out
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="profile-layout">
      <div className="profile-card">
        <div className="profile-header">
          <div className="profile-avatar">{getInitials()}</div>
          <h1>{user.firstName} {user.lastName}</h1>
          <p className="profile-email">{user.email}</p>
        </div>

        <div className="profile-details">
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

          <div className="profile-field">
            <div className="label">Member Since</div>
            <div className="value">
              {new Date(user.createdAt).toLocaleDateString('en-US', {
                year: 'numeric',
                month: 'long',
                day: 'numeric',
              })}
            </div>
          </div>
        </div>

        <button className="btn btn-outline" onClick={handleLogout}>
          Sign Out
        </button>
      </div>
    </div>
  );
}

export default UserDetailsPage;
