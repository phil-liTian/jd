/*
 * @Author: phil
 * @Date: 2025-06-19 18:30:06
 */

import { useSelector, useDispatch } from "react-redux";
import { Button } from "antd";

export function ReduxHome() {
  const { count } = useSelector((state: any) => state.counter);
  const dispatch = useDispatch();

  return (
    <div>
      home: {count}
      <Button onClick={() => dispatch({ type: "counter/increment" })}>
        add
      </Button>
      <button onClick={() => dispatch({ type: "counter/decrement" })}>
        sub
      </button>
    </div>
  );
}
