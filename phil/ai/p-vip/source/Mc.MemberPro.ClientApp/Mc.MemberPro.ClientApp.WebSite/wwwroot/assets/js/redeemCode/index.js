//付费会员购买页面

(function () {
    
    //提交订单数据
    var submitData;
    //当前是否正在处理数据
    var processing = false;

    //获取付费会员配置数据
    function showInfo() {
        //获取付费会员配置基本信息
        var data = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_API + "MemberPlus/Get", data, {
            successCallback: function (res) {
                var data = res.d;

                document.title = data.Title;
                var htmlStr =
                    '<h3 class="tit font18" style="text-overflow:ellipsis;overflow:hidden;white-space:nowrap;" id="proCateTitle">' +
                    data.Title +
                    '</h3>';
                appNative.header.onHeaderTitle(htmlStr, "", "");
                if (util.isNullOrEmpty($("#proCateTitle").html())) {

                    $("#proCateTitle").html(data.Title);
                }

                var redeemCodeTempHtml = redeemCodeTemp();
                $("#divRedeemCode").append(redeemCodeTempHtml);
            }
        });
    }

    //获取并检查用户提交数据
    function checkData() {
        var data = {
            MallID: $mid,
            RedeemCode: $.trim($("#txt_RedeemCode").val())
        }

        if (util.isNullOrEmpty(data.RedeemCode)) {
            ui_ctrl.mcDialog("请输入兑换码");
            return false;
        }

        submitData = data;

        return true;
    }

    //提交订单
    function submit() {
        if (processing) {
            return false;
        }
        if (!checkData()) {
            return false;
        }
        processing = true;
        invokeAPI($SiteDomain_API + "order/CheckRedeemCode", submitData, {
            successCallback: function (res) {

                processing = false;
                var confirmUrl = $SiteDomain + $mid + "/order/confirm?redeemCode=" + submitData.RedeemCode;

                app.gotoPage(confirmUrl);
            },
            errorCallback: function (err) {

                processing = false;
                if (!err) {
                    lib.mcDialogNoBold('此兑换码不存在或已被兑换', '', function () { });
                }

                else if (err.e != undefined && !util.isNullOrEmpty(err.e)){
                    ui_ctrl.mcDialog(err.e);
                }
                return false;
            }
        });
       
    }
    

    function index() {
        this.init = function () {
            //提交订单
            $(document).tapDelegate("#btn_Submit", submit);
        }

        this.action = function () {
            redeemCodeTemp = doT.template($('#redeemCodeTemplate').html());

            $("#divRedeemCode").html("");
            //获取相关信息并展示
            showInfo();
        }
    }

    window.index = new index;
})();