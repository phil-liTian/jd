var ShopFloorEdit = function () {

    var form = $('#formShopFloorEdit');
    var delLocInfo = new Array();
    //保存当前界面信息
    var postData = function () {
      
        //if (form.validate().form()) {
            
        var formData = form.serializeObject();

        //收集商铺和楼层对应关系列表信息
        var shopFloorInfo = getShopFloorInfo();
        var deleteLocInfo = getDelLocInfo();
        //组合最新的保存数据包
            var rqData = {
                formInfo: JSON.stringify(formData),
                shopFloorInfo: shopFloorInfo,
                deleteLocInfo: deleteLocInfo
            };
            if (!shopFloorInfo) {

            }
            else {
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/Shop/DoEditShopFloor",
                    success: function (res) {
                        if (res != null && res != "") {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });
                        }
                    },
                    error: function (res) {
                        App.showTips("保存失败，请重试!");
                    }
                });
            }
        //}

    }

    //初始化注册时间以及验证
    var handleBasicInfoEdit = function () {
   
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        //页面验证
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                DoorNo: {
                    required: true
                },
            },

            messages: {
                DoorNo: {
                    required: "请选择商铺号信息"
                }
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

    }

    //保存
    $('#btnSaveShopFloor').click(function () {
        postData();
    });


    //新增商铺和楼层多对多关系维护
    var addShopFloor = function () {
        var floorName = $('#FloorID').val();
        var rowIndex = 0;
        var _mapAreaID, _doorLoc;
        if ($("#tblShopFloor tr").length > 1)
            {
            _mapAreaID = $('#mapAreaID_0').val();
            _doorLoc = $('#doorLoc_0').val();
        }
        else
            {
            _mapAreaID = "";
            _doorLoc = "";
        }

        var trRowID = $("#tblShopFloor tr").length - 1;
        var trHtml = "<tr>";
        //添加楼层节点信息
        trHtml += "<td data-name='td_Floor'><div class='col-md-12 input-group'><select id='Floor_" + trRowID + "' name='Floor' class='form-control' onchange='onChanged_floor(this)'> ";
        //循环获取楼层信息
        $("#FloorTemp option").each(function () {
            var valuekey = $(this).val();
            var value = $(this).text();
            if (valuekey == floorName)
            {
                trHtml += "<option selected='selected' value='" + valuekey + "'>" + value + "</option> ";
            }
            else {
                trHtml += "<option value='" + valuekey + "'>" + value + "</option> ";
            }
            rowIndex += 1;
        });
        //添加标注位置节点信息
        trHtml += "</select> <span class='input-group-btn'> <button id='btnSetLoc_" + trRowID + "' class='btn blue' type='button' onclick='onClick_btnSetLoc(this)'>标注位置</button></span></div></td>";
        //添加商铺信息节点信息
        trHtml += "<td data-name='td_ddlDoorNo'><div class='col-md-12 input-group'><select id='ddlDoorNo_" + trRowID + "' name='ddlDoorNo' class='form-control select' onchange='onChanged_doorNo(this)'></select></div></td>";
        //添加商铺坐标节点信息
        trHtml += "<td data-name='td_doorLoc' hidden='hidden'><input id='doorLoc_" + trRowID + "' name='doorLoc' type='hidden' value='" + _doorLoc + "' /></td>";
        //添加商铺编号节点信息
        trHtml += "<td data-name='td_mapAreaID' hidden='hidden'><input id='mapAreaID_" + trRowID + "' name='mapAreaID' type='hidden' value='" + _mapAreaID + "' /></td>";
        //添加商铺名称节点信息
        trHtml += "<td data-name='td_doorNo' hidden='hidden'><input id='DoorNo_" + trRowID + "' name='DoorNo' type='hidden' placeholder='' class='form-control' value=''></td>";
        //添加是否被删除节点信息
        trHtml += "<td data-name='td_delLoc' hidden='hidden'><input id ='_delLoc_" + trRowID + "' name='_delLoc' type='hidden' value='' /></td>";
        if (trRowID > 0) {
            trHtml += " <td><a class='btn btn-danger' onclick='delShopFloor(this)'><i class='icon-minus icon-white'></i>删除</a></td> ";
        }
        else {
            trHtml +="<td><a class='btn btn-success' onclick='addShopFloor()'><i class='icon-plus icon-white'></i>添加</a> </td>";
        }
                             
        trHtml += "</tr>";

        $("#tblShopFloor tbody").append(trHtml);

        //手动刷新商铺的下拉列表信息
        //把当前行信息给指定的变量存储，定位使用
        $('#trRowID').val(trRowID);
        //创建商铺编号信息
        createDoorNo($('#DoorName').val());
    }

    //删除商铺和楼层多对多关系（TR）
    var delShopFloor = function (elem) {
        if (confirm("确认要删除该记录？")) {
            if (delLocInfo != null)
            {
                delLocInfo.push($(elem).parents("tr"));
            }

            $(elem).parents("tr").remove();

            if ($("#tblShopFloor tbody tr").length == 0) {
                $("#tblShopFloor tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //获取商铺和楼层多对多关系
    var getShopFloorInfo = function () {
        var resultStr = "";
        var array = new Array();
        var FloorID = ""; 
        var MapAreaID = "";
        var floorMapAreaIDRel = new Array();
        var isExist=false;
        $("#tblShopFloor tbody tr").each(function (i, tr) {

            var innerLoction = $(tr).find('[data-name="td_doorLoc"] input').val().split(',');
            var InnerLocationX = innerLoction[0];
            var InnerLocationY = innerLoction[1];
            FloorID = $(tr).find('select[name="Floor"]').val();
            MapAreaID = $(tr).find('[data-name="td_mapAreaID"] input').val();
            var ShopFloor = {
                FloorID: FloorID,
                FloorName: $(tr).find('select[name="Floor"] option:selected').text(),
                DoorNo: $(tr).find('select[name="ddlDoorNo"] option:selected').text(),
                InnerLocationX: InnerLocationX,
                InnerLocationY: InnerLocationY,
                MapAreaID: MapAreaID,
                DelLoc: false
            };

            if (ShopFloor.FloorID != "" && ShopFloor.DoorNo != "") {
                array.push(ShopFloor);
            }
            //如果存在重复数据则提示并返回
           
            if ((FloorID + MapAreaID) != "" && floorMapAreaIDRel.indexOf(FloorID + MapAreaID) == -1) {
                floorMapAreaIDRel.push(FloorID + MapAreaID);
            }
            else { isExist = true; }
        });

        if (array.length > 0) {
            resultStr = JSON.stringify(array);
        }
        else {
            resultStr = "";
            alert("请至少添加一条商铺和楼层对应关系");
            return false;
        }

        if (isExist) {
            resultStr = "";
            alert("你选择商铺和楼层对应关系存在重复，请重新选择");
            return false;
        }

        return resultStr;
    }

    //获取已经删除的对应关系
    var getDelLocInfo = function () {
        var resultStr = "";
        var arrry = new Array();
        if (delLocInfo.length > 0)
        {
            for (var i = 0; i < delLocInfo.length; i++)
            {
                var innerLoction = $.trim(delLocInfo[i].find('[data-name="td_doorLoc"] input').val()).split(',');
                var InnerLocationX = innerLoction[0];
                var InnerLocationY = innerLoction[1];

                var ShopFloor = {
                    FloorID: $.trim(delLocInfo[i].find('select[name="Floor"]').val()),
                    FloorName: $.trim(delLocInfo[i].find('select[name="Floor"] option:selected').text()),
                    DoorNo: $.trim(delLocInfo[i].find('select[name="ddlDoorNo"] option:selected').text()),
                    InnerLocationX: InnerLocationX,
                    InnerLocationY: InnerLocationY,
                    MapAreaID: $.trim(delLocInfo[i].find('[data-name="td_mapAreaID"] input').val()),
                    DelLoc: true
                };
                arrry.push(ShopFloor);
            }
        }

        if (arrry.length > 0) {
            resultStr = JSON.stringify(arrry);
        }

        return resultStr;
    }

    //floor值选择变更后触发事件
    var onChanged_floor = function (e) {
        //获取当前floor对应的行信息
        var Floor = $(e).attr("id");
        var Floor_ID = Floor.substring(6, Floor.length);
        //把当前行信息给指定的变量存储，定位使用
        $('#trRowID').val(Floor_ID);
        //创建商铺编号信息
        createDoorNo();
    }

    var onClick_btnSetLoc = function (e) {
        var SetLoc = $(e).attr("id");
        var SetLoc_ID = SetLoc.substring(10, SetLoc.length);
        $('#trRowID').val(SetLoc_ID);
        $('#floorModal').modal('show');
        App.blockUI($('.portlet-body'), false);
        return setTimeout(function () {
            return $('#iframeSVG').attr('src', '/mall/GetFloorPlan?mallid=' + $('#MallID').val() + '&floorid=' + $('#Floor_' + SetLoc_ID).find('option:selected').val());
        }, 100);
    }

    //doorno值选择变更后触发事件
    var onChanged_doorNo = function (e) {
        var doorNo = $(e).attr("id");
        var doorNo_ID = doorNo.substring(10, doorNo.length);
        $('#DoorNo_' + doorNo_ID).val($(e).find('option:selected').text());
        return $('#mapAreaID_' + doorNo_ID).val($(e).find('option:selected').val());
    }

    //创建商铺编号信息
    var createDoorNo = function (txt) {
        var floorID, mallID, trRowID, ddlDoorNoName;
        App.blockUI($('.portlet-body'), false);

        mallID = $('#MallID').val();
        //获取当前的行索引
        trRowID = $('#trRowID').val();
        if (trRowID == "") {
            $('#trRowID').val(0)
            floorID = $('#FloorID').val();
            ddlDoorNoName = '#ddlDoorNo_0';
        }
        else {
            floorID = $('#Floor_' + trRowID).find('option:selected').val();
            ddlDoorNoName = '#ddlDoorNo_' + trRowID;
        }
       
        $(ddlDoorNoName).empty().append($("<option>").text('请选择').val(''));
        return $.ajax({
            type: "POST",
            data: {
                'mallID': mallID,
                'floorID': floorID
            },
            url: "/Mall/GetFloorData",
            success: function (res) {
                var d, option, _i, _len, _ref;
                if ((res != null) && res.success) {
                    _ref = res.mapAreaList;
                    for (_i = 0, _len = _ref.length; _i < _len; _i++) {
                        d = _ref[_i];
                        option = $("<option>").val(d.ID).text(d.DoorNo);
                        option.attr("selected", d.DoorNo === txt);
                        $(ddlDoorNoName).append(option);
                    }
                    //$(ddlDoorNoName + " option[text='" + txt + "']").attr("selected", true);
                }
                return App.unblockUI($('.portlet-body'));
            },
            error: function (res) {
                App.showTips("铺位数据获取失败，请重试!");
                return App.unblockUI($('.portlet-body'));
            }
        });
    }

    //End 增加商铺和楼层多对多关系维护

    return {
        mapAreaID: null,
        mapAreaList: [],
        loc: null,
        //main function to initiate the module
        init: function (_fmDict) {

            handleBasicInfoEdit();
            window.delShopFloor = delShopFloor;
            window.addShopFloor = addShopFloor;
            window.onChanged_floor = onChanged_floor;
            window.onClick_btnSetLoc = onClick_btnSetLoc;
            window.onChanged_doorNo = onChanged_doorNo;

            var _this = this;
            var rowIndex = 0;
            if ($('#MallID').val() !== '0') {
                $("select[name='ddlDoorNo']").each(function () {
                    $('#trRowID').val(rowIndex);
                    createDoorNo($('#DoorNo_' + rowIndex).val());
                    rowIndex += 1;
                });
                }

            $('#iframeSVG').on('load', function () {
                return _this.initMarker();
            });

            $('#btnSaveLoc').click(function (e) {
                var trRowID = $('#trRowID').val();
                $('#mapAreaID_' + trRowID).val(ShopFloorEdit.mapAreaID);
                $('#ddlDoorNo_' + trRowID).val(ShopFloorEdit.mapAreaID);
                $('#ddlDoorNo_' + trRowID).change();
                $('#_delLoc_' + trRowID).val(null);
                $('#trRowID').val(-1);
                if (ShopFloorEdit.loc != null) {
                    return $('#doorLoc_' + trRowID).val(ShopFloorEdit.loc.X + ',' + ShopFloorEdit.loc.Y);
                }
            });

            return $('#btnDelLoc').click(function (e) {
                var trRowID = $('#trRowID').val();
                $('#_delLoc_' + trRowID).val(1);
                $('#ddlDoorNo_' + trRowID).val("");
                $('#DoorNo_' + trRowID).val("");
                $('#trRowID').val(-1);
                return $('#doorLoc_' + trRowID).val("0,0");
            }); 
        },
        initMarker: function () {
            var data, floorID, mallID, trRowID;
            trRowID = $('#trRowID').val();
            mallID = $('#MallID').val();
            floorID = $('#Floor_' + trRowID).find('option:selected').val();
            dychCommercialTypeID = $('#dychCommercialTypeID').val();
            data = [];
            return $.ajax({
                type: "POST",
                data: {
                    'mallID': mallID,
                    'floorID': floorID,
                    'dychCommercialTypeID': dychCommercialTypeID
                },
                url: "/Shop/GetFloorData",
                success: function (res) {
                    var area, d, iframe, shop, _i, _j, _len, _len1, _ref;
                    if ((res != null) && res.success) {
                        data = res.shopList;
                        ShopFloorEdit.mapAreaList = res.mapAreaList;
                        iframe = $('#iframeSVG')[0].contentDocument;
                        for (_i = 0, _len = data.length; _i < _len; _i++) {
                            d = data[_i];
                            if (!(d.ID === parseInt($('#ID').val()))) {
                                continue;
                            }
                            shop = d;
                            $('#mapAreaID_' + trRowID).val(d.MapAreaID);
                            break;
                        }
                        _ref = $('._area_merchant', iframe);
                        for (_j = 0, _len1 = _ref.length; _j < _len1; _j++) {
                            area = _ref[_j];
                            area = $(area);
                            if ((shop != null) && shop.MapAreaID === area.attr('id')) {
                                //ShopFloorEdit.setMapArea(area, shop.ID, shop.Name, '#D3ECF3');
                                ShopFloorEdit.setMapArea(area, shop.ID, shop.Name, res.color);
                            }
                            area.css("cursor", "pointer");
                            area.click(function () {
                                return ShopFloorEdit.setMapArea($(this), $('#ID').val(), $('#Name').val(), 'red');
                            });
                        }
                    }
                    return App.unblockUI($('.portlet-body'));
                },
                error: function (res) {
                    App.showTips("数据获取失败，请重试!");
                    return App.unblockUI($('.portlet-body'));
                }
            });
        },
        getAreaCenter: function (area) {
            var cx, cy, height, rect, width, x, x1, x2, y, y1, y2, _ref, _ref1, _ref2;
            if ((area.attr('textbox') != null) && area.attr('textbox') !== '') {
                _ref = area.attr('textbox').split(' '), x1 = _ref[0], y1 = _ref[1], x2 = _ref[2], y2 = _ref[3];
                cx = (parseFloat(x1) + parseFloat(x2)) / 2;
                cy = (parseFloat(y1) + parseFloat(y2)) / 2;
            } else {
                rect = area.find('rect');
                if (rect[0] != null) {
                    _ref1 = [rect.attr('x'), rect.attr('y'), parseFloat(rect.attr('x')) + parseFloat(rect.attr('width')), parseFloat(rect.attr('y')) + parseFloat(rect.attr('height'))], x1 = _ref1[0], y1 = _ref1[1], x2 = _ref1[2], y2 = _ref1[3];
                    cx = (parseFloat(x1) + parseFloat(x2)) / 2;
                    cy = (parseFloat(y1) + parseFloat(y2)) / 2;
                } else {
                    _ref2 = area.children().eq(0)[0].getBBox(), x = _ref2.x, y = _ref2.y, width = _ref2.width, height = _ref2.height;
                    cx = x + width / 2;
                    cy = y + height / 2;
                }
            }
            return {
                x: cx,
                y: cy
            };
        },
        setMapArea: function (area, shopID, shopName, color) {
            var d, id, text, x, y, _i, _len, _ref, _ref1;
            if (area[0] != null) {
                $('text', $('#iframeSVG')[0].contentDocument).remove();
                _ref = this.getAreaCenter(area), x = _ref.x, y = _ref.y;
                text = $('#iframeSVG')[0].contentDocument.createElementNS('http://www.w3.org/2000/svg', 'text');
                text.setAttribute('x', x);
                text.setAttribute('y', y);
                text.setAttribute('font-size', '2');
                text.setAttribute('style', 'text-anchor: middle');
                $('#viewport', $('#iframeSVG')[0].contentDocument).append($(text).text(shopName));
                if (color != null) {
                    area.children().eq(0).attr('fill', color);
                }
                id = area.attr('id');
                _ref1 = ShopFloorEdit.mapAreaList;
                for (_i = 0, _len = _ref1.length; _i < _len; _i++) {
                    d = _ref1[_i];
                    if (!(d.ID === id)) {
                        continue;
                    }
                    console.info(d.DoorLoc);
                    ShopFloorEdit.loc = d.DoorLoc;
                    break;
                }
                return ShopFloorEdit.mapAreaID = id;
            }
        }
    };

}();