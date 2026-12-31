;
var ApplyConfig = function () {
    var form = $('#formMedal');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var formData = form.serializeObject();

            if ($("#Name").val() == "") {
                App.showTips("请填写活动名称");
                return false;
            }
            if ($("#GameID").val() == "") {
                App.showTips("请填写赠送游戏ID");
                return false;
            }
            if ($("#ProtocolURL").val() == "") {
                App.showTips("请填写用户协议地址");
                return false;
            }
            if ($("#TimeArea").val() == "") {
                App.showTips("请填写活动时间");
                return false;
            }

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            // 活动时间
            var timeArea = formData.TimeArea.split('~');
            formData.StartTime = timeArea[0];
            formData.EndTime = timeArea[1];



            var postData = {
                formData: JSON.stringify(formData)
            };


            $.ajax({
                type: "POST",
                data: postData,
                url: "/Apply/SaveApplyConfig",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/ActivitieApply/List?mallID=" + $("#mallID").val() + "&groupID=6";
                            }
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

    var handleEdit = function () {

        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
            },
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();