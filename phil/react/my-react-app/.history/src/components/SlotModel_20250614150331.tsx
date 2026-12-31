/*
 * @Author: phil
 * @Date: 2025-06-14 14:50:11
 */
export function SlotModel({ children, slots }) {
  const { refModel, header } = slots;

  return (
    <div>
      <h4>slot model</h4>
      {children}
      <div> {slots.header}</div>
      <div>{slots.refModel}</div>
    </div>
  );
}
