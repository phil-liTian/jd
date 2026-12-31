import { forwardRef, useImperativeHandle, useRef } from "react";

export const RefModel = forwardRef<any>((props, ref) => {
  const spanRef = useRef<HTMLSpanElement>(null);
  useImperativeHandle(ref, () => {
    return {
      click: () => {
        console.log("modelRef clicked");
      },
    };
  });
  return (
    <div>
      <span ref={spanRef}>12312312</span>
    </div>
  );
});
