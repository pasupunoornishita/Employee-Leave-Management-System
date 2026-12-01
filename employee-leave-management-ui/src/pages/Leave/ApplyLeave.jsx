import { useState } from "react";
import { useNavigate } from "react-router-dom";

import { addLeave } from "../../services/leaveService";

function ApplyLeave() {

    const navigate = useNavigate();

    const [leave, setLeave] = useState({

        employeeId: localStorage.getItem("employeeId"),

        leaveType: "",

        fromDate: "",

        toDate: "",

        reason: "",

        status: "Pending"

    });

    const handleChange = (e) => {

        setLeave({

            ...leave,

            [e.target.name]: e.target.value

        });

    };

    const submit = async (e) => {

        e.preventDefault();

        try {

            await addLeave(leave);

            alert("Leave Applied Successfully");

            navigate("/leaves");

        }
        catch (error) {

            console.log(error);

            alert("Unable to apply leave.");

        }

    };

    return (

        <div className="card shadow">

            <div className="card-body">

                <h2 className="mb-4">

                    Apply Leave

                </h2>
                <button type="button" onClick={() => navigate("/Leaves")} style={{ marginBottom:"20px" }}>
                    Back
                </button>

                <form onSubmit={submit}>

                    <div className="mb-3">
                        
                        <label>
                            Employee ID
                        </label>
                        
                        <input
                        
                            className="form-control"

                            name="employeeId"

                            value={leave.employeeId}

                            readOnly

                        />

                    </div>

                    <div className="mb-3">
                        
                        <label>
                            Leave Type
                        </label>
                        
                        <select

                            className="form-select"

                            name="leaveType"

                            value={leave.leaveType}

                            onChange={handleChange}

                            required>
                            
                            <option value="">
                                
                                Select Leave

                            </option>

                            <option value="Sick">

                                Sick Leave

                            </option>

                            <option value="Casual">

                                Casual Leave

                            </option>

                            <option value="Annual">

                                Annual Leave

                            </option>

                        </select>

                    </div>

                    <div className="mb-3">
                        
                        <label>
                            From Date
                        </label>
                        
                        <input

                            type="date"

                            className="form-control"

                            name="fromDate"

                            value={leave.fromDate}

                            onChange={handleChange}

                            required

                        />

                    </div>

                    <div className="mb-3">
                        
                        <label>
                            To Date
                        </label>

                        <input

                            type="date"

                            className="form-control"

                            name="toDate"

                            value={leave.toDate}

                            onChange={handleChange}

                            required

                        />

                    </div>

                    <div className="mb-3">
                        
                        <label>
                            Reason
                        </label>
                        
                        <textarea
                        
                            className="form-control"

                            rows="4"

                            name="reason"

                            value={leave.reason}

                            onChange={handleChange}

                            required

                        />

                    </div>

                    <button

                        className="btn btn-primary">

                        Apply Leave

                    </button>

                </form>

            </div>

        </div>

    );

}

export default ApplyLeave;