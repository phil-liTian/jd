/**
 * 
 * 2020-12-03 21:00:00
 * 用于价格的精准计算
 * 主要用于如销售价转成需支付价与积分
 * (此方法是从priceUtil.js中Copy出来的)
 * 
 * */

var calculationUtil = function () {
    //加法，用来得到精确的减法结果
    function accAdd(arg1, arg2) {
        var r1, r2, m;
        try { r1 = arg1.toString().split(".")[1].length } catch (e) { r1 = 0 }
        try { r2 = arg2.toString().split(".")[1].length } catch (e) { r2 = 0 }
        m = Math.pow(10, Math.max(r1, r2))
        return (Math.round(arg1 * m) + Math.round(arg2 * m)) / m
    }
    //减法，用来得到精确的减法结果
    function accSub(arg1, arg2) {
        var r1, r2, m, n;
        try { r1 = arg1.toString().split(".")[1].length } catch (e) { r1 = 0 }
        try { r2 = arg2.toString().split(".")[1].length } catch (e) { r2 = 0 }
        m = Math.pow(10, Math.max(r1, r2));
        n = (r1 >= r2) ? r1 : r2;
        return ((arg1 * m - arg2 * m) / m).toFixed(n);
    }

    //乘法，用来得到精确的乘法结果
    function accMul(arg1, arg2) {
        var n, n1, n2, s, s1, s2, ps;

        s1 = arg1.toString();
        ps = s1.split('.');
        n1 = ps[1] ? ps[1].length : 0;

        s2 = arg2.toString();
        ps = s2.split('.');
        n2 = ps[1] ? ps[1].length : 0;

        n = n1 + n2;
        s = Number(s1.replace('.', '')) * Number(s2.replace('.', ''));
        s = s.toString().movePoint(-n);
        return Number(s);
    }

    function accDivied(arg1, arg2) {
        var n, n1, n2, s, s1, s2, ps;

        s1 = arg1.toString();
        ps = s1.split('.');
        n1 = ps[1] ? ps[1].length : 0;

        s2 = arg2.toString();
        ps = s2.split('.');
        n2 = ps[1] ? ps[1].length : 0;

        n = n1 - n2;
        s = Number(s1.replace('.', '')) / Number(s2.replace('.', ''));
        s = s.toString().movePoint(-n);
        return Number(s);

    }
    /** 
     * 左补齐字符串 
     *  
     * @param nSize 
     *            要补齐的长度 
     * @param ch 
     *            要补齐的字符 
     * @return 
     */
    String.prototype.padLeft = function (nSize, ch) {
        var len = 0;
        var s = this ? this : "";
        ch = ch ? ch : '0';// 默认补0  

        len = s.length;
        while (len < nSize) {
            s = ch + s;
            len++;
        }
        return s;
    }

    /** 
     * 右补齐字符串 
     *  
     * @param nSize 
     *            要补齐的长度 
     * @param ch 
     *            要补齐的字符 
     * @return 
     */
    String.prototype.padRight = function (nSize, ch) {
        var len = 0;
        var s = this ? this : "";
        ch = ch ? ch : '0';// 默认补0  

        len = s.length;
        while (len < nSize) {
            s = s + ch;
            len++;
        }
        return s;
    }
    /** 
     * 左移小数点位置（用于数学计算，相当于除以Math.pow(10,scale)） 
     *  
     * @param scale 
     *            要移位的刻度 
     * @return 
     */
    String.prototype.movePointLeft = function (scale) {
        var s, s1, s2, ch, ps, sign;
        ch = '.';
        sign = '';
        s = this ? this : "";

        if (scale <= 0) return s;
        ps = s.split('.');
        s1 = ps[0] ? ps[0] : "";
        s2 = ps[1] ? ps[1] : "";
        if (s1.slice(0, 1) == '-') {
            s1 = s1.slice(1);
            sign = '-';
        }
        if (s1.length <= scale) {
            ch = "0.";
            s1 = s1.padLeft(scale);
        }
        return sign + s1.slice(0, -scale) + ch + s1.slice(-scale) + s2;
    }
    /** 
     * 右移小数点位置（用于数学计算，相当于乘以Math.pow(10,scale)） 
     *  
     * @param scale 
     *            要移位的刻度 
     * @return 
     */
    String.prototype.movePointRight = function (scale) {
        var s, s1, s2, ch, ps;
        ch = '.';
        s = this ? this : "";

        if (scale <= 0) return s;
        ps = s.split('.');
        s1 = ps[0] ? ps[0] : "";
        s2 = ps[1] ? ps[1] : "";
        if (s2.length <= scale) {
            ch = '';
            s2 = s2.padRight(scale);
        }
        return s1 + s2.slice(0, scale) + ch + s2.slice(scale, s2.length);
    }
    /** 
     * 移动小数点位置（用于数学计算，相当于（乘以/除以）Math.pow(10,scale)） 
     *  
     * @param scale 
     *            要移位的刻度（正数表示向右移；负数表示向左移动；0返回原值） 
     * @return 
     */
    String.prototype.movePoint = function (scale) {
        if (scale >= 0)
            return this.movePointRight(scale);
        else
            return this.movePointLeft(-scale);
    }

    return {
        accAdd:accAdd,
        accSub:accSub,
        accMul:accMul,
        accDivied:accDivied,
    };
}();