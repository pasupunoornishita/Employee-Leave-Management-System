import {
  BrowserRouter,
  Routes,
  Route
}

from "react-router-dom";

import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";

import EmployeeList from "./pages/Employee/EmployeeList";
import AddEmployee from "./pages/Employee/AddEmployee";
import EditEmployee from "./pages/Employee/EditEmployee";

import LeaveList from "./pages/Leave/LeaveList";
import ApplyLeave from "./pages/Leave/ApplyLeave";
import EditLeave from "./pages/Leave/EditLeave";

import ProtectedRoute from "./components/ProtectedRoute";
import MainLayout from "./layouts/MainLayout";

function App(){
  return(
    <BrowserRouter>
      <Routes>
        <Route
          path="/"
          element={<Login/>}
        />
    
        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <MainLayout>
                <Dashboard/>
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/employees"
          element={
            <ProtectedRoute>
              <MainLayout>
                <EmployeeList />
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/employees/add"
          element={
            <ProtectedRoute>
              <MainLayout>
                <AddEmployee />
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/employees/edit/:id"
          element={
            <ProtectedRoute>
              <MainLayout>
                <EditEmployee />
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/leaves"
          element={
            <ProtectedRoute>
              <MainLayout>
                <LeaveList />
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/leaves/add"
          element={
            <ProtectedRoute>
              <MainLayout>
                <ApplyLeave />
              </MainLayout>
            </ProtectedRoute>
          }
        />

        <Route
          path="/leaves/edit/:id"
          element={
            <ProtectedRoute>
              <MainLayout>
                <EditLeave />
              </MainLayout>
            </ProtectedRoute>
          }
        />
      </Routes>
    </BrowserRouter>
  );
}

export default App;