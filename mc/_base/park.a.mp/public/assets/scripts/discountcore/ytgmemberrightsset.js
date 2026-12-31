var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        var rules = {
        };
        var messages = {
        };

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


        $('#btnSave').click(function () {

           
            postData();
        });

        $("[data-name='btnPlateNoSave']").click(function () {
            var dataType = $(this).attr("data-type");
            if (0 == dataType) {
                var userId = $("#userId").val();
                if (!!userId) {
                    limitFix("", userId, dataType);
                } else {
                    var tipString = "【用户UID】不能为空"
                    App.showTips(tipString, 3000);
                    return
                }
            } else if (1 == dataType) {
                var plateNo = $("#plateNo").val();
                if (!!plateNo) {
                    limitFix(plateNo, 0, dataType);
                } else {
                    var tipString = "【车辆号】不能为空"
                    App.showTips(tipString, 3000);
                    return
                }
            }
        });

        //券码限制按钮事件
        $("#IsMedalOpen-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#item").removeClass("display_none");
            } else {
                $("#item").addClass("display_none");
            }
        });

        //互斥添加
        $(document).on('click', '#js-btn', function () {
            addHandle(this);
        })
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            formData.YTGRightSetModel = {};

            if (!checkRate(formData.DayLimitCount)) {
                App.showTips("请设置滚动周期！", 5000);
                App.unblockUI(pageContent);
                return;
            }
            formData.YTGRightSetModel.DayLimitCount = formData.DayLimitCount;

            formData.YTGRightSetModel.MemberRightSetList = []

            var flag = false;

            $(".memberRight").each(function (index, item) {
                debugger
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var cardTypeID = $this.find(".memberLevel").data("cardtypeid");
                var isLimitPlateNo = $this.find("input[name='IsLimitBonus_" + cardTypeID + "']:checked").val() == 0;
                var limitBonusCount = $this.find("input[name='LimitBonusCount_" + cardTypeID + "']").val();

                var IsLimitMemberCount = $this.find("input[name='IsLimitMemberCount_" + cardTypeID + "']:checked").val() == 0;
                var memberLimitCount = $this.find("input[name='MemberLimitCount_" + cardTypeID + "']").val();

                if (isLimitPlateNo) {
                    var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(limitBonusCount);
                    if (!regResult) {
                        flag = true;
                        var tipString = level + "-【车辆使用次数】请输入大于0的数字"
                        App.showTips(tipString, 3000);
                        return
                    }
                } else {
                    limitBonusCount = 0;
                }
                if (IsLimitMemberCount) {
                    var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(memberLimitCount);
                    if (!regResult) {
                        flag = true;
                        var tipString = level + "-【会员使用次数】请输入大于0的数字"
                        App.showTips(tipString, 3000);
                        return
                    }
                } else {
                    memberLimitCount = 0;
                }

                memberRight.CardTitle = level;
                memberRight.CardID = cardTypeID;
                memberRight.IsLimitPlateNo = isLimitPlateNo;
                memberRight.LimiPlateNoCount = limitBonusCount;
                memberRight.IsLimitMemberCount = IsLimitMemberCount;
                memberRight.MemberLimitCount = memberLimitCount;
                formData.YTGRightSetModel.MemberRightSetList.push(memberRight);
            });

            if (flag) {
                App.unblockUI(pageContent);
                return true;
            }

            formData.YTGRightSetModel.IsMedalOpen = formData.IsMedalOpen == 'on'
            formData.YTGRightSetModel.MedalList = []
            if (formData.YTGRightSetModel.IsMedalOpen) {
                $.each($('#item-group' + ' .group-item'), function (j, value) {
                    var memberRight = {};

                    $this = $(this);
                    var limit = false;
                    var j = "_" + (j + 1);
                    memberRight.Id = $("input[name='Id" + j + "']").val()
                    // 积分使用次数
                    limit = $("input[name='IsLimitBonus" + j + "']:checked").val() == 0;
                    memberRight.IsLimitBonus = limit;
                    if (limit) {
                        memberRight.LimitBonusCount = $("input[name='LimitBonusCount" + j + "']").val();
                    } else {
                        memberRight.LimitBonusCount = 0;
                    }
                    //车辆使用次数
                    limit = $("input[name='IsLimitMemberCount" + j + "']:checked").val() == 0;
                    memberRight.IsLimitMemberCount = limit;
                    if (limit) {
                        memberRight.MemberLimitCount = $("input[name='MemberLimitCount" + j + "']").val();
                    } else {
                        memberRight.MemberLimitCount = 0;
                    }

                    formData.YTGRightSetModel.MedalList.push(memberRight);
                });

                if (formData.YTGRightSetModel.MedalList.length == 0) {
                    App.showTips("至少配置一个勋章规则！", 5000);
                    App.unblockUI(pageContent);
                    return;
                }
            }
            
            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditYTGimitMemberRightSet"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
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
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }
    var limitFix = function (plateNo, uid, dataType) {
        var mallID = $("#mallID").val();
        var parkID = $("#parkID").val();
        if (1 == dataType) {
            if (confirm("确认要清除车牌号【" + plateNo + "】的限制吗？")) {
                var postdata = {
                    mallID: mallID,
                    parkID: parkID,
                    plateNo: plateNo,
                    uid: 0
                };
                App.blockUI($(".form-body"), false);
                $.ajax({
                    type: "POST",
                    data: postdata,
                    url: mpGlobalUtils.createRequestPath("/DiscountCore/YTGMemberPlateNoLimitReset"),
                    success: function (res) {
                        console.log(res);
                        if (res.success) {
                            App.showTips('操作成功!');
                        } else {
                            App.showTips('操作失败，请稍后重试!');
                        }
                        App.unblockUI($(".form-body"), false);
                    },
                    error: function (res) {
                    }
                });
            }
        } else if (0 == dataType) {
            if (confirm("确认要清除用户UID为【" + uid + "】的限制吗？")) {
                var postdata = {
                    mallID: mallID,
                    parkID: parkID,
                    uid: uid,
                    plateNo: ""
                };
                App.blockUI($(".form-body"), false);
                $.ajax({
                    type: "POST",
                    data: postdata,
                    url: mpGlobalUtils.createRequestPath("/DiscountCore/YTGMemberPlateNoLimitReset"),
                    success: function (res) {
                        console.log(res);
                        if (res.success) {
                            App.showTips('操作成功!');
                        } else {
                            App.showTips('操作失败，请稍后重试!');
                        }
                        App.unblockUI($(".form-body"), false);
                    },
                    error: function (res) {
                    }
                });
            }
        }

        
    }


    var addHandle = function (obj) {
        var $obj = $(obj), $wrap = $("#item-group")
        var index = $wrap.find(".group-item").length + 1
        if (index > 10) {
            App.showTips("最多可添加10个勋章规则！", 5000);
            return;
        }
        var html = new EJS({ text: $("#template-item").html() }).render({ index: index });
        $wrap.append(html);
    }

    //删除
    var delItem = function (item) {
        $(item).closest(".group-item").remove();
    }

    return {
        init: function () {
            handleForm();
            window.delItem = delItem;
        }
    }
}();