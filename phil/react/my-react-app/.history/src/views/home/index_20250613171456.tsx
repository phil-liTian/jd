/*
 * @Author: phil
 * @Date: 2025-06-13 17:06:26
 */
import { useEffect, useState } from "react";

export function Home() {
  const [count, setCount] = useState(1);
  useEffect(() => {
    console.log("mount");

    return () => {
      console.log("unmount");
    };
  }, []);

  return <div>{count}</div>;
}
