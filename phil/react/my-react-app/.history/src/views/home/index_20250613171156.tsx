/*
 * @Author: phil
 * @Date: 2025-06-13 17:06:26
 */
import { useEffect } from "react";

export function Home() {
  useEffect(() => {
    console.log("effect");

    return () => {
      console.log("unmount");
    };
  }, []);

  return <div>home</div>;
}
