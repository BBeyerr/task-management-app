import axios from "axios";

const API_URL = "http://localhost:5152/api/Users";

export const getUsers = async () => {
    const response = await axios.get(API_URL);
    return response.data;
};

export const deleteUser = async (id) => {
  await axios.delete(
    `http://localhost:5152/api/Users/${id}`
  );
};

export const deactivateUser = async (id) => {
  await axios.patch(
    `http://localhost:5152/api/Users/${id}/deactivate`
  );
};

export const createUser = async (user) => {

    const response = await axios.post(
        "http://localhost:5152/api/Users",
        user
    );

    return response.data;
};

export const updateUser = async (id, user) => {

    await axios.put(
        `http://localhost:5152/api/Users/${id}`,
        user
    );
};