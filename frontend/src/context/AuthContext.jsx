import { createContext, useCallback, useEffect, useState } from "react";
import * as authApi from "../api/authApi";
import * as profileApi from "../api/profileApi";
import { TOKEN_KEY, REFRESH_TOKEN_KEY } from "../api/client";

export const AuthContext = createContext(null);

const USER_KEY = "np_user";

function readStoredUser(raw) {
  if (!raw) return null;
  try {
    return JSON.parse(raw);
  } catch {
    // A corrupted value must never break the whole application.
    return null;
  }
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() =>
    readStoredUser(localStorage.getItem(USER_KEY)),
  );
  const [isAuthLoading, setIsAuthLoading] = useState(true);

  const persistUser = useCallback((profile) => {
    setUser(profile);
    if (profile) {
      localStorage.setItem(USER_KEY, JSON.stringify(profile));
    } else {
      localStorage.removeItem(USER_KEY);
    }
  }, []);

  const clearSession = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    persistUser(null);
  }, [persistUser]);

  const refreshProfile = useCallback(async () => {
    const token = localStorage.getItem(TOKEN_KEY);
    if (!token) {
      persistUser(null);
      setIsAuthLoading(false);
      return;
    }

    try {
      const response = await profileApi.getMyProfile();
      if (response.isSuccess) {
        persistUser(response.data);
      } else {
        clearSession();
      }
    } catch (err) {
      // Only a rejected session ends the login. A network problem or a 5xx
      // keeps the cached user; the next load tries again.
      if (err?.response?.status === 401) {
        clearSession();
      }
    } finally {
      setIsAuthLoading(false);
    }
  }, [clearSession, persistUser]);

  useEffect(() => {
    refreshProfile();

    const handleAuthExpired = () => {
      clearSession();
    };

    // Keeps all tabs in sync (login/logout/profile changes in another tab).
    const handleStorage = (event) => {
      if (event.key === null || event.key === USER_KEY) {
        setUser(readStoredUser(event.newValue));
      }
    };

    window.addEventListener("np-auth-expired", handleAuthExpired);
    window.addEventListener("storage", handleStorage);
    return () => {
      window.removeEventListener("np-auth-expired", handleAuthExpired);
      window.removeEventListener("storage", handleStorage);
    };
  }, [clearSession, refreshProfile]);

  const login = useCallback(
    async (usernameOrEmail, password) => {
      const response = await authApi.login({ usernameOrEmail, password });
      if (!response.isSuccess) {
        throw new Error(response.message || "ورود ناموفق بود.");
      }

      localStorage.setItem(TOKEN_KEY, response.data.token);
      localStorage.setItem(REFRESH_TOKEN_KEY, response.data.refreshToken);

      const profileResponse = await profileApi.getMyProfile();
      if (profileResponse.isSuccess) {
        persistUser(profileResponse.data);
      } else {
        clearSession();
        throw new Error(
          profileResponse.message || "دریافت پروفایل پس از ورود ناموفق بود.",
        );
      }

      return response.data;
    },
    [clearSession, persistUser],
  );

  const register = useCallback(async (fullName, username, email, password) => {
    const response = await authApi.register({
      fullName,
      username,
      email,
      password,
    });
    if (!response.isSuccess) {
      throw new Error(response.message || "ثبت‌نام ناموفق بود.");
    }
    return response.data;
  }, []);

  const logout = useCallback(() => {
    const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
    if (refreshToken) {
      authApi.logout(refreshToken).catch(() => {});
    }
    clearSession();
  }, [clearSession]);

  const value = {
    user,
    isAuthenticated: !!user,
    isAuthLoading,
    login,
    register,
    logout,
    refreshProfile,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
