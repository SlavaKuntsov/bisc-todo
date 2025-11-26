import type { AxiosError } from "axios";
import apiClient from "./api";
import { storage } from "../utils/store/storage";
import type { User } from "@/models/user";
import type {
  AuthDataPayload,
  ChangePasswordRequest,
  LoginQuery,
  RegistrationCommand,
} from "@/models/auth";
import type { ApiResponse } from "@/types/api";

export const authService = {
  login: async (credentials: LoginQuery): Promise<AuthDataPayload> => {
    const response = await apiClient.post<ApiResponse<AuthDataPayload>>(
      "/AuthService/auth/login",
      credentials
    );

    const authData = response.data.data;

    if (!authData) {
      throw new Error("Не удалось получить данные аутентификации от сервера.");
    }

    storage.setAccessToken(authData.accessToken);

    console.log("Access Token сохранен:", authData.accessToken);
    return authData;
  },

  register: async (data: RegistrationCommand): Promise<void> => {
    await apiClient.post<ApiResponse<any>>(
      "/AuthService/auth/registration",
      data
    );
  },

  logout: async (): Promise<void> => {
    await apiClient.get<ApiResponse<any>>("/AuthService/auth/unauthorize");
    storage.clearTokens();
  },

  checkAuthStatus: async (): Promise<User | null> => {
    try {
      const response = await apiClient.get<ApiResponse<User>>(
        "/AuthService/auth/authorize"
      );
      return response.data.data; // Возвращаем объект пользователя
    } catch (error) {
      if ((error as AxiosError).response?.status === 401) {
        console.log("Пользователь не авторизован или токен недействителен.");
      } else {
        console.error("Ошибка при проверке статуса аутентификации:", error);
      }
      return null;
    }
  },

  changePassword: async (payload: ChangePasswordRequest): Promise<void> => {
    await apiClient.post<ApiResponse<null>>(
      "/AuthService/auth/change-password",
      payload
    );
  },
};
