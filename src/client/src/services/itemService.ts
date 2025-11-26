import type { ApiResponse } from "@/types/api";
import apiClient from "./api";
import type {
  TodoItem,
  CreateItemRequest,
  UpdateItemRequest,
} from "@/models/item";

export const itemService = {
  getItems: async (): Promise<TodoItem[]> => {
    const response = await apiClient.get<ApiResponse<TodoItem[]>>(
      "/TodoService/items"
    );
    return response.data.data || [];
  },

  getItemById: async (id: string): Promise<TodoItem | null> => {
    const response = await apiClient.get<ApiResponse<TodoItem>>(
      `/TodoService/items/${id}`
    );
    return response.data.data;
  },

  createItem: async (data: CreateItemRequest): Promise<string> => {
    const response = await apiClient.post<ApiResponse<string>>(
      "/TodoService/items",
      data
    );
    if (!response.data.data) {
      throw new Error("Не удалось получить ID созданной задачи.");
    }
    return response.data.data;
  },

  updateItem: async (data: UpdateItemRequest): Promise<TodoItem> => {
    const response = await apiClient.patch<ApiResponse<TodoItem>>(
      "/TodoService/items",
      data
    );
    if (!response.data.data) {
      throw new Error("Не удалось обновить задачу.");
    }
    return response.data.data;
  },

  deleteItem: async (id: string): Promise<void> => {
    await apiClient.delete(`/TodoService/items/${id}`);
  },
};
