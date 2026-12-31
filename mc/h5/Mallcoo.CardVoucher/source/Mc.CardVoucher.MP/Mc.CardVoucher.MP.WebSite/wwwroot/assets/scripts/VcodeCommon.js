//券码操作帮助类
var vcodeCommon = function () {

    //券码按照指定字符进行分割
    function format(vcode_old, char) {
        var vcode = vcode_old.replace(/ |\ /gi, '');
        var newVCode = "";
        for (var i = 0; i < vcode.length; i++) {
            if (i % 4 == 0 && i > 0) {
                newVCode += char;
            }
            newVCode += vcode[i];
        }
        return newVCode;
    }

    //券码格式化还原
    function formatRestore(vcode) {
        return vcode.replace(/ |\s/g, "");
    }

    return {
        format: format,
        formatRestore: formatRestore
    }
}();