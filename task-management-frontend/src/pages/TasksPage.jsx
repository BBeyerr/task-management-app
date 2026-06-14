import { useEffect, useState } from "react";
import {
  getTasks,
  createTask,
  updateTask,
  deleteTask,
  updateTaskStatus
} from "../services/taskService";

function TasksPage() {

  const [tasks, setTasks] = useState([]);

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [status, setStatus] = useState("Pending");
  const [priority, setPriority] = useState("Medium");
  const [userId, setUserId] = useState(1);
  const [editingId, setEditingId] = useState(null);
  const [page, setPage] = useState(1);
  const [filterStatus, setFilterStatus] = useState("");

  useEffect(() => {
    loadTasks();
}, [page]);

  const loadTasks = async () => {
    const data = await getTasks(
        filterStatus,
        page
    );

    setTasks(data);
};

  const clearForm = () => {
    setTitle("");
    setDescription("");
    setStatus("Pending");
    setPriority("Medium");
    setUserId(1);
    setEditingId(null);
  };

const handleCreate = async () => {

    try {

        await createTask({
            title,
            description,
            status,
            priority,
            dueDate: new Date(),
            userId
        });

        clearForm();

        loadTasks();
    }
    catch {

        alert(
            "Error al crear tarea"
        );
    }
};

  const handleEdit = (task) => {

    setEditingId(task.id);

    setTitle(task.title);

    setDescription(task.description);

    setStatus(task.status);

    setPriority(task.priority);

    setUserId(task.userId);
  };

const handleUpdate = async () => {

    try {

        await updateTask(
            editingId,
            {
                title,
                description,
                status,
                priority,
                dueDate: new Date(),
                userId
            }
        );

        clearForm();

        loadTasks();
    }
    catch {

        alert(
            "Error al actualizar tarea"
        );
    }
};

  const handleDelete = async (id) => {

    if (!window.confirm("¿Eliminar tarea?"))
        return;

    try {

        await deleteTask(id);

        loadTasks();
    }
    catch {

        alert(
            "Error al eliminar tarea"
        );
    }
};

const handleStatusChange = async (
    id,
    newStatus
) => {

    try {

        await updateTaskStatus(
            id,
            newStatus
        );

        loadTasks();
    }
    catch {

        alert(
            "Error al actualizar estado"
        );
    }
};

  return (
  <div className="container card">
      <h1>Tareas</h1>

      <div className="form-container">
        <input
          placeholder="Título"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />

        <input
          placeholder="Descripción"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />

        <select
          value={priority}
          onChange={(e) => setPriority(e.target.value)}
        >
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
        </select>

        {
          editingId ? (
            <button 
            className="btn-primary"
            onClick={handleUpdate}>
              Actualizar Tarea
            </button>
          ) : (
            <button className="btn-primary" 
            onClick={handleCreate}>
              Crear Tarea
            </button>
          )
        }

      </div>

      <select
        value={filterStatus}
        onChange={(e) =>
          setFilterStatus(e.target.value)
        }
      >
        <option value="">
           Todos
        </option>

        <option value="Pending">
            Pending
        </option>

        <option value="InProgress">
            InProgress
        </option>

        <option value="Completed">
            Completed
        </option>

        <option value="Cancelled">
            Cancelled
        </option>
      </select>

      <button 
        className="btn-primary"
        onClick={loadTasks}>
        Filtrar
      </button>

        <button
        className="btn-primary"
        onClick={() => {
        if (page > 1)
            setPage(page - 1);
    }}
>
    ← Anterior
</button>

<span
    style={{
        marginLeft: "10px",
        marginRight: "10px"
    }}
>
    Página {page}
</span>

<button
    className="btn-primary"
    onClick={() => setPage(page + 1)}
>
    Siguiente →
</button>

      <table border="1">
        <thead>
          <tr>
            <th>ID</th>
            <th>Título</th>
            <th>Estado</th>
            <th>Prioridad</th>
            <th>Acciones</th>
          </tr>
        </thead>

        <tbody>
          {tasks.map(task => (
            <tr key={task.id}>
              <td>{task.id}</td>
              <td>{task.title}</td>
              <td>
                <select
                    value={task.status}
                    onChange={(e) =>
                    handleStatusChange(
                    task.id,
                    e.target.value
                )
            }
        >
            <option>Pending</option>
            <option>InProgress</option>
            <option>Completed</option>
            <option>Cancelled</option>
        </select>
    </td>              
<td>{task.priority}</td>

              <td>

                <button
                  className="btn-edit"
                  onClick={() => handleEdit(task)}
                >
                  Editar
                </button>

                <button
                  className="btn-danger"
                  onClick={() => handleDelete(task.id)}
                >
                  Eliminar
                </button>

                {
                    editingId !== null && (
                        <button 
                        className="btn-warning"
                        onClick={clearForm}>
                            Cancelar
                        </button>
                    )
                }

              </td>

            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default TasksPage;