var form;
var vm = new Vue({
    el: '#formdiv',
    data: {
        ServicesList: [],
        Services: -1
    },
    mounted: function () {
        window.GetServicesList = this.GetServicesList;
    },
    methods:
    {
        GetServicesList: function (mallId, platformID) {
            var that = this;
            if (!mallId || mallId <= 0) {
                that.ServicesList = [];
                return;
            }
            that.Services = -1;
            getAjax("/Settlement/GetServicesList", { mallId,platformID }, function (res) {
                that.ServicesList = res.PlatformAccounts;
            });
        }
    }
})
var settleAdd = function () {
    form = $("#formInfo");
    function fmoney(s, n) {
        n = n > 0 && n <= 20 ? n : 2;
        s = parseFloat((s + "").replace(/[^\d\.-]/g, "")).toFixed(n) + "";
        var l = s.split(".")[0].split("").reverse(), r = s.split(".")[1];
        t = "";
        for (i = 0; i < l.length; i++) {
            t += l[i] + ((i + 1) % 3 == 0 && (i + 1) != l.length ? "," : "");
        }
        return t.split("").reverse().join("") + "." + r;
    }
    var handle = function () {
        $("#MallID").select2({
            allowClear: true
            //ajax: {
            //    url: '/Settlement/GetMallList',
            //    dataType: 'json',
            //    delay: 250,
            //    data: function (params) {
            //        return {
            //            keyword: params,
            //            pageIndex: 1,
            //            pageSize: 20
            //        };
            //    },
            //    results: function (data, params) {
            //        var res = JSON.parse(data);
            //        var d = res.d;
            //        var dataList = [];
            //        for (var i = 0; i < d.length; i++) {
            //            dataList.push({ id: d[i].mallID, text: "[" + d[i].mallID + "]" + d[i].mallName })
            //        }
            //        //params.page = params.page || 1;
            //        return {
            //            results: dataList,
            //            pagination: {
            //                more: false
            //            }
            //        };
            //    },
            //    cache: false
            //},

            //minimumInputLength: 1
        })

        if ($("input[type=radio][name='CashPlatformID']:checked").val() == undefined) {
            App.showTips("请配置资金平台");
        }
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        $("#btnConfirm").click(function () {
            if (!form.validate().form()) {
                return;
            }
            if (vm.Services == -1) { return; }
            var data = $("#formInfo").serializeObject();
            data.MallID = $("#MallID").val();
            data["MchNo"] = vm.Services.MchNo;
            data["Channel"] = vm.Services.Channel;
            data["ChannelName"] = vm.Services.ChannelName;
            console.log(data);
            $.ajax({
                type: "post",
                url: "/Settlement/CreateCashPoll",
                data: data,
                dataType: "json",
                success: function (res) {
                    if (res.success) {
                        App.showTips("调整成功");
                        //form[0].reset();
                        window.location.reload();
                        //getCashPooling();
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function () {
                    alert("error")
                }

            })
        });

        $("#btnSave").click(function () {
            if (!form.validate().form()) {
                return;
            }
            if ($("input[type=radio][name='CashPlatformID']:checked").val() == undefined) {
                return;
            }
            if (vm.Services == -1) { return; }
            var data = $("#formInfo").serializeObject();
            data.MallID = $("#MallID").val();
            data.MchNo = vm.Services.MchNo;
            $.ajax({
                type: "post",
                url: "/Settlement/CheckCashPool",
                data: data,
                dataType: "json",
                success: function (res) {
                    if (res.success) {
                        $("#txtMallID").html($("#MallID").select2("data").text + "(" + data.MallID + ")");
                        $("#txtCashPlatform").html($("#span" + data.CashPlatformID).html());
                        $("#txtOperationType").html($("#span" + data.OperationType).html());
                        $("#txtAmount").html(data.Amount + "元");
                        $("#divConfirm").modal("show");
                    } else {
                        App.showTips("资金调整失败，该资金池没有足够资金进行调整");
                    }
                },
                error: function () {
                    alert("error")
                }

            })
        })
        $("#btnReset").click(function () {
            //form[0].reset();
            $("#MallID").val("");
            $("#MallID").select2();
            vm.Services = -1;
            vm.ServicesList = [];
            $("#Amount").val(0);
            $("#ApproveNo").val("");
            $("#AgreementNo").val(""); 
        });
        $("input[type=radio][name='CashPlatformID']").change(function () {
            getCashPooling();
        })
        $("#MallID").on("change", function () {
            getCashPooling();
            window.GetServicesList($("#MallID").val(), $("input[type=radio][name='CashPlatformID']:checked").val())
            //vm.$options.methods.GetServicesList($("#MallID").val());
        })
        $("#Services").on("change", function () {
            getCashPooling();
        })
        jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
            value = parseFloat(value);
            return this.optional(element) || value > 0;
        }, "请输入大于0的值");
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallID: {
                    required: true
                },
                ApproveNo: {
                    required: true,
                },
                Amount: {
                    required: true,
                    //number: true,
                    isFloatGteZero: true,
                    maxlength: 9,
                    max: 10000000
                },

            },
            messages: {
                MallID: {
                    required: "请选择调整商场",
                },
                ApproveNo: {
                    required: "请输入内部审批编号如钉钉审批编号",
                },
                Amount: {
                    required: "请输入调整金额",
                    //number: "请输入数字",
                    min: "不能小于0",
                    isFloatGteZero: "请输入大于0的值",
                },
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        $("#Amount").inputmask("decimal", { digits: 2, allowMinus: false });
    }
    var getCashPooling = function () {
        var mallID = $("#MallID").val();
        if (mallID == "" || mallID == undefined) {
            return;
        }
        if (vm.Services == -1)
            return;
        var mchNo = vm.Services.MchNo;

        var cashPlatformID = $("input[name=CashPlatformID]:checked").val();
        if (cashPlatformID == undefined) {
            return;
        }
        $.ajax({
            type: "get",
            url: "/Settlement/GetCashPooling",
            data: { mallID, cashPlatformID, mchNo },
            dataType: "Json",
            success: function (res) {
                var amount = 0;
                if (res != null) {
                    var amount = res.AvailableMoney;

                }
                $("#cashPoolSpan").html(fmoney(amount, 2));
            },
            error: function () {
                alert("error");
            }
        })
    }
    return {
        init: function () {
            handle();
            $("#cashPoolSpan").html(fmoney(0, 2))
            getCashPooling();
        }
    };
}()