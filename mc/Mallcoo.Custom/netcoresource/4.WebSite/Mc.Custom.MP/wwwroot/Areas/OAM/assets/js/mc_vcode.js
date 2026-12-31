var mcVCode = {
    obj:null,
    init: function () {
        var _that = this;
        this.obj.bind('input propertychange', function () {
            $(this).val(_that._format($(this).val(), '-'));
        });
    },
    /**
     * 对券码格式进行整形
     */
    _format: function (vcode_old, char) {
        var vcode = vcode_old.replace(/-|\ /gi, '');
        var newVCode = "";
        for (var i = 0; i < vcode.length; i++) {
            if (i % 4 == 0 && i > 0) {
                newVCode += char;
            }
            newVCode += vcode[i];
        }
        return newVCode;
    },
    /**
     * 展示券码
     */
    presentation: function () {
        return this._format(this.val(), ' ');
    },

    /**
     * 返回真正的券码
     */
    getValue: function () {
        return this.obj.val().replace(/-|\ /gi, '');
    },
    /**
     * 设置券码
     */
    setValue: function (vcode_old) {
        this.obj.val(this._format(vcode_old, '-'));
    },
    /**
    * 返回格式化的券码
    */
    getFormatValue: function () {
        return this.obj.val();
    },
};