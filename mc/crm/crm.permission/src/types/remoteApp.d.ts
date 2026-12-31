/*
 * @Author: phil
 * @Date: 2025-11-13 13:44:28
 */
// 声明remoteApp中导出的模块

declare module 'remoteApp/JDHttp' {
  export const defHttp;
}

declare module 'remoteApp/JDTable' {
  export default JDTable;
  export const JDTable;
  export const useTable;
}

declare module 'remoteApp/JDForm' {
  export const JDForm;
  export const useForm;
}

declare module 'remoteApp/JDButton' {
  export default JDButton;
}

declare module 'remoteApp/JDPage' {
  export default JDPage;
}

declare module 'remoteApp/JDModal' {
  export default JDModal;
  export const useModal;
}

declare module 'remoteApp/MpLayout' {
  export default MpLayout;
}

declare module 'remoteApp/JDHooks' {
  export const useMessage;
}

declare module 'remoteApp/JDUtils' {
  export const useDebouncedRef;
  export const useDebounce;
  export const deepCloneWithCircular;
  export const deepClone;
  export const fastDeepClone;
}


declare module 'remoteApp/JDProjectSelector' {
  export default JDProjectSelector
}
