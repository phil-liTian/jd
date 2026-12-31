var Config = function () {
    //保存
    var saveBlockFloorConfig = function () {
        var blockID = $("#blockID").val();
        if (blockID == null) {
            alert("街区不能为空，请先维护街区！");
            return false;
        }
        var rqData = "mallID=" + $("#mallID").val() + "&blockID=" + blockID + getBlockFloorListData();
        var pageContent = $('#tblBlockFloor');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/EditBlockFloorList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m == 1 ? "保存成功！" : res.e, 1500, function () {
                        window.location.reload();
                    });

                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var getBlockFloorListData = function () {
        var floorListData = "";
        var dataArray = [];

        if ($("#tblBlockFloor tbody tr").length > 0) {
            $("#tblBlockFloor tbody tr").each(function (i) {
                var info = {};
                var objInputs = $(this).find("input");

                var selName = $(this).find("td[data-name='Name']").children();
                if (selName != null && selName.length > 0) {
                    info.ID = selName[0].value;
                    info.Name = selName.find("option:selected").text();
                }

                //info.Description = objInputs.eq(2).val();
                info.Tag = objInputs.eq(0).val();
                //var selector = $(this).find("select");
                //if (selector != null && selector.length > 0) {
                //    info.IsHavePark = selector[0].value;
                //}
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
    var addBlockFloor = function () {
        var option = '';
        for (var i = 0; i < _floorlist.length; i++) {
            option += '<option value="' + _floorlist[i].ID + '">' + _floorlist[i].Name + '</option>';
        }
        var str = '<tr>'
                //+ '<td data-name="ID"><input type="text" class="form-control input-xsmall" value="" name="blockID" autocomplete="off"></td>'
                //+ '<td data-name="Name" ><input type="text" class="form-control input-small" value="" name="blockName" autocomplete="off"></td>'
                + '<td data-name="Name" ><select class="form-control">' + option + '</select></td>'
                //+ '<td data-name="Tag"><input type="text" class="form-control input-small" value="" name="floorTag" autocomplete="off"></td>'
                + '<td data-name="IsHavePark"><select class="form-control input-small"><option value="false">否</option><option value="true">是</option></select></td>'
                + '<td data-name="IsHaveShop"><select class="form-control input-xsmall"><option value="false">否</option><option value="true">是</option></select></td>'
                + '<td><a class="btn btn-danger" onclick="delBlockFloor(this)"><i class="icon-minus icon-white"></i>删除楼层</a></td></tr>';
        $("#tblBlockFloor tbody").append(str);
    }

    //删除楼层
    var delBlockFloor = function (obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }
    //获取街区下的楼层
    var getBlockFloor = function () {

        var rqData = "mallID=" + $("#mallID").val() + "&blockID=" + $("#blockID").val();

        var pageContent = $('#divFloor');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/GetBlockFloor",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m !== 1) {
                        App.showTips(res.e, 1500, function () {
                            window.location.reload();
                        });
                    } else {
                        $("#tblBlockFloor tbody").html("");
                        if (res.d != null) {
                            var floorList = "";

                            $.each(res.d?.FloorList || [], function (key, val) {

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
                App.showTips("保存失败，请重试!");
            }
        });
    }
    //设置楼层数据
    var setBlockFloorData = function (floor) {
        var option = '';
        for (var i = 0; i < _floorlist.length; i++) {
            if (floor.ID == _floorlist[i].ID) {
                option += '<option value="' + _floorlist[i].ID + '" selected>' + _floorlist[i].Name + '</option>';
            } else {
                option += '<option value="' + _floorlist[i].ID + '">' + _floorlist[i].Name + '</option>';
            }
            
        }
        var str = '<tr>'
                //+ '<td data-name="ID"><input type="text" class="form-control input-xsmall" value=' + floor.ID + ' name="blockID" autocomplete="off"></td>'
                //+ '<td data-name="Name" ><input type="text" class="form-control input-small" value=' + floor.Name + ' name="blockName" autocomplete="off"></td>'
                + '<td data-name="Name" ><select class="form-control">' + option + '</select></td>'
                //+ '<td data-name="Tag"><input type="text" class="form-control col-md-12" value="' + floor.Tag + '" name="floorTag" autocomplete="off"></td>'
                + '<td data-name="IsHavePark"><select class="form-control input-small">'
                    + '<option value="false" ' + (!floor.IsHavePark ? "selected" : "") + '>否</option>'
                    + '<option value="true" ' + (floor.IsHavePark ? "selected" : "") + '>是</option>'
                + '</select></td>'
                + '<td data-name="IsHaveShop"><select class="form-control input-small">'
                    + '<option value="false" ' + (!floor.IsHaveShop ? "selected" : "") + '>否</option>'
                    + '<option value="true" ' + (floor.IsHaveShop ? "selected" : "") + '>是</option>'
                + '</select></td>'
                + '<td><a class="btn btn-danger" onclick="delBlockFloor(this)"><i class="icon-minus icon-white"></i>删除楼层</a></td></tr>';
        return str;

    }

    var handle = function () {
        $("#btnSave").click(function () {
            saveBlockFloorConfig();
        });

        $("#blockID").change(function () {
            getBlockFloor();
        });
    }

    var _floorlist=[];
    return {
        //main function to initiate the module
        init: function (floorlist) {
            handle();
            _floorlist = floorlist;
            window.addBlockFloor = addBlockFloor;
            window.delBlockFloor = delBlockFloor;
        }

    };

}();