/*
 * @Author: phil
 * @Date: 2026-09-10
 * @Description: 自动发布相关 API（迁移自 auto-publish 项目，改用 defHttp）
 */
import { createAxios } from '@/http';

// 线上请求到 https://midendpub.mallcoo.cn；dev 留空走 vite proxy
const apiUrl = import.meta.env.VITE_APP_FRONTEND_TOOLS_API || '';
const autoHttp = createAxios({
  requestOptions: {
    apiUrl,
    joinPrefix: false,
  },
});

// 自动发布接口需要的 Cookie（experimentation_subject_id + pub_session）
const AUTO_PUBLISH_COOKIE =
  'experimentation_subject_id=IjFjN2Q0ZjU4LTZjOGYtNDNmMy05MzQyLWM1YzVkOTU4YjM1MiI%3D--8393a4c82b5f929af9d7889683cd5827a96503d9; pub_session=hnYF9opNaaFoxJx7cWHC+PxUfjzjTF6RmA3CcxnRORkCShlUXzGk8DN3SfBKlzYqnHi6gC3Zr1VPfxxRnxtYzZ2ouU8CMfH3sjZZd5Mh1/ZSm+1lS74jHzN3SfBKlzYqJ4jqM2ME99xPfxxRnxtYzbLRGap4f1HOsjZZd5Mh1/brrBhNhgiocPsoBHaIAcDmjSIhDfJ2naOq2mqOBN29lb0fThRmdbb8PARuQ3bsbnmsJme3d3GpIFGL8rk2MCEz/fcN5b9FQ/Fs6wnl/kM7QwdJCusvN+Kua4EiJsHn7GO6TxNbeJELAcL10IWg6XBD; hnYF9opNaaFoxJx7cWHC+PxUfjzjTF6RmA3CcxnRORkCShlUXzGk8DN3SfBKlzYqnHi6gC3Zr1VPfxxRnxtYzZ2ouU8CMfH3sjZZd5Mh1/ZSm+1lS74jHzN3SfBKlzYqJ4jqM2ME99xPfxxRnxtYzbLRGap4f1HOsjZZd5Mh1/brrBhNhgiocPsoBHaIAcDmjSIhDfJ2naOq2mqOBN29lb0fThRmdbb8PARuQ3bsbnmsJme3d3GpIFGL8rk2MCEz/fcN5b9FQ/Fs6wnl/kM7QwdJCusvN+Kua4EiJsHn7GO6TxNbeJELAcL10IWg6XBD';

autoHttp.setHeader({ Cookie: AUTO_PUBLISH_COOKIE });

/** 客户 */
export interface Customer {
  id: number;
  name: string;
  [key: string]: any;
}

/** 项目（App） */
export interface AppItem {
  id: number;
  projectCode: string;
  [key: string]: any;
}

/** 分支/Tag */
export interface AppBranch {
  name: string;
  commit?: { id?: string; [k: string]: any };
  [key: string]: any;
}

/** 部署记录 */
export interface DeployRecord {
  branch?: string;
  shortCommit?: string;
  status?: string;
  [key: string]: any;
}

/** AppConfig */
export interface AppConfig {
  version: number;
  [key: string]: any;
}

/** 发布参数 */
export interface DeployParams {
  environmentType: number;
  onlineTimeRegion: {
    deployTimeWindowType: number;
    applyOnlineBeginTime: string;
    applyOnlineEndTime: string;
  };
  customerId: number;
  projectIds: number[];
  projectId: number;
  branch: string;
  commit: string;
  testUser: string;
  testUserID: number;
  appConfigs: AppConfig[];
  deployDetail: string;
  isPackDockerOnly: boolean;
}

/** 基于指定提交创建远程 Git tag */
export interface CreateTagParams {
  projectId: number;
  customerId: number;
  tagName: string;
  commitRef: string;
}

/** 列表接口返回结构 */
export interface ApiListResult<T> {
  data: T[];
  [key: string]: any;
}

/** 获取客户列表 */
export const getCustomerList = () =>
  autoHttp.get<ApiListResult<Customer>>({
    url: '/api/customer',
    params: { pageSize: 1000 },
  });

/** 获取客户的项目列表 */
export const getAppList = (customerId: number, vsVersion: 'Vue' | 'Html' = 'Vue') =>
  autoHttp.get<ApiListResult<AppItem>>({
    url: '/api/app',
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 50,
      customerId,
      vsVersion,
    },
  });

/** 获取项目的最新部署分支 */
export const getDeployBranch = (customerId: number, keyword: string) =>
  autoHttp.get<ApiListResult<DeployRecord>>({
    url: '/api/deployapply',
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 10,
      customerId,
      keyword,
    },
  });

/** 获取项目的所有分支/tag */
export const getAppBranches = (projectId: number, customerId: number, env = 2) =>
  autoHttp.get<ApiListResult<AppBranch>>({
    url: '/api/app/branches',
    params: {
      projectId,
      env,
      customerId,
    },
  });

/** 获取项目的 appconfig 配置 */
export const getAppConfig = (customerId: number, projectId: number) =>
  autoHttp.get<ApiListResult<AppConfig>>({
    url: '/api/appconfig',
    params: {
      customerId,
      projectId,
      forDeploy: true,
      pageSize: 0,
    },
  });

/** 更新项目的 appconfig 配置 */
export const updateAppConfig = (data: AppConfig) =>
  autoHttp.post<any>({
    url: '/api/appconfig',
    data,
  });

/** 自动发布项目 */
export const deployApp = (data: DeployParams) =>
  autoHttp.post<any>({
    url: '/api/deployapply',
    data,
  });

/** 发布平台直接在项目远程仓库创建 tag，无需额外推送 */
export async function createAppTag(data: CreateTagParams): Promise<void> {
  const result = await autoHttp.post<{ m: number; e?: string }>(
    { url: '/api/app/createTag', data },
    { isTransformResponse: false },
  );
  if (result?.m !== 1) {
    throw new Error(result?.e || '创建远程 tag 失败');
  }
}
