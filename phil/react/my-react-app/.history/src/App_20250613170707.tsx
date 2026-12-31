import { useState } from "react";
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
