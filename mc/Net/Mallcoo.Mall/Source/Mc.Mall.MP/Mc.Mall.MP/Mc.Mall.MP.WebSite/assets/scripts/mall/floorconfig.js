var FloorConfig = function () {

    var saveFloorConfig = function () {

        var rqData = "mallID=" + $("#MallID").val() + getFloorListData();

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Mall/EditFloorList",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err);
                    if (res.success) {
                        window.location.reload();
                    }
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var getFloorListData = function () {
        var floorListData = "";
        var dataArray = [];

        if ($("#tblFloor tbody tr").length > 0) {
            $("#tblFloor tbody tr").each(function (i) {
                var info = {};
                var objInputs = $(this).find("input");
                info.ID = objInputs.eq(0).val();
                info.Name = objInputs.eq(1).val();
                info.Tag = objInputs.eq(2).val();
                var selIsHavePark = $(this).find("td[data-name='IsHavePark']").children();
                if (selIsHavePark != null && selIsHavePark.length > 0) {
                    info.IsHavePark = selIsHavePark[0].value;
                }
                var selIsHaveShop = $(this).find("td[data-name='IsHaveShop']").children();
                if (selIsHaveShop != null && selIsHaveShop.length > 0) {
                    info.IsHaveShop = selIsHaveShop[0].value;
                }
                dataArray.push(info);
            });

            floorListData = "&floordata=" + encodeURIComponent(JSON.stringify(dataArray));
        }


        return floorListData;
    }

    //添加楼层
    var addFloor = function () {
        var str = '<tr>'
                + '<td data-name="ID"><input type="text" class="form-control col-md-12" value="" name="floorID" autocomplete="off"></td>'
                + '<td data-name="Name" ><input type="text" class="form-control col-md-12" value="" name="floorName" autocomplete="off"></td>'
                + '<td data-name="Tag"><input type="text" class="form-control col-md-12" value="" name="floorTag" autocomplete="off"></td>'
                + '<td></td><td></td><td></td><td></td><td></td><td></td>'
                + '<td><a class="btn btn-danger" onclick="delFloor(this)"><i class="icon-minus icon-white"></i> 删除楼层</a></td></tr>';
        $("#tblFloor tbody").append(str);
    }

    //删除楼层
    var delFloor = function (obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }

    //上传楼层平面图
    var editFloorPlan = function (floorID, fpid) {
        if (fpid != "") {
            $("#txtFloorPlanID").val(fpid);
            $("#txtFloorID").val(floorID);
            var svgStr = "";
            $.ajax({
                type: "GET",
                async: false,
                data: "mallid=" + $("#MallID").val() + "&floorid=" + floorID + "&" + Math.random,
                url: "/service/GetFloorPlanSVG",
                success: function (res) {
                    svgStr = res;
                },
                error: function (res) {

                }
            });

            $("#divSVG").html(svgStr);
            $("#txtSVG").val(svgStr);
        } else {
            $("#txtFloorPlanID").val("");
            $("#txtFloorID").val(floorID);
            $("#divSVG").html("");
            $("#txtSVG").val("");
        }
        $("#divFloorPlanEdit").modal("show");
    }

    //删除楼层平面图
    var removeFloorPlan = function () {
        if (confirm("确定要删除此楼层平面图吗？")) {
            $("#divSVG").html("");
            $("#txtSVG").val("");
        }
        return false;
    }

    //保存楼层平面图
    var saveFloorPlan = function () {
        var floorPlanJson = $("#formFloorPlanInfo").serializeObject();
        floorPlanJson.MallID = $("#MallID").val();
        floorPlanJson.SVG = $("#txtSVG").val();//$("#divSVG").html();

        $("#divFloorPlanEdit").modal("hide");
        $.ajax({
            type: "POST",
            data: "data=" + encodeURIComponent(JSON.stringify(floorPlanJson)),
            url: "/Mall/EditFloorPlan",
            success: function (res) {

                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err);
                    if (res.success) {
                        setTimeout(function () { window.location.reload(); }, 500);
                    }
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }

    //上传json
    var editFloorShopJson = function (floorid) {
        $("#txtSelFloorID").val(floorid);
        $("#txtJson").val("");
        $("#divFloorShopJsonEdit").modal("show");
    }

    //保存楼层商户json数据
    var saveFloorShopJson = function () {
        var jsonData = $("#txtJson").val();
        if (jsonData == "") {
            alert("请先上传json数据");
        }
        var rqData = "mallid=" + $("#MallID").val() + "&floorid=" + $("#txtSelFloorID").val() + "&data=" + encodeURIComponent(jsonData);

        $("#divFloorShopJsonEdit").modal("hide");
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Mall/EditFloorShopJson",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err);
                    if (res.success) {
                        setTimeout(function () { window.location.reload(); }, 500);
                    }
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var handleForm = function () {

        $("#btnSave").click(function () {
            saveFloorConfig();
        });

        var _uploadify = $('#SVGUploadify').uploadify({
            'uploader': '/assets/plugins/jquery-uploadify/uploadify.swf',
            'script': '/Service/GetUploadFileContent',
            'scriptData': { 'UpLoadFileType': 'File' },
            'buttonImg': App.ImgBaseURL + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png",
            'rollover': true,
            'cancelImg': '/assets/plugins/jquery-uploadify/uploadify-cancel.png',
            'width': 90,
            'height': 20,
            'scriptAccess': 'always',
            'auto': true,
            'multi': false,
            'fileExt': '*.xml;*.svg',
            'fileDesc': 'Web Files (*.xml;*.svg)',
            'onOpen': function (event, queueId, fileObj) {
            },
            'onSelect': function () {
            },
            'onError': function () {
                window.alert('上传错误请重试');
            },
            'onComplete': function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        var fileContent = resJSON.fileContent;
                        $("#divSVG").html(fileContent);
                        $("#txtSVG").val(fileContent);
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }
        });

        var _jsonUploadify = $('#JsonUploadify').uploadify({
            'uploader': '/assets/plugins/jquery-uploadify/uploadify.swf',
            'script': '/Service/GetUploadFileContent',
            'scriptData': { 'UpLoadFileType': 'File' },
            'buttonImg': App.ImgBaseURL + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png",
            'rollover': true,
            'cancelImg': '/assets/plugins/jquery-uploadify/uploadify-cancel.png',
            'width': 90,
            'height': 20,
            'scriptAccess': 'always',
            'auto': true,
            'multi': false,
            'fileExt': '*.json;',
            'fileDesc': 'Web Files (*.json;)',
            'onOpen': function (event, queueId, fileObj) {
            },
            'onSelect': function () {
            },
            'onError': function () {
                window.alert('上传错误请重试');
            },
            'onComplete': function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        var fileContent = resJSON.fileContent;
                        $("#txtJson").val(fileContent);
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }
        });
    }

    //用于同步商家楼层信息
    $("#btnSync").click(function () {

        var postData = {
            mallid: $("#MallID").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Mall/SyncMallFloorConfig",
            success: function (res) {
                if (res.success) {
                    App.showTips("同步成功！");
                }
            },
            error: function (res) {
                App.showTips("同步失败，请重试!");
            }
        });
    });

    return {
        //main function to initiate the module
        init: function () {
            handleForm();

            window.addFloor = addFloor;
            window.delFloor = delFloor;

            window.editFloorPlan = editFloorPlan;
            window.removeFloorPlan = removeFloorPlan;
            window.saveFloorPlan = saveFloorPlan;
            window.editFloorShopJson = editFloorShopJson;
            window.saveFloorShopJson = saveFloorShopJson;
        }

    };

}();