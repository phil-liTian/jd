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
 * @param {Function} callback - 回调函数，接收权限数据数组
 * @param {Function} errorCallback - 错误回调函数（可选）
 * @example
 * // 获取权限数据
 * fetchUserPermissions(function(permissions) {
 *   console.log('用户权限:', permissions);
 * });
 */
function fetchUserPermissions(callback, errorCallback) {
  $.ajax({
    type: "POST",
    data: JSON.stringify({}),
    url: '/api/pmsn/frame/user/get/permission',
    contentType: 'application/json',
    success: function (res) {
      if(res&&res.m==1002){
        location.href = `${window.location.origin}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
      }else
      if (res != null && res != "") {
        // 检查返回的数据结构
        if (res.m === 1 && Array.isArray(res.d)) {
          // 成功获取权限数据
          if (callback) callback(res.d);
        } else {
          console.error('API返回数据格式错误:', res);
          if (callback) callback([]);
        }
      } else {
        console.error('API返回数据为空');
        if (callback) callback([]);
      }
    },
    error: function (xhr, status, error) {
      console.error('获取权限数据失败:', error);
      if (errorCallback) {
        errorCallback(error);
      } else {
        if (callback) callback([]);
      }
    }
  });
}

/**
 * 初始化权限系统（从API获取数据）
 * @param {Function} callback - 回调函数，接收是否成功初始化的布尔值
 * @example
 * // 初始化权限系统
 * initPermissionSystem(function(success) {
 *   if (success) {
 *     console.log('权限系统初始化成功');
 *   }
 * });
 */
function initPermissionSystem(callback) {
  fetchUserPermissions(function(permissions) {
    if (permissions.length > 0) {
      window.permissionList = permissions;
      if (callback) callback(true);
    } else {
      if (callback) callback(false);
    }
  }, function(error) {
    console.error('初始化权限系统失败:', error);
    if (callback) callback(false);
  });
}

// 将函数挂载到全局作用域
window.checkPermission = checkPermission;
window.initPermissionSystem = initPermissionSystem;