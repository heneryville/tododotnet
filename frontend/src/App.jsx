import { Routes, Route, Navigate } from 'react-router-dom'
import { useAuth } from './hooks/useAuth'
import AuthForm from './components/AuthForm'
import TodoList from './components/TodoList'

function ProtectedRoute({ children }) {
  const { user, isAuthLoading } = useAuth()

  if (isAuthLoading) return <p>Protected Route Loading…</p>
  if (!user) return <Navigate to="/" replace />
  return children
}

function HomePage() {
  const { user, isAuthLoading } = useAuth()

  if (isAuthLoading) return <p>HomePage Loading…</p>
  if (user) return <Navigate to="/todos" replace />

  return (
    <>
      <AuthForm mode="login" />
      <p><a href="/register">Don't have an account? Register</a></p>
    </>
  )
}

function RegisterPage() {
  const { user, isAuthLoading } = useAuth()
  if (isAuthLoading) return <p>Loading…</p>
  if (user) return <Navigate to="/todos" replace />

  return (
    <>
      <AuthForm mode="register" />
      <p><a href="/">Already have an account? Sign in</a></p>
    </>
  )
}

function TodosPage() {

  return ( <TodoList />)
}

export default function App() {

  const { user, logoutMutation } = useAuth()

  return (


    <main>
      <nav class="navbar navbar-expand-lg navbar-light bg-light mb-4">
        <h1 class="navbar-brand">Todos.Net</h1>
        {user && (
          <div>
            <span class="username">{user?.email}</span>
            <button
              onClick={() => logoutMutation.mutate()}
              disabled={logoutMutation.isPending}
            >
              {logoutMutation.isPending ? 'Signing out…' : 'Sign out'}
            </button>
          </div>
        )}
      </nav>
    <div className="container">
    <Routes>
      <Route path="/" element={<HomePage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route
        path="/todos"
        element={
          <ProtectedRoute>
            <TodosPage />
          </ProtectedRoute>
        }
      />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
    </div>
    </main>


    
  )
}
