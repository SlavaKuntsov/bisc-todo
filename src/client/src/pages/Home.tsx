import { useEffect, useState, useCallback } from "react";
import CreateItemForm from "@/components/Items/CreateItemForm";
import ItemCard from "@/components/Items/ItemCard";
import { TodoStatus, type TodoItem } from "@/models/item";
import { itemService } from "@/services/itemService";

function Home() {
  const [items, setItems] = useState<TodoItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchItems = useCallback(async () => {
    try {
      setLoading(true);
      const userItems: TodoItem[] = await itemService.getItems();

      setItems(userItems);
      setError(null);
    } catch (err) {
      console.error("Ошибка загрузки задач:", err);
      setError("Не удалось загрузить задачи.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchItems();
  }, [fetchItems]);

  const filterItemsByStatus = (status: TodoStatus) => {
    return items.filter((item) => item.status === status);
  };

  if (loading) {
    return <div className="p-4">Загрузка задач...</div>;
  }

  if (error) {
    return <div className="p-4 text-red-600">Ошибка: {error}</div>;
  }

  return (
    <div className="p-4 bg-zinc-50">
      <CreateItemForm onItemCreated={fetchItems} />

      <div className="flex gap-4 justify-center">
        <div className="flex-1 bg-white p-4 rounded-lg shadow-lg max-w-sm">
          <h2 className="text-xl font-semibold mb-4 text-red-600">
            Начать ({filterItemsByStatus(TodoStatus.NOT_STARTED).length})
          </h2>
          {filterItemsByStatus(TodoStatus.NOT_STARTED).map((item) => (
            <ItemCard key={item.id} item={item} onUpdate={fetchItems} />
          ))}
        </div>

        <div className="flex-1 bg-white p-4 rounded-lg shadow-lg max-w-sm">
          <h2 className="text-xl font-semibold mb-4 text-blue-600">
            В работе ({filterItemsByStatus(TodoStatus.IN_PROGRESS).length})
          </h2>
          {filterItemsByStatus(TodoStatus.IN_PROGRESS).map((item) => (
            <ItemCard key={item.id} item={item} onUpdate={fetchItems} />
          ))}
        </div>

        <div className="flex-1 bg-white p-4 rounded-lg shadow-lg max-w-sm">
          <h2 className="text-xl font-semibold mb-4 text-green-600">
            Завершено ({filterItemsByStatus(TodoStatus.COMPLETED).length})
          </h2>
          {filterItemsByStatus(TodoStatus.COMPLETED).map((item) => (
            <ItemCard key={item.id} item={item} onUpdate={fetchItems} />
          ))}
        </div>
      </div>
    </div>
  );
}

export default Home;
