/*
 * @Author: phil
 * @Date: 2025-06-14 14:50:11
 */
export function SlotModel({ children, slots }) {
  const { refModel } = slots;
  console.log("refModel", refModel);

  return (
    <div>
      <h4>slot model</h4>
      {children}
      <refModel />
    </div>
  );
}
