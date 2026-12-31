/*
 * @Author: phil
 * @Date: 2025-06-13 17:06:26
 */
import { useEffect, useState, useRef } from "react";
import { Button } from "antd";
import { useNavigate } from "react-router-dom";
import { RefModel } from "@c/RefModel";
import { SlotModel } from "@c/SlotModel";
import { UseIdModel } from "@c/UseIdModel";
import { UseMemoModel } from "@c/UseMemoModel";

/**
 * useState
 * useEffect
 * useRef
 * useContext
 * useImperativeHandle
 *
 */

export function Home() {
  let [count, setCount] = useState(1);
  const navigate = useNavigate();

  const handleClick = () => {
    navigate("/about", { state: { count } });
  };

  const modelRef = useRef<HTMLDivElement>(null);
  const handleModelClick = () => {
    modelRef.current?.click();
  };

  const handleToRedux = () => {
    navigate("/redux");
  };
  useEffect(() => {
    console.log("mount");

    return () => {
      console.log("unmount");
    };
  }, []);

  useEffect(() => {
    console.log("count change");
  }, [count]);

  useEffect(() => {
    console.log("useEffect---->");
  });

  return (
    <div>
      <p>{count}</p>
      {/* <RefModel a="1" ref={modelRef} />
      <button onClick={() => setCount(++count)}>add</button>
      <button onClick={handleModelClick}>getModelRef</button> */}

      {/* <SlotModel
        slots={{
          header: <header>header</header>,
          refModel: (text) => <RefModel a={text} />,
        }}
      >
        我是默认的children
      </SlotModel> */}

      {/* <UseIdModel /> */}
      <UseMemoModel />

      <Button onClick={handleClick} type="primary">
        home
      </Button>

      <Button onClick={handleToRedux} type="primary">
        redux
      </Button>
    </div>
  );
}
