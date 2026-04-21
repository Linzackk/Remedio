import axios, { AxiosInstance, AxiosError } from 'axios'
import { ApiError } from '@/types'

const BASE_URL = import.meta.env.VITE_API_URL ?? 'https://localhost:53790'

export const api: AxiosInstance = axios.create({
  baseURL: BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  timeout: 15000,
})

// ─── Request interceptor: inject JWT ────────────────────────────────────────
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('remedio:token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// ─── Response interceptor: normalize errors ──────────────────────────────────
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('remedio:token')
      localStorage.removeItem('remedio:user')
      window.location.href = '/login'
    }

    const apiError: ApiError = {
      message:
        (error.response?.data as Record<string, string>)?.message ??
        'Erro inesperado. Tente novamente.',
      statusCode: error.response?.status ?? 500,
    }

    return Promise.reject(apiError)
  }
)

export default api
