/**
 * 公共工具函数库
 * 用于服务端变量迁移到前端后的数据处理
 * 
 * @author Holmes
 * @since 2026-05-11
 */

/**
 * 获取 URL 参数
 * @param {string} name - 参数名
 * @param {string|null} [defaultValue=null] - 默认值
 * @returns {string|null} 参数值或默认值
 * 
 * @example
 * // URL: ?mallID=1&shopID=S001
 * getUrlParam('mallID') // '1'
 * getUrlParam('notexist', 'default') // 'default'
 * getUrlParam('notexist') // null
 */
function getUrlParam(name, defaultValue) {
    if (defaultValue === undefined) {
        defaultValue = null;
    }
    
    var search = window.location.search;
    if (!search) {
        return defaultValue;
    }
    
    // 使用 URLSearchParams (现代浏览器)
    if (typeof URLSearchParams !== 'undefined') {
        var urlParams = new URLSearchParams(search);
        var value = urlParams.get(name);
        return value !== null ? value : defaultValue;
    }
    
    // 降级方案: 使用正则解析 (兼容旧浏览器)
    var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i');
    var result = search.substr(1).match(reg);
    if (result !== null) {
        return decodeURIComponent(result[2]);
    }
    
    return defaultValue;
}

/**
 * 获取所有 URL 参数
 * @returns {Object} 参数对象
 * 
 * @example
 * // URL: ?mallID=1&shopID=S001
 * getAllUrlParams() // { mallID: '1', shopID: 'S001' }
 */
function getAllUrlParams() {
    var params = {};
    var search = window.location.search;
    
    if (!search) {
        return params;
    }
    
    // 使用 URLSearchParams (现代浏览器)
    if (typeof URLSearchParams !== 'undefined') {
        var urlParams = new URLSearchParams(search);
        urlParams.forEach(function(value, key) {
            params[key] = value;
        });
        return params;
    }
    
    // 降级方案: 使用正则解析 (兼容旧浏览器)
    var pairs = search.substr(1).split('&');
    for (var i = 0; i < pairs.length; i++) {
        var pair = pairs[i].split('=');
        if (pair.length === 2) {
            params[decodeURIComponent(pair[0])] = decodeURIComponent(pair[1]);
        }
    }
    
    return params;
}

/**
 * 填充表单数据到 DOM 元素
 * 支持嵌套对象属性 (如 bonusClearConfig.ID)
 * 
 * @param {Object} data - 数据对象
 * @param {string} [prefix=''] - 字段名前缀（用于嵌套对象）
 * 
 * @example
 * // 简单对象
 * var data = { ID: 1, Name: 'Test', IsEnable: true };
 * fillFormData(data);
 * 
 * // 嵌套对象
 * var config = { ID: 1, DisplayMonthCount: 12 };
 * fillFormData(config, 'bonusClearConfig');
 */
function fillFormData(data, prefix) {
    if (!data || typeof data !== 'object') {
        return;
    }
    
    if (prefix === undefined) {
        prefix = '';
    }
    
    Object.keys(data).forEach(function(key) {
        var value = data[key];
        
        // 跳过 null 和 undefined
        if (value === null || value === undefined) {
            return;
        }
        
        // 跳过函数和对象 (非数组)
        if (typeof value === 'function' || (typeof value === 'object' && !Array.isArray(value))) {
            return;
        }
        
        var fieldName = prefix ? prefix + '.' + key : key;
        
        // 查找字段: 先按完整 name，再按简短 name，最后按 id
        var $field = $('[name="' + fieldName + '"]');
        if ($field.length === 0) {
            $field = $('[name="' + key + '"]');
        }
        if ($field.length === 0) {
            $field = $('#' + key);
        }
        
        // 如果找不到表单字段，尝试填充显示元素
        if ($field.length === 0) {
            var $display = $('[data-field="' + key + '"], .form-control-static[data-key="' + key + '"]');
            if ($display.length > 0) {
                $display.text(value);
            }
            return;
        }
        
        // 根据元素类型填充
        if ($field.is(':checkbox')) {
            $field.prop('checked', Boolean(value));
        } else if ($field.is(':radio')) {
            $field.filter('[value="' + value + '"]').prop('checked', true);
        } else if ($field.is('select')) {
            $field.val(value).trigger('change');
        } else {
            // input, textarea
            $field.val(value);
        }
    });
}

/**
 * 填充隐藏字段
 * @param {string} fieldId - 字段 ID
 * @param {string|number} value - 值
 * 
 * @example
 * fillHiddenField('MallID', '1');
 */
function fillHiddenField(fieldId, value) {
    $('#' + fieldId).val(value);
}

/**
 * 统一的 API 错误处理
 * @param {Object} error - jQuery AJAX 错误对象
 * @param {string} [message='数据加载失败'] - 自定义错误消息
 * 
 * @example
 * $.ajax({
 *     url: '/api/data',
 *     error: function(err) {
 *         handleApiError(err, '加载数据失败');
 *     }
 * });
 */
function handleApiError(error, message) {
    if (message === undefined) {
        message = '数据加载失败';
    }
    
    console.error('[API Error]', error);
    
    var errorMsg = message;
    
    // 尝试从响应中提取错误消息
    if (error && error.responseJSON && error.responseJSON.message) {
        errorMsg = error.responseJSON.message;
    } else if (error && error.statusText) {
        errorMsg = error.statusText;
    }
    
    // 使用项目的提示方法
    if (typeof App !== 'undefined' && App.showTips) {
        App.showTips(errorMsg);
    } else if (typeof alert !== 'undefined') {
        alert(errorMsg);
    }
}

/**
 * 检查必要参数是否存在
 * @param {string[]} requiredParams - 必要参数名数组
 * @returns {boolean} 是否所有参数都存在
 * 
 * @example
 * if (!checkRequiredParams(['mallID', 'shopID'])) {
 *     return; // 缺少必要参数，已提示用户
 * }
 */
function checkRequiredParams(requiredParams) {
    if (!Array.isArray(requiredParams)) {
        return true;
    }
    
    var missing = [];
    
    for (var i = 0; i < requiredParams.length; i++) {
        var param = requiredParams[i];
        if (!getUrlParam(param)) {
            missing.push(param);
        }
    }
    
    if (missing.length > 0) {
        var msg = '缺少必要参数: ' + missing.join(', ');
        console.error(msg);
        
        if (typeof App !== 'undefined' && App.showTips) {
            App.showTips(msg);
        } else if (typeof alert !== 'undefined') {
            alert(msg);
        }
        
        return false;
    }
    
    return true;
}

/**
 * 设置全局变量 (用于模板中的变量)
 * @param {string} name - 变量名
 * @param {*} value - 变量值
 * 
 * @example
 * setGlobalVar('crmType', 1);
 * // 后续可使用 window.crmType
 */
function setGlobalVar(name, value) {
    window[name] = value;
}

/**
 * 延迟执行函数
 * @param {Function} fn - 要执行的函数
 * @param {number} [delay=0] - 延迟时间(毫秒)
 * 
 * @example
 * delayExec(function() {
 *     console.log('延迟执行');
 * }, 100);
 */
function delayExec(fn, delay) {
    if (delay === undefined) {
        delay = 0;
    }
    setTimeout(fn, delay);
}

/**
 * 根据文件URL和类型获取大文件路径
 * 用于处理文件URL，将其转换为指定基础路径下的新路径
 * 
 * @param {string} fileUrl - 原始文件URL
 * @param {number} fileType - 文件类型 (1: 图片文件, 2: 视频文件)
 * @param {string} [fileResizePath] - 图片文件基础路径 (对应 _fileResizePath)
 * @param {string} [videoFileResizePath] - 视频文件基础路径 (对应 _videoFileResizePath)
 * @returns {string} 转换后的文件路径，如果参数无效则返回空字符串
 * 
 * @example
 * // 图片文件处理
 * getBigFileByUrl('http://example.com/path/image.jpg', 1, '/resize', '/video')
 * // 返回: '/resize/http://example.com/pathimage.jpg'
 * 
 * // 视频文件处理
 * getBigFileByUrl('http://example.com/path/video.mp4', 2, '/resize', '/video')
 * // 返回: '/video/http://example.com/pathvideo.mp4'
 * 
 * // 无效参数
 * getBigFileByUrl('', 1, '/resize', '/video') // 返回: ''
 * getBigFileByUrl('image.jpg', 3, '/resize', '/video') // 返回: ''
 */
function getBigFileByUrl(fileUrl, fileType, fileResizePath, videoFileResizePath) {
    var text = 'http://oss/';
    
    // 根据文件类型选择基础路径
    // switch (fileType) {
    //     case 1:
    //         text = Site_BigFilePath || '';
    //         break;
    //     case 2:
    //         text = videoFileResizePath || '';
    //         break;
    //     default:
    //         // 保持原逻辑，不设置text
    //         break;
    // }
    
    var result = '';
    
    // 检查输入参数有效性
    if (fileUrl && text) {
        // 确保基础路径以"/"结尾
        if (text.charAt(text.length - 1) !== '/') {
            text += '/';
        }
        
        try {
            // 获取文件扩展名
            var lastDotIndex = fileUrl.lastIndexOf('.');
            if (lastDotIndex === -1) {
                return result; // 没有扩展名，返回空字符串
            }
            var extension = fileUrl.substring(lastDotIndex);
            
            // 查找第一个"/"的位置
            var num = fileUrl.indexOf('/');
            if (num > 0) {
                // 获取域名部分（第一个"/"之前的部分）
                var value = fileUrl.substring(0, num);
                
                // 获取路径部分（去掉域名和扩展名）
                var text2 = fileUrl.substring(num);
                text2 = text2.replace(/\//g, '').replace(extension, '');
                
                // 构建结果路径
                result = text + value + '/' + text2 + extension;
            }
        } catch (e) {
            // 异常处理：保持原逻辑，返回空字符串
            console.error('[getBigFileByUrl] Error:', e);
        }
        
        return result;
    }
    
    return result;
}