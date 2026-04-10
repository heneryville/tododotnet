import { useState, useRef, useEffect } from 'react'

export default function TodoForm({ onSubmit, isPending }) {
  const [content, setContent] = useState('')
  const inputRef = useRef(null)

  useEffect(() => {
    if (!isPending) inputRef.current?.focus()
  }, [isPending])

  function handleSubmit(e) {
    e.preventDefault()
    if (!content.trim()) return
    onSubmit(content.trim(), () => setContent(''))
  }

  return (
    <form onSubmit={handleSubmit} className="input-group mb-3">
      <input
        ref={inputRef}
        type="text"
        className="form-control"
        value={content}
        onChange={e => setContent(e.target.value)}
        placeholder="Add a new todo…"
        maxLength={1000}
        disabled={isPending}
        aria-label="New todo content"
      />
      <button type="submit" className="btn btn-primary" disabled={isPending || !content.trim()}>
        {isPending ? 'Adding…' : 'Add'}
      </button>
    </form>
  )
}
