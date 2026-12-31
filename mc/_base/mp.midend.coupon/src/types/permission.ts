/**
 * 权限点（与 /api/pmsn/frame/user/get/permission 返回项一致）
 */
export interface PermissionPoint {
  /** 权限码，如 'CV_PUT_IN_CHANNEL_LIST' */
  Name: string;
  /** 站点 ID，券中台只保留 6（券） */
  SiteID: number;
}

/**
 * /api/pmsn/account/get/curr 返回的当前用户信息
 */
export interface UserInfo {
  ID: number;
  Name: string;
  /** 用户身份类型：1 内部 / 2 项目 / 3 商户 / ... */
  IdentityType: number;
  MallIDList: number[];
  ShopIDList: number[];
}
