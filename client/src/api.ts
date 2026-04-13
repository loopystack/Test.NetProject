const storageKey = 'products_jwt'

export function getToken(): string | null {
  return sessionStorage.getItem(storageKey)
}

export function setToken(token: string | null): void {
  if (token) sessionStorage.setItem(storageKey, token)
  else sessionStorage.removeItem(storageKey)
}

function apiBase(): string {
  return import.meta.env.VITE_API_BASE ?? ''
}

async function parseJson<T>(res: Response): Promise<T> {
  const text = await res.text()
  if (!text) return undefined as T
  return JSON.parse(text) as T
}

export async function fetchHealth(): Promise<{ status: string }> {
  const res = await fetch(`${apiBase()}/health`)
  if (!res.ok) throw new Error(`Health failed: ${res.status}`)
  return parseJson(res)
}

export async function login(username: string, password: string): Promise<{ token: string }> {
  const res = await fetch(`${apiBase()}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password }),
  })
  if (!res.ok) {
    const msg = await res.text()
    throw new Error(msg || `Login failed: ${res.status}`)
  }
  return parseJson(res)
}

export type Product = {
  id: string
  name: string
  color: string
  price: number
  createdAtUtc: string
}

export async function fetchProducts(color?: string): Promise<Product[]> {
  const token = getToken()
  const q = color?.trim() ? `?color=${encodeURIComponent(color.trim())}` : ''
  const res = await fetch(`${apiBase()}/api/products${q}`, {
    headers: token ? { Authorization: `Bearer ${token}` } : undefined,
  })
  if (!res.ok) throw new Error(`Products failed: ${res.status}`)
  return parseJson<Product[]>(res)
}

export async function createProduct(body: {
  name: string
  color: string
  price: number
}): Promise<Product> {
  const token = getToken()
  const res = await fetch(`${apiBase()}/api/products`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: JSON.stringify(body),
  })
  if (!res.ok) {
    const msg = await res.text()
    throw new Error(msg || `Create failed: ${res.status}`)
  }
  return parseJson<Product>(res)
}
