import api from "./api";

export const getLeaves = async () => {
    const response = await api.get("/Leave");
    return response.data;
};

export const getLeaveById = async (id) => {
    const response = await api.get(`/Leave/${id}`);
    return response.data;
};

export const addLeave = async (leave) => {
    const response = await api.post("/Leave", leave);
    return response.data;
};

export const updateLeave = async (id, leave) => {
    const response = await api.put(`/Leave/${id}`, leave);
    return response.data;
};

export const deleteLeave = async (id) => {
    await api.delete(`/Leave/${id}`);
};

export const approveLeave = async (id) => {
    await api.put(`/Leave/approve/${id}`);

};

export const rejectLeave = async (id) => {
    await api.put(`/Leave/reject/${id}`);

};