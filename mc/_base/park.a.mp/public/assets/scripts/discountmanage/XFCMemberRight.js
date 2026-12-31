var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        //$("#formEdit").rules("add", { rules: { IDs: { validAmount: true } }, messages: { IDs: { validAmount: "请输入大于0的数字" } } });


        var rules = {
        };
        var messages = {
        };

        //$("div .memberRight").each(function (index, item) {
        //    rules["MemberRightAmount_" + index] = { validAmount: true };
        //    messages["MemberRightAmount_" + index] = { validAmount: "请输入大于0的数字" };
        //    rules["MemberRightTime_" + index] = { validTime: true };
        //    messages["MemberRightTime_" + index] = { validTime: "请输入大于0的整数" };
        //});
        console.log(rules);

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: rules,
            messages: messages,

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

        //$("div .memberRight").each(function (index, item) {
        //    console.log($(item).find("input[name='MemberRightAmount_" + index + "']"))
        //    // 添加
        //    $(item).find("input[name='MemberRightAmount_" + index + "']").rules("add", { rules: { validAmount: true }, messages: { validAmount: "请输入大于0的数字" } });
        //    $(item).find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });
        //    // 移除
        //    //$("#addConnectUser").rules('remove', 'required');
        //})
        //$("div .memberRight").find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

        $('#btnSave').click(function () {
            postData();
        });

        dateTime();
    }

    var dateTime = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() > 0 && $('[name="DateValidityType"]:checked').val() == 2) {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
        $('#TimeRange').daterangepicker({
            "startDate": dateA,
            "endDate": dateB,
            "opens": 'bottom',
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 732
            },
        }, function (start, end, label) {
        });

        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            formData.IsIntellegent = formData.IsIntellegent == 'on'

            var arr = []
            var Days = []
            var DaysOther = []
            for (var i = 1; i <= 4; i++) {
                // 确定元素
                var $thisItem = $('[data-group="Fixed_MemberRights_' + i + '"]');
                // 会员权益
                var MemberRights = [];
                $thisItem.find(".memberRight").each(function (index, item) {
                    var memberRight = {};
                    $this = $(this);
                    var level = $this.find(".memberLevel").text().trim();
                    var levelId = $this.find(".memberLevel").attr("data-id").trim();
                    var rightType = $this.find("input[type='radio']:checked").val();
                    var memberAmount = $this.find("input[name='" + levelId + "_MemberRightAmount_" + i + "']").val();
                    var memberTime = $this.find("input[name='" + levelId + "_MemberRightTime_" + i + "']").val();

                    memberRight.MemberLevel = level;
                    memberRight.CardTypeID = levelId;
                    memberRight.RightType = rightType;
                    memberRight.MemberTime = rightType == "Time" ? memberTime : 0;
                    memberRight.MemberAmount = rightType == "Cash" ? signFigures(parseFloat(memberAmount) * 100) : 0;
                    MemberRights.push(memberRight);
                });
                if (i == 1) {
                    //var StartTime = $("#TimeRange").val().split('~')[0]
                    //var EndTime = $("#TimeRange").val().split('~')[1]
                    var StartTime = $("#StartTime").val()
                    var EndTime = $("#EndTime").val()
                    arr.push({
                        TimeType: i,
                        BeginTime: StartTime,
                        EndTime: EndTime,
                        MemberRights: MemberRights
                    })
                } else if (i == 2) {
                    arr.push({
                        TimeType: i,
                        MemberRights: MemberRights
                    })
                } else if (i == 3) {
                    Days = formData.WeekList == null ? [] : formData.WeekList.split(",");
                    if (Days.length == 0) {
                        App.showTips('请配置【周末休息日配置】的星期');
                        App.unblockUI(pageContent);
                        return false
                    }
                    arr.push({
                        TimeType: i,
                        WeekList: Days,
                        MemberRights: MemberRights
                    })
                } else if (i == 4) {
                    DaysOther = formData.WeekListOther == null ? [] : formData.WeekListOther.split(",");
                    if (DaysOther.length == 0) {
                        App.showTips('请配置【其他星期配置】的星期');
                        App.unblockUI(pageContent);
                        return false
                    }
                    arr.push({
                        TimeType: i,
                        WeekList: DaysOther,
                        MemberRights: MemberRights
                    })
                }
            }
            // 定义一个空数组来存放交集
            var intersection = [];

            // 遍历第一个数组
            $.each(Days, function (index, value) {
                // 检查当前元素是否在第二个数组中
                if ($.inArray(value, DaysOther) !== -1) {
                    // 如果存在于第二个数组中，则加入交集数组
                    intersection.push(value);
                }
            });
            if (intersection.length > 0) {
                App.showTips('【周末休息日配置】与【其他星期配置】存在交集，请处理后再保存');
                App.unblockUI(pageContent);
                return false
            }

            var arrObject = {
                ID: formData.ID,
                MallID: formData.MallID,
                ParkID: formData.ParkID,
                IsIntellegent: formData.IsIntellegent,
                MemberRights: arr,
            }
            var postData = {
                formData: JSON.stringify(arrObject)
            };
            console.log(postData);
            //App.unblockUI(pageContent);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/DoXFCMemberRight"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            //window.location.reload();
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var WeekListChange3 = function (e) {
        console.log("WeekListChange3");
        console.log(e);
    }

    return {
        init: function () {
            handleForm();
            window.WeekListChange3 = WeekListChange3
        }
    }
}();