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
}

declare module 'remoteApp/JDForm' {
  export default JDForm;
}

declare module 'remoteApp/JDButton' {
  export default JDButton;
}

declare module 'remoteApp/MpLayout' {
  export default MpLayout;
}
