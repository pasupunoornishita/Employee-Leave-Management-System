import api from "./api";

export const login = async (user) => {
    try {
        const response =
            await api.post("/Auth/login", user);

        console.log("SUCCESS:", response.data);

        localStorage.setItem(
            "token",
            response.data.token
        );

        return response.data;
    }
    catch (error) {
        console.log("ERROR:", error);
        console.log("RESPONSE:", error.response);
        console.log("DATA:", error.response?.data);

        throw error;
    }
};