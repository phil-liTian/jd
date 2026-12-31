var ConfigList = function() {
    var _list = {
        "qq": "qer",
        "aa": "123",
        "bb": "wer",
        "cc": "qer",
    };

    var getList = function () {
        $.ajax({
            url: "/WxOpserviceConfig/GetConfig",
            type: "get",
            dataType: "json",
            success: function(res) {
                if (res.Code == 1) {
                    _list = res.Data.KeyValues;
                } else {
                    _list = {};
                }
                var _html = "";
                for (var key in _list) {
                    _html +=
                        '<div class="row" id="'+key+'"> <div class="col-md-6 col-md-offset-2"> <div class="form-group"> <div class="col-md-4"> <input id="Key" type="text" placeholder="请输入Key值" class="form-control" value="' +
                        key +
                        '"> </div> <div class="col-md-5"> <input id="Value" type="text" placeholder="请输入Value值" class="form-control" value="' +
                        _list[key] +
                        '"> </div> <div class="col-md-3 icon_div"> <i class="icon-minus" onclick="deleteKey(\'' +
                        key +
                        '\')"></i> </div> </div> </div> </div>';
                }
                $("#listDiv").html(_html);
            },
            error: function() {
                alert("error")

            }
        })


    };
    var deleteKey = function(key) {
        delete _list[key];
        $("#" + key).remove();
    };
    var addKey = function() {
        var key = $("#KeyText").val();
        var val = $("#ValueText").val();
        if (key == "" || key == null) {
            showMsg("key值不能为空");
            return;
        }
        if (val == "" || val == null) {
            showMsg("value值不能为空");
            return;
        }
        if (!!_list[key]) {
            showMsg("key值不能重复");
            $("#KeyText").val("");
            return;
        }
        _list[key] = val;
        var _html = "";
        _html =
            '<div class="row" id="' +
            key +
            '"> <div class="col-md-6 col-md-offset-2"> <div class="form-group"> <div class="col-md-4"> <input id="Key" type="text" placeholder="请输入Key值" class="form-control" value="' +
            key +
            '"> </div> <div class="col-md-5"> <input id="Value" type="text" placeholder="请输入Value值" class="form-control" value="' +
            val +
            '"> </div> <div class="col-md-3 icon_div"> <i class="icon-minus" onclick="deleteKey(\'' +
            key +
            '\')"></i> </div> </div> </div> </div>';
        $("#listDiv").append(_html);
        $("#KeyText").val("");
        $("#ValueText").val("");


    };
    var setConfig = function() {
        var inputs = $("#listDiv input");
        var Alllist = {};
        var key = "";
        var isRelay = false;
       
        inputs.each(e => {
            if (e % 2 == 0) {
                key = inputs[e].value.trim();
                if (!!Alllist[key]) {
                    isRelay = true;
                    return;
                }
            } else {
                Alllist[key] = inputs[e].value.trim();
            }

        });
        if (isRelay) {
            showMsg("key值重复,请检查!");
            return;
        }
        var addkey = $("#KeyText").val();
        var addvalue = $("#ValueText").val();
        if (addkey.trim() != "" && addvalue.trim() != "") {
            if (!!Alllist[addkey]) {
                showMsg("key值重复,请检查!");
                return;
            } else {
                Alllist[addkey] = addvalue;
            }
        }
        $.ajax({
            url: "/WxOpserviceConfig/SetCofig",
            type: "post",
            data: {
                KeyValues: Alllist
            },
            dataType: "json",
            success: function (res) {
                if (res.Code == 1) {
                    showMsg("保存成功");
                    getList();
                    $("#KeyText").val("");
                    $("#ValueText").val("");
                } else {
                    showMsg(res.Message);
                }

            },
            error: function () {
                alert("error")

            }
        })

    }
    return {
        init: function () {
            getList();
            window.deleteKey = deleteKey;
            window.addKey = addKey;
            window.setConfig = setConfig;
        },
    };

}();
function showMsg(msg) {
    if (msg) {
        App.showTips(msg, 3000, function () {

        });
    }
}