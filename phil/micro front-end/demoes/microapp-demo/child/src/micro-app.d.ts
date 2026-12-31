/*
 * @Author: phil
 * @Date: 2025-10-11 16:13:43
 */
// micro-app 类型声明
interface Window {
  __MICRO_APP_ENVIRONMENT__?: boolean;
  __MICRO_APP_NAME__?: string;
  __MICRO_APP_PUBLIC_PATH__?: string;
  microApp?: {
    addDataListener: (callback: (data: any) => void) => void;
    removeDataListener: (callback: (data: any) => void) => void;
    dispatch: (data: any) => void;
    getData: () => any;
  };
}
