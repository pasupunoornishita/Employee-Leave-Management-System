import { useState } from "react";

import { useNavigate }
from "react-router-dom";

import { login as loginService }
from "../services/authService";

import { useAuth }
from "../context/AuthContext";

function Login(){
    
    const navigate=useNavigate();

    const auth=useAuth();

    const[user,setUser]=useState({
        
        username:"",
        
        password:""

    });

    const submit=async(e)=>{

        e.preventDefault();
        
        try{

            const result = await loginService(user);

            auth.login(
                result.token,
                result.username,
                result.role,
                result.employeeId
            );

            navigate("/dashboard");

        }

        catch{

            alert("Invalid Credentials");

        }

    };

    return(

        <div className="container mt-5">
            
            <div className="row justify-content-center">
                
                <div className="col-md-4">
                    
                    <h2>Login</h2>
                    
                    <form onSubmit={submit}>
                        
                        <input
            
                            className="form-control mb-3"

                            placeholder="Username"

                            onChange={(e)=>
                    
                                setUser({
                        
                                    ...user,
                        
                                    username:e.target.value

                                })

                            }

                        />

                        <input

                            type="password"

                            className="form-control mb-3"

                            placeholder="Password"

                            onChange={(e)=>

                                setUser({

                                    ...user,

                                    password:e.target.value

                                })

                            }

                        />
                        
                        <button
                
                            className="btn btn-primary w-100">
                    
                                Login

                        </button>

                    </form>

                </div>

            </div>

        </div>

    );

}

export default Login;