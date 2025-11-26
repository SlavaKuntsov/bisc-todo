export interface LoginQuery {
  email?: string;
  password?: string;
}

export interface RegistrationCommand {
  email?: string;
  password?: string;
  firstName?: string;
  lastName?: string;
}

export interface AuthDataPayload {
  accessToken: string;
  refreshToken: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}
