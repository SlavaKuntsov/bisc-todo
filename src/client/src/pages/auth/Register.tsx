import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import * as z from "zod";
import { Link, useNavigate } from "react-router";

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
import { registrationSchema } from "@/utils/validators/registrationSchema";
import { authService } from "@/services/authService";

function FieldError({ message }: { message?: string }) {
  if (!message) return null;
  return <p className="text-sm text-red-500">{message}</p>;
}

type RegistrationSchema = z.infer<typeof registrationSchema>;

export default function Registration({
  className,
  ...props
}: React.ComponentProps<"div">) {
  const navigate = useNavigate();

  const form = useForm<RegistrationSchema>({
    resolver: zodResolver(registrationSchema),
    defaultValues: {
      email: "",
      password: "",
      firstName: "",
      lastName: "",
    },
  });

  const {
    formState: { errors, isSubmitting },
    setError,
  } = form;

  const onSubmit = async (data: RegistrationSchema) => {
    console.log("Данные для регистрации:", data);
    try {
      await authService.register(data);

      navigate("/auth/login");
      console.log("Успешная регистрация. Перенаправление на страницу входа.");
    } catch (error) {
      console.error("Ошибка регистрации:", error);
      setError("root.serverError", {
        type: "manual",
        message: `${error}`,
        // message: "Произошла ошибка при регистрации. Возможно, email уже занят.",
      });
    }
  };

  return (
    <div className="flex min-h-svh w-full items-center justify-center p-6 md:p-10">
      <div className="w-full max-w-sm">
        <div className={cn("flex flex-col gap-6", className)} {...props}>
          <Card>
            <CardHeader>
              <CardTitle>Create new account</CardTitle>
              <CardDescription>
                Enter your details below to create an account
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

                  <Field className="gap-2">
                    <div className="flex items-center">
                      <FieldLabel htmlFor="firstName">FirstName</FieldLabel>
                    </div>
                    <Input
                      id="firstName"
                      type="text"
                      {...form.register("firstName")}
                    />
                    <FieldError message={errors.firstName?.message} />
                  </Field>

                  <Field className="gap-2">
                    <div className="flex items-center">
                      <FieldLabel htmlFor="lastName">LastName</FieldLabel>
                    </div>
                    <Input
                      id="lastName"
                      type="text"
                      {...form.register("lastName")}
                    />
                    <FieldError message={errors.lastName?.message} />
                  </Field>

                  {errors.root?.serverError && (
                    <FieldError message={errors.root.serverError.message} />
                  )}

                  <Field className="mt-2">
                    <Button type="submit" disabled={isSubmitting}>
                      {isSubmitting ? "Регистрация..." : "Registration"}
                    </Button>
                    <FieldDescription className="text-center">
                      Already have an account?{" "}
                      <Link to="/auth/login">Sign in</Link>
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
