import { z } from "zod";

export const loginSchema = z.object({
  email: z.string().email({
    message: "Некорректный адрес электронной почты.",
  }),
  password: z
    .string()
    .min(8, { message: "Пароль должен содержать не менее 8 символов." })
    .regex(/[A-Z]+/, {
      message: "Пароль должен содержать хотя бы одну заглавную букву.",
    })
    .regex(/[a-z]+/, {
      message: "Пароль должен содержать хотя бы одну строчную букву.",
    })
    .regex(/\d+/, { message: "Пароль должен содержать хотя бы одну цифру." }),
});

export type LoginSchema = z.infer<typeof loginSchema>;
