
var CustomerList = {
    getCustomer: function () {
        CustomerList.updateUrl("mobile", $("#mobile").val());
        
    },
    
    updateUrl: function (name,val) {
        var thisURL = document.location.href;

        // 如果 url中包含这个参数 则修改
        if (thisURL.indexOf(name + '=') > 0) {
            var v = Tools.GetParam(name);
            if (v != null) {
                // 是否包含参数
                thisURL = thisURL.replace(name + '=' + v, name + '=' + val);

            }
            else {
                thisURL = thisURL.replace(name + '=', name + '=' + val);
            }

        } // 不包含这个参数 则添加
        else {
            if (thisURL.indexOf("?") > 0) {
                thisURL = thisURL + "&" + name + "=" + val;
            }
            else {
                thisURL = thisURL + "?" + name + "=" + val;
            }
        }
        location.href = thisURL;
    }

}
$(function () {
    $('#btnSearch').click(function (e) {
        CustomerList.getCustomer();
    })
    if (!!Tools.GetParam("mobile")) {
        $("#mobile").val(Tools.GetParam("mobile"));
    }

})
