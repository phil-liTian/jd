/*
卡券工具类
*/
var couponutil = {
    //按照指定要求格式化券码并返回（例："957058190331582"转为"9570 5819 0331 582"）
    vcodeFormat: function (vcode, option) {
        if (!vcode || vcode.length == 0) {
            return vcode;
        }
        option = option || {};
        var _option = {
            splitValue: option.splitValue || " ",  //分割符
            splitLength: option.splitLength || 4,  //按几个字符分割
            firstLength: option.firstLength || 3   //头部特殊保留几个字符（若不需要特殊保留，传 -1 即可）
        };
        if (_option.firstLength == -1) {
            _option.firstLength = 0;
        }
        if (vcode.length <= _option.firstLength) {
            return vcode;
        }
        if (vcode.length <= _option.splitLength || _option.splitLength <= 0) {
            return vcode;
        }
        var newVCode = "";
        if (_option.firstLength > 0) {
            newVCode = vcode.substr(0, _option.firstLength) + _option.splitValue;
        }
        var count = parseInt((vcode.length - _option.firstLength) / _option.splitLength);
        count = Math.ceil(count);
        for (var i = 0; i < count; i++) {
            var startIndex = i * _option.splitLength + _option.firstLength;
            newVCode += vcode.substr(startIndex, _option.splitLength);
            if (i + 1 < count) {
                newVCode += _option.splitValue;
            }
        }
        return newVCode;
    },
    //将格式化后的券码还原（例："9570 5819 0331 582"转为"957058190331582"）
    //vcode：需要还原格式的券码
    //splitValue：间隔格式
    vcodeDeroff: function (vcode, splitValue) {
        if (!vcode || vcode.length == 0) {
            return vcode;
        }
        var reg = new RegExp(splitValue, "gi");
        return vcode.replace(reg, "");
    }
}

window.couponutil = couponutil;