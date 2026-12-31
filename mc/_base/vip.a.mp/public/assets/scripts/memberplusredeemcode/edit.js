
var Edit = function () {

    var form = $('#form');
    var _MallID = $("#MallID").val();
    var _Saving = false;

    //保存
    var doSave = function () {

        var formJson = form.serializeObject();
        if (formJson.Content) {
            formJson.Content = encodeURIComponent(formJson.Content);
        }
        formJson.MallID = _MallID;
        formJson.SkuID = $("#PriceSpec").val();

        if (!validEx(formJson)) {
            _Saving = false;
            return;
        }
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(formJson),
            contentType: "application/json; charset=UTF-8",
            url: "/api/vip/MemberPlusRedeemCode/DoSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    App.showTips(res.Code === 1 ? "保存成功！" : res.Message, 1500, function () {
                        window.location.href = "/a/vip/MemberPlusRedeemCode/List?mallID=" + _MallID + "&groupID=" + Tools.GetParam('groupID');
                    });
                } else {
                    App.showTips(res.Message, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    //处理表单
    var handleForm = function () {

        //时间选择器
        laydate.render({
            elem: '#ExpireTime'
            , type: 'datetime'
            , min: getDateFormat(new Date())
            , ready: function (date) {
                if ($.trim($('#ExpireTime').val()) == '') {
                    this.dateTime.hours = 23;
                    this.dateTime.minutes = 59;
                    this.dateTime.seconds = 59;
                }
            }
        }); 
        $('#CardLevelID').on('change', function () {
            if ($(this).val()) {//判断是否选取prompt属性，无返回值；
                $('#PriceSpec').attr("disabled", "disabled");
                $('#PriceSpec').empty();
                $('#ValidTime').html('');
                var item;
                var rqData = {
                    mallID: 10008 || _MallID,
                    cardLevelID: $(this).val()
                };
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/vip/MemberPlusPriceSpec/GetSepsByCardLevel",
                    async: false,
                    success: function (res) {
                        item = res;
                    },
                    error: function (res) {
                        App.showTips("获取规格失败，请重试！");
                    }
                });
                var priceSpecs = item.Data;
                if (priceSpecs.length <= 0) {
                    $('#PriceSpec').html("<option value='0'>当前无可选择的价格规格！</option>");
                }
                else {
                    for (var i = 0; i < priceSpecs.length; i++) {
                        $('#PriceSpec').append("<option value=" +
                            priceSpecs[i].ID +
                            ">[" + priceSpecs[i].ID+"]" + priceSpecs[i].PriceSpecName + "</option>");
                    }
                    $("#PriceSpec").trigger("change");
                    $("#PriceSpec").removeAttr("disabled");
                }
                
            } else {
                $('#PriceSpec').val('');
            }
        });

        $('#PriceSpec').on('change', function () {
            if ($(this).val()) {//判断是否选取prompt属性，无返回值；
                if ($(this).val() <= 0) {
                    return;
                }
                var item;
                var rqData = {
                    mallID: _MallID,
                    SpecId: $(this).val()
                };
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/vip/MemberPlusPriceSpec/EditSpec",
                    async: false,
                    success: function (res) {
                        item = res;
                    },
                    error: function (res) {
                        App.showTips("获取规格失败，请重试！");
                    }
                });
                var priceSpec = item.Data;
                //时长
                var timePer = priceSpec.ValidDate.Year > 0 ? priceSpec.ValidDate.Year + "年" : "";
                timePer += priceSpec.ValidDate.Quarter > 0 ? priceSpec.ValidDate.Quarter + "季" : "";
                timePer += priceSpec.ValidDate.Month > 0 ? priceSpec.ValidDate.Month + "月" : "";
                $('#ValidTime').html(timePer);
            } else {
                $('#ValidTime').html('');
            }
        });

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave();
        });

    }

    var validEx = function (formJson) {
        var flag = false;
        var err = "";

        if (!formJson.Title || formJson.Title.length > 15) {
            err = "请输入标题，最多15个字!";
        }
        else if (formJson.Releaser.length > 10) {
            err = "发放人最多10个字!";
        } else if (util.isNullOrEmpty(formJson.ExpireTime)) {
            err = "请设置过期时间!";
        } else if (formJson.PriceSpec == undefined || formJson.PriceSpec <= 0) {
            err = "请选择价格规格！";
        } else if (formJson.Count > 10000 || formJson.Count < 1) {
            err = "请输入1-10000之间的整数数字!";
        } else {
            flag = true;
        }

        if (!flag) {
            App.showTips(err);
        }

        return flag;
    }

    return {
        init: function () {
            handleForm();
        },
    };
}();