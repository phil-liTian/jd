var Config = function () {
    //获取街区下的楼层
    var getBlockFloor = function () {
        var rqData = "mallID=" + $("#mallID").val() + "&blockID=" + $("#blockID").val();
        
        var pageContent = $('#divFloor');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: SiteDomain_Current + "api/map/MallFP/GetBlockFloor",
            success: function (res) {
                if (res != null && res != "") {
                    if (!res.m) {
                        App.showTips(res.e, 1500, function () {
                            window.location.reload();
                        });
                    } else {
                        $("#tblBlockFloor tbody").html("");
                        if (res.d != null) {
                            var floorList = "";
                            $.each(res.d, function (key, val) {
                                floorList += setBlockFloorData(val);
                            });
                            $("#tblBlockFloor tbody").append(floorList);
                        }
                    }
                    App.unblockUI(pageContent);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("数据加载失败，请重试!");
            }
        });
    }
    //设置楼层数据
    var setBlockFloorData = function (floor) {
        var blockId = $("#blockID").val();
        var fpid = floor.MallFloorPlanID;
        var hrefSvgExport = SiteDomain_Current + "api/map/MallFP/GetFloorPlanSVG?mallID=" + $("#mallID").val() + "&floorID=" + floor.ID + "&blockID=" + blockId;
        var hrefSvg = SiteDomain_Current + "a/map/MallFP/FloorPlan?mallID=" + $("#mallID").val() + "&floorID=" + floor.ID + "&blockID=" + blockId;

        var str = '<tr>'
                + '<td data-name="ID" >' + floor.ID + '</td>'
                + '<td data-name="Name" >' + floor.Name + '</td>'
                + '<td data-name="IsHavePark">'
                    + (floor.IsHavePark ? "是" : "否")
                + '</td>'
                + '<td data-name="IsHaveShop">'
                    + (floor.IsHaveShop ? "是" : "否")
                + '<td data-name="IsHaveMallFloorPlan">'
                    + (fpid != "0" ? "是" : "否")
                + '</td>';

                if (_isSuperAdmin) {
                    str += '<td><a class="btn btn-warning" onclick="editFloorPlan(' + floor.ID + ',\'' + fpid + '\',' + blockId + ')"><i class="icon-pencil"></i>上传楼层平面图</a>&nbsp;&nbsp;'
                        + (fpid != "0" ? '<a class="btn btn-info" href="' + hrefSvgExport + '"><i class="icon-eye"></i>导出</a>&nbsp;&nbsp;' : '&nbsp;&nbsp;')
                        + '<a class="btn btn-success" href="' + hrefSvg + '"><i class="icon-search"></i>查看楼层平面图</a>'
                        +'</td></tr>';
                } else {
                    str += '<a class="btn btn-success" href="' + hrefSvg + '"><i class="icon-search"></i>查看楼层平面图</a>'
                        +'</td></tr>';
                }

        return str;
    }


    //上传楼层平面图
    var editFloorPlan = function (floorID, fpid,blockID) {
        if (fpid != "0") {
            $("#txtFloorPlanID").val(fpid);
            $("#txtFloorID").val(floorID);
            $("#txtBlockID").val(blockID);
            var svgStr = "";

            $.ajax({
                type: "GET",
                async: false,
                data: "mallid=" + $("#mallID").val() + "&floorid=" + floorID + "&blockid=" + blockID + "&" + Math.random(),
                url: SiteDomain_Current + "api/map/Service/GetFloorPlanSVG",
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
            $("#txtBlockID").val(blockID);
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
    //保存楼层平面图, 如果勾选了‘是否删除存在的地图’则要弹出确认提示
    var saveFloorPlan = function () {

        var deleteFloorPlan = $("#IsDeleteFloorPlan").is(":checked");
        if (deleteFloorPlan) {
            if (confirm("原有地图会被删除，删除后数据不可恢复，新上传地图需要重新落位。是否保存？")) {
                SaveFloorPlanConfirm(true);
            }
        } else {
            SaveFloorPlanConfirm(false);
        }
    }
    function SaveFloorPlanConfirm(deleteFloorPlan) {
        var floorPlanJson = $("#formFloorPlanInfo").serializeObject();
        floorPlanJson.MallID = $("#mallID").val();
        floorPlanJson.SVG = $("#txtSVG").val();//$("#divSVG").html();

        $("#divFloorPlanEdit").modal("hide");
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ mallFloorPlan: floorPlanJson, deleteFloorPlan: deleteFloorPlan }),
            // data: { data: JSON.stringify(floorPlanJson), deleteFloorPlan: deleteFloorPlan },
            url: SiteDomain_Current + "api/map/MallFP/EditFloorPlan",
            success: function (res) {
                  if (res != null && res != "") {
                    App.showTips(res.m ? "保存成功！" : res.e);
                    if (res.m) {
                        setTimeout(function () { window.location.reload(); }, 500);
                    }
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }




    var handle = function () {

        $("#blockID").change(function () {
            getBlockFloor();
        });

        var _uploadify = $("#SVGUploadify").uploadifive({
            'auto': true,
            'multi': false,
            'buttonText': "上传",
            'buttonClass': 'button-size',//自定义样式
            'width': 90,
            'height': 20,
            'queueID': "",
            'removeCompleted': true,
            'fileType': ['xml', 'svg'],
            'fileTypeDesc': '只能上传xml和svg文件',
            'formData': { 'folder': "mc", AuthType:'2','UpLoadFileType': App.UpLoadType.File },
            'uploadScript': SiteDomain_Current + "api/map/Service/GetUploadFileContent",
            'onSelect': function (file) {
            },
            'onError': function () {
                window.alert('上传错误请重试');
            },
            'onUploadComplete': function (file, data) {
                if (arguments[0] != null && arguments[1] != null) {
                    var resJSON = JSON.parse(arguments[1]);
                    if (resJSON.e == '') {
                        $("#divSVG").html(resJSON.d);
                        $("#txtSVG").val(resJSON.d);
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }
        });
    }

    var _isSuperAdmin = false;

    return {
        init: function (isSuperAdmin) {
            _isSuperAdmin = isSuperAdmin;

            handle();
            getBlockFloor();

            window.editFloorPlan = editFloorPlan;
            window.removeFloorPlan = removeFloorPlan;
            window.saveFloorPlan = saveFloorPlan;
        }

    };

}();