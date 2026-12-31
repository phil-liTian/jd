var Edit = function () {
    var temporaryCardno = 0;
    var form = $('#formConsumeRule');

    //新增、编辑
    var checkCardNoMobile = function () {
        $("#CardNo").val($("#CardNo").val().replace(/\s+/g, ""));
        if ($("#CardNo").valid()==false)
        {
            $("#lab_CardNo").text('');
            $("#lab_Mobile").text('');
            $("#lab_MallCardLevel").text('');
            $("#lab_MallCardBonus").text('');
            $("#lab_CreateTime").text('');
            $("#lab_ApplyTime").text('');
            //$("#lab_MallCardDetail>a").attr("href", "#");
            $("#lab_MallCardDetail").unbind("click");
            $("#divMallCardInfo").hide();
            return;
        }
        $("#ID").val("");
        $("#Bonus").val("");
        $("#txtBonus").val("");
        if ($("#CardNo").val() == "") {
            //App.showTips('请输入会员卡号或手机号');
            return false;
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);


        MpService.Bonus.checkUserBonusAdd($("#CardNo").val(), $("#MallID").val())
            .then(function (res) {
                App.unblockUI(pageContent);

                if (res.Code === 1 && res.Data) {
                    var data = res.Data;
                    $("#UserID").val(data.UserId);
                    $("#lab_CardNo").text(data.CardNo);
                    $("#lab_Mobile").text(data.Mobile);
                    $("#lab_MallCardLevel").text(data.CardTitle);
                    $("#lab_MallCardBonus").html(parseFloat(data.Bonus).toFixed(2));
                    $("#lab_CreateTime").text(data.CreateTime);
                    $("#lab_ApplyTime").text(data.ApplyTime);
                    $("#lab_MallCardDetail").unbind("click");
                    $("#lab_MallCardDetail").click(function () {
                        window.open("/a/user/Member/UserInfoDetail?userid=" + data.UserId + "&mallID=" + data.MallId + "");
                    });
                    $("#divMallCardInfo").show();

                }
                else {
                    $("#CardNo").closest('.form-group').addClass('has-error');
                    $("#CardNo").closest('.form-group').find('.help-block').text(res.Message || '查找会员失败');
                    $("#lab_CardNo").text('');
                    $("#lab_Mobile").text('');
                    $("#lab_MallCardLevel").text('');
                    $("#lab_MallCardBonus").text('');
                    $("#lab_CreateTime").text('');
                    $("#lab_ApplyTime").text('');
                    $("#lab_MallCardDetail").unbind("click");
                    $("#divMallCardInfo").hide();
                }
            })
            .catch(function (error) {
                $("#lab_CardNo").text('');
                $("#lab_Mobile").text('');
                $("#lab_MallCardLevel").text('');
                $("#lab_MallCardBonus").text('');
                $("#lab_CreateTime").text('');
                $("#lab_ApplyTime").text('');
                $("#lab_MallCardDetail").unbind("click");
                $("#divMallCardInfo").hide();

                App.unblockUI(pageContent);
                App.showTips('查找会员失败，请重试!');
            });
    }


    var postData = function () {
        //if (form.validate().form()) {
            
            var ID = $("#ID").val();
            if (ID == "" || ID == "0") {
                App.showTips("未选择会员，无法继续操作，请输入正确的会员卡号或手机!", 2500);
                return;
            }
            //var curBonus = $("#CurBonus").text();
            var curBonus = $("#lab_MallCardBonus").text();
            if (curBonus == "") {
                App.showTips("没有找到会员当前积分，无法继续操作，请输入正确的会员卡号或手机!", 2500);
                return;
            }

            var checkedRadio = $("input[type='radio'][name='bonusRadio']:checked").val();
            if (checkedRadio == "-") {
                $("#Bonus").val(-$("#txtBonus").val());
            } else {
                $("#Bonus").val($("#txtBonus").val());
            }

            var bonus = $("#Bonus").val();
            if (bonus != "") {
                //if (parseInt(curBonus) +parseInt(bonus) < 0)
                //{
                //    App.showTips("会员当前积分余额不足，无法继续操作!", 2500);
                //    return;
                //}
                $('#btnSave').attr("disabled", "disabled");
                var formData = form.serializeObject();
                var btime = formData.BonusTime + " " + formData.BonusTime_HH;
                delete formData.BonusTime_HH;
                formData.BonusTime = btime;

                $.ajax({
                    type: "POST",
                    data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
                    url: "/api/user/Bonus/DoUserBonusAdd?mallID=" + $("#MallID").val(),
                    success: function (res) {
                        if (res != null && res != "") {
                            if (res.success == true) {
                                App.showTips("操作成功！", 1500, function () {
                                    //window.location.reload();
                                    window.location.href = "/a/user/Bonus/UserBonusAdd?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                                });
                                
                            } else {
                                App.showTips(res.Message, 2500);
                                $('#btnSave').removeAttr("disabled");
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips("操作失败，请重试!", 2500);
                        $('#btnSave').removeAttr("disabled");
                    }
                });
                
                // MpService.Bonus.saveUserBonusAdd(formData)
                //     .then(function (res) {
                //         if (res.Code === 1) {
                //             App.showTips("操作成功！", 1500, function () {
                //                 window.location.href = "/a/user/Bonus/UserBonusAdd?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                //             });
                //         } else {
                //             App.showTips(res.Message || '操作失败', 2500);
                //             $('#btnSave').removeAttr("disabled");
                //         }
                //     })
                //     .catch(function (error) {
                //         App.showTips("操作失败，请重试!", 2500);
                //         $('#btnSave').removeAttr("disabled");
                //     });
            }
            else {
                App.showTips("增减积分为空，无法继续操作!", 2500);
            }
        //}
        //else {
        //    checkCardNoMobile();
        //}
    }

    jQuery.validator.addMethod("IsIntGtZero", function (value,element) {
        value = parseInt(value);
        return this.optional(element) || value > 0;
    }, "请输入合法数字");

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                CardNo: {
                    required: true,
                    //number:true
                },
                //BonusTime:{
                //    required: true
                //},
                BonusTime_HH: {
                    required: true
                },
                BonusAction: {
                    required: true
                },
                txtBonus: {
                    required: true,
                    digits: true,
                    IsIntGtZero:true
                },
                //Desc: {
                //    required: true
                //}
            },

            messages: {
                CardNo: {
                    required: function () {
                        $("#lab_CardNo").text('');
                        $("#lab_Mobile").text('');
                        $("#lab_MallCardLevel").text('');
                        $("#lab_MallCardBonus").text('');
                        $("#lab_CreateTime").text('');
                        $("#lab_ApplyTime").text('');
                        $("#lab_MallCardDetail").unbind("click");
                        $("#divMallCardInfo").hide();
                        return "请输入会员卡号/手机号";
                    },
                    //number:"请输入数字"
                },
                //BonusTime: {
                //    required: "请选择积分时间"
                //},
                BonusTime_HH:{
                    required: "请输入积分时间"
                },
                BonusAction: {
                    required: "请选择积分类型"
                },
                txtBonus: {
                    required: "请输入积分",
                    digits: "请输入合法数字",
                    IsIntGtZero: "请输入合法数字"
                },
                //Desc: {
                //    required: "请输入积分备注",
                //}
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



        $('#btnSave').click(function () {
            if (form.validate().form()) {
                //postData();
                var txtBonus = $("#txtBonus").val();
                if (txtBonus >= 100000) {
                    if (confirm("您输入的积分值较大，确认要继续吗？")) {
                        postData();
                    }
                } else {
                    postData();
                }
            } else {
                checkCardNoMobile();
            }
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-right',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn',
        });
        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        Inputmask("hh:mm:ss").mask($("#BonusTime_HH"));

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
            checkCardNoMobile();
        }
    }


    return {
        init: function () {
            handleEdit();
            window.checkCardNoMobile = checkCardNoMobile;
            $("#CardNo").focus();
        }
    };

}();