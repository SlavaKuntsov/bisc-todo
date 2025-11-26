import React, { useState } from "react";
import {
  Card,
  CardHeader,
  CardTitle,
  CardContent,
  CardDescription,
} from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from "@/components/ui/dialog";
import { Label } from "@/components/ui/label";
import {
  TodoStatusDisplay,
  type TodoItem,
  type TodoStatus,
} from "@/models/item";
import { itemService } from "@/services/itemService";

interface ItemCardProps {
  item: TodoItem;
  onUpdate: () => void;
}

const ItemCard: React.FC<ItemCardProps> = ({ item, onUpdate }) => {
  const [isEditing, setIsEditing] = useState(false);
  const [editTitle, setEditTitle] = useState(item.title);
  const [editDescription, setEditDescription] = useState(item.description);
  const [editStatus, setEditStatus] = useState<TodoStatus>(item.status);

  const handleDelete = async () => {
    if (window.confirm("Вы уверены, что хотите удалить эту задачу?")) {
      try {
        await itemService.deleteItem(item.id);
        onUpdate();
      } catch (error) {
        alert("Не удалось удалить задачу.");
      }
    }
  };

  const handleEditSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await itemService.updateItem({
        id: item.id,
        title: editTitle,
        description: editDescription,
        status: editStatus,
      });
      setIsEditing(false);
      onUpdate();
    } catch (error) {
      alert("Не удалось обновить задачу.");
    }
  };

  return (
    <>
      <Card className="mb-4 shadow-sm gap-2">
        <CardHeader>
          <CardTitle>{item.title}</CardTitle>
        </CardHeader>
        <CardContent>
          <CardDescription>{item.description}</CardDescription>
          <p className="text-xs text-gray-500 mt-2">
            Создано: {new Date(item.createdAt).toLocaleString()}
          </p>
          <p className="text-xs text-gray-500 mt-2">
            Обновлено: {new Date(item.updatedAt).toLocaleString()}
          </p>
          <div className="flex justify-end gap-2 mt-4">
            <Button
              variant="outline"
              size="sm"
              onClick={() => setIsEditing(true)}
            >
              Редактировать
            </Button>
            <Button variant="destructive" size="sm" onClick={handleDelete}>
              Удалить
            </Button>
          </div>
        </CardContent>
      </Card>

      <Dialog open={isEditing} onOpenChange={setIsEditing}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Редактировать задачу</DialogTitle>
          </DialogHeader>
          <form
            onSubmit={handleEditSubmit}
            className="flex flex-col gap-4 py-4"
          >
            <div className="grid gap-2">
              <Label htmlFor="title">Название</Label>
              <Input
                id="title"
                value={editTitle}
                onChange={(e) => setEditTitle(e.target.value)}
                required
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="description">Описание</Label>
              <textarea
                id="description"
                value={editDescription}
                onChange={(e) => setEditDescription(e.target.value)}
                className="border p-2 rounded-md h-24"
                required
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="status">Статус</Label>
              <Select
                value={editStatus.toString()}
                onValueChange={(value) =>
                  setEditStatus(Number(value) as TodoStatus)
                }
              >
                <SelectTrigger>
                  <SelectValue placeholder="Выберите статус" />
                </SelectTrigger>
                <SelectContent>
                  {Object.keys(TodoStatusDisplay).map((keyString) => {
                    const value = Number(keyString) as TodoStatus;
                    return (
                      <SelectItem key={value} value={value.toString()}>
                        {TodoStatusDisplay[value]}
                      </SelectItem>
                    );
                  })}
                </SelectContent>
              </Select>
            </div>
            <DialogFooter className="mt-4">
              <Button
                type="button"
                variant="outline"
                onClick={() => setIsEditing(false)}
              >
                Отмена
              </Button>
              <Button type="submit">Сохранить</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </>
  );
};

export default ItemCard;
