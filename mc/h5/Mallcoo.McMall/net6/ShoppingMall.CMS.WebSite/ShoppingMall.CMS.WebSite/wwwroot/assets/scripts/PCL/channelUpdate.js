(function () {
    var flag = true;

    //正在使用的运费模板记录
    var last_deliverID = 0;

    function init() {
        last_deliverID = parseInt($("#last_deliverID").val());
        commentKeyup();
        dTInit();
        IsCrossBroderShow();

        $('input[type=radio][name=sourceType]').change(function () {
            dTInit();
            IsCrossBroderShow();
        });
    }

    //显示/隐藏跨境交易配置
    function IsCrossBroderShow() {
        var sourceType = $("input[name='sourceType']:checked").val();
        if (sourceType == 7 || sourceType == 8) {
            $("#div_IsCrossBorderTran").show();
        }
        else {
            $("#div_IsCrossBorderTran").hide();
        }
    }

    //运费模板初始化 PCLChannel/GetDeliverTemplates
    function dTInit() {
        var sourceType = $("input[name='sourceType']:checked").val();

        $('#select_Deliver').empty();
        $('#select_Deliver').html("<option value='0'>请选择</option>");
        var url = "/PCLChannel/GetDeliverTemplates";
        if (isGroup) {
            url = "/PCL/PCLChannel/GetDeliverTemplatesForGroup";
        }
        $.ajax({
            type: "POST",
            data: {
                sourceType: sourceType,
                groupID: groupId
            },
            url: urlChange(url),
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    if (res != null && res.model != "") {
                        for (var i = 0; i < res.model.length; i++) {
                            if (res.model[i].ID == last_deliverID) {
                                $('#select_Deliver').append("<option selected value=" +
                                    res.model[i].ID +
                                    ">" +
                                    res.model[i].Name +
                                    "</option>");
                            }
                            else {
                                $('#select_Deliver').append("<option value=" +
                                    res.model[i].ID +
                                    ">" +
                                    res.model[i].Name +
                                    "</option>");
                            }
                        }
                    }
                }
            },
            error: function (res) {
                App.showTips("查询运费模板失败，请重试!");
            }
        });
    }

    //备注 文本框的输入限制
    function commentKeyup() {
        $('#Comment').keyup(function () {

            var len = $(this).val().length;
            if (len <= 200) {
                $('#LengthLimitLabel').css({ "color": "inherit" });
                $('#LengthLimitLabel').text(len + "/200");
            } else {
                $('#LengthLimitLabel').text("超出字数限制！");
                $('#LengthLimitLabel').css({ "color": "red" });
            }
        });
    };

    $("input[name='IsCrossBorderTran']").click(function () {
        var isCrossBorderTran = $('input:radio[name="IsCrossBorderTran"]:checked').val();
        if (isCrossBorderTran == 'false') {
            $("#CrossBorderTranDiv").hide();
        } else {
            $("#CrossBorderTranDiv").show();
        }
    });

    //提交数据（新增/编辑）
    function addOrUpdate() {
        if (!flag) { return false; }

        var data = $("#form1").ToMVCData();

        var val = $('input:radio[name="sourceType"]:checked').val();
        if (val != null) {
            data.SourceType = val;
        }

        //运费模板变更提示
        if (last_deliverID > 0 && last_deliverID != parseInt(data.DeliverTemplateID)) {
            App.showConfirm({
                msg: "更改渠道运费模板后，所有关联该渠道的商品物流信息同步更改，请谨慎操作！", yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                    postData(data);
                }, cancelBtnShow: true
            });
        }
        else {
            postData(data);
        }

        return false;
    };

    function postData(data) {
        data.Name = $("#Name").val();
        data.Comment = $.trim($("#Comment").val());
        flag = false;
        var url = "/PCL/PCLChannel/AddUpdateChannel";
        if (isGroup) {
            url = "/PCL/PCLChannel/AddUpdateChannelForGroup";
        }
        $.ajax({
            type: "post",
            url: url,
            data: data,
            traditional: true,
            success: function (result) {
                if (result.AlertMessage) {
                    App.showTips(result.AlertMessage, 2500);
                } else {
                    last_deliverID = parseInt(data.DeliverTemplateID);
                    var msg = "添加成功";
                    if (data.ID && data.ID > 0) { msg = "编辑成功" };
                    App.showTips(msg, 2500, location.reload);
                }
                flag = true;
            },
            error: function () {
                flag = true;
            }
        });
    }

    var channelUpdate = function () {
        return {
            init: init,
            addOrUpdate: addOrUpdate
        };
    }

    window.channelUpdate = new channelUpdate();
})();