/*
 * @Author: phil
 * @Date: 2025-06-16 13:24:55
 */
import { createBrowserRouter, useLocation } from "react-router";
import { Navigate } from "react-router-dom";
import { Home } from "@v/home/index";
import { About } from "@v/about/index";
import { ReduxHome, TsxHome } from "@v/redux/index";
import { Layout } from "@/layout/index";

function RequireAuth({ children }) {
  const loctation = useLocation();
  console.log("loctation", loctation);
  // if (location.pathname === "/about") {
  //   return <Navigate to="/" />;
  // }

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
        path: "redux",
        element: <ReduxHome />,
      },
      {
        path: "*",
        element: <div>404</div>,
      },
    ],
  },
]);
