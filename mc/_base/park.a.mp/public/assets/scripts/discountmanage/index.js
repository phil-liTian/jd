var DisCountManage = function () {
    var timout_err = 3000;//出错弹框保留时间

    //获取车场优惠配置dom，parent为添加按钮对象，dataArray为数据，ParkName为车场名称,isFirst第一次载入非空字符串
    var getHtml = function (parent, dataArray, ParkName, isFirst) {
        var data = dataArray || [{ IsStandard: false }];
        var parkName = ParkName || "";
        var $par = parent || "";
        var firstItem = isFirst || "";
        var html = new EJS({ text: $("#template").html() }).render({ list: data, ParkName: parkName, firstItem: firstItem});
        if (firstItem != "") {
            $(".form-body").append(html);
        } else {
            if ($par == "") {
                $(".fieldContent_wrap").append(html);
            } else {
                $par.closest(".fieldItem").find(".fieldContent_wrap").append(html);
            }
        }
        $('.make-switch').not(".has-switch")['bootstrapSwitch']();
    }
    //获取配置信息
    var getDiscountInfo = function (mallIDValue) {
        var mallID = mallIDValue || 0;
        if (mallID == 0) { return; }
        var postdata = {
            mallID: mallIDValue,
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/GetDiscount"),
            success: function (res) {
                if (res && res.m === 1) {
                    handInfo(res.d);
                } else {
                    App.showTips('获取优惠规则配置出错，请重试!');
                }
                App.unblockUI($(".form-body"), false);
            },
            error: function (res) {
            }
        });
    }
    //配置信息处理
    var handInfo = function (jsonObj) {
        var obj = JSON.parse(jsonObj || {});
        for (var item in obj) {
            //console.log(obj[item], item);
            getHtml(null, obj[item], item.split("&&&&")[0], "yes");
        }
    }
    //保存数据处理
    var GetData = function () {
        var result = [];
        var $wrap = $(".form-body");
        var $parkList = $wrap.find(".fieldItem");
        var mallID = $("#mallID").val();
        var OrderRecordArray = [];
        var OrderRecordArray_Tips = [];
        var DiscountName = [];
        var isBreak = false;
        $parkList.each(function () {
            var $this = $(this), $discountList = $this.find(".fieldContent");
            DiscountName = [];//每个车场的优惠名称不重复
            OrderRecordArray = [];
            OrderRecordArray_Tips = [];
            $discountList.each(function () {
                var $thisD = $(this), item = {};
                item.ID = $thisD.find("[data-name='ID']").val();
                item.MallID = mallID;
                item.ParkName = $thisD.find("[data-name='ParkName']").val();
                item.PID = $thisD.find("[data-name='PID']").val();
                item.IsStandard = $thisD.find("[data-name='IsStandard']").val();
                item.DiscountName = $thisD.find("[data-name='DiscountName']").val();
                item.QueryUrl = $thisD.find("[data-name='QueryUrl']").val();
                item.DeductUrl = $thisD.find("[data-name='DeductUrl']").val();
                item.RollbackUrl = $thisD.find("[data-name='RollbackUrl']").val();
                item.IsOpen = ($thisD.find("[data-name='IsOpen']").closest(".switch-animate").hasClass("switch-on"));
                item.OrderRecord = $thisD.find("[data-name='OrderRecord']").val();
                item.SortWeight = $thisD.find("[data-name='SortWeight']").val();
                item.BackUrl = $thisD.find("[data-name='BackUrl']").val();
                item.DefaultCheck = $thisD.find("[data-name='DefaultCheck']").val();
                //名称，查询，核销不能为空，订单记录字段不能重复（同一车场？同一项目？订单按项目展示）
                if (item.DiscountName == "" || item.QueryUrl == "" || item.DeductUrl == "") {
                    var tipString = item.ParkName + " ";
                    if (item.DiscountName == "") {
                        tipString += "【优惠规则名称不能为空】";
                    } 
                    if (item.QueryUrl == "") {
                        tipString += "【查询地址不能为空】";
                    }
                    if (item.DeductUrl == "") {
                        tipString += "【核销地址不能为空】";
                    }
                    App.showTips(tipString, timout_err);
                    isBreak = true;
                    return true;
                } else if (item.DiscountName != "") {
                    var index = $.inArray(item.ParkName + "-" + item.DiscountName, DiscountName);
                    if (index > -1) {
                        var nowItem = item.ParkName + "-" + item.DiscountName;
                        App.showTips(nowItem + "与" + DiscountName[index] + "【优惠规则名称重复】", timout_err);
                        isBreak = true;
                        return true;
                    } else {
                        DiscountName.push(item.ParkName + "-" + item.DiscountName);
                    }
                }

                if (item.IsStandard == "false") {
                    var index = $.inArray(item.OrderRecord, OrderRecordArray);
                    if (index > -1) {
                        var nowItem = item.ParkName + "-" + item.DiscountName;
                        App.showTips(nowItem + "与" + OrderRecordArray_Tips[index] + "【订单表字段重复】", timout_err);
                        isBreak = true;
                        return true;
                    } else {
                        OrderRecordArray.push(item.OrderRecord);
                        OrderRecordArray_Tips.push(item.ParkName + "-" + item.DiscountName);
                    }
                }
                result.push(item);
            });
            if (isBreak) {
                result = [];
                return true;
            }
        });
        console.log(result);
        return result;
    }
    //保存
    var saveInfo = function ($obj) {
        var data = GetData();
        if (!data.length) {
            $obj.data("click", "");
            return;
        }
        var postdata = {
            list: data,
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/SaveDiscount"),
            success: function (res) {
                if (res && res.m === 1) {
                    App.showTips("保存成功！", 1500, function () {
                        location.reload();
                    });
                } else {
                    App.showTips(res.e + '，请重试!', timout_err);
                }
                App.unblockUI($(".form-body"), false);
                $obj.data("click", "");
            },
            error: function (res) {
            }
        });
       
    }
    //拷贝
    var copyContent = function (option) {
        var opt = $.extend({ opreItem: null }, option);
        if (!Tools.CheckInt(opt.value)) {
            opt.opreItem.data("click", "");
            return;
        }
        var postdata = {
            ID: opt.value
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/GetClone"),
            success: function (res) {
                if (res && res.m === 1) {
                    var $contentItem = opt.opreItem.closest(".fieldContent");
                    var content = JSON.parse(res.d);
                    $contentItem.find("[data-name='DiscountName']").val(content.DiscountName);
                    $contentItem.find("[data-name='QueryUrl']").val(content.QueryUrl);
                    $contentItem.find("[data-name='DeductUrl']").val(content.DeductUrl);
                    $contentItem.find("[data-name='RollbackUrl']").val(content.RollbackUrl);
                    App.showTips("拷贝成功！点【保存】后有效！");
                } else {
                    App.showTips(res.e, timout_err);
                }
                App.unblockUI($(".form-body"), false);
                opt.opreItem.data("click", "");
            },
            error: function (res) {
            }
        });
    }

    //初始化数据
    var handle = function () {
        //获取配置信息
        getDiscountInfo($("#mallID").val());
        //保存数据
        $(document).on("click", "#btnSave", function () {
            var $this = $(this);
            var isClick = ($this.data("click") || "");
            if (isClick == "" && $this.data("click", "click")) {
                saveInfo($this);
            }
        });
        //添加该车场优惠规则
        $(document).on("click", ".js_btn_addDiscount", function () {
            var $this = $(this);
            var parkName = $this.closest(".fieldItem").find(".fieldName").html();
            var PID = $this.closest(".fieldItem").find("[data-name='PID']").val();
            getHtml($this, [{ IsStandard: false, PID: PID, ID:0}], parkName);
        });
        //拷贝
        $(document).on("click", ".js_copy", function () {
            var $this = $(this);
            var isClick = ($this.data("click") || "");
            var value = $this.closest(".fieldContent").find("[data-name='DiscountIDConle']").val();
            if(value != "" && isClick == "" && $this.data("click", "click")){
                copyContent({ opreItem: $this, value: value});
            }
        });
    }

    return {
        init: function () {
            handle();
        }
    };
}();