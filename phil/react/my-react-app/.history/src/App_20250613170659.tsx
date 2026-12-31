import { useState } from "react";
import reactLogo from "./assets/react.svg";
import viteLogo from "/vite.svg";
import { Home } from "./views/home";
import "./App.css";

function App() {
  const [count, setCount] = useState(0);

  return (
    <>
      <p>12312</p>
      <Home />
    </>
  );
}

export default App;
