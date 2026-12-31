/*
 * @Author: phil
 * @Date: 2025-06-19 18:30:06
 */

import { useSelector, useDispatch } from "react-redux";

export function ReduxHome() {
  const { count } = useSelector((state: any) => state.counter);
  const useDispatch = useDispatch();

  return <div>home: {count}</div>;
}
