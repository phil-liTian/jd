export {};

declare global {
  type Recordable<T = any> = Record<string, T>;

  interface Window {
    MallcooAPi?: Record<string, string>;
  }
}
