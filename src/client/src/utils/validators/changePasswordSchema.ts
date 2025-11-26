import { z } from "zod";

export const changePasswordSchema = z
  .object({
    currentPassword: z.string().min(1, { message: "Укажите текущий пароль." }),
    newPassword: z
      .string()
      .min(8, { message: "Пароль должен содержать не менее 8 символов." })
      .regex(/[A-Z]+/, {
        message: "Пароль должен содержать хотя бы одну заглавную букву.",
      })
      .regex(/[a-z]+/, {
        message: "Пароль должен содержать хотя бы одну строчную букву.",
      })
      .regex(/\d+/, {
        message: "Пароль должен содержать хотя бы одну цифру.",
      }),
    confirmPassword: z
      .string()
      .min(1, { message: "Подтвердите новый пароль." }),
  })
  .refine((data) => data.newPassword === data.confirmPassword, {
    path: ["confirmPassword"],
    message: "Подтверждение пароля не совпадает.",
  });

export type ChangePasswordSchema = z.infer<typeof changePasswordSchema>;
