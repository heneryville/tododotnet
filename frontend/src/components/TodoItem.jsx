import { useState, useRef, useEffect } from 'react'

export default function TodoItem({ item, onUpdate, onDelete }) {
  const [isEditing, setIsEditing] = useState(false)
  const [editContent, setEditContent] = useState(item.content)
  const inputRef = useRef(null)

  useEffect(() => {
    if (isEditing) {
      inputRef.current?.focus()
      setEditContent(item.content) // reset content when entering edit mode
      inputRef.current?.select()
    }
  }, [isEditing])

  function handleToggle() {
    onUpdate(item.id, { isCompleted: !item.isCompleted })
  }

  function commit() {
    const trimmed = editContent.trim()
    if (trimmed && trimmed !== item.content) {
      onUpdate(item.id, { content: trimmed })
    } else {
      setEditContent(item.content) // revert if empty or unchanged
    }
    setIsEditing(false)
  }

  function handleKeyDown(e) {
    if (e.key === 'Escape') {
      setEditContent(item.content)
      setIsEditing(false)
    }
  }

  return (
    <li className="list-group-item d-flex align-items-center gap-2">
      <input
        type="checkbox"
        className="form-check-input flex-shrink-0"
        checked={item.isCompleted}
        onChange={handleToggle}
        aria-label={`Mark "${item.content}" as ${item.isCompleted ? 'incomplete' : 'complete'}`}
      />

      {isEditing ? (
        <input
          ref={inputRef}
          type="text"
          className="form-control form-control-sm flex-grow-1"
          value={editContent}
          onChange={e => setEditContent(e.target.value)}
          onBlur={commit}
          onKeyDown={handleKeyDown}
          onKeyUp={e => e.key === 'Enter' && commit()}
          maxLength={1000}
          aria-label="Edit todo content"
        />
      ) : (
        <span
          className={`flex-grow-1 ${item.isCompleted ? 'text-decoration-line-through text-muted' : ''}`}
          style={{ cursor: 'text' }}
          onClick={() => setIsEditing(true)}
          title="Click to edit"
        >
          {item.content}
        </span>
      )}

      <button
        className="btn btn-sm btn-link text-danger p-0 flex-shrink-0"
        onClick={() => onDelete(item.id)}
        aria-label="Delete"
      >
        <i className="bi bi-trash" />
      </button>
    </li>
  )
}
