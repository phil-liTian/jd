/*
 * @Author: phil
 * @Date: 2025-06-14 21:32:02
 */
import { memo, useMemo, useState } from "react";
export function UseMemoModel() {
  const [list, setList] = useState([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
  let [num, setNum] = useState(0);
  return (
    <div>
      <div>useMemo model: {num}</div>
      <button onClick={() => setNum(++num)}>change num</button>
      <button onClick={() => setList([1, 2, 3, 4, 5, 6, 7, 8, 9])}>
        change list
      </button>
      <DetailList items={list} />
    </div>
  );
}

function DetailList({ items }) {
  const list = useMemo(() => {
    console.log("useMemo 执行了");

    return [...items].map((item) => {
      return <div key={item}>{item}</div>;
    });
  }, [items]);

  const list1 = () => {
    console.log("list1 执行了");

    return [...items].map((item) => {
      return <div key={item}>{item}</div>;
    });
  };

  return (
    <>
      <div>{list1()}</div>
      <div>{list}</div>

      <UserInfo name="phil" age={18} />
      <MemoUserInfo name="phil" age={18} />
    </>
  );
}

function UserInfo({ name, age }) {
  console.log("UserInfo 执行了");

  return (
    <div>
      my name is: {name}; age is: {age}
    </div>
  );
}

const MemoUserInfo: any = memo<any>(({ name, age }) => {
  console.log("MemoUserInfo 执行了");
  return (
    <div>
      my name is: {name}; age is: {age}
    </div>
  );
});
