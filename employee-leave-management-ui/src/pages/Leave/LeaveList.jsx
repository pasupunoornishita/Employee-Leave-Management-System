import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";

import {
    getLeaves,
    deleteLeave,
    approveLeave,
    rejectLeave
}
from "../../services/leaveService";

function LeaveList() {

    const { role } = useAuth();

    const [leaves, setLeaves] = useState([]);
    const [loading, setLoading] = useState(true);

    const loadLeaves = async () => {
        
        setLoading(true);
        
        const data = await getLeaves();

        setLeaves(data);

        setLoading(false);
    };

    useEffect(() => {

        loadLeaves();

    }, []);

    const removeLeave = async (id) => {

        if (!window.confirm("Delete this leave request?"))
            return;

        await deleteLeave(id);

        loadLeaves();
    };

    const approve = async (id) => {
        
        await approveLeave(id);

        loadLeaves();

    };

    const reject = async (id) => {

        await rejectLeave(id);

        loadLeaves();

    };

    if (loading) {
        
        return <h3>Loading Leaves...</h3>;
    }

    return (

        <div>

            <div className="d-flex justify-content-between mb-3">

                <h2 className="text-primary">

                    Leave Management

                </h2>

                <Link

                    to="/leaves/add"

                    className="btn btn-success">

                    Apply Leave

                </Link>

            </div>

            <table className="table table-striped table-bordered">

                <thead>

                    <tr>

                        <th>ID</th>

                        <th>Type</th>

                        <th>From</th>

                        <th>To</th>

                        <th>Reason</th>

                        <th>Status</th>

                        <th>Employee</th>

                        <th>Action</th>

                    </tr>

                </thead>

                <tbody>

                    {

                        leaves.map((leave) => (

                            <tr key={leave.leaveId}>

                                <td>{leave.leaveId}</td>

                                <td>{leave.leaveType}</td>

                                <td>{leave.fromDate}</td>

                                <td>{leave.toDate}</td>

                                <td>{leave.reason}</td>

                                <td>{leave.status}</td>

                                <td>{leave.employeeName}</td>

                                <td>
                                    
                                    {
                                        (role === "Admin" || role === "HR") &&

                                        leave.status === "Pending" && (
                                            
                                            <>
                                            
                                                <button
                                                    className="btn btn-success btn-sm me-2"
                                                    onClick={() => approve(leave.leaveId)}
                                                >
                                                    Approve
                                                </button>

                                                <button
                                                    className="btn btn-secondary btn-sm me-2"
                                                    onClick={() => reject(leave.leaveId)}
                                                >
                                                    Reject
                                                </button>

                                            </>
                                        )
                                    
                                    }

                                    {(role === "Admin" || role === "HR") && (
                                        
                                        <>
                                        
                                            <Link
                                                to={`/leaves/edit/${leave.leaveId}`}
                                                className="btn btn-warning btn-sm me-2">
                                                Edit
                                            </Link>

                                            <button
                                                className="btn btn-danger btn-sm"
                                                onClick={() => removeLeave(leave.leaveId)}>
                                                Delete
                                            </button>
                                        </>

                                    )}

                                </td>

                            </tr>

                        ))

                    }

                </tbody>

            </table>

        </div>

    );
}

export default LeaveList;