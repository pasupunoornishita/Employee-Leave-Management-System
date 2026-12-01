import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";

import {
    getEmployees,
    deleteEmployee
} from "../../services/employeeService";

function EmployeeList() {

    const { role } = useAuth();

    const [employees, setEmployees] = useState([]);

    const [filteredEmployees, setFilteredEmployees] = useState([]);
    
    const [searchText, setSearchText] = useState("");
    
    const [loading, setLoading] = useState(true);

    const loadEmployees = async () => {
        
        try {

            setLoading(true);

            const data = await getEmployees();

            setEmployees(data);

            setFilteredEmployees(data);

        }
        catch (error) {

            console.log(error);

            alert("Unable to load employees.");
        }
        finally {

            setLoading(false);
        }
    };

    const searchEmployees = (value) => {
        
        setSearchText(value);
        
        const filtered = employees.filter((employee) =>
            employee.name.toLowerCase().includes(value.toLowerCase()) ||
            
            employee.department.toLowerCase().includes(value.toLowerCase()) ||

            employee.email.toLowerCase().includes(value.toLowerCase())

        );

        setFilteredEmployees(filtered);
    };

    useEffect(() => {

        loadEmployees();

    }, []);

    const removeEmployee = async (id) => {
        
        const result = window.confirm("Are you sure you want to delete this employee?");
        
        if (!result) {
            return;
        }

        await deleteEmployee(id);
        
        alert("Employee deleted successfully.");
        
        loadEmployees();
    };

    if (loading) {
        return <h4>Loading Employees...</h4>;
    }

    return (

        <div>

            <div className="d-flex justify-content-between align-items-center mb-4">

                <h3 className="fw-bold">
                    
                    Employee Management System

                </h3>

                {(role === "Admin" || role === "HR") && (
                    <Link
                        to="/employees/add"
                        className="btn btn-success">
                            Add Employee
                    </Link>
                )}

            </div>

            <input
                type="text"
                className="form-control w-50 mb-3"
                placeholder="Search by Name, Email or Department..."
                value={searchText}
                onChange={(e) => searchEmployees(e.target.value)}
            />

            <div className="card shadow">

                <div className="card-body">
                    
                    <table className="table table-hover table-striped table-bordered shadow-sm">
                        
                        <thead>
                            
                            <tr>
                                
                                <th>ID</th>
                                
                                <th>Name</th>
                                
                                <th>Email</th>

                                <th>Department</th>

                                <th>Salary</th>

                                <th>Action</th>

                            </tr>

                        </thead>
                            
                            <tbody>
                                
                                {
                                    
                                    filteredEmployees.length === 0 ? (
                                        
                                        <tr>
                                            <td colSpan="6" className="text-center">
                                                No Employees Found
                                            </td>
                                        </tr>
                                        ) : (
                                        
                                                filteredEmployees.map((employee) => (
                                                    
                                                    <tr key={employee.employeeId}>
                                                        
                                                        <td>{employee.employeeId}</td>

                                                        <td>{employee.name}</td>

                                                        <td>{employee.email}</td>

                                                        <td>{employee.department}</td>

                                                        <td>₹ {employee.salary}</td>

                                                        <td>
                                                            {(role === "Admin" || role === "HR") && (
                                                                <>
                                                                    <Link
                                                                        to={`/employees/edit/${employee.employeeId}`}
                                                                        className="btn btn-warning btn-sm me-2">
                                                                            Edit
                                                                    </Link>
                                                                    
                                                                    <button
                                                                        className="btn btn-danger btn-sm"
                                                                        onClick={() => removeEmployee(employee.employeeId)}>
                                                                            Delete
                                                                    </button>
                                                                </>
                                                            )}                                  
                                                        </td>
                                                
                                                    </tr>
                                                ))
                                            )
                                }

                            </tbody>

                    </table>
                
                </div>
            
            </div>

        </div>

    );
}

export default EmployeeList;