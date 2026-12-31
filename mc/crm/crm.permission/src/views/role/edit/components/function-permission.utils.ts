/**
 * 功能权限数据转换工具
 * 将接口返回的菜单权限数据转换为组件需要的格式
 */

interface ApiMenuItem {
  appId: number | string;
  appName: string;
  menuList?: MenuItem[];
  permissionList?: PermissionItem[];
}

interface MenuItem {
  menuId: number | string;
  menuName: string;
  parentId?: number | string;
  menuList?: MenuItem[];
  permissionList?: PermissionItem[];
}

interface PermissionItem {
  key: string | number;
  id: string | number;
  label: string;
  permissionId?: string;
  siteId?: number;
  permissionName?: string;
  isGroup?: string | number;
  menuPath?: string;
  permissionList?: PermissionItem[];
}

interface TransformedNode {
  id: number | string;
  label: string;
  children?: TransformedNode[];
  permissions?: PermissionItem[];
  checkList?: PermissionItem[];
  disabled?: boolean;
}

/**
 * 转换接口返回的菜单权限数据为组件可用的格式
 * @param apiData - 接口返回的原始数据
 * @returns 转换后的树形数据
 */
export function transformMenuPermissionData(apiData: ApiMenuItem[]) {
  console.log('apiData', apiData);
  
  if (!Array.isArray(apiData)) {
    console.warn('菜单权限数据格式错误，期望数组类型');
    return [];
  }

  // return apiData
  return apiData.map(item => transformMenuItem(item));
}

/**
 * 转换单个菜单项
 * @param item - 单个菜单项数据
 * @returns 转换后的节点
 */
function transformMenuItem(item: ApiMenuItem | MenuItem): TransformedNode {
  const isAppNode = 'appId' in item;
  const node: TransformedNode = {
    id: isAppNode ? item.appId : item.menuId,
    label: isAppNode ? (item.appName || '未命名') : (item.menuName || '未命名'),
    disabled: false
  };

  // 处理 menuList（递归处理子菜单）
  if (item.menuList && Array.isArray(item.menuList) && item.menuList.length > 0) {
    node.children = item.menuList.map(child => transformMenuItem(child));
  }

  // 处理 permissionList（递归处理权限点）
  if (item.permissionList && Array.isArray(item.permissionList)) {
    // 排序：isGroup 为 0 的排前面
    item.permissionList.sort((a, b) => {
      const aIsGroup = a.isGroup === 0 ? 0 : 1;
      const bIsGroup = b.isGroup === 0 ? 0 : 1;
      return aIsGroup - bIsGroup;
    });
    node.permissions = item.permissionList.map(perm => transformPermission(perm));
  }

  return node;
}

/**
 * 转换单个权限项
 * @param perm - 单个权限项数据
 * @returns 转换后的权限项
 */
function transformPermission(perm: PermissionItem) {
  const transformed = {
    key: perm.permissionId,
    id: perm.permissionId,
    siteId: perm.siteId,
    label: perm.permissionName || perm.permissionId,
    menuPath: perm.menuPath || ''
  };

  // 递归处理嵌套的 permissionList
  if (perm.permissionList && Array.isArray(perm.permissionList) && perm.permissionList.length > 0) {
    // 排序：isGroup 为 0 的排前面
    perm.permissionList.sort((a, b) => {
      const aIsGroup = a.isGroup === 0 ? 0 : 1;
      const bIsGroup = b.isGroup === 0 ? 0 : 1;
      return aIsGroup - bIsGroup;
    });
    (transformed as any).children = perm.permissionList.map(child => transformPermission(child));
  }

  return transformed as PermissionItem;
}

/**
 * 从接口获取并转换菜单权限数据
 * @param requestFunction - 获取数据的接口函数
 * @returns 转换后的数据
 */
export async function fetchAndTransformMenuPermissions(requestFunction: () => Promise<any>): Promise<TransformedNode[]> {
  try {
    const response = await requestFunction();
    
    // 处理不同的响应格式
    let apiData = response;
    if (response && response.data) {
      apiData = response.data;
    }
    if (response && response.result) {
      apiData = response.result;
    }
    
    if (!Array.isArray(apiData)) {
      console.error('接口返回数据格式错误，期望数组类型');
      return [];
    }

    return transformMenuPermissionData(apiData);
  } catch (error) {
    console.error('获取菜单权限数据失败:', error);
    return [];
  }
}
