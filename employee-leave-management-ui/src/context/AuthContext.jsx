import { createContext, useContext, useState } from "react";

const AuthContext = createContext();

export function AuthProvider({ children }) {

    const [token, setToken] = useState(
        localStorage.getItem("token")
    );

    const [username, setUsername] = useState(
        localStorage.getItem("username")
    );

    const [role, setRole] = useState(
        localStorage.getItem("role")
    );

    const [employeeId, setEmployeeId] = useState(
        localStorage.getItem("employeeId")
    );

    const login = (jwt, userName, userRole, employeeId) => {

        localStorage.setItem("token", jwt);
        localStorage.setItem("username", userName);
        localStorage.setItem("role", userRole);
        localStorage.setItem("employeeId", employeeId);

        setToken(jwt);
        setUsername(userName);
        setRole(userRole);
        setEmployeeId(employeeId);

    };

    const logout = () => {
        
        localStorage.removeItem("token");
        localStorage.removeItem("username");
        localStorage.removeItem("role");
        localStorage.removeItem("employeeId");

        
        setToken(null);
        setUsername(null);
        setRole(null);
        setEmployeeId(null);
        
        window.location = "/";
    };

    return (

        <AuthContext.Provider
            value={{
                token,
                username,
                role,
                employeeId,
                login,
                logout,
                isAuthenticated: !!token
            }}
        >
            {children}
        </AuthContext.Provider>

    );
}

export const useAuth = () =>
    useContext(AuthContext);