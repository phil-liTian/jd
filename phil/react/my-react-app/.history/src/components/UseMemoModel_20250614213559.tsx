/*
 * @Author: phil
 * @Date: 2025-06-14 21:32:02
 */
import { useMemo } from "react";
export function UseMemoModel() {
  return (
    <div>
      <div>useMemo model</div>
    </div>
  );
}

function DetailList({ items }) {
  const list = useMemo(() => {
    return [...items].map((item) => {
      return {
        name: item.name,
        age: item.age,
        data: item.dat,
      };
    });
  }, [items]);
}
