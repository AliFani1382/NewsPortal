import axios from "axios";

export const BASE_URL =
  import.meta.env.VITE_API_BASE_URL || "https://localhost:7285/api";

export const TOKEN_KEY = "np_token";
export const REFRESH_TOKEN_KEY = "np_refresh_token";
const USER_KEY = "np_user";
const SESSION_EXPIRED_EVENT = "np-auth-expired";

export const apiClient = axios.create({
  baseURL: BASE_URL,
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  // Remember which token this request used, so a 401 can be told apart from
  // "another tab already refreshed the session".
  config.__sentToken = token || null;
  return config;
});

function clearAuthStorage() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(REFRESH_TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

function expireSession() {
  clearAuthStorage();
  window.dispatchEvent(new Event(SESSION_EXPIRED_EVENT));
}

async function requestNewTokens(failedToken) {
  // Another tab (or an earlier request) may already have rotated the tokens.
  const currentToken = localStorage.getItem(TOKEN_KEY);
  if (currentToken && currentToken !== failedToken) {
    return currentToken;
  }

  const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
  if (!refreshToken) {
    throw Object.assign(new Error("no refresh token"), {
      response: { status: 401 },
    });
  }

  // A plain axios call: this request must not go through the interceptors.
  const res = await axios.post(`${BASE_URL}/auth/refresh`, { refreshToken });
  const { token, refreshToken: newRefreshToken } = res.data.data;

  localStorage.setItem(TOKEN_KEY, token);
  localStorage.setItem(REFRESH_TOKEN_KEY, newRefreshToken);

  return token;
}

// The backend revokes a refresh token as soon as it is used. Two refreshes with
// the same token (parallel tabs) would log everybody out, so they run one after
// another (Web Locks) and the second one reuses the result of the first.
function withRefreshLock(task) {
  if (typeof navigator !== "undefined" && navigator.locks?.request) {
    return navigator.locks.request("np-refresh-token", task);
  }
  return task();
}

let refreshPromise = null;

function refreshAccessToken(failedToken) {
  if (!refreshPromise) {
    refreshPromise = withRefreshLock(() => requestNewTokens(failedToken)).finally(
      () => {
        refreshPromise = null;
      },
    );
  }
  return refreshPromise;
}

function isSessionRejected(error) {
  const status = error?.response?.status;
  return status === 400 || status === 401 || status === 403;
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;
    const status = error.response?.status;
    const isAuthRoute = originalRequest?.url?.includes("/auth/");

    // 401 from /auth/* (for example a wrong password) is not an expired session.
    if (status !== 401 || !originalRequest || isAuthRoute) {
      return Promise.reject(error);
    }

    // An anonymous request that was rejected: nothing to refresh or clear.
    if (!originalRequest.__sentToken) {
      return Promise.reject(error);
    }

    // The retried request was rejected as well (for example the account was
    // deactivated): the session is really over.
    if (originalRequest._retry) {
      expireSession();
      return Promise.reject(error);
    }

    originalRequest._retry = true;

    try {
      const newToken = await refreshAccessToken(originalRequest.__sentToken);
      originalRequest.headers.Authorization = `Bearer ${newToken}`;
      return apiClient(originalRequest);
    } catch (refreshError) {
      // Network problems or a 5xx during refresh must not log the user out.
      if (isSessionRejected(refreshError)) {
        expireSession();
      }
      return Promise.reject(error);
    }
  },
);

const STATUS_FALLBACK_MESSAGES = {
  400: "درخواست نامعتبر است.",
  401: "برای انجام این عملیات باید وارد حساب کاربری خود شوید.",
  403: "شما اجازه دسترسی به این بخش را ندارید.",
  404: "مورد درخواستی پیدا نشد.",
  409: "این عملیات با وضعیت فعلی داده‌ها در تعارض است.",
  429: "تعداد درخواست‌ها بیش از حد مجاز است؛ لطفاً کمی بعد دوباره تلاش کنید.",
  500: "خطای داخلی سرور رخ داد. لطفاً بعداً دوباره تلاش کنید.",
};

export function extractErrorMessage(error) {
  const apiResponse = error?.response?.data;

  if (apiResponse?.errors?.length) {
    return apiResponse.errors.join(" ");
  }
  if (apiResponse?.message) {
    return apiResponse.message;
  }

  const status = error?.response?.status;
  if (status && STATUS_FALLBACK_MESSAGES[status]) {
    return STATUS_FALLBACK_MESSAGES[status];
  }

  return "خطا در ارتباط با سرور. لطفاً دوباره تلاش کنید.";
}
