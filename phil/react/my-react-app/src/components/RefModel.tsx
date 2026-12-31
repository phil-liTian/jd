/*
 * @Author: phil
 * @Date: 2025-06-13 20:50:14
 */
import { forwardRef, useImperativeHandle, useRef } from "react";

type IProps = {
  a?: string;
};

export const RefModel = forwardRef<any, IProps>((props, ref) => {
  console.log("props", props);

  const spanRef = useRef<HTMLSpanElement>(null);
  useImperativeHandle(ref, () => {
    return {
      click: () => {
        console.log("modelRef clicked", spanRef.current);
      },
    };
  });
  return (
    <div>
      <span ref={spanRef}>ref model: {props.a}</span>
    </div>
  );
});
