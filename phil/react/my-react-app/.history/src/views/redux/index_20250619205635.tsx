/*
 * @Author: phil
 * @Date: 2025-06-19 18:30:06
 */

import { useSelector, useDispatch } from "react-redux";
import { Button, Space } from "antd";
import "./index.less";

export function ReduxHome() {
  const { count } = useSelector((state: any) => state.counter);
  const dispatch = useDispatch();

  return (
    <div className="redux-home">
      home: {count}
      <Inner />
      <br />
      <Space>
        <Button onClick={() => dispatch({ type: "counter/increment" })}>
          add
        </Button>
        <Button onClick={() => dispatch({ type: "counter/decrement" })}>
          sub
        </Button>
      </Space>
    </div>
  );
}

function Inner(n: number) {
  const { count } = useSelector((state: any) => state.counter);
  return count * 2;
}
