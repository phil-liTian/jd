var Edit = function () {

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    var valadatepostJson = function (postJson) {
        if (isNullOrEmpty(postJson.nickName)) {
            App.showTips('昵称不能为空');
            return false
        }
        if (isNullOrEmpty(postJson.EmployeeNo)) {
            App.showTips('员工编号不能为空');
            return false
        }
        if (isNullOrEmpty(postJson.Phone)) {
            App.showTips('手机号不能为空');
            return false
        }
        if (isNullOrEmpty(postJson.HeadPortrait)) {
            App.showTips('头像不能为空');
            return false
        }
        return true
    }

    //新增、编辑
    var postData = function () {
        let postJson = {
            "ID": $("#ID").val(),
            "MallID": $("#MallID").val(),
            "nickName": $("#nickName").val(),
            "EmployeeNo": $("#EmployeeNo").val(),
            "Phone": $("#Phone").val(),
            "HeadPortrait": $("#HeadPortraitImg").val()
        }
        if (valadatepostJson(postJson)) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $("#btnSave").attr("disabled", true);
            $.ajax({
                url: "/HL/SaveParkingOperator",    //请求的url地址
                dataType: "json",   //返回格式为json
                contentType: "application/json",
                data: JSON.stringify(postJson),    //参数值
                type: "POST",   //请求方式
                success: function (res) {
                    //请求成功时处理
                    if (res.success == true) {
                        App.unblockUI(pageContent);
                        App.showTips('处理成功!', 700, function () {
                            location.href = "/HL/ParkingOperatorConfIndex?mallid=" + Menu.mallID;
                        });
                    } else {
                        App.unblockUI(pageContent);
                        App.showTips(res.err);
                        $("#btnSave").attr("disabled", false);
                    }
                },
                error: function (res) {
                    //请求出错处理
                    $("#btnSave").attr("disabled", false);
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }

    var handleEdit = function () {
        App.uploadifive("imgHeadPortraitUploadify", "上传", 56, 25, "divHeadPortraitUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    if (fileType != "png" && fileType != "jpg") //png、jpg、jpeg
                    {
                        window.alert("请选择PNG/JPG格式的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 80 || ph != 80) {
                            App.showTips("请上传80*80的图片"); return false;
                        }
                        imgurl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 85, 1)
                        $("#imgHeadPortrait").attr("src", imgurl);
                        $("#HeadPortraitImg").val(imgurl);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $(".btnAdd").click(function () {
            postData()
        })
        $(".btngoback").click(function () {
            location.href = "/HL/ParkingOperatorConfIndex?mallid=" + Menu.mallID;
        });
    }
    var DelHeadPortrait = function () {
        $("#imgHeadPortrait").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#HeadPortraitImg").val("");
    }
    return {
        init: function () {
            handleEdit();
        },
        DelHeadPortrait: DelHeadPortrait
    };
}();