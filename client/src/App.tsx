import { useCallback, useEffect, useState } from 'react'
import {
  createProduct,
  fetchHealth,
  fetchProducts,
  getToken,
  login,
  setToken,
  type Product,
} from './api'
import './App.css'

export default function App() {
  const [healthOk, setHealthOk] = useState<boolean | null>(null)
  const [authUser, setAuthUser] = useState(() => (getToken() ? 'session' : ''))
  const [username, setUsername] = useState('demo')
  const [password, setPassword] = useState('demo')
  const [loginError, setLoginError] = useState<string | null>(null)

  const [colorFilter, setColorFilter] = useState('')
  const [products, setProducts] = useState<Product[]>([])
  const [loadError, setLoadError] = useState<string | null>(null)

  const [newName, setNewName] = useState('')
  const [newColor, setNewColor] = useState('')
  const [newPrice, setNewPrice] = useState('0')
  const [createMsg, setCreateMsg] = useState<string | null>(null)

  const refreshHealth = useCallback(async () => {
    try {
      await fetchHealth()
      setHealthOk(true)
    } catch {
      setHealthOk(false)
    }
  }, [])

  const refreshProducts = useCallback(async () => {
    if (!getToken()) {
      setProducts([])
      return
    }
    setLoadError(null)
    try {
      const list = await fetchProducts(colorFilter || undefined)
      setProducts(list)
    } catch (e) {
      setLoadError(e instanceof Error ? e.message : 'Failed to load products')
    }
  }, [colorFilter])

  useEffect(() => {
    void refreshHealth()
  }, [refreshHealth])

  useEffect(() => {
    void refreshProducts()
  }, [refreshProducts])

  async function handleLogin(e: React.FormEvent) {
    e.preventDefault()
    setLoginError(null)
    try {
      const res = await login(username, password)
      setToken(res.token)
      setAuthUser(username)
    } catch (e) {
      setLoginError(e instanceof Error ? e.message : 'Login failed')
    }
  }

  function handleLogout() {
    setToken(null)
    setAuthUser('')
    setProducts([])
  }

  async function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setCreateMsg(null)
    const price = Number(newPrice)
    if (!newName.trim() || !newColor.trim() || Number.isNaN(price) || price < 0) {
      setCreateMsg('Enter name, color, and a valid non-negative price.')
      return
    }
    try {
      await createProduct({ name: newName.trim(), color: newColor.trim(), price })
      setNewName('')
      setNewColor('')
      setNewPrice('0')
      setCreateMsg('Product created.')
      await refreshProducts()
    } catch (e) {
      setCreateMsg(e instanceof Error ? e.message : 'Create failed')
    }
  }

  return (
    <div className="app">
      <header className="top">
        <div>
          <h1>Products</h1>
          <p className="lede">React client for the Products API (JWT secured).</p>
        </div>
        <div
          className={`health ${healthOk === true ? 'ok' : healthOk === false ? 'bad' : ''}`}
          title="GET /health"
        >
          API: {healthOk === null ? '…' : healthOk ? 'healthy' : 'unreachable'}
        </div>
      </header>

      {!authUser ? (
        <section className="card">
          <h2>Sign in</h2>
          <p className="hint">Demo: any non-empty username and password receive a JWT.</p>
          <form className="form" onSubmit={handleLogin}>
            <label>
              Username
              <input
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                autoComplete="username"
              />
            </label>
            <label>
              Password
              <input
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                autoComplete="current-password"
              />
            </label>
            <button type="submit">Get token</button>
          </form>
          {loginError && <p className="error">{loginError}</p>}
        </section>
      ) : (
        <>
          <div className="toolbar">
            <span className="signed-in">Signed in</span>
            <button type="button" className="ghost" onClick={handleLogout}>
              Sign out
            </button>
          </div>

          <section className="card">
            <h2>Create product</h2>
            <form className="form grid" onSubmit={handleCreate}>
              <label>
                Name
                <input value={newName} onChange={(e) => setNewName(e.target.value)} />
              </label>
              <label>
                Color
                <input value={newColor} onChange={(e) => setNewColor(e.target.value)} />
              </label>
              <label>
                Price
                <input
                  type="number"
                  min={0}
                  step="0.01"
                  value={newPrice}
                  onChange={(e) => setNewPrice(e.target.value)}
                />
              </label>
              <button type="submit">Create</button>
            </form>
            {createMsg && <p className={createMsg.startsWith('Product') ? 'okmsg' : 'error'}>{createMsg}</p>}
          </section>

          <section className="card">
            <div className="row">
              <h2>Catalog</h2>
              <label className="inline">
                Color filter
                <input
                  placeholder="e.g. Green"
                  value={colorFilter}
                  onChange={(e) => setColorFilter(e.target.value)}
                />
              </label>
            </div>
            {loadError && <p className="error">{loadError}</p>}
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Color</th>
                    <th>Price</th>
                    <th>Created (UTC)</th>
                  </tr>
                </thead>
                <tbody>
                  {products.length === 0 ? (
                    <tr>
                      <td colSpan={4} className="empty">
                        No products yet, or none match the filter.
                      </td>
                    </tr>
                  ) : (
                    products.map((p) => (
                      <tr key={p.id}>
                        <td>{p.name}</td>
                        <td>{p.color}</td>
                        <td>{p.price.toFixed(2)}</td>
                        <td>{new Date(p.createdAtUtc).toISOString()}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}
    </div>
  )
}
