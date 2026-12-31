(function () {
    window.convertToBonus = convertToBonus;
    window.converyToNoBonus = converyToNoBonus;
    //根据用户输入的 总价 和 需支付金额，按照比例计算出需要扣除的 积分
    //e：当前输入的文本框对象
    function convertToBonus(e) {
        if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) {
            return false;
        }
        var groupPriceEle = $(e).parent().find("input[name='groupPrice']"); //当前行的 总价Input
        var priceEle = $(e).parent().find("input[name='price']");   //当前行的的 需支付Input
        var pointEle = $(e).parent().find("input[name='point']");   ////当前行的 积分Input
        var marketPriceEle = $(e).parent().parent().find("td[name='marketPrice']");   ////当前行的 成本Input

        var marketPrice = getTdPrice(marketPriceEle);
        var groupPrice = getNowPrice(groupPriceEle);
        var price = getNowPrice(priceEle);

        if (groupPrice > marketPrice) {
            setInputVal(groupPriceEle, marketPrice);
            setInputVal(priceEle, marketPrice);
            setInputVal(pointEle, 0);
            App.showTips("拼团价金额 不能大于 该规格的销售价", 1500);
            return false;
        }

        if (price > groupPrice) {
            setInputVal(priceEle, groupPrice);
            setInputVal(pointEle, 0);
            App.showTips("需支付金额 不能大于 该规格的拼团价", 1500);
            return false;
        }
       
        //if (groupPrice <= 0) {
        //    alert("销售价 必须大于 0");
        //    return false;
        //}

        //重新设置 需支付 金额
        price = setPrice(priceEle, groupPrice, price);

        //（总价 - 需支付） / 每xx元 * 换算的xx积分，结果向上取整
        var point = accMul(accDivied((accSub(groupPrice, price)), productMoney), productBonus);
        point = Math.ceil(point);
        setInputVal(pointEle, point);
    }

    function converyToNoBonus(e) {
        if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) {
            return false;
        }

        var groupPriceEle = $(e).parent().find("input[name='groupPrice']"); //当前行的 总价Input
        var priceEle = $(e).parent().find("input[name='price']");   //当前行的的 需支付Input
        var pointEle = $(e).parent().find("input[name='point']");   ////当前行的 积分Input
        var marketPriceEle = $(e).parent().parent().find("td[name='marketPrice']");

        var marketPrice = getTdPrice(marketPriceEle);
        var groupPrice = getNowPrice(groupPriceEle);
        //var price = getNowPrice(priceEle);
       
        if (groupPrice <= 0) {
            App.showTips("拼团价 必须大于 0",1500);
            return false;
        }
        if (groupPrice > marketPrice) {
            setInputVal(groupPriceEle, marketPrice);
            setInputVal(priceEle, marketPrice);
            setInputVal(pointEle, 0);
            App.showTips("拼团价金额 不能大于 该规格的销售价", 1500);
            return false;
        }
        //重新设置 需支付 金额
        price = setPrice(priceEle, groupPrice, groupPrice);

        //（总价 - 需支付） / 每xx元 * 换算的xx积分，结果向上取整
        var point = accMul(accDivied((accSub(groupPrice, price)), productMoney), productBonus);
        point = Math.ceil(point);
        setInputVal(pointEle, point);
    }

    //根据 总价 设置 需支付 的金额
    function setPrice(priceEle, groupPrice, price) {
        //当输入 需支付为0 时，按照全积分计算（积分可能有小数，向上取整）
        if (price > 0) {
            //当 总价 小于 1 时，不计算积分，全部用 金额支付
            if (groupPrice < 1) {
                price = groupPrice;
            }
            //当 总价 大于等于 1 时，需支付 金额必须要是包括 总价 小数 的数值，因为必须要保证最后计算的 积分 必须是整数
            else {
                var groupPriceStr = groupPrice + "";

                //获取 总价 的小数部分
                var groupPriceDecimal = 0;
                if (groupPriceStr.indexOf(".") >= 0) {
                    groupPriceDecimal = parseFloat("0." + groupPriceStr.split(".")[1]);
                }

                //如果总数有小数，则直接将小数放到 需支付 金额里面
                if (groupPriceDecimal > 0) {
                    price = accAdd(Math.floor(price), groupPriceDecimal)
                }
                //如果没有小数，则 需支付 也不能有小数
                else {
                    price = Math.floor(price);
                }
            }
        } 

        setInputVal(priceEle, price);
        return price;
    }

    //设置 input 文本框的值
    function setInputVal(ele, value) {
        ele.val(value);
        if (typeof (guigeData) == "undefined" || !guigeData || guigeData.length == 0) { return; }

        var name = ele.attr("name");
        var index = ele.parents('tr').index();
        if (index < 0) { return; }
        if (name == "price") {
            guigeData[ele.parents('tr').index()].price = value;
        }
        else if (name == "point") {
            guigeData[ele.parents('tr').index()].point = value;
        }
    }

    //获取指定的 groupPrice/price 并转换为可使用 Float 类型
    function getNowPrice(ele) {
        var nowPrice = ele.val();
        if (!nowPrice || nowPrice == "") {
            nowPrice = 0;
        }
        else {
            nowPrice = parseFloat(nowPrice);
        }
        return nowPrice;
    }
    //获取指定的值并转换为可使用 Float 类型
    function getTdPrice(ele) {
        var tdPrice = ele.text();
        if (!tdPrice || tdPrice == "") {
            tdPrice = 0;
        }
        else {
            tdPrice = parseFloat(tdPrice);
        }
        return tdPrice;
    }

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
})();

