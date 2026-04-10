import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { todosApi } from '../api'

export function useTodos() {
  const queryClient = useQueryClient()

  const { data: todos = [], isLoading, isError, error } = useQuery({
    queryKey: ['todos'],
    queryFn: todosApi.getAll,
  })

  const createMutation = useMutation({
    mutationFn: todosApi.create,
    onSuccess: (newItem) => {
      queryClient.setQueryData(['todos'], (prev = []) => [...prev, newItem])
    },
  })

  const updateMutation = useMutation({
    mutationFn: ({ id, updatedAt, ...data }) => todosApi.update(id, data, updatedAt),
    onSuccess: (updatedItem) => {
      queryClient.setQueryData(['todos'], (prev = []) =>
        prev.map(t => t.id === updatedItem.id ? updatedItem : t)
      )
    },
    onError: (err) => {
      if (err.status === 412) {
        queryClient.invalidateQueries({ queryKey: ['todos'] })
      }
    },
  })

  const deleteMutation = useMutation({
    mutationFn: ({ id, updatedAt }) => todosApi.remove(id, updatedAt),
    onSuccess: (_, { id }) => {
      queryClient.setQueryData(['todos'], (prev = []) =>
        prev.filter(t => t.id !== id)
      )
    },
    onError: (err) => {
      if (err.status === 412) {
        queryClient.invalidateQueries({ queryKey: ['todos'] })
      }
    },
  })

  return { todos, isLoading, isError, error, createMutation, updateMutation, deleteMutation }
}
