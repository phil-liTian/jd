/**
 * 权限缓存配置
 */
const PERMISSION_CACHE_KEY = 'mc_permission_cache';
const PERMISSION_CACHE_EXPIRE = 30 * 60 * 1000; // 30分钟缓存有效期

/**
 * 获取缓存的权限数据
 * @returns {Array|null} - 缓存的权限数据或null
 */
function getCachedPermissions() {
  try {
    const cached = localStorage.getItem(PERMISSION_CACHE_KEY);
    if (!cached) return null;
    
    const { data, timestamp } = JSON.parse(cached);
    const now = Date.now();
    
    // 检查缓存是否过期
    if (now - timestamp > PERMISSION_CACHE_EXPIRE) {
      localStorage.removeItem(PERMISSION_CACHE_KEY);
      return null;
    }
    
    return data;
  } catch (error) {
    console.error('读取权限缓存失败:', error);
    return null;
  }
}

/**
 * 设置权限数据缓存
 * @param {Array} permissions - 权限数据
 */
function setCachedPermissions(permissions) {
  try {
    const cacheData = {
      data: permissions,
      timestamp: Date.now()
    };
    localStorage.setItem(PERMISSION_CACHE_KEY, JSON.stringify(cacheData));
  } catch (error) {
    console.error('设置权限缓存失败:', error);
  }
}

/**
 * 清除权限缓存
 */
function clearPermissionCache() {
  try {
    localStorage.removeItem(PERMISSION_CACHE_KEY);
  } catch (error) {
    console.error('清除权限缓存失败:', error);
  }
}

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
function checkPermission(requiredPermissions, element) {
  // 检查全局权限数组是否存在
  if (!window.permissionList || !Array.isArray(window.permissionList)) {
    console.error('window.permissionList 不存在或不是数组');
    if (element) {
      element.style.display = 'none';
    }
    return false;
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
  const userPermissions = window.permissionList.map(item => item.Name);
  
  // 检查用户是否拥有所需的任意一个权限
  const hasPermission = requiredPermissions.some(permission => {
    return userPermissions.includes(permission);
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
      // 成功获取权限数据，设置缓存
      setCachedPermissions(data.d);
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
 * 初始化权限系统（优先使用缓存，无缓存则从API获取）
 * @returns {Promise<Boolean>} - 是否成功初始化
 * @example
 * // 初始化权限系统
 * initPermissionSystem().then(success => {
 *   if (success) {
 *     console.log('权限系统初始化成功');
 *   }
 * });
 */
async function initPermissionSystem() {
  try {
    // 首先尝试从缓存获取权限数据
    const cachedPermissions = getCachedPermissions();
    if (cachedPermissions && cachedPermissions.length > 0) {
      console.log('使用缓存的权限数据');
      window.permissionList = cachedPermissions;
      return true;
    }
    
    // 缓存中没有数据，从API获取
    console.log('缓存中没有权限数据，从API获取');
    const permissions = await fetchUserPermissions();
    console.log('permissions===>', permissions);
    
    if (permissions.length > 0) {
      window.permissionList = permissions;
      return true;
    } else {
      return false;
    }
  } catch (error) {
    console.error('初始化权限系统失败:', error);
    return false;
  }
}

/**
 * 强制刷新权限数据（清除缓存并重新获取）
 * @returns {Promise<Boolean>} - 是否成功刷新
 */
async function refreshPermissions() {
  try {
    // 清除缓存
    clearPermissionCache();
    
    // 重新获取权限数据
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

// 自动初始化权限系统
initPermissionSystem().then(success => {
  if (success) {
    console.log('权限系统初始化成功');
  }
});

// 将函数挂载到全局作用域
window.checkPermission = checkPermission;
window.initPermissionSystem = initPermissionSystem;
window.refreshPermissions = refreshPermissions;