/*
 * @Author: phil
 * @Date: 2025-06-14 14:50:11
 */
import { createContext, useContext } from "react";

const slotContext = createContext<any>({});
export function SlotModel({ children, slots }) {
  const { refModel, header } = slots;

  return (
    <div>
      <h4>slot model</h4>
      {children}
      <div>{header}</div>
      <div>{refModel("测试内容")}</div>

      <Parent />

      <RenderList />
    </div>
  );
}

// useContext 实现跨级传递插槽
function Parent() {
  return (
    <slotContext.Provider
      value={{ slots: { header: <h4>我是parent中的header</h4> } }}
    >
      <DeepChild />
    </slotContext.Provider>
  );
}

function DeepChild() {
  const { slots } = useContext(slotContext);
  return (
    <div>
      deep child:
      {slots.header}
    </div>
  );
}

// render props 实现跨级传递插槽

function List({ items, renderItem, renderEmpty }) {
  if (items.length === 0) return renderEmpty();
  return (
    <ul>
      {items.map((item) => {
        return <li key={item}>{renderItem(item)}</li>;
      })}
    </ul>
  );
}

function RenderList() {
  const users = [{ name: "phil" }];

  return (
    <List
      items={users}
      renderItem={(item) => {
        return <div>{item.name}</div>;
      }}
      renderEmpty={() => {
        return <div>empty</div>;
      }}
    />
  );
}
