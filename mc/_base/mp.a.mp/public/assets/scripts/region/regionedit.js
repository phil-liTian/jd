var Edit = function () {
    //获取当前数据属于第几节点
    //如果是第一节点，则不需要查询父类信息
    //如果是第二节点，则需查询所有第一节点数据
    //如果是第三节点，则需查询第一节点与第二节点数据
    var getRegionList = function () {
        //获取当前数据所属节点
        var depthId = $("#Depth").val();
        if (depthId == "1") {
            $("#parentDiv").hide();
        } else if (depthId == "2") {
            getProvincesList(0, 0, $("#hidRegionProvinceID").val());
            $("#parentDiv").show();
            $("#provincesDiv").show();
            $("#cityDiv").hide();

        } else {
            getProvincesList(0, 0, $("#hidRegionProvinceID").val());
            getProvincesList($("#hidRegionProvinceID").val(), 0, $("#hidRegionCityID").val());
            $("#parentDiv").show();
            $("#provincesDiv").show();
            $("#cityDiv").show();
        }

    };
    //获取省市数据
    var getProvincesList = function (parentId, nextSet, id) {
        var postData = {
            parentId: parentId
        };
        var pageContent = $('#parentDiv');
        App.blockUI(pageContent, false);

        if ($("#MallProvince").val() != "") {
            $("#s2id_MallProvinces").find('.select2-chosen').text($("#MallProvince").val());
        }

        var optionStr = "";
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Region/ProvinceList",
            success: function (res) {
                App.unblockUI(pageContent);
                // 兼容JSON格式
                var dataList = res.d && res.d.data ? res.d.data : [];
                if (dataList.length > 0) {
                    var selectedValue = 0;
                    $.each(dataList, function (i, item) {
                        if (item.ID == Number(id)) {
                            optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            $("#MallProvince").val(item.Name);
                            selectedValue = item.ID;
                        }
                        else {
                            optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        }
                    });
                    $("#MallProvinces").html(optionStr);
                    $("#MallProvinces").val(selectedValue);
                } else {
                    $("#provincesDiv").html("<option value=''>请选择省市</option>");
                }
            },
            error: function (res) {
            }
        });
    };
    //获取区县数据
    var getCityList = function (parentId, id) {

        var postData = {
            parentId: parentId
        };

        var pageContent = $('#parentDiv');
        App.blockUI(pageContent, false);

            if ($("#MallCity").val() != "") {
                $("#s2id_MallCitys").find('.select2-chosen').text($("#MallCity").val());
            }

        var optionStr = "";
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Service/GetRegionListByParentId",
            success: function (res) {
                App.unblockUI(pageContent);
                // 兼容JSON格式
                var dataList = res.d && res.d.List ? res.d.List : [];
                if (dataList.length > 0) {
                    optionStr = "<option value=''>请选择城市</option>";
                    var selectedValue = 0;
                    $.each(dataList, function (i, item) {
                        if (item.ID == Number(id)) {
                            optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            $("#MallCity").val(item.Name);
                            selectedValue = item.ID;
                        }
                        else {
                            optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        }
                    });
                    $("#MallCitys").html(optionStr);
                    $("#MallCitys").val(selectedValue);
                } else {
                    $("#MallCitys").html("<option value=''>请选择城市</option>");
                }
            },
            error: function (res) {
            }
        });
    };

    //保存数据
    var saveData = function () {
        var postData = {
            ID: $("#ID").val(),
            Name: $("#Name").val(),
            Depth: $("#Depth").val(),
            ZipCode: $("#ZipCode").val(),
            ParentID:0
        };

        switch (postData.Depth) {
            case "2":
                postData.ParentID = $("#MallProvinces").val();
                postData.HasDeveloped = $("#HasDeveloped").val();
                postData.IsHot = $("#IsHot").val();
                break;
            case "3":
                postData.ParentID = $("#MallCitys").val();
                break;
        }

        var postData1 = {
            entity: postData,
            isAdd: $("#hidIsAdd").val(),
            beforRegionID: $("#hidBeforeRegionID").val()
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData1),
            contentType: "application/json; charset=utf-8",
            url: "/api/mp/Region/RegionSave",
            success: function (res) {
                if (res.m == 1) {
                    window.location.href = "/a/mp/Region/RegionList";
                } else {
                    //提示信息
                    App.showTips(res.mess);
                    return;
                }
            },
            error: function (res) {
            }
        });


    };

    var depthDataChange = function () {
        var depthId = $("#Depth").val();
        switch (depthId) {
            case "1":
                $("#parentDiv").hide();
                $("#HasDevelopedDiv").hide();
                break;
            case "2"://选择了市数据
                getProvincesList(0, 0, $("#hidRegionProvinceID").val());
                $("#parentDiv").show();
                $("#provincesDiv").show();
                $("#cityDiv").hide();
                $("#HasDevelopedDiv").show();
                break;
            case "3"://选择了区数据
                getProvincesList(0, 0, $("#hidRegionProvinceID").val());
                if ($("#hidIsAdd").val() == "0") {
                    var hidRegionProvinceIDValue = $("#MallProvinces").val();
                    if (hidRegionProvinceIDValue != "" && hidRegionProvinceIDValue != "0") {
                        getCityList(hidRegionProvinceIDValue, 0);
                    } else {
                        $("#MallCitys").html("<option value=''>请选择城市</option>");
                    }
                } else {
                    getCityList($("#hidRegionProvinceID").val(), $("#hidRegionCityID").val());
                }
                $("#parentDiv").show();
                $("#provincesDiv").show();
                $("#cityDiv").show();
                $("#HasDevelopedDiv").hide();
                break;
        }
    }

    var handForm = function () {

        $("#Depth").change(function () {
            depthDataChange();
        });

        $("#MallProvinces").change(function () {
            $("#MallCity").val("请选择城市");
            getCityList($("#MallProvinces").val(), 0);
        });

        $("#btnSave").click(function () {
            saveData();
        });

        $("#btnCancle").click(function () {
            window.location.href = "/a/mp/Region/RegionList";
        })

        depthDataChange();
    };


    return {
        //main function to initiate the module
        init: function () {
            handForm();
        }
    };
}();