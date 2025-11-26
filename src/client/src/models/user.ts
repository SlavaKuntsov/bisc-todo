export interface User {
  id: string;
  email: string;
  role: string;
  firstName: string;
  lastName: string;
}

export interface UpdateUserRequest {
  firstName?: string | null;
  lastName?: string | null;
}
