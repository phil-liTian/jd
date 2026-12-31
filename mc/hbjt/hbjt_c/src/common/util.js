/**
 * js数值计算加法、乘法 调用：funCalc([1.02,3,4])
 * @param {*} arrList 参数数组
 * @param {*} operator 操作符：1加法 2乘法
 * @param {*} precision 精度 默认2位
 */
function funCalc(arrList, operator = 1, precision = 2) {
    if (arrList.length === 0) return 0;
    // 计算最大数度值,避免精度丢失，先扩大位数，再缩小
    let mPow = Math.pow(10, precision); // 默认2位小数
    let total = 0;
    if (operator == 2) {
        total = 1;
        mPow = 1;
    }
    for (const item of arrList) {
        let tem = 0;
        if (item) {
            tem = parseFloat(item) ?? 0; // parseFloat处理，转化失败时给0
            tem = !isNaN(tem) ? tem : 0; // 处理 NaN 情况
        }
        switch (operator) {
            case 1:
                total += tem * mPow;
                break;
            case 2:
                total *= tem * mPow;
                break;
            default:
                total += tem * mPow;
        }
    }
    return (total / mPow).toFixed(precision);
}


// 相乘，不四舍五入，向下取整
function multiplyDown(arrList, precision = 2) {
    if (arrList.length === 0) return 0;
    // 计算最大数度值,避免精度丢失，先扩大位数，再缩小
    let mPow = Math.pow(10, precision); // 默认2位小数
    let total = 1;
    mPow = 1;
    for (const item of arrList) {
        let tem = 0;
        if (item) {
            tem = parseFloat(item) ?? 0; // parseFloat处理，转化失败时给0
            tem = !isNaN(tem) ? tem : 0; // 处理 NaN 情况
        }
        total *= tem * mPow;
    }
    return (Math.floor((total / mPow) * 100) / 100).toFixed(precision)
}


/**
 ** 减法函数，用来得到精确的减法结果
 ** 调用：accSub(arg1,arg2)
 ** 返回值：arg1减去arg2的精确结果
 **/
function accSub(arg1, arg2) {
    let r1, r2, m, n;

    try {
        r1 = arg1.toString().split(".")[1].length;
    } catch (e) {
        r1 = 0;
    }
    try {
        r2 = arg2.toString().split(".")[1].length;
    } catch (e) {
        r2 = 0;
    }
    m = Math.pow(10, Math.max(r1, r2)); //last modify by deeka //动态控制精度长度
    n = (r1 >= r2) ? r1 : r2;
    return ((arg1 * m - arg2 * m) / m).toFixed(n);
}


//防抖
function debounce(fn, interval) {
    let timer;
    let gapTime = interval || 500;//间隔时间，如果interval不传，则默认500ms
    return function () {
        clearTimeout(timer);
        let context = this;
        let args = arguments;//保存此处的arguments，因为setTimeout是全局的，arguments不是防抖函数需要的。
        timer = setTimeout(function () {
            fn.call(context, args);
        }, gapTime);
    };
}

//节流
const throttle = (fn, delay) => {
    let oldDate = Date.now();
    let gapTime = delay || 1000;//间隔时间，则默认1000ms
    return function () {
        let args = arguments;
        let newDate = Date.now();
        let that = this;
        if (newDate - oldDate > gapTime) {
            fn.apply(that, args);
            //倘若时间差大于延长时间 就更新一次旧时间
            oldDate = Date.now();
        }
    }
}
export {
    debounce, throttle, funCalc, accSub, multiplyDown
}
