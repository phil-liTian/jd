/*
 * @Author: phil
 * @Date: 2025-06-12 19:51:34
 */
import { RouterProvider } from "react-router";
import { router } from "@r/index";

function App() {
  try {
    return <RouterProvider router={router} />;
  } catch (error) {
    console.error(error);
    return <div>error</div>;
  }
}

export default App;
