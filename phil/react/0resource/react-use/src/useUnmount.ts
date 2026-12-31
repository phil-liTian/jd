/*
 * @Author: phil
 * @Date: 2025-11-28 15:34:55
 */
import { useRef } from "react";
import useEffectOnce from "./useEffectOnce";

const useUnmount = (fn: () => any): void => {
  const fnRef = useRef(fn);

  // update the ref each render so if it change the newest callback will be invoked
  fnRef.current = fn;

  useEffectOnce(() => () => fnRef.current());
};

export default useUnmount;
