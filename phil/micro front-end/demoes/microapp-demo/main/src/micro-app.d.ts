/*
 * @Author: phil
 * @Date: 2025-10-11 16:15:56
 */
// micro-app 类型声明
declare module '@micro-zoe/micro-app' {
  interface MicroApp {
    start(options?: any): void;
    setGlobalData(data: any): void;
    addDataListener(appName: string, callback: (data: any) => void): void;
    removeDataListener(appName: string, callback: (data: any) => void): void;
    dispatch(appName: string, data: any): void;
    getData(appName: string): any;
  }

  const microApp: MicroApp;
  export default microApp;
}
