var deliveryAdd = function () {
    var form = $('#formFreightTemplate');

    var checkAreaIds = {};
    var checkAreaNames = {};

    //加载城市数据
    var LoadData = function (id) {

        var optionStr = "";
        var parentId = $("#ProvinceAddress").val();
        var cityId = $("#CityAddress").val();
        if (cityId != null && cityId != "") {
            parentId = cityId;
        }
        var postData = {
            parentId: parentId
        };

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: urlChange("/Region/GetByParentId"),
            success: function (res) {
                if (res.AlertMessage) {
                    app.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        if (res.total > 0) {
                            optionStr += "<option value=''>请选择</option>";
                        }
                        for (var i = 0; i < res.regionList.length; i++) {
                            if (res.regionList[i].ID == id) {
                                optionStr += "<option value='" + res.regionList[i].ID + "' selected>" + res.regionList[i].Name + "</option>";
                            }
                            else {
                                optionStr += "<option value='" + res.regionList[i].ID + "' >" + res.regionList[i].Name + "</option>";
                            }
                        }
                        if (optionStr != "") {
                            if (cityId != null && cityId != "") {
                                $("#divAreaAddress").css("display", "block");
                                $("#AreaAddress").html(optionStr);
                            }
                            else {
                                $("#divCityAddress").css("display", "block");
                                $("#CityAddress").html(optionStr);
                            }
                        }
                    }
                }
            },
            error: function (res) {
            }
        });

    }

    var updateArea = function (ids) {
        var optionStr = "";
        //var optionStrCounty = "";
        var postData = {
            ids: ids
        };
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: urlChange("/Region/GetBySelectForDT"),
            success: function (res) {
                if (res.AlertMessage) {
                    app.showTips(res.AlertMessage, 2500);
                }
                else {
                    var shenId = res.Shen.ID;
                    $("#ReceiptAreaTree option[value='" + shenId + "']").attr("selected", true);
                    var arr = ids.split(',');
                    if (res != null && res != "") {
                        checkAreaIds = {};
                        checkAreaNames = {};

                        for (var i = 0; i < res.SelectedCityList.length; i++) {
                            checkAreaIds[res.SelectedCityList[i].ID] = new Array();
                            checkAreaNames[res.SelectedCityList[i].Name] = new Array();
                            for (var j = 0; j < res.SelectedCityList[i].SelectCountyList.length; j++) {
                                checkAreaIds[res.SelectedCityList[i].ID].push(res.SelectedCityList[i].SelectCountyList[j].ID.toString());
                                checkAreaNames[res.SelectedCityList[i].Name].push(res.SelectedCityList[i].SelectCountyList[j].Name);
                            }
                        }

                        for (var i = 0; i < res.Shis.length; i++) {
                            if (shenId == ids) {
                                optionStr += "<li><input type='checkbox' onclick='checkall(this)' id='checkall'  checked='checked'/>全选</li>";
                                for (var i = 0; i < res.Shis.length; i++) {
                                    optionStr += "<li><input type='checkbox' checked='checked' area='" + res.Shis[i].ID + "'  areatext='" + res.Shis[i].Name + "' onclick='check(this)'/>" + res.Shis[i].Name + "</li>";
                                }
                            }
                            else {
                                optionStr += "<li><input type='checkbox' onclick='checkall(this)' id='checkall' />全选</li>";
                                for (var i = 0; i < res.Shis.length; i++) {
                                    if (checkAreaIds[res.Shis[i].ID.toString()] != undefined && checkAreaIds[res.Shis[i].ID.toString()].length >= 0) {
                                        optionStr += "<li><input type='checkbox' checked='checked' area='" + res.Shis[i].ID + "'  areatext='" + res.Shis[i].Name + "' onclick='check(this)'/>" + res.Shis[i].Name + "</li>";
                                    }
                                    else {
                                        optionStr += "<li><input type='checkbox' area='" + res.Shis[i].ID + "'  areatext='" + res.Shis[i].Name + "' onclick='check(this)'/>" + res.Shis[i].Name + "</li>";
                                    }
                                }

                                //optionStrCounty += "<li><input type='checkbox' onclick='checkallCounty(this)' id='checkallCounty' />全选</li>";
                                //for (var i = 0; i < res.Qus.length; i++) {
                                //    if (arr.indexOf(res.Qus[i].ID.toString()) >= 0) {
                                //        optionStrCounty += "<li><input type='checkbox' checked='checked' area='" + res.Qus[i].ID + "'  areatext='" + res.Qus[i].Name + "' onclick='checkCounty(this)'/>" + res.Qus[i].Name + "</li>";
                                //    }
                                //    else {
                                //        optionStrCounty += "<li><input type='checkbox' area='" + res.Qus[i].ID + "'  areatext='" + res.Qus[i].Name + "' onclick='checkCounty(this)'/>" + res.Qus[i].Name + "</li>";
                                //    }
                                //}

                            }
                        }
                        $("#ReceiptAreaList").html(optionStr);
                        //$("#ReceiptAreaListCounty").html(optionStrCounty);
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //开始 快递新增和删除功能
    //新增运费信息
    var addDeliveryInfo = function () {

        //获取当前行索引
        var trRowID = $("#tblExp tr").length - 1;

        //开始行编辑
        var trHtml = "<tr id='" + trRowID + "'>";

        //添加列节点信息
        trHtml += "<td><input id='kuaidiarea_" + trRowID + "' name='KuaiDiArea' type='hidden' value='0' /><div class='col-md-12 input-group'><label class='control-label '>指定地区</label>"
            + "<a  class='edit' href='javascript:void(0)'   onclick='addKuaiArea(this)'>编辑</a>"
            + "<a  href='javascript:void(0)'  class='delete' onclick='delDeliveryInfo(this)'>删除</a>"
            + ""
            + "</div><div class='col-md-12 input-group'><span class='js_area_item'><span id='kuaiditext_" + trRowID + "' class='js_no_area' data-value=''>未指定地区</span></span>"
            + "</div></td> ";

        //添加首单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='KuaiDiFirstNumber' type='text' value='1' /></td>";
        //添加首运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='KuaiDiFirstAmount' type='text' value='' /></td>";
        //添加续单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='KuaiDiNextNumber' type='text' value='1' /></td>";
        //添加续运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='KuaiDiNextAmount' type='text' value='' /></td>";
        //添加 满XX包邮 节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='KuaiDiSatisfyPinkage' type='text' value='' /></td>";
        //结束行编辑
        trHtml += "</tr>";
        //添加到table表单中
        $("#tblExp tbody").append(trHtml);
        //添加整数和小数的限制功能
        IntegerlimitInput();
        NumberlimitInput();
    }

    //删除运费信息
    var delDeliveryInfo = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();
            if ($("#tblExp tbody tr").length == 0) {
                $("#tblExp tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //设置区域信息
    var addKuaiArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "kuaidiarea_" + rowid);
        $("#btnOK").attr("hreftext", "kuaiditext_" + rowid);
        $('#divReceiptArea').modal('show');
    }

    var updateKuaiArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "kuaidiarea_" + rowid);
        $("#btnOK").attr("hreftext", "kuaiditext_" + rowid);
        var ids = $(elem).parent().parent().find("input")[0].value;
        updateArea(ids);
        $('#divReceiptArea').modal('show');
    }
    //新增运费信息
    var addEMSDeliveryInfo = function () {

        //获取当前行索引
        var trRowID = $("#tblEMS tr").length - 1;

        //开始行编辑
        var trHtml = "<tr id='" + trRowID + "'>";

        //添加列节点信息
        trHtml += "<td><input id='emsarea_" + trRowID + "' name='EMSArea' type='hidden' value='0' /><div class='col-md-12 input-group'><label class='control-label '>指定地区</label>"
            + "<a  class='edit' href='javascript:void(0)'   onclick='addEMSArea(this)'>编辑</a>"
            + "<a  href='javascript:void(0)'  class='delete' onclick='delEMSDeliveryInfo(this)'>删除</a>"
            + ""
            + "</div><div class='col-md-12 input-group'><span class='js_area_item'><span id='emstext_" + trRowID + "' class='js_no_area'  data-name='ReceiptAreas' data-value=''>未指定地区</span></span>"
            + "</div></td> ";

        //添加首单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='EMSFirstNumber' type='text' value='1' /></td>";
        //添加首运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='EMSFirstAmount' type='text' value='' /></td>";
        //添加续单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='EMSNextNumber' type='text' value='1' /></td>";
        //添加续运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='EMSNextAmount' type='text' value='' /></td>";
        //添加 满XX包邮 节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='EMSSatisfyPinkage' type='text' value='' /></td>";
        //结束行编辑
        trHtml += "</tr>";
        //添加到table表单中
        $("#tblEMS tbody").append(trHtml);
        //添加整数和小数的限制功能
        IntegerlimitInput();
        NumberlimitInput();
    }

    //删除运费信息
    var delEMSDeliveryInfo = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblEMS tbody tr").length == 0) {
                $("#tblEMS tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //设置区域信息
    var addEMSArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "emsarea_" + rowid);
        $("#btnOK").attr("hreftext", "emstext_" + rowid);
        $('#divReceiptArea').modal('show');
    }
    var updateEMSArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "emsarea_" + rowid);
        $("#btnOK").attr("hreftext", "emstext_" + rowid);
        var ids = $(elem).parent().parent().find("input")[0].value;
        updateArea(ids);
        $('#divReceiptArea').modal('show');
    }

    //结束 EMS新增和删除功能

    //开始 平邮新增和删除功能
    //新增运费信息
    var addGeneralPostDeliveryInfo = function () {

        //获取当前行索引
        var trRowID = $("#tblGeneralPost tr").length - 1;

        //开始行编辑
        var trHtml = "<tr id='" + trRowID + "'>";

        //添加列节点信息
        trHtml += "<td><input id='pingyouarea_" + trRowID + "' name='PingYouArea' type='hidden' value='0' /><div class='col-md-12 input-group'><label class='control-label '>指定地区</label>"
            + "<a class='edit' href='javascript:void(0)'   onclick='addGeneralPostReceiptArea(this)'>编辑</a>"
            + "<a href='javascript:void(0)'  class='delete' onclick='delGeneralPostDeliveryInfo(this)'>删除</a>"
            + ""
            + "</div><div class='col-md-12 input-group'><span class='js_area_item'><span id='pingyoutext_" + trRowID + "' class='js_no_area'  data-name='ReceiptAreas' data-value=''>未指定地区</span></span>"
            + "</div></td> ";

        //添加首单位节点信息
        trHtml += "<td><input  class='Integer InfoNullRequired' name='PingYouFirstNumber' type='text' value='1' /></td>";
        //添加首运费节点信息
        trHtml += "<td ><input class='Number InfoNullRequired' name='PingYouFirstAmount' type='text' value='' /></td>";
        //添加续单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='PingYouNextNumber' type='text' value='1' /></td>";
        //添加续运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='PingYouNextAmount' type='text' value='' /></td>";
        //添加 满XX包邮 节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='PingYouSatisfyPinkage' type='text' value='' /></td>";
        //结束行编辑
        trHtml += "</tr>";
        //添加到table表单中
        $("#tblGeneralPost tbody").append(trHtml);
        //添加整数和小数的限制功能
        IntegerlimitInput();
        NumberlimitInput();
    }

    //删除运费信息
    var delGeneralPostDeliveryInfo = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblGeneralPost tbody tr").length == 0) {
                $("#tblGeneralPost tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //设置区域信息
    var addGeneralPostReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "pingyouarea_" + rowid);
        $("#btnOK").attr("hreftext", "pingyoutext_" + rowid);
        $('#divReceiptArea').modal('show');
    }

    var updateGeneralPostReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "pingyouarea_" + rowid);
        $("#btnOK").attr("hreftext", "pingyoutext_" + rowid);
        var ids = $(elem).parent().parent().find("input")[0].value;
        updateArea(ids);
        $('#divReceiptArea').modal('show');
    }
    //结束 平邮新增和删除功能


    //开始 京东速递新增和删除功能
    //新增运费信息
    var addJDSendDeliveryInfo = function () {

        //获取当前行索引
        var trRowID = $("#tblJDSend tr").length - 1;

        //开始行编辑
        var trHtml = "<tr id='" + trRowID + "'>";

        //添加列节点信息
        trHtml += "<td><input id='jdsendarea_" + trRowID + "' name='JDSendArea' type='hidden' value='0' /><div class='col-md-12 input-group'><label class='control-label '>指定地区</label>"
            + "<a class='edit' href='javascript:void(0)'   onclick='addJDSendReceiptArea(this)'>编辑</a>"
            + "<a href='javascript:void(0)'  class='delete' onclick='delJDSendDeliveryInfo(this)'>删除</a>"
            + ""
            + "</div><div class='col-md-12 input-group'><span class='js_area_item'><span id='jdsendtext_" + trRowID + "' class='js_no_area'  data-name='ReceiptAreas' data-value=''>未指定地区</span></span>"
            + "</div></td> ";

        //添加首单位节点信息
        trHtml += "<td><input  class='Integer InfoNullRequired' name='JDSendFirstNumber' type='text' value='1' /></td>";
        //添加首运费节点信息
        trHtml += "<td ><input class='Number InfoNullRequired' name='JDSendFirstAmount' type='text' value='' /></td>";
        //添加续单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='JDSendNextNumber' type='text' value='1' /></td>";
        //添加续运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='JDSendNextAmount' type='text' value='' /></td>";
        //添加 满XX包邮 节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='JDSendSatisfyPinkage' type='text' value='' /></td>";
        //结束行编辑
        trHtml += "</tr>";
        //添加到table表单中
        $("#tblJDSend tbody").append(trHtml);
        //添加整数和小数的限制功能
        IntegerlimitInput();
        NumberlimitInput();
    }

    //删除运费信息
    var delJDSendDeliveryInfo = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblJDSend tbody tr").length == 0) {
                $("#tblJDSend tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //设置区域信息
    var addJDSendReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "jdsendarea_" + rowid);
        $("#btnOK").attr("hreftext", "jdsendtext_" + rowid);
        $('#divReceiptArea').modal('show');
    }

    var updateJDSendReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "jdsendarea_" + rowid);
        $("#btnOK").attr("hreftext", "jdsendtext_" + rowid);
        var ids = $(elem).parent().parent().find("input")[0].value;
        updateArea(ids);
        $('#divReceiptArea').modal('show');
    }
    //结束 京东速递新增和删除功能

    //开始 京东自营新增和删除功能
    //新增运费信息
    var addJDProductDeliveryInfo = function () {

        //获取当前行索引
        var trRowID = $("#tblJDProduct tr").length - 1;

        //开始行编辑
        var trHtml = "<tr id='" + trRowID + "'>";

        //添加列节点信息
        trHtml += "<td><input id='jdproductarea_" + trRowID + "' name='JDProductArea' type='hidden' value='0' /><div class='col-md-12 input-group'><label class='control-label '>指定地区</label>"
            + "<a class='edit' href='javascript:void(0)'   onclick='addJDProductReceiptArea(this)'>编辑</a>"
            + "<a href='javascript:void(0)'  class='delete' onclick='delJDProductDeliveryInfo(this)'>删除</a>"
            + ""
            + "</div><div class='col-md-12 input-group'><span class='js_area_item'><span id='jdproducttext_" + trRowID + "' class='js_no_area'  data-name='ReceiptAreas' data-value=''>未指定地区</span></span>"
            + "</div></td> ";

        //添加首单位节点信息
        trHtml += "<td><input  class='Integer InfoNullRequired' name='JDProductFirstNumber' type='text' value='1' /></td>";
        //添加首运费节点信息
        trHtml += "<td ><input class='Number InfoNullRequired' name='JDProductFirstAmount' type='text' value='' /></td>";
        //添加续单位节点信息
        trHtml += "<td><input class='Integer InfoNullRequired' name='JDProductNextNumber' type='text' value='1' /></td>";
        //添加续运费节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='JDProductNextAmount' type='text' value='' /></td>";
        //添加 满XX包邮 节点信息
        trHtml += "<td><input class='Number InfoNullRequired' name='JDProductSatisfyPinkage' type='text' value='' /></td>";
        //结束行编辑
        trHtml += "</tr>";
        //添加到table表单中
        $("#tblJDProduct tbody").append(trHtml);
        //添加整数和小数的限制功能
        IntegerlimitInput();
        NumberlimitInput();
    }

    //删除运费信息
    var delJDProductDeliveryInfo = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblJDProduct tbody tr").length == 0) {
                $("#tblJDProduct tbody").append("<tr id='trEmptyData'><td colspan='7' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    //设置区域信息
    var addJDProductReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "jdproductarea_" + rowid);
        $("#btnOK").attr("hreftext", "jdproducttext_" + rowid);
        $('#divReceiptArea').modal('show');
    }

    var updateJDProductReceiptArea = function (elem) {
        var rowid = parseInt($(elem).parents("tr").attr("id"));
        $("#btnOK").attr("hrefid", "jdproductarea_" + rowid);
        $("#btnOK").attr("hreftext", "jdproducttext_" + rowid);
        var ids = $(elem).parent().parent().find("input")[0].value;
        updateArea(ids);
        $('#divReceiptArea').modal('show');
    }
    //结束 京东速递新增和删除功能

    //呈现省
    var provinceFn = function () {
        var js_province = "";
        if (province != null) {
            for (var i = 0; i < province.length; i++) {
                js_province += "<option value=\"" + province[i][0] + "\">" + province[i][1] + "</option>";
            }
            $(".js_province").html($(js_province));
        }
    }

    //呈现市
    var citiesFn = function (dataID, callback) {
        var js_cities = "";
        if ($.isEmptyObject(dataID)) {
            if (city[dataID] != null) {
                js_cities = "<li data-id=\"" + dataID + "\"><input type=\"checkbox\"/>全选</li>";

                for (var o = 0; o < city[dataID].length; o++) {
                    js_cities += "<li data-id=\"" + city[dataID][o][0] + "\"><input type=\"checkbox\" />" + city[dataID][o][1] + "</li>";
                }
            }
        } else {
            for (var key in dataID) {
                if (dataID[key] != null && city[key] != null) {
                    if (dataID[key].length == city[key].length) {
                        js_cities = "<li data-id=\"" + key + "\"><input type=\"checkbox\" checked=\"checked\"/>全选</li>";

                        for (var i = 0; i < city[key].length; i++) {
                            js_cities += "<li data-id=\"" + city[key][i][0] + "\"><input type=\"checkbox\" checked=\"checked\"/>" + city[key][i][1] + "</li>";
                        }

                    } else {
                        js_cities = "<li data-id=\"" + key + "\"><input type=\"checkbox\"/>全选</li>";
                        for (var i = 0; i < city[key].length; i++) {
                            var flag = false;
                            for (var j = 0; j < dataID[key].length; j++) {
                                if (dataID[key][j] == city[key][i][0]) {
                                    flag = true;
                                }
                            }
                            if (flag) {
                                js_cities += "<li data-id=\"" + city[key][i][0] + "\"><input type=\"checkbox\" checked=\"checked\"/>" + city[key][i][1] + "</li>";
                            } else {
                                js_cities += "<li data-id=\"" + city[key][i][0] + "\"><input type=\"checkbox\" />" + city[key][i][1] + "</li>";
                            }
                        }
                    }
                }
            }
        }

        $(".js_cities").html($(js_cities));

        if (callback) {
            callback();
        }

    }

    //输入限制
    //文本框只能输入数字，并屏蔽输入法和粘贴  ，定义为class
    var IntegerlimitInput = function () {
        $(".Integer").css("ime-mode", "disabled").bind("keypress", function (e) {
            var code = (e.keyCode ? e.keyCode : e.which);  //兼容火狐 IE
            if (!$.browser.msie && (e.keyCode == 0x8))  //火狐下不能使用退格键
            {
                return;
            }
            return code >= 48 && code <= 57;
        }).bind("blur", function () {
            if (this.value.lastIndexOf(".") == (this.value.length - 1)) {
                this.value = this.value.substr(0, this.value.length - 1);
            } else if (isNaN(this.value)) {
                this.value = "";
            }
        }).bind("paste", function () {
            var s = clipboardData.getData('text');
            if (!/\D/.test(s));
            value = s.replace(/^0*/, '');
            return false;
        }).bind("dragenter", function () {
            return false;
        }).bind("keyup", function () {
            if (/(^0+)/.test(this.value)) {
                this.value = this.value.replace(/^0*/, '');
            }
        });
    }

    //文本框只能输入数字(包括小数)，并屏蔽输入法和粘贴 ，定义为class进行操作
    var NumberlimitInput = function () {
        $(".Number").css("ime-mode", "disabled").bind("keypress", function (e) {
            var code = (e.keyCode ? e.keyCode : e.which); //兼容火狐 IE
            if (!$.browser.msie && (e.keyCode == 0x8)) { //火狐下不能使用退格键
                return;
            }
            if (this.value.indexOf(".") == -1) {
                return (code >= 48 && code <= 57) || (code == 46);
            }
            else {
                return (code >= 48 && code <= 57);
            }
        }).bind("paste", function () {
            return false;
        }).bind("keyup", function () {
            if (this.value.slice(0, 1) == ".") {
                this.value = "";
            }
        }).bind("blur", function () {
            if (this.value.slice(-1) == ".") {
                this.value = this.value.slice(0, this.value.length - 1);
            }
        });
    }

    //验证金额
    var CheckAmount = function (obj) {

        //纠正当前录入的值
        if (obj.value.trim() != "" && !isNaN(obj.value)) {
            obj.value = parseFloat(obj.value).toFixed(2);
        } else {
            obj.value = "0.00";
        }
    }

    var checkall = function (obj) {
        var t = $(obj).is(":checked");
        var d = false;
        $("#ReceiptAreaList li input[area]").each(function () {
            $(this).prop('checked', t);
            if (t) {
                if (checkAreaIds[$(this)[0].getAttribute("area")] != undefined && checkAreaIds[$(this)[0].getAttribute("area")].length > 0) {
                    d = true;
                }
                else {
                    checkAreaIds[$(this)[0].getAttribute("area")] = new Array();
                    checkAreaNames[$(this)[0].getAttribute("areatext")] = new Array();

                }
            }
        });

        if (!t || (t && !d)) {
            checkAreaIds = {};
            checkAreaNames = {};
        }
    };

    var checkallCounty = function (obj) {
        var t = $(obj).is(":checked");
        var cityID = $(obj)[0].getAttribute("parentID");
        var cityName = $(obj)[0].getAttribute("parentName");
        $("#ReceiptAreaListCounty li input[area]").each(function () {
            $(this).prop('checked', t);
        });

        $("#ReceiptAreaList li input[area=" + cityID + "]").prop('checked', t);
        if (!t) {
            delete checkAreaIds[cityID];
            delete checkAreaNames[cityName];
        }
        else {
            checkAreaIds[cityID] = new Array();
            checkAreaNames[cityName] = new Array();
        }

    };

    var check = function (obj) {
        var t = true;
        $("#ReceiptAreaList li input[area]").each(function () {
            var cID = $(this).attr("area");
            var cName = $(this).attr("areatext");
            var p = $(this).is(":checked");
            if (p == false) {
                t = false;
                delete checkAreaIds[cID];
                delete checkAreaNames[cName];
            }
            else {
                if (checkAreaIds[cID] == undefined || checkAreaIds[cID].length <= 0) {
                    checkAreaIds[cID] = new Array();
                    checkAreaNames[cName] = new Array();
                }
            }
        });
        $("#checkall").prop('checked', t);
    }
    var checkCounty = function (obj) {
        var t = true;//是否全选
        var cityID = obj.parentNode.parentNode.firstChild.firstChild.getAttribute("parentID");
        var cityName = obj.parentNode.parentNode.firstChild.firstChild.getAttribute("parentName");
        checkAreaIds[cityID] = new Array();
        checkAreaNames[cityName] = new Array();
        $("#ReceiptAreaListCounty li input[area]").each(function () {
            var p = $(this).is(":checked");
            var countyID = $(this).attr("area");
            var countyName = $(this).attr("areatext");
            if (p == false) {
                t = false;
            }
            else {
                checkAreaIds[cityID].push(countyID);
                checkAreaNames[cityName].push(countyName);
                $("#ReceiptAreaList li input[area=" + cityID + "]").prop('checked', true);
            }
        });
        $("#checkallCounty").prop('checked', t);
    }

    //加载基础信息
    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);


        //省份城市选择区域 开始
        var cityDataName = [];
        var currentData = {};
        var list = {};
        var arr = [];

        //省份选择
        $(".province").live("change", function () {
            var ID = $(this).val();
            for (var key in list) {
                if (ID == key) {
                    var dataID = {};
                    dataID[ID] = list[ID];
                    citiesFn(dataID);
                    return false;
                }
            }
            var dataID = {};
            dataID[ID] = [];
            citiesFn(dataID);
        });

        var dataValue = [];
        //市选择
        $(".js_cities li input[type=checkbox]").live("click", function () {
            dataValue = [];
            var dataID = $(this).parents("li").attr("data-id");
            var keyID = $(this).parents("ul").find("li").eq(0).attr("data-id");

            if (dataID == keyID) {
                //是否是全选按钮
                var li = $(this).parents("li").siblings();

                if ($(this).is(":checked")) {
                    arr = [];
                    for (var i = 0; i < li.length; i++) {
                        li.eq(i).find("input").attr("checked", true);
                        var arr2 = [];
                        arr2.push(li.eq(i).attr("data-id"))
                        arr.push(arr2)
                    }
                } else {
                    for (var i = 0; i < li.length; i++) {
                        li.eq(i).find("input").attr("checked", false);
                    }
                    arr = [];
                }
                list[keyID] = arr;
            } else {
                if ($(this).is(":checked")) {
                    arr = [];

                    //判断是否全选
                    var num = 0;
                    var li = $(this).parents("ul").find("li").not(":first");
                    for (var i = 0; i < li.length; i++) {
                        if (li.eq(i).find("input").is(":checked")) {
                            num += 1
                        }
                    }

                    if (num == li.length) {
                        $(this).parents("ul").find("li").eq(0).find("input").attr("checked", true);
                    }

                    if (list[keyID] != undefined) {
                        for (var j = 0; j < list[keyID].length; j++) {
                            arr.push(list[keyID][j])
                        }
                    }
                    arr.push($(this).parents("li").attr("data-id"))
                    list[keyID] = arr;

                } else {
                    $(this).parents("ul").find("li").eq(0).find("input").attr("checked", false);
                    for (var i = 0; i < list[keyID].length; i++) {
                        if (list[keyID][i][0] == $(this).parents("li").attr("data-id")) {
                            list[keyID].splice(i, 1);
                        }
                    }
                }
            }

            //把全部已选择的list数据集合转化为data-value值
            for (var key in list) {
                var item = {};
                if (list[key] != undefined && list[key].length != 0)//全选操作
                {
                    if (list[key].length == city[key].length) {
                        for (var j = 0; j < province.length; j++) {
                            if (key == province[j][0]) {
                                item["id"] = key;
                                item["name"] = province[j][1];
                                var cities = [];
                                for (var o = 0; o < list[key].length; o++) {
                                    cities.push(list[key][o][0])
                                }
                                item["city"] = cities;
                            }
                        }

                    }
                    else//否则非全选中
                    {
                        var names = [];
                        var pName = "";
                        for (var j = 0; j < province.length; j++) {
                            if (key == province[j][0]) {
                                item["id"] = key;
                                pName = province[j][1];
                            }
                        }
                        var cities = [];

                        for (var i = 0; i < list[key].length; i++) {
                            cities.push(list[key][i]);
                            for (var j = 0; j < city[key].length; j++) {
                                if (city[key][j][0] == list[key][i]) {
                                    names.push(city[key][j][1]);
                                }
                            }

                        }

                        item["city"] = cities;
                        item["name"] = pName + '[' + names + ']';
                    }

                }
                dataValue.push(item);
            }


            var f = 0;
            var dataName = [];
            for (var t = 0; t < dataValue.length; t++) {
                if (!$.isEmptyObject(dataValue[t])) {
                    dataName.push(dataValue[t].name);
                    f++
                }
            }

            if (f != 0) {
                cityDataName = "" + dataName;
                $(".js_selected_cities").html("已选:" + dataName).show();
            } else {
                $(".js_selected_cities").html("").hide();
            }

        });

        //确认选择结果并返回选择后的信息给前端显示
        $("#btnOK").bind("click", function () {
            var hrefid = $("#btnOK").attr("hrefid");
            var hreftext = $("#btnOK").attr("hreftext");

            //未选择city,则默认是选择的省
            if ($.isEmptyObject(checkAreaIds)) {
                $("#" + hrefid).val($("#ReceiptAreaTree").val());
                $("#" + hreftext).text($("#ReceiptAreaTree").find("option:selected").text());
                return;
            }

            var hrefid_content = new Array();
            var hreftext_content = new Array();
            //遍历选择的市区信息
            for (var key in checkAreaIds) {
                //选择过区，则仅保存区
                if (checkAreaIds[key].length > 0) {
                    for (var j = 0; j < checkAreaIds[key].length; j++) {
                        hrefid_content.push(checkAreaIds[key][j]);
                    }
                }
                else {
                    hrefid_content.push(key);
                }
            }
            for (var key in checkAreaNames) {
                //选择过区，则仅保存区
                if (checkAreaNames[key].length > 0) {
                    for (var j = 0; j < checkAreaNames[key].length; j++) {
                        hreftext_content.push(checkAreaNames[key][j]);
                    }
                }
                else {
                    hreftext_content.push(key);
                }
            }
            $("#" + hrefid).val(hrefid_content.join(","));
            $("#" + hreftext).text(hreftext_content.join(","));
        });

        $("#btnCancel").bind("click", function () {
            dataValue = {};
            cityDataName = "";
        });

        //开始省份城市街区选择
        //选择省份
        $("#ProvinceAddress").change(function () {
            $("#divCityAddress").css("display", "none");
            $("#divAreaAddress").css("display", "none");
            $("#CityAddress").empty();
            $("#AreaAddress").empty();
            LoadData();
        });
        //选择城市
        $("#CityAddress").change(function () {
            $("#divAreaAddress").css("display", "none");
            $("#AreaAddress").empty();
            LoadData();
        });

        //如果省份已经被选中
        if ($("#ProvinceAddress").val() > 0) {
            $("#divCityAddress").css("display", "none");
            $("#divAreaAddress").css("display", "none");
            $("#CityAddress").empty();
            $("#AreaAddress").empty();
            LoadData($("#CityAddressID").val());
        }
        //如果城市已经被选中
        if ($("#CityAddressID").val() > 0) {
            $("#divAreaAddress").css("display", "none");
            $("#AreaAddress").empty();
            LoadData($("#AreaAddressID").val());
        }
        //结束省份城市街区选择

        var flag = true;
        $('#btnSave').click(function () {
            var url = "/DeliverTemplate/Add";
            if (isPcl == 1) {
                url = "/DeliverTemplate/PCLAdd";
            }
            if (isGroup) {
                url = "/PCL/DeliverTemplate/AddForGroup";
            }
            if ($("#ID").val() != "0") {
                url = "/DeliverTemplate/Update";
                if (isPcl == 1) {
                    url = "/DeliverTemplate/PCLUpdate";
                }
                if (isGroup) {
                    url = "/PCL/DeliverTemplate/UpdateForGroup";
                }
            }
            var data = $("#formFreightTemplate").ToMVCData();

            data.KuaiDiFirstAmount = handleNumberList(data.KuaiDiFirstAmount);
            data.KuaiDiFirstNumber = handleNumberList(data.KuaiDiFirstNumber);
            data.KuaiDiNextAmount = handleNumberList(data.KuaiDiNextAmount);
            data.KuaiDiNextNumber = handleNumberList(data.KuaiDiNextNumber);


            data.PingYouFirstAmount = handleNumberList(data.PingYouFirstAmount);
            data.PingYouFirstNumber = handleNumberList(data.PingYouFirstNumber);
            data.PingYouNextAmount = handleNumberList(data.PingYouNextAmount);
            data.PingYouNextNumber = handleNumberList(data.PingYouNextNumber);

            data.EMSFirstAmount = handleNumberList(data.EMSFirstAmount);
            data.EMSFirstNumber = handleNumberList(data.EMSFirstNumber);
            data.EMSNextAmount = handleNumberList(data.EMSNextAmount);
            data.EMSNextNumber = handleNumberList(data.EMSNextNumber);

            if (flag) {
                flag = false;
                $.ajax({
                    type: "post",
                    url: urlChange(url),
                    data: data,
                    traditional: true,
                    success: function (result) {
                        if (typeof result == "object") {
                            if (result.AlertMessage) {
                                App.showTips(result.AlertMessage, 2500);
                            }
                            else {
                                if ($("#ID").val() != "0") {
                                    App.showTips("更新成功", 2500);
                                }
                                else {
                                    App.showTips("添加成功", 2500, function () {
                                        location.reload();
                                    });
                                }
                            }
                            flag = true;
                        }
                    },
                    error: function () {
                        flag = true;
                    }
                });
            }
        });

        var handleNumberList = function (list) {
            list = list || [];
            for (var i = 0; i < list.length; i++) {
                if (list[i] == "") {
                    list[i] = "0";
                }
            }
            if (list.length == 0) {
                list.push("0");
            }
            return list;
        };

        //保存设置的区域
        $("#btnReceiptAreaSave").click(function () {
            //将选中的信息传递给显示标签中
            //隐藏选择区域
            $('#divReceiptArea').modal('hide');
        });

        //选择省
        $("#ReceiptAreaTree").change(function (obj, type) {
            var optionStr = "";
            var parentId = $("#ReceiptAreaTree").val();
            var postData = {
                parentId: parentId
            };
            $.ajax({
                type: "POST",
                data: postData,
                async: false,
                url: urlChange("/Region/GetByParentId"),
                success: function (res) {
                    if (res != null && res != "") {
                        checkAreaIds = {};
                        checkAreaNames = {};
                        $("#ReceiptAreaListCounty").html("");
                        if (res.total > 0) {
                            optionStr += "<li><input type='checkbox' onclick='checkall(this)' id='checkall' />全选</li>";
                        }
                        for (var i = 0; i < res.regionList.length; i++) {
                            optionStr += "<li><input type='checkbox' area='" + res.regionList[i].ID + "'  areatext='" + res.regionList[i].Name + "' onclick='check(this)'/>" + res.regionList[i].Name + "</li>";
                        }
                        $("#ReceiptAreaList").html(optionStr);
                    } else {
                    }
                },
                error: function (res) {
                }
            });
        });

        ////选择城市 -点击
        $("#ReceiptAreaList li").live("click", function () {
            var optionStr = "";
            var checkBox = $(this).children("input:first");

            if (checkBox.attr("id") == "checkall") {

                $("#ReceiptAreaListCounty").html("");
                return;
            }

            var parentId = checkBox.attr("area");
            var parentName = checkBox.attr("areatext");
            if (parentId == undefined) {
                $(this).children("input:first").attr("checked", false);
                $("#ReceiptAreaListCounty").html("");
                return;
            }

            var postData = {
                parentId: parentId
            };
            $.ajax({
                type: "POST",
                data: postData,
                async: false,
                url: urlChange("/Region/GetByParentId"),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.total > 0) {
                            optionStr += "<li><input type='checkbox' onclick='checkallCounty(this)' id='checkallCounty' parentID='" + parentId + "'parentName='" + parentName + "' />全选</li>";
                        }
                        for (var i = 0; i < res.regionList.length; i++) {
                            var isChecked = $.inArray(res.regionList[i].ID.toString(), checkAreaIds[parentId]) >= 0 ? "checked='checked'" : "";
                            optionStr += "<li><input type='checkbox'" + isChecked + " area='" + res.regionList[i].ID + "'  areatext='" + res.regionList[i].Name + "' onclick='checkCounty(this)'/>" + res.regionList[i].Name + "</li>";
                        }
                        $("#ReceiptAreaListCounty").html(optionStr);
                    } else {
                    }
                },
                error: function (res) {
                }
            });
        });
    }


    var ChangeDeliverTemplateType = function () {
        var type = $("#DeliverTemplateType").val();
        if (type == "0") {
            $(".ChangeDeliverTemplateType").each(function () {
                var t = $(this);
                $(this).text("首件");
            });
            $(".ChangeDeliverTemplateType1").each(function () {
                $(this).text("续件");
            });
        }
        if (type == "1") {
            $(".ChangeDeliverTemplateType").each(function () {
                $(this).text("首重（公斤）");
            });
            $(".ChangeDeliverTemplateType1").each(function () {
                $(this).text("续重（公斤）");
            });
        }
    }

    return {
        init: function () {
            handleEdit();
            //定义公有函数

            window.delDeliveryInfo = delDeliveryInfo;
            window.delEMSDeliveryInfo = delEMSDeliveryInfo;
            window.delGeneralPostDeliveryInfo = delGeneralPostDeliveryInfo;
            window.delJDSendDeliveryInfo = delJDSendDeliveryInfo;
            window.delJDProductDeliveryInfo = delJDProductDeliveryInfo;

            window.addKuaiArea = addKuaiArea;
            window.addEMSArea = addEMSArea;
            window.addGeneralPostReceiptArea = addGeneralPostReceiptArea;
            window.addJDSendReceiptArea = addJDSendReceiptArea;
            window.addJDProductReceiptArea = addJDProductReceiptArea;

            window.updateKuaiArea = updateKuaiArea;
            window.updateEMSArea = updateEMSArea;
            window.updateGeneralPostReceiptArea = updateGeneralPostReceiptArea;
            window.updateJDSendReceiptArea = updateJDSendReceiptArea;
            window.updateJDProductReceiptArea = updateJDProductReceiptArea;

            window.addDeliveryInfo = addDeliveryInfo;
            window.addEMSDeliveryInfo = addEMSDeliveryInfo;
            window.addGeneralPostDeliveryInfo = addGeneralPostDeliveryInfo;
            window.addJDSendDeliveryInfo = addJDSendDeliveryInfo;
            window.addJDProductDeliveryInfo = addJDProductDeliveryInfo;

            window.checkall = checkall;
            window.check = check;
            window.checkallCounty = checkallCounty;
            window.checkCounty = checkCounty;
            window.ChangeDeliverTemplateType = ChangeDeliverTemplateType;

            //添加整数和小数的限制功能
            IntegerlimitInput();
            NumberlimitInput();
        }
    };
}();