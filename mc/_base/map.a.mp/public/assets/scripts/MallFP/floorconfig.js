var FloorConfig = function () {

    var saveFloorConfig = function () {

        var floorListData = getFloorListData();
        var result = floorListData.every(function (item) {
            return isFinite(item.ID) && parseInt(item.ID) == item.ID;
        });
        if (!result) {
            App.showTips("楼层ID必须是连续的、从小到大的整数");
            return false;
        }
        var rqData = "mallID=" + $("#MallID").val() + "&floordata=" + encodeURIComponent(JSON.stringify(floorListData));

        $.ajax({
            type: "POST",
            data: rqData,
            contentType: "application/x-www-form-urlencoded",
            url: SiteDomain_Current + "api/map/MallFP/EditFloorList",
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
                var isEntrance = $(this).find("td[data-name='IsEntrance']").children(); {
                    if (isEntrance.length > 0) {
                        info.IsEntrance = isEntrance[0].value;
                    }
                }

                dataArray.push(info);
            });
        }

        return dataArray;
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
                data: "mallid=" + $("#MallID").val() + "&floorid=" + floorID + "&" + Math.random(),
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
        floorPlanJson.MallID = $("#MallID").val();
        floorPlanJson.SVG = $("#txtSVG").val();//$("#divSVG").html();

        $("#divFloorPlanEdit").modal("hide");
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ mallFloorPlan: floorPlanJson, deleteFloorPlan: deleteFloorPlan }),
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
            url: SiteDomain_Current + "api/map/MallFP/EditFloorShopJson",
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

    var handleForm = function () {

        $("#btnSave").click(function () {
            saveFloorConfig();
        });

        var folder = "mc";

        var _uploadify = $('#SVGUploadify').uploadifive({
            'auto': true,
            'multi': false,
            'buttonText': "上传",
            'buttonClass': 'button-size',//自定义样式
            'width': 56,
            'height': 25,
            'queueID': "divSVGUploadify",
            'removeCompleted': true,
            'formData': { 'folder': folder, 'AuthType': 2, 'UpLoadFileType': App.UpLoadType.File },//以后用upload3时，一定要注意此参数的问题，否则会上传不成功，因为app.js中的upload目前是错的
            'uploadScript': SiteDomain_Current + "api/map/Service/GetUploadFileContent",//App.UploadBaseURL,
            'fileType': ['xml', 'svg'],
            'fileTypeDesc': '只能上传xml和svg文件',
            'onSelect': function (file) {
            },
            'onError': function () {
                if (arguments[3] != null) {
                    window.alert('上传错误请重试，代码：' + arguments[3].info);
                }
            },
            'onUploadComplete': function (data) {
                if (arguments[1] != null) {
                    var resJSON = JSON.parse(arguments[1]);
                    if (resJSON.e == '') {
                        $("#divSVG").html(resJSON.d);
                        $("#txtSVG").val(resJSON.d);
                    }
                }
            }
        });
        var _jsonUploadify = $('#JsonUploadify').uploadifive({

            'auto': true,
            'multi': false,
            'buttonText': "上传",
            'buttonClass': 'button-size',//自定义样式
            'width': 90,
            'height': 20,
            'queueID': "",
            'removeCompleted': true,
            'formData': { 'folder': "mc", 'AuthType': 2, 'UpLoadFileType': App.UpLoadType.File },
            'uploadScript': App.UploadBaseURL,
            'fileType': ['json'],
            'fileTypeDesc': '只能上传json文件',
            'onSelect': function (file) {
            },
            'onError': function () {
                window.alert('上传错误请重试');
            },
            'onUploadComplete': function (data) {
                if (arguments[1] != null) {
                    var resJSON = eval('(' + arguments[1] + ')');
                    if (resJSON.err == '') {
                        $("#txtJson").html(data.fileContent);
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
            url: SiteDomain_Current + "api/map/MallFP/SyncMallFloorConfig",
            success: function (res) {
                if (res.d) {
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