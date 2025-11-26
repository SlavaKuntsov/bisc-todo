import { z } from "zod";

export const registrationSchema = z.object({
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
  firstName: z.string(),
  lastName: z.string(),
});

export type RegistrationSchema = z.infer<typeof registrationSchema>;
