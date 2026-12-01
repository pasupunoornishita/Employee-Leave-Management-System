import { useEffect, useState } from "react";

import {
    useNavigate,
    useParams
} from "react-router-dom";

import {
    getLeaveById,
    updateLeave
} from "../../services/leaveService";

function EditLeave() {

    const { id } = useParams();

    const navigate = useNavigate();

    const [leave, setLeave] = useState({
        leaveId: 0,
        leaveType: "",
        fromDate: "",
        toDate: "",
        reason: "",
        status: "",
        employeeId: 0
    });

    useEffect(() => {

        loadLeave();

    }, []);

    const loadLeave = async () => {

        const data = await getLeaveById(id);

        setLeave(data);
    };

    const submit = async (e) => {

        e.preventDefault();

        await updateLeave(id, leave);

        navigate("/leaves");
    };

    return (

        <div>

            <h2>Edit Leave</h2>
            <button type="button" onClick={() => navigate("/Leaves")} style={{ marginBottom:"20px" }}>
                Back
            </button>

            <form onSubmit={submit}>

                <input
                    className="form-control mb-3"
                    value={leave.leaveType}
                    onChange={(e) =>
                        setLeave({
                            ...leave,
                            leaveType: e.target.value
                        })
                    }
                />

                <input
                    type="date"
                    className="form-control mb-3"
                    value={leave.fromDate?.substring(0,10)}
                    onChange={(e) =>
                        setLeave({
                            ...leave,
                            fromDate: e.target.value
                        })
                    }
                />

                <input
                    type="date"
                    className="form-control mb-3"
                    value={leave.toDate?.substring(0,10)}
                    onChange={(e) =>
                        setLeave({
                            ...leave,
                            toDate: e.target.value
                        })
                    }
                />

                <input
                    className="form-control mb-3"
                    value={leave.reason}
                    onChange={(e) =>
                        setLeave({
                            ...leave,
                            reason: e.target.value
                        })
                    }
                />

                <input
                    className="form-control mb-3"
                    value={leave.status}
                    onChange={(e) =>
                        setLeave({
                            ...leave,
                            status: e.target.value
                        })
                    }
                />

                <button
                    className="btn btn-primary"
                >
                    Update
                </button>

            </form>

        </div>
    );
}

export default EditLeave;