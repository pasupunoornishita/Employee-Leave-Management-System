import Navbar from "../components/Navbar";
import Sidebar from "../components/Sidebar";
import Footer from "../components/Footer";

function MainLayout({ children }) {

    return (

        <div className="d-flex flex-column min-vh-100">

            <Navbar />

            <div className="container-fluid flex-grow-1">

                <div className="row">

                    <div className="col-md-2 bg-light border-end p-3">

                        <Sidebar />

                    </div>

                    <div className="col-md-10 p-4">

                        {children}

                    </div>

                </div>

            </div>

            <Footer />

        </div>

    );

}

export default MainLayout;