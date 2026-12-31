/**
 * 原生JS权限检查方法
 * @param {Array} requiredPermissions - 需要的权限数组，如 ['CMSUserList', 'RoleList']
 * @param {HTMLElement} element - 需要控制显示/隐藏的DOM元素（可选）
 * @returns {Boolean} - 是否有权限
 * @example
 * // 检查权限
 * checkPermission(['CMSUserList']);
 *
 * // 检查权限并控制DOM显示
 * checkPermission(['CMSUserList'], document.getElementById('admin-panel'));
 */
async function checkPermission(requiredPermissions, element) {
  // 检查全局权限数组是否存在
  
  if (!window.permissionList || !Array.isArray(window.permissionList) || window.permissionList.length === 0) {
    // console.error('window.permissionList 不存在或不是数组');
    await initPermissionSystem();
    // if (element) {
    //   element.style.display = 'none';
    // }
    // return false;
  }

  // 检查传入的权限参数
  if (!requiredPermissions || !Array.isArray(requiredPermissions) || requiredPermissions.length === 0) {
    console.error('需要权限参数! 如: checkPermission(["CMSUserList", "RoleList"])');
    if (element) {
      element.style.display = 'none';
    }
    return false;
  }
  // 获取当前用户的权限名称数组
  const userPermissions = window.permissionList?.map(item => item.Name);
  
  // 检查用户是否拥有所需的任意一个权限
  const hasPermission = requiredPermissions.some(permission => {
    return userPermissions?.includes(permission);
  });

  // 如果有DOM元素参数，控制其显示/隐藏
  if (element) {
    if (hasPermission) {
      element.style.display = ''; // 显示元素
    } else {
      element.style.display = 'none'; // 隐藏元素
    }
  }

  return hasPermission;
}

/**
 * 正在进行中的权限请求 Promise（用于防止并发重复请求）
 */
let _permissionFetchPromise = null;

/**
 * 从API获取用户权限数据
 * @returns {Promise<Array>} - 返回权限数据数组
 * @example
 * // 获取权限数据
 * fetchUserPermissions().then(permissions => {
 *   console.log('用户权限:', permissions);
 * });
 */
async function fetchUserPermissions() {
  try {
    const response = await fetch('/api/pmsn/frame/user/get/permission', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({})
    });
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const data = await response.json();
    
    // 检查返回的数据结构
    if (data.m === 1 && Array.isArray(data.d)) {
      return data.d;
    } else {
      console.error('API返回数据格式错误:', data);
      return [];
    }
  } catch (error) {
    console.error('获取权限数据失败:', error);
    return [];
  }
}

/**
 * 初始化权限系统（从API获取权限数据）
 * @returns {Promise<Boolean>} - 是否成功初始化
 * @example
 * // 初始化权限系统
 * initPermissionSystem().then(success => {
 *   if (success) {
 *     console.log('权限系统初始化成功');
 *   }
 * });
 */
// async function initPermissionSystem() {
//   try {
//     const permissions = await fetchUserPermissions();
//     if (permissions.length > 0) {
//       window.permissionList = permissions.filter(v => v.SiteID === 2);
//       return true;
//     } else {
//       return false;
//     }
//   } catch (error) {
//     console.error('初始化权限系统失败:', error);
//     return false;
//   }
// }

/**
 * 强制刷新权限数据（重新获取）
 * @returns {Promise<Boolean>} - 是否成功刷新
 */
async function refreshPermissions() {
  try {
    const permissions = await fetchUserPermissions();
    
    if (permissions.length > 0) {
      window.permissionList = permissions;
      console.log('权限数据刷新成功');
      return true;
    } else {
      console.error('权限数据刷新失败：获取到的数据为空');
      return false;
    }
  } catch (error) {
    console.error('权限数据刷新失败:', error);
    return false;
  }
}

/**
 * 使用指定的 siteIds 数组初始化权限系统
 * @param {Array<string|number>} siteIds - site-id 数组
 * @returns {Promise<Boolean>} - 是否成功初始化
 * @example
 * // 使用 siteIds 数组初始化权限系统
 * initPermissionSystem([1, 2, 3]).then(success => {
 *   if (success) {
 *     console.log('权限系统初始化成功');
 *   }
 * });
 */
async function initPermissionSystem(siteIds = []) {
  // 如果已有缓存的权限数据，直接返回，无需再次请求
  if (window.permissionList && Array.isArray(window.permissionList) && window.permissionList.length > 0) {
    return true;
  }

  // 如果已有正在进行中的请求，复用同一个 Promise，避免并发重复请求
  if (_permissionFetchPromise) {
    return _permissionFetchPromise;
  }

  _permissionFetchPromise = (async () => {
    try {
      if (!siteIds || !Array.isArray(siteIds) || siteIds.length === 0) {
        console.warn('siteIds 参数无效，可能导致权限匹配不对');
        if (localStorage.getItem('siteIds')) {
          siteIds = JSON.parse(localStorage.getItem('siteIds'));
        }
      }

      const permissions = await fetchUserPermissions();
      if (permissions.length > 0) {
        // 将 siteIds 转换为数字数组进行匹配
        const siteIdNumbers = siteIds.map(id => Number(id));
        if (siteIdNumbers.length) {
          window.permissionList = permissions.filter(v => siteIdNumbers.includes(Number(v.SiteID)));
        } else {
          // 没有 siteIds 过滤条件时，直接使用全量权限数据
          window.permissionList = permissions;
        }
        return true;
      } else {
        return false;
      }
    } catch (error) {
      console.error('使用 siteIds 初始化权限系统失败:', error);
      return false;
    } finally {
      // 请求完成后清除 in-flight Promise，允许后续主动刷新
      _permissionFetchPromise = null;
    }
  })();

  return _permissionFetchPromise;
}

// 将函数挂载到全局作用域
window.checkPermission = checkPermission;
window.refreshPermissions = refreshPermissions;
window.initPermissionSystem = initPermissionSystem;