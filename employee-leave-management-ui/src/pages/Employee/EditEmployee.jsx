import { useEffect, useState } from "react";

import { useNavigate, useParams }
from "react-router-dom";

import {
    getEmployeeById,
    updateEmployee
}
from "../../services/employeeService";

function EditEmployee() {

    const { id } = useParams();

    const navigate = useNavigate();

    const [employee, setEmployee] = useState({
        employeeId: 0,
        name: "",
        email: "",
        department: "",
        salary: 0
    });

    useEffect(() => {

        loadEmployee();

    }, []);

    const loadEmployee = async () => {

        const data =
            await getEmployeeById(id);

        setEmployee(data);
    };

    const submit = async (e) => {

        e.preventDefault();

        await updateEmployee(id, employee);

        navigate("/employees");
    };

    return (

        <div>

            <h2>Edit Employee</h2>
            <button type="button" onClick={() => navigate("/Employees")} style={{ marginBottom:"20px" }}>
                Back
            </button>

            <form onSubmit={submit}>

                <input

                    className="form-control mb-3"

                    value={employee.name}

                    onChange={(e) =>
                        setEmployee({
                            ...employee,
                            name: e.target.value
                        })
                    }

                />

                <input

                    className="form-control mb-3"

                    value={employee.email}

                    onChange={(e) =>
                        setEmployee({
                            ...employee,
                            email: e.target.value
                        })
                    }

                />

                <select
                    
                    className="form-select mb-3"
                    
                    value={employee.department}
                    
                    onChange={(e) =>
                        
                        setEmployee({
                            
                            ...employee,
                            
                            department: e.target.value
                        
                        })
            
                    }
                
                >
                    
                    <option value="">Select Department</option>
    
                    <option value="IT">IT</option>
                    
                    <option value="HR">HR</option>
                    
                    <option value="Finance">Finance</option>
                    
                    <option value="Designer">Designer</option>

                </select>

                <input

                    type="number"

                    className="form-control mb-3"

                    value={employee.salary}

                    onChange={(e) =>
                        setEmployee({
                            ...employee,
                            salary: e.target.value
                        })
                    }

                />

                <button
                    className="btn btn-primary">

                    Update

                </button>

            </form>

        </div>

    );
}

export default EditEmployee;