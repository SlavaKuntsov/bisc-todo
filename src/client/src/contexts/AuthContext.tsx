import {
  createContext,
  useContext,
  useState,
  useEffect,
  type ReactNode,
} from "react";
import { useNavigate } from "react-router";
import { authService } from "../services/authService";
import { storage } from "../utils/store/storage";
import type { User } from "@/models/user";

interface AuthContextType {
  isAuthenticated: boolean;
  user: User | null;
  loading: boolean;
  login: (credentials: any) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const navigate = useNavigate();

  const [isAuthenticated, setIsAuthenticated] = useState(
    !!storage.getAccessToken()
  );
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  const login = async (credentials: any) => {
    await authService.login(credentials);
    const profile = await authService.checkAuthStatus();
    setUser(profile);
    setIsAuthenticated(true);
  };

  const logout = async () => {
    await authService.logout();
    storage.clearTokens();
    setIsAuthenticated(false);
    setUser(null);
    navigate("/auth/login");
  };

  useEffect(() => {
    const loadUser = async () => {
      const profile = await authService.checkAuthStatus();
      if (profile) {
        setUser(profile);
        setIsAuthenticated(true);
      } else {
        setIsAuthenticated(false);
        storage.clearTokens();
      }
      setLoading(false);
    };
    loadUser();
  }, []);

  return (
    <AuthContext.Provider
      value={{ isAuthenticated, user, loading, login, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
};
