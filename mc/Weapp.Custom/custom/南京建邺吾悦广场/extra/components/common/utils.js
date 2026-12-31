/* 获取元素的宽高 */
export function getRect(context, selector) {
    return new Promise(resolve => {
        wx.createSelectorQuery()
            .in(context)
            .select(selector)
            .boundingClientRect()
            .exec((rect = []) => resolve(rect[0]));
    });
}
/* 判断是否存在 */
export function isDef(value) {
    return value !== undefined && value !== null;
}
/* 判断是否是数字 */
export function isNumber(value) {
    return /^\d+(\.\d+)?$/.test(value);
}
// 是否是对象
export function isObj(x) {
    const type = typeof x;
    return x !== null && (type === 'object' || type === 'function');
}
export function addUnit(value) {
    if (!isDef(value)) {
        return undefined;
    }
    value = String(value);
    return isNumber(value) ? `${value}px` : value;
}
export function requestAnimationFrame(cb) {
    const systemInfo = wx.getSystemInfoSync();
    if (systemInfo.platform === 'devtools') {
        return setTimeout(() => {
            cb();
        }, 1000 / 30);
    }
    return wx
        .createSelectorQuery()
        .selectViewport()
        .boundingClientRect()
        .exec(() => {
        cb();
    });
}
