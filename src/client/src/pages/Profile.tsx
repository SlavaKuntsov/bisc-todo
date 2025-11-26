import React, { useEffect, useMemo, useState } from "react";
import type { AxiosError } from "axios";
import { userService } from "../services/userService";
import { useNavigate } from "react-router";

import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
  CardFooter,
} from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Separator } from "@/components/ui/separator";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Loader2, Trash2 } from "lucide-react";
import { changePasswordSchema } from "@/utils/validators/changePasswordSchema";
import type { User } from "@/models/user";
import { authService } from "@/services/authService";

type UpdateNameForm = {
  firstName: string;
  lastName: string;
};

type ChangePasswordForm = {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
};

const initialNameForm: UpdateNameForm = { firstName: "", lastName: "" };
const initialPwdForm: ChangePasswordForm = {
  currentPassword: "",
  newPassword: "",
  confirmPassword: "",
};

export default function ProfilePage() {
  const navigate = useNavigate();

  const [me, setMe] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  const [nameForm, setNameForm] = useState<UpdateNameForm>(initialNameForm);
  const [nameSubmitting, setNameSubmitting] = useState(false);
  const [nameMsg, setNameMsg] = useState<string | null>(null);

  const [pwdForm, setPwdForm] = useState<ChangePasswordForm>(initialPwdForm);
  const [pwdSubmitting, setPwdSubmitting] = useState(false);
  const [pwdMsg, setPwdMsg] = useState<string | null>(null);

  const [deleteSubmitting, setDeleteSubmitting] = useState(false);
  const [deleteMsg, setDeleteMsg] = useState<string | null>(null);
  const [openDelete, setOpenDelete] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const user = await authService.checkAuthStatus();
        setMe(user);
        if (user) {
          setNameForm({
            firstName: user.firstName ?? "",
            lastName: user.lastName ?? "",
          });
        }
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  const isAuthorized = useMemo(() => !!me?.id, [me]);

  const handleSubmitName = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!isAuthorized) return;
    setNameMsg(null);
    setNameSubmitting(true);
    try {
      const updated = await userService.updateCurrentUser({
        firstName: nameForm.firstName?.trim() || null,
        lastName: nameForm.lastName?.trim() || null,
      });
      setMe(updated);
      setNameMsg("Профиль обновлён.");
    } catch (err) {
      setNameMsg(extractMessage(err, "Не удалось обновить профиль."));
    } finally {
      setNameSubmitting(false);
    }
  };

  const handleSubmitPassword = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!isAuthorized) return;

    setPwdMsg(null);

    const validation = changePasswordSchema.safeParse(pwdForm);
    if (!validation.success) {
      setPwdMsg(validation.error.issues[0]?.message ?? "Ошибка валидации.");
      return;
    }

    setPwdSubmitting(true);
    try {
      await authService.changePassword({
        currentPassword: pwdForm.currentPassword,
        newPassword: pwdForm.newPassword,
      });
      setPwdMsg("Пароль обновлён.");
      setPwdForm(initialPwdForm);
    } catch (err) {
      setPwdMsg(extractMessage(err, "Не удалось обновить пароль."));
    } finally {
      setPwdSubmitting(false);
    }
  };

  const handleDeleteAccount = async () => {
    if (!isAuthorized) return;

    setDeleteMsg(null);
    setDeleteSubmitting(true);
    try {
      await userService.deleteCurrentUser();
      setDeleteMsg("Аккаунт удалён. Выход из системы...");
      await authService.logout();
      navigate("/auth", { replace: true });
    } catch (err) {
      setDeleteMsg(extractMessage(err, "Не удалось удалить аккаунт."));
    } finally {
      setDeleteSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="p-6 flex items-center gap-2 text-sm text-muted-foreground">
        <Loader2 className="h-4 w-4 animate-spin" />
        Загрузка...
      </div>
    );
  }

  if (!isAuthorized) {
    return (
      <div className="p-6">
        <Card>
          <CardHeader>
            <CardTitle>Профиль</CardTitle>
          </CardHeader>
          <CardContent className="text-sm text-muted-foreground">
            Вы не авторизованы.
          </CardContent>
          <CardFooter>
            <Button onClick={() => navigate("/auth")}>
              Перейти к авторизации
            </Button>
          </CardFooter>
        </Card>
      </div>
    );
  }

  return (
    <div className="mx-auto p-6 max-w-3xl space-y-6">
      <div>
        <h1 className="text-2xl font-semibold">Профиль</h1>
        <p className="text-sm text-muted-foreground">
          {me?.email} · Роль: {me?.role}
        </p>
      </div>

      <Card className="gap-2">
        <CardHeader>
          <CardTitle>Личные данные</CardTitle>
        </CardHeader>
        <Separator />
        <CardContent className="pt-6">
          <form onSubmit={handleSubmitName} className="grid gap-4">
            <div className="grid gap-2">
              <Label htmlFor="firstName">Имя</Label>
              <Input
                id="firstName"
                value={nameForm.firstName}
                onChange={(e) =>
                  setNameForm((s) => ({ ...s, firstName: e.target.value }))
                }
                autoComplete="given-name"
              />
            </div>

            <div className="grid gap-2">
              <Label htmlFor="lastName">Фамилия</Label>
              <Input
                id="lastName"
                value={nameForm.lastName}
                onChange={(e) =>
                  setNameForm((s) => ({ ...s, lastName: e.target.value }))
                }
                autoComplete="family-name"
              />
            </div>

            <div className="flex items-center gap-3">
              <Button type="submit" disabled={nameSubmitting}>
                {nameSubmitting && (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                )}
                {nameSubmitting ? "Сохранение..." : "Сохранить"}
              </Button>
              {nameMsg && (
                <span className="text-sm text-muted-foreground">{nameMsg}</span>
              )}
            </div>
          </form>
        </CardContent>
      </Card>

      <Card className="gap-2">
        <CardHeader>
          <CardTitle>Смена пароля</CardTitle>
        </CardHeader>
        <Separator />
        <CardContent className="pt-6">
          <form onSubmit={handleSubmitPassword} className="grid gap-4">
            <div className="grid gap-2">
              <Label htmlFor="currentPassword">Текущий пароль</Label>
              <Input
                id="currentPassword"
                type="password"
                value={pwdForm.currentPassword}
                onChange={(e) =>
                  setPwdForm((s) => ({ ...s, currentPassword: e.target.value }))
                }
                autoComplete="current-password"
                required
              />
            </div>

            <div className="grid gap-2">
              <Label htmlFor="newPassword">Новый пароль</Label>
              <Input
                id="newPassword"
                type="password"
                value={pwdForm.newPassword}
                onChange={(e) =>
                  setPwdForm((s) => ({ ...s, newPassword: e.target.value }))
                }
                autoComplete="new-password"
                required
                minLength={8}
              />
            </div>

            <div className="grid gap-2">
              <Label htmlFor="confirmPassword">
                Подтверждение нового пароля
              </Label>
              <Input
                id="confirmPassword"
                type="password"
                value={pwdForm.confirmPassword}
                onChange={(e) =>
                  setPwdForm((s) => ({ ...s, confirmPassword: e.target.value }))
                }
                autoComplete="new-password"
                required
              />
            </div>

            <div className="flex items-center gap-3">
              <Button type="submit" disabled={pwdSubmitting}>
                {pwdSubmitting && (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                )}
                {pwdSubmitting ? "Обновление..." : "Обновить пароль"}
              </Button>
              {pwdMsg && (
                <span className="text-sm text-muted-foreground">{pwdMsg}</span>
              )}
            </div>
          </form>
        </CardContent>
      </Card>

      <Card className="border-destructive/30 gap-2">
        <CardHeader>
          <CardTitle className="text-destructive">Опасная зона</CardTitle>
        </CardHeader>
        <Separator />
        <CardContent className="pt-6">
          <p className="text-sm text-muted-foreground mb-4">
            Удаление аккаунта необратимо: все данные будут безвозвратно удалены.
          </p>

          <AlertDialog open={openDelete} onOpenChange={setOpenDelete}>
            <AlertDialogTrigger asChild>
              <Button variant="destructive">
                <Trash2 className="mr-2 h-4 w-4" />
                Удалить аккаунт
              </Button>
            </AlertDialogTrigger>
            <AlertDialogContent>
              <AlertDialogHeader>
                <AlertDialogTitle>
                  Удалить аккаунт {me?.email}?
                </AlertDialogTitle>
                <AlertDialogDescription>
                  Это действие нельзя отменить. Ваши данные будут удалены без
                  возможности восстановления.
                </AlertDialogDescription>
              </AlertDialogHeader>
              {deleteMsg && (
                <p className="text-sm text-muted-foreground">{deleteMsg}</p>
              )}
              <AlertDialogFooter>
                <AlertDialogCancel disabled={deleteSubmitting}>
                  Отмена
                </AlertDialogCancel>
                <AlertDialogAction
                  onClick={handleDeleteAccount}
                  disabled={deleteSubmitting}
                >
                  {deleteSubmitting && (
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  )}
                  Подтвердить
                </AlertDialogAction>
              </AlertDialogFooter>
            </AlertDialogContent>
          </AlertDialog>
        </CardContent>
      </Card>
    </div>
  );
}

function extractMessage(error: unknown, fallback: string): string {
  const err = error as AxiosError<any>;
  const serverMsg =
    (err.response?.data as any)?.message ||
    (err.response?.data as any)?.error ||
    err.message;
  return serverMsg ? String(serverMsg) : fallback;
}
