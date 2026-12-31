/*
 * @Author: phil
 * @Date: 2025-09-12 17:05:14
 */
export interface QiankunProps {
  container?: HTMLElement;
  [x: string]: any;
}

export type QiankunLifeCycle = {
  bootstrap: () => void | Promise<void>;
  mount: (props: QiankunProps) => void | Promise<void>;
  unmount: (props: QiankunProps) => void | Promise<void>;
  update: (props: QiankunProps) => void | Promise<void>;
};

export interface QiankunWindow {
  // eslint-disable-next-line @typescript-eslint/naming-convention
  __POWERED_BY_QIANKUN__?: boolean;
  [x: string]: any;
}

export const qiankunWindow: QiankunWindow =
  // @ts-ignore
  typeof window !== "undefined" ? window.proxy || window : {};

export const renderWithQiankun = (qiankunLifeCycle: QiankunLifeCycle) => {
  // 函数只有一次执行机会，需要把生命周期赋值给全局
  if (qiankunWindow?.__POWERED_BY_QIANKUN__) {
    // @ts-ignore
    if (!window.moudleQiankunAppLifeCycles) {
      // @ts-ignore
      window.moudleQiankunAppLifeCycles = {};
    }
    if (qiankunWindow.qiankunName) {
      // @ts-ignore
      window.moudleQiankunAppLifeCycles[qiankunWindow.qiankunName] =
        qiankunLifeCycle;
    }
  }
};

export default renderWithQiankun;
