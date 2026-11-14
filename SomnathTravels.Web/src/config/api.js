export const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5174';
export const API_BASE = `${API_BASE_URL.replace(/\/$/, '')}/api`;
