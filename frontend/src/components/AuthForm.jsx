import { useState } from 'react'
import { useAuth } from '../hooks/useAuth'

export default function AuthForm({ mode }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const { loginMutation, registerMutation } = useAuth()

  const mutation = mode === 'register' ? registerMutation : loginMutation
  const error = mutation.error

  function handleSubmit(e) {
    e.preventDefault()
    mutation.mutate({ email, password })
  }

  return (
    <form onSubmit={handleSubmit}>
      <h2>{mode === 'register' ? 'Create account' : 'Sign in'}</h2>

      {error && (
        <div role="alert" className="alert alert-danger">
          {error.message}
          {error.details?.length > 0 && (
            <ul className="mb-0 mt-2">
              {error.details.map((d, i) => <li key={i}>{d}</li>)}
            </ul>
          )}
        </div>
      )}

      <div className="mb-3">
        <label htmlFor="email" className="form-label">Email</label>
        <input
          id="email"
          type="email"
          className="form-control"
          value={email}
          onChange={e => setEmail(e.target.value)}
          required
          autoComplete="email"
        />
      </div>

      <div className="mb-3">
        <label htmlFor="password" className="form-label">Password</label>
        <input
          id="password"
          type="password"
          className="form-control"
          value={password}
          onChange={e => setPassword(e.target.value)}
          required
          autoComplete={mode === 'register' ? 'new-password' : 'current-password'}
        />
      </div>

      <button type="submit" className="btn btn-primary" disabled={mutation.isPending}>
        {mutation.isPending
          ? (mode === 'register' ? 'Creating account…' : 'Signing in…')
          : (mode === 'register' ? 'Create account' : 'Sign in')}
      </button>
    </form>
  )
}
