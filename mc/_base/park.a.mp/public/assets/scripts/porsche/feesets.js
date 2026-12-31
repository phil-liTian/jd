var _warpItem = "";
var _template = "";
var Edit = function () {
    var folder = "mc";

    var form = $('#form');

    var postData = function () {
        var pageContent = $('.form');
        var arr = [];
        var errMsg = "";
        var flag = true;
        var reg = /^(-)?(0|[1-9]\d*)(\s|$|\.\d{1,2}\b)/; 
        $(".fieldItem").each(function () {
            var $this = $(this), $item = $this.find(".fieldName"), id = $item.attr("data-id"),
                IsOpen = $this.find("[data-name='IsOpen_" + id + "']").closest(".switch-animate").hasClass("switch-on")
                , ParkMunite = $this.find("[data-name='ParkMunite_" + id + "']").val()
                , Amount = $this.find("[data-name='Amount_" + id + "']").val()
                , IsOpenFirst = $this.find("[data-name='IsFirstOpen_" + id + "']").closest(".switch-animate").hasClass("switch-on")
                , FirstMunite = IsOpenFirst ? $this.find("[data-name='FirstMunite_" + id + "']").val() : 0
                , FirstAmount = IsOpenFirst ? $this.find("[data-name='FirstAmount_" + id + "']").val() : 0
            if (IsOpen) {
                if (!reg.test(Amount)) {
                    flag = false
                    errMsg += "请输入正确的对应金额";
                    return
                }
                if (IsOpenFirst) {
                    if (!reg.test(FirstAmount)) {
                        flag = false
                        errMsg += "请输入正确的对应金额";
                        return
                    }
                }
                arr.push({
                    MCPID: id,
                    MCPName: $item.attr("data-name"),
                    IsOpen: IsOpen,
                    ParkMunite: ParkMunite,
                    Amount: Amount * 100.0,
                    IsOpenFirst: IsOpenFirst,
                    FirstMunite: FirstMunite,
                    FirstAmount: FirstAmount * 100.0,
                });
            }
            
        });
        if (!flag) {
            App.showTips(errMsg);
            return
        }
        // 表单数据
        var formData = form.serializeObject();
        formData.PorscheFeeMapping = arr;
        var postData = { formData: JSON.stringify(formData) };
        console.log(postData);
        
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Porsche/FeeSetsInfoSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });

    }


    //初始化数据
    var handleEdit = function () {

        //保存数据
        $('#btnSave').click(function () {
            postData();
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".fieldItem");
            $item.remove();
        });

        //$(document).on("click", ".js-isopen .js-switch", function () {
        //    var $this = $(this), mcpid = $this.attr("data-mcpid"),
        //        IsOpen = $this.find("[data-name='IsOpen_" + mcpid + "']").closest(".switch-animate").hasClass("switch-on");
        //    var $item = $("[data-name='openfirst_" + mcpid + "']");
        //    if (IsOpen) {
        //        $item.show();
        //    } else {
        //        $item.hide();
        //    }
        //});

        // 时长转换状态变更
        $(".js-isopen .js-switch").on("switch-change", function (e, data) {
            var $this = $(e.currentTarget), mcpid = $this.attr("data-mcpid"),
                IsOpen = $this.find("[data-name='IsOpen_" + mcpid + "']").closest(".switch-animate").hasClass("switch-on");
            var $item = $("[data-name='openfirst_" + mcpid + "']");
            var $itemT = $("[data-name='fisrt_" + mcpid + "']");
            if (data.value) {
                $item.show();
                var isTrue = $item.find("[data-name='IsFirstOpen_" + mcpid + "']").closest(".switch-animate").hasClass("switch-on")
                if (isTrue) {
                    $itemT.show();
                }
            } else {
                $item.hide();
                $itemT.hide();
            }
        });

        // 首段
        $(".js-first .js-switch").on("switch-change", function (e, data) {
            var $this = $(e.currentTarget), mcpid = $this.attr("data-mcpid"),
                IsOpen = $this.find("[data-name='IsFirstOpen_switch_" + mcpid + "']").closest(".switch-animate").hasClass("switch-on");
            var $item = $("[data-name='fisrt_" + mcpid + "']");
            if (data.value) {
                $item.show();
            } else {
                $item.hide();
            }
        });

    }

    var signFigures = function (num, rank) {
        rank = rank || 6;
        if (!num) return (0);
        var sign = num / Math.abs(num);
        var number = num * sign;
        var temp = rank - 1 - Math.floor(Math.log10(number));
        var ans = 0.0;
        if (temp > 0) {
            ans = parseFloat(number.toFixed(temp));
        }
        else if (temp < 0) {
            ans = Math.round(number / Math.pow(10, temp)) * temp;
        }
        else {
            ans = Math.round(number);
        }
        return (ans * sign);
    };

    return {
        init: function () {
            handleEdit();

        }
    };
}();