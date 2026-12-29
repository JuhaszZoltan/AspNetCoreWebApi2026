// A hozzáférési token csak a memóriában van, a frissítő token a sütiben.
let accessToken = null;
let refreshing = null;

async function login(userName, password) {
  const response = await fetch(`${API_BASE}/api/auth/login`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ userName, password })
  });
  const data = await response.json();
  if (!response.ok) {
    throw new Error(data.detail ?? data.title);
  }
  accessToken = data.token;
}

// Öt egyszerre lejárt kérés is csak egy frissítést indít,
// a zár miatt két lap is egymás után.
function refresh() {
  refreshing ??= navigator.locks
    .request("refresh", async () => {
      const response = await fetch(`${API_BASE}/api/auth/refresh`, {
        method: "POST",
        credentials: "include"
      });
      accessToken = response.ok ? (await response.json()).token : null;
      return response.ok;
    })
    .finally(() => { refreshing = null; });
  return refreshing;
}

// A fetch helyett ezt hívd: lejárt tokennél frissít, és újra elküldi.
async function api(path, options = {}) {
  const send = () => fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      ...options.headers,
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {})
    }
  });
  const response = await send();
  if (response.status === 401 && await refresh()) {
    return await send();
  }
  return response;
}

async function logout() {
  accessToken = null;
  await fetch(`${API_BASE}/api/auth/logout`, {
    method: "POST",
    credentials: "include"
  });
}
