import { forwardRef } from "react";

export const RefModel = forwardRef<HTMLDivElement>((props, ref) => {
  return (
    <div>
      <button>12312312</button>
    </div>
  );
});
