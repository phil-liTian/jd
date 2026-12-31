/*
 * @Author: phil
 * @Date: 2025-06-16 13:24:55
 */
import { createBrowserRouter } from "react-router";
import { Home } from "@v/home/index";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <div>hello world</div>,
  },
]);
