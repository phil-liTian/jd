import { forwardRef, useImperativeHandle } from "react";

export const RefModel = forwardRef<HTMLDivElement>((props, ref) => {
  useImperativeHandle(ref, () => {
    return {
      click: () => {
        console.log("click");
      },
    };
  });
  return (
    <div>
      <span>12312312</span>
    </div>
  );
});
