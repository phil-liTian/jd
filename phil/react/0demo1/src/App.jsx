/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { useState } from "react";
import TestDispatcher from "../test-dispatcher.jsx";
import TestError from "../test-error.jsx";
import "./App.css";

function App() {
  const [count, setCount] = useState(0);

  return (
    <>
      <div>Count: {count}</div>
    </>
  );
}

const demo = <div>outer <span className="inner_span">inner</span></div>
console.log('demo', demo);


export default App;
