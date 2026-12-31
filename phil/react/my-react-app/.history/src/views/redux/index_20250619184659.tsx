/*
 * @Author: phil
 * @Date: 2025-06-19 18:30:06
 */

import { useSelector } from "react-redux";

export function ReduxHome() {
  const { count } = useSelector((state: any) => state.counter);
  console.log("state", state);

  return <div>redux home: {count}</div>;
}
