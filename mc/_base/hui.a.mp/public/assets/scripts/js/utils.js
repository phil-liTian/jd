/**
 * 从URL查询字符串中获取指定参数的值
 * @param {string} paramName - 参数名称
 * @param {string} [searchString] - 查询字符串，默认为location.search
 * @returns {string|null} - 参数值，如果不存在则返回null
 * @example
 * // 假设URL是: ?mallID=10008&groupID=1&ID=1123
 * getQueryParam('ID');     // 返回: "1123"
 * getQueryParam('mallID'); // 返回: "10008"
 * getQueryParam('groupID');// 返回: "1"
 */
function getQueryParam(paramName, searchString) {
    // 如果没有提供searchString，使用location.search
    const search = searchString || window.location.search;
    
    // 创建URLSearchParams对象
    const urlParams = new URLSearchParams(search);
    
    // 获取参数值
    return urlParams.get(paramName);
}

// 将函数挂载到全局作用域
window.getQueryParam = getQueryParam;