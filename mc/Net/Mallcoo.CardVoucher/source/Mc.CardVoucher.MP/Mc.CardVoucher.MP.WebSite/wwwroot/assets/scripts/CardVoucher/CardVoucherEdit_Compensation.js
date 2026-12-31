//券模板配置的 商户补差比例配置
var cveCompensation = {
    //补差比例表格模板
    compensationEditTemp: null,
    //配置好的补贴比例
    compenScaleList: [],

    //券优惠金额补差开关 点击事件
    btnCheckIsCompensation: function () {
        var isCompensation = $("#cb_IsCompensation").prop("checked");
        if (isCompensation) {
            var subsidyTitText = "开启券补差后，支持补差的业务核销该券时，将按“单张补贴”配置的金额，从本商场资金池扣减资金补贴至使用此券的订单中去" + "<br />";
            subsidyTitText += "备注：使用此功能前请先确认商场资金池充足，以保证使用此券的业务订单能顺利完成，否则可能补差失败，造成业务收款账号少收到钱";
            $("#span_subsidyTitText").html(subsidyTitText);
            $("#em_Subsidy").show();
            cveCompensation.div_CompenScaleShow(true);
        }
        else {
            $("#span_subsidyTitText").html("对此优惠券的补贴金额（用于对账）");
            $("#em_Subsidy").hide();
            cveCompensation.div_CompenScaleShow(false);
        }
    },
    //按商户独立配置商场补贴比例 显示隐藏
    div_CompenScaleShow: function (show) {
        //未开启补差开关时，不展示 独立配置补差比例相关
        var isCompensation = $("#cb_IsCompensation").prop("checked");
        if (!isCompensation) {
            CVE.doChecked("cb_IsCompenScale", false);
            $("#div_CompenScale").hide();
            return;
        }
        //未选择 商户核销 时，不展示 独立配置补差比例相关
        if ($("#div_fff input[name='Verification']:checked").val() != '3') {
            CVE.doChecked("cb_IsCompenScale", false);
            $("#div_CompenScale").hide();
            return;
        }

        if (show) {
            $("#div_CompenScale").show();
        }
        else {
            CVE.doChecked("cb_IsCompenScale", false);
            $("#div_CompenScale").hide();
        }
    },
    //按商户独立配置商场补贴比例选择框 点击事件
    btnCheckIsCompenScale: function () {
        var isCompenScale = $("#cb_IsCompenScale").prop("checked");
        if (isCompenScale) {
            $("#seller_CompenScale_DivModal").show();
        }
        else {
            $("#seller_CompenScale_DivModal").hide();
        }
    },
    //点击配置各商户的补贴比例超链接 点击事件
    btnCompenScaleClick: function () {
        cveCompensation.generateScaleTable()
        var html = cveCompensation.compensationEditTemp(cveCompensation.compenScaleList);
        $("#seller_Compensation_Content").html(html);

        $("#seller_CompenScale_Modal").modal('show');
    },

    //适用商户补贴比例配置弹窗上的 确认按钮点击事件
    btn_CompenScaleSaveClick: function () {
        //获取输入数据
        cveCompensation.getCompenScaleList();

        //输入验证
        var check = cveCompensation.verificationCompenScale();
        if (!check) { return; }

        $("#seller_CompenScale_Modal").modal('hide');
    },

    //生成补贴配置集合
    getCompenScaleList: function () {
        //获取输入的所有比例配置
        var compenScaleShopIDList = $("input[name='compenScaleShopID']");
        if (compenScaleShopIDList == null || compenScaleShopIDList.length == 0) {
            cveCompensation.compenScaleList = [];
            return;
        }
        var compenScaleShopNameList = $("input[name='compenScaleShopName']");
        var compenScaleList = $("input[name='compenScale']");

        cveCompensation.compenScaleList = [];
        for (var i = 0; i < compenScaleShopIDList.length; i++) {
            var shopID = $(compenScaleShopIDList[i]).val();
            var shopName = $(compenScaleShopNameList[i]).val();
            var compenScaleVal = $(compenScaleList[i]).val();
            cveCompensation.compenScaleList.push({
                ID: Number(shopID),
                Name: shopName,
                CompenScale: Number(compenScaleVal),
                IsCompenScaleSet: compenScaleVal !== ""
            });
        }
    },

    //将商户配置的补贴比例重新写入核销商户集合中
    reworkJoinShopList: function (joinShopList) {
        if (!joinShopList || joinShopList.length == 0) {
            cveCompensation.compenScaleList = [];
        }

        for (var i = 0; i < joinShopList.length; i++) {
            var joinShop = joinShopList[i];
            var compenIndex = cveCompensation.compenScaleFindIndex(joinShop.ID);
            if (compenIndex < 0) {
                joinShop.CompenScale = 0;
                joinShop.IsCompenScaleSet = false;
            }
            else {
                joinShop.CompenScale = cveCompensation.compenScaleList[compenIndex].CompenScale;
                joinShop.IsCompenScaleSet = cveCompensation.compenScaleList[compenIndex].IsCompenScaleSet;
            }
        }

        return joinShopList;
    },


    //商户补贴比例配置表格生成
    generateScaleTable: function () {
        //获取
        var joinShopList = CVE.getJoinShopList();
        if (!joinShopList || joinShopList.length == 0) {
            cveCompensation.compenScaleList = [];
            return;
        }

        //删除在补差比例中配置的已失效的商户
        cveCompensation.compenScaleInvalidRemove(joinShopList);

        for (var i = 0; i < joinShopList.length; i++) {
            var joinShop = joinShopList[i];
            var isExists = cveCompensation.compenScaleExists(joinShop.ID);
            if (!isExists) {
                cveCompensation.compenScaleList.push({
                    ID: joinShop.ID,
                    Name: joinShop.Name,
                    CompenScale: 0,
                    IsCompenScaleSet: false
                });
            }
        }
        return;
    },

    //修改进入时，初始化商户补贴比例配置数据
    initCompenScaleList: function (rawJoinShopList) {
        if (rawJoinShopList == null || rawJoinShopList.length == 0) {
            return;
        }

        cveCompensation.compenScaleList = [];
        for (var i = 0; i < rawJoinShopList.length; i++) {
            var rawJoinShop = rawJoinShopList[i];
            cveCompensation.compenScaleList.push({
                ID: rawJoinShop.ID,
                Name: rawJoinShop.Name,
                CompenScale: rawJoinShop.CompenScale,
                IsCompenScaleSet: rawJoinShop.IsCompenScaleSet || rawJoinShop.CompenScale > 0
            });
        }
    },

    //判断指定核销商户是否有配置过补差比例
    compenScaleExists: function (shopId) {
        var index = cveCompensation.compenScaleFindIndex(shopId);
        return index >= 0;
    },

    //删除在补差比例中配置的已失效的商户
    compenScaleInvalidRemove: function (joinShopList) {
        var i = cveCompensation.compenScaleList.length - 1;
        for (var i = cveCompensation.compenScaleList.length - 1; i >= 0; i--) {
            var compenScaleShop = cveCompensation.compenScaleList[i];
            var index = cveCompensation.joinShopFindIndex(compenScaleShop.ID, joinShopList);
            if (index < 0) {
                cveCompensation.compenScaleList.splice(i, 1);
            }
        }
    },

    //获取指定核销商户在配置的补差比例中的下标
    compenScaleFindIndex: function (shopId) {
        var index = -1; //对应元素的数组下标
        for (var i = 0; i < cveCompensation.compenScaleList.length; i++) {
            var compenScaleShop = cveCompensation.compenScaleList[i];
            if (shopId == compenScaleShop.ID) {
                index = i;
                break;
            }
        }
        return index;
    },

    //获取指定商户配置的补差比例在核销商户中的下标
    joinShopFindIndex: function (compenShopId, joinShopList) {
        var index = -1; //对应元素的数组下标
        for (var i = 0; i < joinShopList.length; i++) {
            if (compenShopId == joinShopList[i].ID) {
                index = i;
                break;
            }
        }
        return index;
    },

    //适用商户补贴比例设置 数据验证
    verificationCompenScale: function () {
        var joinShopList = CVE.getJoinShopList();
        if (!joinShopList || joinShopList.length == 0) {
            cveCompensation.compenScaleList = [];
            return true;
        }
        if (cveCompensation.compenScaleList.length == 0) {
            return true;
        }

        for (var i = 0; i < cveCompensation.compenScaleList.length; i++) {
            compenScaleShop = cveCompensation.compenScaleList[i];

            if (compenScaleShop.CompenScale > 0 && !Tools.isPositiveNum(compenScaleShop.CompenScale)) {
                ShowErrMess("商户：" + compenScaleShop[i].Name + '行的【商场补贴比例】必须为整数', true);
                return false;
            }
            if (compenScaleShop.CompenScale < 0 || compenScaleShop.CompenScale > 100) {
                ShowErrMess("商户：" + compenScaleShop[i].Name + '行的【商场补贴比例】必须在0到100之间（含0和100）', true);
                return false;
            }
        }

        return true;
    },

    //修改进入时，数据初始化
    initUpdateData: function (updateData) {
        //元素绑定
        if (updateData.IsCompenScale) {
            if (!($("#cb_IsCompenScale").prop("checked"))) {
                $("#cb_IsCompenScale").click();
            }
            $("#seller_CompenScale_DivModal").show();
        }

        //适用商户补贴比例
        cveCompensation.initCompenScaleList(updateData.JoinShopList);
    },

    //页面初始化
    init: function () {
        //券优惠金额补差框 点击事件
        $(document).delegate("#cb_IsCompensation", "click", cveCompensation.btnCheckIsCompensation);
        //按商户独立配置商场补贴比例 点击事件
        $(document).delegate("#cb_IsCompenScale", "click", cveCompensation.btnCheckIsCompenScale);
        //点击配置各商户的补贴比例 点击事件
        $(document).delegate("#seller_CompenScale", "click", cveCompensation.btnCompenScaleClick);
        //比例配置弹窗上的确定按钮 点击事件
        $(document).delegate("#btn_CompenScaleSave", "click", cveCompensation.btn_CompenScaleSaveClick);

        //非负整数输入限制
        $(document).delegate("input[name='compenScale']", "input", function () {
            var value = $(this).val();
            //输入必须要是大于等于0的整数
            if (value != "" && value != "0" && !Tools.isPositiveNum(value)) {
                $(this).val("");
            }
            //输入必须要在0到100之间;
            if (value < 0 || value > 100) {
                $(this).val("");
            }
        });
    }
}