import { forwardRef, useImperativeHandle } from "react";

export const RefModel = forwardRef<any>((props, ref) => {
  useImperativeHandle(ref, () => {
    return {
      click: () => {
        console.log("modelRef clicked");
      },
    };
  });
  return (
    <div>
      <span>12312312</span>
    </div>
  );
});
