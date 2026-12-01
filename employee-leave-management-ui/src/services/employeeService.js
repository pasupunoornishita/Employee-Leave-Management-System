import api from "./api";

export const getEmployees = async () => {
    const response = await api.get("/Employee");
    return response.data.data;
};

export const getEmployeeById = async (id) => {
    const response = await api.get(`/Employee/${id}`);
    return response.data.data;
};

export const addEmployee = async (employee) => {
    const response = await api.post("/Employee", employee);
    return response.data.data;
};

export const updateEmployee = async (id, employee) => {
    const response = await api.put(`/Employee/${id}`, employee);
    return response.data.data;
};

export const deleteEmployee = async (id) => {
    await api.delete(`/Employee/${id}`);
};