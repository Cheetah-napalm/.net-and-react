import { useState, useEffect } from 'react';
import './App.css';

const API_URL = 'http://localhost:5035/api/todo';

export default function App() {
  const [todos, setTodos] = useState([]);
  const [error, setError] = useState(null);

  const fetchTodos = async () => {
    try {
      const response = await fetch(API_URL);
      if (!response.ok) throw new Error(`HTTP status: ${response.status}`);
      const data = await response.json();
      setTodos(data);
    } catch (err) {
      console.error("Fetch error:", err);
      setError('Error connecting to backend database: ' + err.message);
    }
  };

  useEffect(() => {
    const fetchTodos = async () => {
      try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error(`HTTP status: ${response.status}`);
        const data = await response.json();
        setTodos(data); // Safely sets state asynchronously after network resolution
      } catch (err) {
        console.error("Fetch error:", err);
        setError('Error connecting to backend database: ' + err.message);
      }
    };

    fetchTodos();
  }, []); 

  const handleAddTodo = async (titleText) => {
    try {
      const response = await fetch(API_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title: titleText, isCompleted: false })
      });
      if (!response.ok) throw new Error('Failed to save item.');
      
      fetchTodos();
    } catch (err) {
      alert(err.message);
    }
  };

  const handleToggleTodo = async (id, title, isChecked) => {
    try {
      const response = await fetch(`${API_URL}/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ id, title, isCompleted: isChecked })
      });
      if (!response.ok) throw new Error('Failed to update state.');
      
      fetchTodos();
    } catch (err) {
      alert(err.message);
    }
  };

  return (
    <div className="app-container">
      <h2>My React + .NET Todo List</h2>
      <TodoForm onAddTodo={handleAddTodo} />
      {error ? (
        <div className="error-msg">{error}</div>
      ) : (
        <TodoList todos={todos} onToggleTodo={handleToggleTodo} />
      )}
    </div>
  );
}

function TodoForm({ onAddTodo }) {
  const [text, setText] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!text.trim()) return;
    onAddTodo(text.trim());
    setText(''); 
  };

  return (
    <form onSubmit={handleSubmit} className="form-group">
      <input 
        type="text" 
        placeholder="What needs to be done?" 
        value={text}
        onChange={(e) => setText(e.target.value)}
      />
      <button type="submit">Add Task</button>
    </form>
  );
}

function TodoList({ todos, onToggleTodo }) {
  if (todos.length === 0) return <p>No tasks remaining!</p>;

  return (
    <div className="todo-list">
      {todos.map(todo => (
        <TodoItem key={todo.id} todo={todo} onToggleTodo={onToggleTodo} />
      ))}
    </div>
  );
}

function TodoItem({ todo, onToggleTodo }) {
  return (
    <div className="todo-item">
      <div className="todo-left">
        <input 
          type="checkbox" 
          checked={todo.isCompleted} 
          onChange={(e) => onToggleTodo(todo.id, todo.title, e.target.checked)}
        />
        <span className={todo.isCompleted ? 'completed' : ''}>
          {todo.title}
        </span>
      </div>
      <small>ID: {todo.id}</small>
    </div>
  );
}