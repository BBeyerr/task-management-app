import { useEffect, useState } from "react";

import {
  getUsers,
  deleteUser,
  deactivateUser,
  createUser,
  updateUser
} from "../services/userService";

function UsersPage() {
    const [users, setUsers] = useState([]);
    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [editingId, setEditingId] = useState(null);

    useEffect(() => {
        loadUsers();
    }, []);

    const loadUsers = async () => {
        const data = await getUsers();
        setUsers(data);
    };

    const handleDelete = async (id) => {

        if (!window.confirm("¿Eliminar usuario?"))
            return;

        await deleteUser(id);

        loadUsers();
    };

    const handleDeactivate = async (id) => {

        if (!window.confirm("¿Desactivar usuario?"))
            return;

        await deactivateUser(id);

        loadUsers();
    };

    const handleCreate = async () => {

        if (!name || !email)
            return;

        await createUser({
            name,
            email
        });

        setName("");
        setEmail("");

        loadUsers();
    };

    const handleEdit = (user) => {

        setEditingId(user.id);

        setName(user.name);

        setEmail(user.email);
    };

    const handleUpdate = async () => {

        await updateUser(editingId, {
            name,
            email,
            active: true
        });

        setEditingId(null);

        setName("");

        setEmail("");

        loadUsers();
    };

return (
<div className="container card">

    <h1>Usuarios</h1>

    <div className="form-container">

        <input
            placeholder="Nombre"
            value={name}
            onChange={(e) => setName(e.target.value)}
        />

        <input
            placeholder="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
        />

        {
            editingId ? (
                <button
                    className="btn-primary"
                    onClick={handleUpdate}
                >
                    Actualizar Usuario
                </button>
            ) : (
                <button
                    className="btn-primary"
                    onClick={handleCreate}
                >
                    Crear Usuario
                </button>
            )
        }

    </div>

<br />
    <div className="container card"></div>
        <table border="1">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>Email</th>
                    <th>Activo</th>
          <th>Acciones</th>
        </tr>
      </thead>

      <tbody>
        {users.map(user => (
          <tr key={user.id}>
            <td>{user.id}</td>
            <td>{user.name}</td>
            <td>{user.email}</td>
            <td>{user.active ? "Sí" : "No"}</td>
            <td>
            <button
            className="btn-edit"
            onClick={() => handleEdit(user)}
            >
            Editar
            </button>
            <button
            className="btn-warning"
            onClick={() => handleDeactivate(user.id)}
            >
            Desactivar
            </button>
            <button
            className="btn-danger"
            onClick={() => handleDelete(user.id)}
            >
            Eliminar
            </button>            
            </td>
          </tr>
        ))}
            </tbody>
        </table>
    </div>
);
}

export default UsersPage;