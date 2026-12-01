import { useEffect, useState } from "react";

import { getDashboard }
from "../services/dashboardService";

function Dashboard() {

    const [dashboard, setDashboard] = useState({

        totalEmployees: 0,

        totalLeaves: 0,

        approvedLeaves: 0

    });

    useEffect(() => {

        loadDashboard();

    }, []);

    const loadDashboard = async () => {

        const data =
            await getDashboard();

        setDashboard(data);

    };

    return (

        <div>

            <h2 className="text-primary mb-4">

                Dashboard

            </h2>

            <div className="row">

                <div className="col-md-4">

                    <div className="card shadow">

                        <div className="card-body text-center">

                            <h5>

                                Total Employees

                            </h5>

                            <h1>

                                {dashboard.totalEmployees}

                            </h1>

                        </div>

                    </div>

                </div>

                <div className="col-md-4">

                    <div className="card shadow">

                        <div className="card-body text-center">

                            <h5>

                                Total Leaves

                            </h5>

                            <h1>

                                {dashboard.totalLeaves}

                            </h1>

                        </div>

                    </div>

                </div>

                <div className="col-md-4">

                    <div className="card shadow">

                        <div className="card-body text-center">

                            <h5>

                                Approved Leaves

                            </h5>

                            <h1>

                                {dashboard.approvedLeaves}

                            </h1>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    );

}

export default Dashboard;