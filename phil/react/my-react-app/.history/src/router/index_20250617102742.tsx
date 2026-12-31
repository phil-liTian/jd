/*
 * @Author: phil
 * @Date: 2025-06-16 13:24:55
 */
import { createBrowserRouter } from "react-router";
import { Home } from "@v/home/index";
import { About } from "@v/about/index";
import { Layout } from "@/layout/index";

function RequireAuth({ children }) {
  return children;
}

export const router = createBrowserRouter([
  {
    path: "/",
    element: (
      <RequireAuth>
        <Layout />
      </RequireAuth>
    ),
    children: [
      {
        index: true,
        element: <Home />,
      },
      {
        path: "about",
        element: <About />,
      },
      {
        path: "*",
        element: <div>404</div>,
      },
    ],
  },
]);
