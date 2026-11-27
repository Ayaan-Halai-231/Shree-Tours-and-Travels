const DEFAULT_PROD_API_URL = 'https://shreetoursapi.somee.com';
const DEFAULT_DEV_API_URL = 'http://localhost:5174';

const envApiUrl = import.meta.env.VITE_API_URL?.trim();
const isLocalhostUrl = (url) => /^https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?(\/|$)/i.test(url);

// Prevent localhost API URLs from being baked into production builds (e.g. Vercel)
export const API_BASE_URL =
  envApiUrl && !(import.meta.env.PROD && isLocalhostUrl(envApiUrl))
    ? envApiUrl
    : import.meta.env.PROD
      ? DEFAULT_PROD_API_URL
      : DEFAULT_DEV_API_URL;

export const API_BASE = `${API_BASE_URL.replace(/\/$/, '')}/api`;
