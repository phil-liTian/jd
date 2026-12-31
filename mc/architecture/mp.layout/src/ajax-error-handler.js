/**
 * jQuery Ajax 异常请求处理模块
 */

import { DOMAIN_I0, DOMAIN_MPRES } from './config.js';

// jQuery 全局变量
let $jQ = null;

// 加载 jQuery 的 Promise
let jqueryLoadPromise = null;

/**
 * 动态加载 jQuery
 * @returns {Promise<jQuery>}
 */
export function loadJQuery() {
  if ($jQ) {
    return Promise.resolve($jQ);
  }

  if (jqueryLoadPromise) {
    return jqueryLoadPromise;
  }

  jqueryLoadPromise = new Promise((resolve, reject) => {
    // 检查是否已经加载
    if (window.jQuery) {
      $jQ = window.jQuery;
      resolve($jQ);
      return;
    }

    // 创建 script 标签加载 jQuery
    const script = document.createElement('script');
    script.src = `${DOMAIN_I0}/public/cms/mp/plugins/jquery-3.1.0.min.js`;
    script.async = true;
    
    script.onload = () => {
      $jQ = window.jQuery;
      console.log('jQuery loaded successfully, version:', $jQ.fn.jquery);
      resolve($jQ);
    };

    script.onerror = (error) => {
      console.error('Failed to load jQuery:', error);
      reject(new Error('Failed to load jQuery'));
    };

    document.head.appendChild(script);
  });

  return jqueryLoadPromise;
}

/**
 * 获取已加载的 jQuery 实例
 * @returns {jQuery|null}
 */
export function getJQuery() {
  return $jQ;
}

/**
 * 初始化 jQuery Ajax 全局错误处理
 * 处理 jQuery 发起的请求中的异常情况
 */
export function initJQueryAjaxHandler() {
  if (!$jQ) {
    console.warn('jQuery not loaded yet, cannot initialize ajax handler');
    return;
  }

  // 设置 jQuery Ajax 全局配置
  $jQ.ajaxSetup({
    // 处理 401/403 等认证错误
    statusCode: {
      401: function() {
        console.error('jQuery AJAX: Unauthorized (401)');
        // 可以触发重新登录逻辑
        handleAuthError();
      },
      403: function() {
        console.error('jQuery AJAX: Forbidden (403)');
        handleAuthError();
      }
    }
  });

  // 全局 AJAX 错误处理
  $jQ(document).ajaxError(function(event, jqXHR, ajaxSettings, thrownError) {
    
    console.error('jQuery AJAX Error:', {
      status: jqXHR.status,
      statusText: jqXHR.statusText,
      url: ajaxSettings.url,
      error: thrownError
    });

    // 处理 HTTP 错误状态码
    if (jqXHR.status >= 400) {
      handleHttpError(jqXHR);
    }
  });

  // 全局 AJAX 成功处理（用于处理业务逻辑错误，如后端返回的 m=1 或 Code=1 错误）
  $jQ(document).ajaxSuccess(function(event, jqXHR, ajaxSettings, data) {
    // 开发环境跳过登录跳转
    if (import.meta.env.DEV) {
      return;
    }
    // 检查业务逻辑错误
    if (data && typeof data === 'object') {
      if (data.m > 1 ) {
        if ( data.m === 1002 ) {
          
          // 跳转到登录页面
          const currentOrigin = window.location.origin;
          const currentPath = window.location.href;
          window.location.href = `${currentOrigin}/a/passport/login?callbackUrl=${encodeURIComponent(currentPath)}`;
        } else
        // 业务错误，使用 MpGoHandle 处理
        if (typeof MpGoHandle !== 'undefined' && MpGoHandle.init) {
          MpGoHandle.init(data);
        }
      }
    }
  });
}

/**
 * 处理认证错误
 */
function handleAuthError() {
  // 触发自定义认证错误事件
  window.dispatchEvent(new CustomEvent('mp-auth-error', {
    detail: { type: 'auth' }
  }));
}

/**
 * 处理 HTTP 错误
 * @param {Object} jqXHR - jQuery XMLHttpRequest 对象
 */
function handleHttpError(jqXHR) {
  // 触发自定义 HTTP 错误事件
  window.dispatchEvent(new CustomEvent('mp-http-error', {
    detail: {
      status: jqXHR.status,
      statusText: jqXHR.statusText,
      response: jqXHR.responseJSON || jqXHR.responseText
    }
  }));
}

/**
 * 加载外部状态脚本
 */
export function loadStatusScript() {
  const script = document.createElement('script');
  script.src = `${DOMAIN_MPRES}/mp/js/status.js?1779262444710`;
  script.async = true;
  document.head.appendChild(script);
}

/**
 * 初始化 jQuery（加载并设置异常处理）
 * @returns {Promise<jQuery>}
 */
export async function initJQuery() {
  // 加载外部 status.js 脚本
  loadStatusScript();
  const jq = await loadJQuery();
  initJQueryAjaxHandler();
  return jq;
}