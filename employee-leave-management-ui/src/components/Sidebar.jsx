import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

function Sidebar() {

    const { role } = useAuth();

    return (

        <div className="list-group shadow-sm">

            <Link
                to="/dashboard"
                className="list-group-item list-group-item-action">
                Dashboard
            </Link>

            {(role === "Admin" || role === "HR") && (

                <Link
                    to="/employees"
                    className="list-group-item list-group-item-action">
                    Employees
                </Link>

            )}

            <Link
                to="/leaves"
                className="list-group-item list-group-item-action">
                Leaves
            </Link>

        </div>

    );
}

export default Sidebar;