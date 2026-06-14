import axios from "axios";

const API_URL = "http://localhost:5152/api/Tasks";

export const getTasks = async (
    status = "",
    page = 1
) => {

    let url =
        `${API_URL}?page=${page}&pageSize=5`;

    if (status)
        url += `&status=${status}`;

    const response =
        await axios.get(url);

    return response.data;
};

export const createTask = async (task) => {

    const response =
        await axios.post(
            API_URL,
            task
        );

    return response.data;
};

export const updateTask = async (
    id,
    task
) => {

    await axios.put(
        `${API_URL}/${id}`,
        task
    );
};

export const deleteTask = async (id) => {

    await axios.delete(
        `${API_URL}/${id}`
    );
};

export const updateTaskStatus = async (
    id,
    status
) => {

    await axios.patch(
        `${API_URL}/${id}/status`,
        {
            status
        }
    );
};