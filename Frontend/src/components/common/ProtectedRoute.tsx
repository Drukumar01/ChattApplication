import React, { useEffect } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuthStore } from '../../context/authStore';
import { signalrService } from '../../services/signalrService';

interface ProtectedRouteProps {
  children: React.ReactNode;
}

const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children }) => {

  const {
    initialize,
    isAuthenticated,
    isInitialized
  } = useAuthStore();

  const location = useLocation();

  useEffect(() => {
    initialize();
  }, []);

  useEffect(() => {

    if (!isAuthenticated)
      return;

    signalrService.connect();

    return () => {
      signalrService.disconnect();
    };

  }, [isAuthenticated]);

  if (!isInitialized) {
    return <div>Loading...</div>;
  }

  if (!isAuthenticated) {
    return (
      <Navigate
        to="/login"
        replace
        state={{ from: location }}
      />
    );
  }

  return <>{children}</>;
};

export default ProtectedRoute;