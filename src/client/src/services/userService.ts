import type { ApiResponse } from "@/types/api";
import apiClient from "./api";
import type { UpdateUserRequest, User } from "@/models/user";

export const userService = {
  getAllUsers: async (): Promise<User[]> => {
    try {
      const response = await apiClient.get<ApiResponse<User[]>>(
        "/AuthService/user"
      );

      if (!response.data.data) {
        return [];
      }
      return response.data.data;
    } catch (error) {
      console.error("Ошибка при получении списка пользователей:", error);
      throw error;
    }
  },

  updateCurrentUser: async (data: UpdateUserRequest): Promise<User> => {
    try {
      const response = await apiClient.patch<ApiResponse<User>>(
        "/AuthService/user",
        data
      );

      if (!response.data.data) {
        throw new Error("Не удалось получить обновленные данные пользователя.");
      }
      return response.data.data;
    } catch (error) {
      console.error("Ошибка при обновлении профиля пользователя:", error);
      throw error;
    }
  },

  deleteCurrentUser: async (): Promise<void> => {
    await apiClient.delete<ApiResponse<null>>("/AuthService/user");
  },
};
