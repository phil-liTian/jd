/**
 * 兼容入口：项目统一使用 src/utils/checkPermission.ts 进行权限校验。
 * 该文件之前的实现引用了不存在的 store 路径 (@/stores/user) 和不存在的方法
 * (userStore.hasPermission)，会导致：
 *   1) 导入即报错 / 静默失败
 *   2) 不会触发 AuthReq.requestGetPermission 接口
 * 因此这里改为透传 checkPermission，避免历史引用造成"权限接口未被调用"的假象。
 *
 * 真正的接口调用入口：
 *   路由守卫 createPermission -> userStore.getPermission -> AuthReq.requestGetPermission
 *   见 src/router/routes/guard/permission.ts、src/store/modules/user.ts
 */
import checkPermission from './checkPermission';

export { checkPermission };
export default checkPermission;