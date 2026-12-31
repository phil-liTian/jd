/*
 * @Author: phil
 * @Date: 2025-06-14 21:12:17
 */
import { useId } from "react";
export function UseIdModel() {
  const id = useId();
  return (
    <div>
      <div>useId model</div>
    </div>
  );
}
