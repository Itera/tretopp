import { createBrowserRouter } from "react-router";
import { Home } from "./pages/Home";
import { MotivationResult } from "./pages/MotivationResult";

export const router = createBrowserRouter([
  {
    path: "/",
    Component: Home,
  },
  {
    path: "/motivation",
    Component: MotivationResult,
  },
]);
