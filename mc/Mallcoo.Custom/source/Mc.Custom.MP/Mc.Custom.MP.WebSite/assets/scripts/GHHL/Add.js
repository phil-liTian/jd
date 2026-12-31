var Edit = function () {
    var form = $('#formConfig');

    var falg = true;

    var Initial = function () {
      

        $('#btnCancel').click(function () {
            //location.href = Menu.siteUrl + "GHHL/LongList?mallID=" + "@ViewBag.MallID" + "&groupID=" + App.getQueryStringByName('groupID');
            window.location.href = "/GHHL/LongList?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
        });

        $("#ShopID").change(function () {
            console.log($(this).val());
            if ($(this).val() > 0) {
              var $shopinfo = $("#ShopID").find("option:selected");

                $('#shopInfo').show();
                $("#ShopName").val($shopinfo.data('name'));
                //$("#ShopDoorNo").val($shopinfo.data('doorNo'));
                $("#ShopDoorNo").val($shopinfo.data('floorname') + "-" + $shopinfo.data('doorno'));
                var logo = $shopinfo.data('logo');

                if (logo != null && logo != "") {
                    $("#ShopLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(logo, 100, 1));
                    $("#ShopLogo").data('src', logo);
                } else {
                    $("#ShopLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_100x1_3_0_0.jpg");
                    $("#ShopLogo").data('src', '');
                }

            } else {
                $('#shopInfo').hide();
                $("#ShopDoorNo").val("");
                $("#ShopLogo").data('url', "");
                $("#ShopName").val("");
            }
        });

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
            $this = $(this);
            $this.next().val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            $this.next().next().val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            $this.val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));

        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $this.next().val('');
            $this.next().next().val('');
        });


        App.uploadifive("sharePictureUploadify", "上传", 56, 25, "divQueueForUploadifySharePicture", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
       
                        $("#Photo_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


    };
    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    };
    var Save = function () {
        var data = form.serializeObject();
        console.log($("#WaterFallEmpty").val());
        var doorNo = $("#ShopDoorNo").val();
        var logo = $("#ShopLogo").data('src');
        if ($("#WaterFallEmpty").val()==0) {
            if (data.ShopID == 0) {
                App.showTips("请选择商户名称");
                return false;
            }
            if (doorNo == "") {
                App.showTips("请前往【商户列表】填写商户铺位号");
                return false;
            }
            if (logo == "") {
                App.showTips("请前往【商户列表】填写商户Logo");
                return false;
            }
        }
        if (data.ShopID != 0) {
            data.ShopDoorNo = doorNo;
            data.ShopLogo = logo;
        }


       
        if (data.Title == "") {
            App.showTips("请输入展示标题");
            return false;
        }
        if (data.Photo == "") {
            App.showTips("请输入展示图片");
            return false;
        }
        if (data.TimeArea == "") {
            //App.showTips("请输入展示时间");
            //return false;
            data.ShowTimeStart = null;
            data.ShowTimeEnd = null;
        }

        var postData = {
            fromdata: JSON.stringify(data)
        };

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            url: "/GHHL/Save",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('保存成功', 1500, function () {
                        setTimeout(function () {
                            window.location.href = "/GHHL/LongList?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');

                        }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });


    };

    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        Save: Save,

    };

}();