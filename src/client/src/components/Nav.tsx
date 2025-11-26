import { useAuth } from "@/contexts/AuthContext";
import { Button } from "./ui/button";
import { Link, NavLink } from "react-router";

function Nav() {
  const { user, logout } = useAuth();

  return (
    <nav className="flex flex-row justify-between items-center gap-10 px-4 py-2">
      <NavLink to="/">
        <h2 className="font-bold text-xl">Todo App</h2>
      </NavLink>
      <div className="flex flex-row gap-6 items-center justify-center">
        {user?.role === "Admin" && <NavLink to="/admin">Admin</NavLink>}
      </div>
      <div className="flex flex-row gap-3 items-center justify-center">
        <Button>
          <Link to="/profile">Profile</Link>
        </Button>
        <Button className="bg-red-600" onClick={logout}>
          Logout
        </Button>
      </div>
    </nav>
  );
}

export default Nav;
