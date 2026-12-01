import { useAuth } from "../context/AuthContext";

function Navbar() {

    const auth = useAuth();

    return (

        <nav className="navbar navbar-expand-lg navbar-dark bg-primary shadow">

            <div className="container-fluid">

                <span className="navbar-brand fw-bold fs-3">

                    Employee Leave Management System

                </span>

                <button
                    className="btn btn-light"
                    onClick={auth.logout}
                >
                    Logout
                </button>

            </div>

        </nav>

    );
}

export default Navbar;