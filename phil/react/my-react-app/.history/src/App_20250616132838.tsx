/*
 * @Author: phil
 * @Date: 2025-06-12 19:51:34
 */
import { RouterProvider } from "react-router";
import { router } from "@r/index";
import { Home } from "./views/home";
import "./App.css";

function App() {
  console.log("app");

  return <RouterProvider router={router} />;
}

export default App;
