import { Outlet } from "react-router";
import Nav from "../Nav";

function MainLayout() {
  return (
    <div className="min-h-screen flex flex-col">
      <Nav />
      <main>
        <Outlet />
      </main>
    </div>
  );
}

export default MainLayout;
