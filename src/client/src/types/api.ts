export type ApiResponse<T> = {
  data: T | null;
  message: string | null;
  total: number | null;
};

export type VoidResponse = ApiResponse<null>;
