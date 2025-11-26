import { BrowserRouter, Route, Routes } from "react-router";
import NotFoundPage from "./pages/NotFound";
import Home from "./pages/Home";
import AuthLayout from "./components/layout/AuthLayout";
import Login from "./pages/auth/Login";
import Registration from "./pages/auth/Register";
import Admin from "./pages/Admin";
import MainLayout from "./components/layout/MainLayout";
import { AuthProvider } from "./contexts/AuthContext";
import ProtectedRoute from "./components/layout/ProtectedRoute";
import Profile from "./pages/Profile";

const App = () => {  
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route element={<ProtectedRoute />}>
            <Route path="/" element={<MainLayout />}>
              <Route index element={<Home />} />

              <Route path="profile" element={<Profile />} />
              <Route element={<ProtectedRoute requiredRole="Admin" />}>
                <Route path="admin" element={<Admin />} />
              </Route>
            </Route>
          </Route>

          <Route path="auth" element={<AuthLayout />}>
            <Route index element={<Login />} />
            <Route path="register" element={<Registration />} />
            <Route path="login" element={<Login />} />
          </Route>

          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
};

export default App;
