import { useState } from "react";

import { useNavigate } from "react-router-dom";

import { addEmployee }
from "../../services/employeeService";

function AddEmployee(){
    
    const navigate=useNavigate();

    const [employee,setEmployee]=useState({
    
        name:"",
        email:"",
        department:"",
        salary:0

    });

    const submit=async(e)=>{
    
        e.preventDefault();

        await addEmployee(employee);

        navigate("/employees");

    };

    return(
        
        <div>
        
            <h2>Add Employee</h2>
            <button type="button" onClick={() => navigate("/Employees")} style={{ marginBottom:"20px" }}>
                Back
            </button>
            
            <form onSubmit={submit}>
                
                <input
                
                    className="form-control mb-3"

                    placeholder="Name"

                    onChange={(e)=>
                    
                        setEmployee({
                        
                            ...employee,
                        
                            name:e.target.value
                        })
                
                    }
            
                />
            
                <input

                    className="form-control mb-3"

                    placeholder="Email"

                    onChange={(e)=>
                    
                        setEmployee({

                            ...employee,

                            email:e.target.value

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

                    placeholder="Salary"

                    onChange={(e)=>

                        setEmployee({

                            ...employee,

                            salary:e.target.value

                        })

                    }

                />

                <button

                    className="btn btn-primary">
                    
                        Save

                </button>

            </form>

        </div>

    );

}

export default AddEmployee;