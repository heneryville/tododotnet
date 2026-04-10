import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { QueryClient, QueryClientProvider, QueryCache, MutationCache } from '@tanstack/react-query'
import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import App from './App'
import './bootstrap.min.css'
import 'bootstrap-icons/font/bootstrap-icons.css'
import './index.css'

// createBrowserRouter gives us an imperative router.navigate usable outside React components,
// which lets the cache error handlers redirect without needing a hook.
const router = createBrowserRouter([{ path: '*', element: <App /> }])

const queryClient = new QueryClient({
  // QueryCache.onError fires for every failed query — acts as global middleware.
  // Skip the ['me'] query: a 401 there just means "not logged in" and is handled
  // by ProtectedRoute, so redirecting would cause an infinite loop.
  queryCache: new QueryCache({
    onError: (error, query) => {
      if ((error.status === 401 || error.status === 403) && query.queryKey[0] !== 'me') {
        queryClient.clear()
        router.navigate('/', { replace: true })
      }
    },
  }),
  // MutationCache.onError fires for every failed mutation.
  mutationCache: new MutationCache({
    onError: (error) => {
      if (error.status === 401 || error.status === 403) {
        queryClient.clear()
        router.navigate('/', { replace: true })
      }
    },
  }),
  defaultOptions: {
    queries: { retry: false, staleTime: 30_000 },
  },
})

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={router} />
    </QueryClientProvider>
  </StrictMode>
)
