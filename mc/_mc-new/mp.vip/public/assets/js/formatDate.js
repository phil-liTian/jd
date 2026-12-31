/**
 * 日期时间格式化工具
 * @param {Date|string|number} date - 日期对象、日期字符串或时间戳
 * @param {string} format - 格式字符串，默认为 'yyyy-MM-dd HH:mm:ss'
 * @returns {string} 格式化后的日期字符串
 * @example
 * formatDate(new Date(), 'yyyy-MM-dd HH:mm:ss')
 * formatDate('2024-01-01', 'yyyy年MM月dd日')
 * formatDate(1704067200000, 'MM/dd/yyyy')
 */
function formatDate(date, format) {
    if (!date) return '';
    
    // 处理不同类型的输入
    let d;
    if (date instanceof Date) {
        d = date;
    } else if (typeof date === 'string') {
        d = new Date(date);
    } else if (typeof date === 'number') {
        // 处理时间戳（可能是秒或毫秒）
        d = new Date(date.toString().length === 10 ? date * 1000 : date);
    } else {
        return '';
    }
    
    // 验证日期有效性
    if (isNaN(d.getTime())) return '';
    
    // 默认格式
    format = format || 'yyyy-MM-dd HH:mm:ss';
    
    const year = d.getFullYear();
    const month = d.getMonth() + 1;
    const day = d.getDate();
    const hour = d.getHours();
    const minute = d.getMinutes();
    const second = d.getSeconds();
    
    // 格式化函数
    const padZero = (num) => num < 10 ? '0' + num : num.toString();
    
    // 替换格式字符串
    const formatted = format
        .replace(/yyyy/g, year.toString())
        .replace(/MM/g, padZero(month))
        .replace(/dd/g, padZero(day))
        .replace(/HH/g, padZero(hour))
        .replace(/mm/g, padZero(minute))
        .replace(/ss/g, padZero(second));
    
    return formatted;
}

// 将函数挂载到全局作用域
window.formatDate = formatDate;