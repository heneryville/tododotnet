import { useTodos } from '../hooks/useTodos'
import TodoItem from './TodoItem'
import TodoForm from './TodoForm'

export default function TodoList() {
  const { todos, isLoading, isError, error, createMutation, updateMutation, deleteMutation } = useTodos()

  if (isLoading) return <p className="text-center text-muted my-4" aria-live="polite">Loading…</p>

  if (isError) return (
    <div role="alert" className="alert alert-danger">
      <p className="mb-2">Failed to load todos: {error.message}</p>
      <button className="btn btn-sm btn-outline-danger" onClick={() => window.location.reload()}>Retry</button>
    </div>
  )

  return (
    <div>
      <TodoForm
        onSubmit={(content, onSuccess) => createMutation.mutate({ content }, { onSuccess })}
        isPending={createMutation.isPending}
      />

      {createMutation.error && (
        <div role="alert" className="alert alert-danger mt-2">{createMutation.error.message}</div>
      )}

      {updateMutation.error && (
        <div role="alert" className="alert alert-warning mt-2">{updateMutation.error.message}</div>
      )}

      {deleteMutation.error && (
        <div role="alert" className="alert alert-warning mt-2">{deleteMutation.error.message}</div>
      )}

      {todos.length === 0
        ? <p className="text-muted mt-3">No todos yet — add one above.</p>
        : (
          <ul className="list-group mt-3">
            {todos.map(item => (
              <TodoItem
                key={item.id}
                item={item}
                onUpdate={(id, data) => updateMutation.mutate({ id, updatedAt: item.updatedAt, ...data })}
                onDelete={(id) => deleteMutation.mutate({ id, updatedAt: item.updatedAt })}
              />
            ))}
          </ul>
        )
      }
    </div>
  )
}
