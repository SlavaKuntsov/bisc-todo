import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import * as z from "zod";

import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Field,
  FieldDescription,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Link, useNavigate } from "react-router"; 
import { loginSchema } from "@/utils/validators/loginSchema";
import { useAuth } from "@/contexts/AuthContext"; 

function FieldError({ message }: { message?: string }) {
  if (!message) return null;
  return <p className="text-sm text-red-500">{message}</p>;
}

type LoginSchema = z.infer<typeof loginSchema>;

export default function Login({
  className,
  ...props
}: React.ComponentProps<"div">) {
  const navigate = useNavigate();
  const { login } = useAuth();

  const form = useForm<LoginSchema>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  });

  const {
    formState: { errors, isSubmitting },
    setError,
  } = form;

  const onSubmit = async (data: LoginSchema) => {
    console.log("Данные для входа:", data);
    try {
      await login({
        email: data.email,
        password: data.password,
      });

      navigate("/");

      console.log("Успешный вход. Пользователь должен быть перенаправлен.");
    } catch (error) {
      console.error("Ошибка входа:", error);
      setError("root.serverError", {
        type: "manual",
        message: `${error}`,
        // message: "Неверный адрес электронной почты или пароль.",
      });
    }
  };

  return (
    <div className="flex min-h-svh w-full items-center justify-center p-6 md:p-10">
      <div className="w-full max-w-sm">
        <div className={cn("flex flex-col gap-6", className)} {...props}>
          <Card>
            <CardHeader>
              <CardTitle>Login to your account</CardTitle>
              <CardDescription>
                Enter your email below to login to your account
              </CardDescription>
            </CardHeader>
            <CardContent>
              <form onSubmit={form.handleSubmit(onSubmit)}>
                <FieldGroup className="gap-5">
                  <Field className="gap-2">
                    <FieldLabel htmlFor="email">Email</FieldLabel>
                    <Input
                      id="email"
                      type="email"
                      placeholder="m@example.com"
                      {...form.register("email")}
                    />
                    <FieldError message={errors.email?.message} />
                  </Field>

                  <Field className="gap-2">
                    <div className="flex items-center">
                      <FieldLabel htmlFor="password">Password</FieldLabel>
                    </div>
                    <Input
                      id="password"
                      type="password"
                      {...form.register("password")}
                    />
                    <FieldError message={errors.password?.message} />
                  </Field>

                  {errors.root?.serverError && (
                    <FieldError message={errors.root.serverError.message} />
                  )}

                  <Field className="mt-2">
                    <Button type="submit" disabled={isSubmitting}>
                      {isSubmitting ? "Вход..." : "Login"}
                    </Button>
                    <FieldDescription className="text-center">
                      Don&apos;t have an account?{" "}
                      <Link to="/auth/register">Sign up</Link>
                    </FieldDescription>
                  </Field>
                </FieldGroup>
              </form>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
