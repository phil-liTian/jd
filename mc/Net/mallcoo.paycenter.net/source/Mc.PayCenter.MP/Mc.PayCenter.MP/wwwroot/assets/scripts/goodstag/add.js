var Add = function () {
    var form = $('#formGoodsTag');

    var validateForm = function () {
        if ($("#txt_name").val() == "") {
            ShowError("请填写GoodsTag名称");
            return false;
        }
        if ($("#txt_goodsTag").val() == "") {
            ShowError("请填写GoodsTag");
            return false;
        }
        if ($('#enjoyMaxLimit').prop("checked") == false && ($("#txt_enjoyLimit").val() == '' || parseInt($("#txt_enjoyLimit").val()) == 0)) {
            ShowError("请输入享受次数");
            return false;
        }

        if ($("#beginTime").val() == "" || $("#endTime").val() == "") {
            ShowError("请填写有效期");
            return false;
        }

        if ($("input[name='Type']:checked").val() == "1" && $("#mallSelect li").hasClass("select2-search-choice")<=0) {
            ShowError("请选择商场");
            return false;
        }

        if ($("input[name='AppIds']:checked").length <= 0) {
            ShowError("请先设置业务类型");
            return false;
        }
        if ($("#beginTime").val() == "" || $("#endTime").val() == "") {
            ShowError("请填写有效期");
            return false;
        }
        return true;
    }

    // 新增、编辑
    var doAddConfig = function () {
        if (validateForm()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: $("#formGoodsTag").serialize(),
                url: "/GoodsTag/DoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.Code == 1) {

                            var hrefUrl = "/GoodsTag/Add?id=" + res.Id;
                            App.showTips(res.Message == "ok" ? "保存成功" : res.Message, 1000, function () {
                                location.href = hrefUrl;
                            });
                        }
                        else {
                            ShowError(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }


    var timer = {
        initTimer: function (inputId, startName, endName, isNeedClear, cancelLabel) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            cancelLabel = cancelLabel || "清除";

            var initStartDate = new Date().dateAdd("d", -6);
            var initEndDate = new Date().dateAdd("d", 1);
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": cancelLabel,
                    "format": "YYYY/MM/DD HH:mm",
                },
                "startDate": initStartDate,
                "endDate": initEndDate
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + endName + "]").val(end.format('YYYY/MM/DD HH:mm'));
                $("#" + inputId).val(start.format('YYYY/MM/DD HH:mm') + ' 至 ' + start.format('YYYY/MM/DD HH:mm'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY/MM/DD HH:mm') + ' 至 ' + picker.endDate.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                if (isNeedClear) {
                    $("#" + inputId).val('');
                    $("input[name=" + startName + "]").val('');
                    $("input[name=" + endName + "]").val('');
                }
                else {
                    $("input[name=" + startName + "]").val(initStartDate.Format('yyyy/MM/dd hh:mm'));
                    $("input[name=" + endName + "]").val(initEndDate.Format('yyyy/MM/dd hh:mm'));
                    $("#" + inputId).val(initStartDate.Format('yyyy/MM/dd hh:mm') + " 至 " + initEndDate.Format('yyyy/MM/dd hh:mm'));
                }
            });
        }
    }

    var uploadCompleted = function (file, res) {
        if (res) {
            var data = JSON.parse(res);
            var pageContent = $('.form');
            App.unblockUI(pageContent);
            if (data.Code != 1) {
                alert(data.Message);
                $("#importDataDiv").hide();
            } else {
                $("#importDataDiv").show();
                $(".importDataLabel").text(data.ImportCount+"条记录");
            }
        }

    }
    //初始化数据
    var handleEdit = function () {


        timer.initTimer("time", "beginTime", "endTime", false, "重置");
        $('input:radio[name="Type"]').change(function () {
            typeRadioChange();
        });

        $("#btnSave").click(function () {
            doAddConfig();

        });

        $('#enjoyMaxLimit').click(function () {
            if ($(this).prop("checked")) {
                $("#txt_enjoyLimit").val("");
                $("#txt_enjoyLimit").attr('placeholder', '')
                $("#txt_enjoyLimit").attr("disabled", "disabled");
            }
            else {
                $("#txt_enjoyLimit").attr('placeholder', '请输入大于0的整数')
                $("#txt_enjoyLimit").removeAttr("disabled");
                $("#txt_enjoyLimit").val("0");
            }
        });

        $("#uploadFile").click(function () {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
        });



        //上传excel
        $(document).ready(function () {
            var id = $("#hidConfigId").val();
            $("#uploadFile").uploadifive({
                'swf': '/assets/scripts/Plugins/jquery-uploadify-v3.2.1/uploadify.swf',
                'uploadScript': '/GoodsTag/UploadUserId?configId=' + id,
                'buttonText': '上传',
                'buttonClass': 'btn green',
                'onUploadComplete': uploadCompleted,
                'height': 35,
                'width': 120,
                'removeCompleted': true,
            });
            $("#uploadifive-uploadFile").css('line-height', '28px');
        });
    }

    var typeRadioChange = function () {
        var radionVal = $('input:radio[name="Type"]:checked').val();
        var hiddieId = $("#hidConfigId").val();
        if (radionVal == '1') {
            $("#mallSelect").show();
            $("#userDiv").hide();
            $("#csvTxtWarn").hide();
        }
        else {
            $("#mallSelect").hide();
            if (parseInt(hiddieId) > 0 && parseInt($("#hidUserNumber").val())<=0) {
                $("#userDiv").show();
            }
            $("#csvTxtWarn").show();
        }
    }




    return {
        init: function () {
            handleEdit();
            typeRadioChange();
        },
        doAddConfig: doAddConfig,

    };
}();