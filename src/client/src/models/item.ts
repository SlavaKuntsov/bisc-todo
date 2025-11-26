export const enum TodoStatus {
  NOT_STARTED = 0,
  IN_PROGRESS = 1,
  COMPLETED = 2,
}

export const TodoStatusDisplay = {
  [TodoStatus.NOT_STARTED]: "Not Started",
  [TodoStatus.IN_PROGRESS]: "In Progress",
  [TodoStatus.COMPLETED]: "Completed",
};

export interface TodoItem {
  id: string;
  userId: string;
  title: string;
  description: string;
  status: TodoStatus;
  createdAt: string;
  updatedAt: string;
}

export interface CreateItemRequest {
  title: string;
  description: string;
  status: TodoStatus;
}

export interface UpdateItemRequest {
  id: string;
  title: string;
  description: string;
  status: TodoStatus;
}
