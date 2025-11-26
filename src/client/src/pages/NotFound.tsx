import { Button } from "@/components/ui/button";
import { Link } from "react-router";

function NotFoundPage() {
  return (
    <div className="flex items-center justify-center min-h-screen flex-col gap-4 w-full">
      <h1 className="font-bold text-2xl">404: Page not found</h1>

      <Button>
        <Link to="/">Home</Link>
      </Button>
    </div>
  );
}

export default NotFoundPage;
