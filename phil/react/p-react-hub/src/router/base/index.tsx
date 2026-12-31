/*
 * @Author: phil
 * @Date: 2025-12-20 08:54:16
 */
import Home from "@/pages/Home";
import About from "@/pages/About";
import Chat from "@/pages/Chat";

export const baseRoutes = [
  { path: "/", element: <Home /> },
  { path: "/about", element: <About /> },
  { path: "/chat", element: <Chat /> },
];
