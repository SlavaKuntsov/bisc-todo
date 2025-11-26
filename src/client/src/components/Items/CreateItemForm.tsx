import React, { useState } from "react";
import { itemService } from "@/services/itemService";
import { Button } from "@/components/ui/button";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Input } from "@/components/ui/input";
import { TodoStatus, TodoStatusDisplay } from "@/models/item";

interface CreateItemFormProps {
  onItemCreated: () => void;
}

const CreateItemForm: React.FC<CreateItemFormProps> = ({ onItemCreated }) => {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [status, setStatus] = useState<TodoStatus>(TodoStatus.NOT_STARTED);
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    try {
      await itemService.createItem({
        title,
        description,
        status,
      });

      setTitle("");
      setDescription("");
      setStatus(TodoStatus.NOT_STARTED);
      onItemCreated();
    } catch (error) {
      console.error("Ошибка создания задачи:", error);
      alert("Не удалось создать задачу.");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <form
      onSubmit={handleSubmit}
      className="mb-8 p-4 border rounded-lg bg-white shadow-md"
    >
      <h2 className="text-xl font-semibold mb-3">Создать новую задачу</h2>
      <div className="flex gap-4">
        <Input
          type="text"
          placeholder="Название"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          required
        />
        <Input
          type="text"
          placeholder="Описание"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          required
        />

        <Select
          value={status.toString()}
          onValueChange={(value) => setStatus(Number(value) as TodoStatus)}
        >
          <SelectTrigger className="min-w-36">
            <SelectValue placeholder="Status" />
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

        <Button type="submit" disabled={isLoading}>
          {isLoading ? "Добавление..." : "Добавить задачу"}
        </Button>
      </div>
    </form>
  );
};

export default CreateItemForm;
