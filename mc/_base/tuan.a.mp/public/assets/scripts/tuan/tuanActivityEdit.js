var Edit = function () {
    var form = $('#formActivity');
    var getting = false;
    // 新增、编辑
    var postData = function () {
        //if (form.validate().form()) {
        if (form.validate().form()) {
            if (!validTuanData()) { ShowError("请添加商品信息"); return false; }
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
            // 表单数据
            var formData = form.serializeObject();
            formData.Type = $("#type").val();
            formData.TagName = $("#tagName").val();
            //全局限量购买
            if ($('#type').val() == 1) {

                var goodsLimitType = $('input:radio[name="GoodsLimitType"]:checked').val();

                if (goodsLimitType == null) {

                    ShowError("请选中活动商品限购"); return false; 
                }
                formData.GoodsLimitType = goodsLimitType;
                if (goodsLimitType == 1) {
                    formData.KindLimit = $("#kindLimit").val();
                    formData.ChanceLimit = 0;
                    formData.ExtraChanceDesc ="";
                }
                else if (goodsLimitType == 2) {
                    formData.KindLimit = 0;
                    formData.ChanceLimit = $("#chanceLimit").val();
                    formData.ExtraChanceDesc = $("#extraChanceDesc").val();
                }
            }
            formData.MallId = $("#mallId").val();
            formData.Name = $("#name").val() ==  "" ? $("#type").find("option:selected").text() : $("#name").val();
            formData.ID = $("#id").val();
            var tuanInfoRule = new Array();
            for (var i = 0; i < arrTuanData.length; i++) {
                var trdata = {};
                //新增或者删除的
                if (arrTuanData[i].State == 2 || arrTuanData[i].State == 3) {
                    trdata.TuanId = arrTuanData[i].TuanId;
                    trdata.State = arrTuanData[i].State;
                    //放入集合
                    tuanInfoRule.push(trdata);
                }
            }
            var postData = {
                formData: encodeURIComponent(JSON.stringify(formData)),
                tuanData: JSON.stringify(tuanInfoRule),
                initVersion: $('#initVersion').val(),//验证多人同时修改
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Tuan/DoEditActivity",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.err == undefined ? "保存成功" : res.err, 1500, function () {
                                if ($('#id').val() > 0)
                                    window.close();
                                else
                                    location.href = "/tuan/ActivityList" + location.search;
                            });
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }
    //弹出新增卡券窗口
    var addTuan = function () {
        $('#divShowTuan').modal('show');
        $("#btnSearchGoods").click();
    }
    //获待选择的商品列表
    var getGoodsList = function (pageIndex) {
        //全选按钮
        $("#selectAll").prop("checked", false);
        var id = $("#id").val();
        var postData = {
            mallID: $("#mallId").val(),
            name: $("#keyword").val(),
            type: $("#type").val(),
            id: id,
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var pageContent = $('#divShowTuanInfo');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/tuan/GetTuanGoodsList",
            success: function (res) {
                if (res.m != 1)
                    return;
                App.unblockUI(pageContent);
                var strHtml = doT.template($("#tuanActivityGoods").html())(res.d);;
                $('#divShowTuanInfo').html(strHtml);
                var checkNum = 0;
                //设置列表显示内容
                $(".cboptuanGoods").each(function () {
                    var trSelected = $(this).parent().parent();
                    var trtuanId = trSelected.find(".tuan_goods_ID").text();
                    if ($.inArray(trtuanId, tuanCheckIdList) >=0) {
                        $(this).attr("checked", true);
                        checkNum++;
                    }
                });
                if (checkNum >= 10) {
                    $("#selectAll").prop("checked", true);
                }
                $("#tuanGoodsPager").mcPager({
                    pageIndex: pageIndex,

                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.totalCount,
                    ajaxProviderFormat: "Edit.getGoodsList({0})"
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    //获取营销活动规则列表
    var getActivityRuleList = function () {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallId").val(),
            id: $("#id").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Tuan/ActivityGoodsListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
                initTuaninfo();
            },
            error: function (res) {
                getting = false;
            }
        });
    }
    //添加团购（TR）
    var addTuanTr = function (item) {
        if (item.State != 3) {
            var statusNamehtml = "";
            if (item.StatusName == "禁用") {
                statusNamehtml = "<span class='label label-sm label-warning'>禁用</span>";
            }
            else if (item.StatusName == "删除") {
                statusNamehtml = "<span class='label label-sm label-danger'>删除</span>";
            }
            else {
                statusNamehtml = "<span class='label label-sm label-success'>启用</span>";
            }
            var trHtml = "";
            trHtml = "<tr>";
            trHtml += "<td style='text-align: center' width='60px' data-name='tuanId'>";
            trHtml += item.TuanId + "</td>";
            trHtml += "<td style='text-align: center' width='300px' data-name='tuanName'>" + item.TuanName + "</td>";
            trHtml += "<td style='text-align: center' width='100px' data-name='categoryName'>" + item.CategoryName + "</td>";
            trHtml += "<td style='text-align: center' width='80px' data-name='typeName'>" + item.TypeName + "</span></td>";
            trHtml += "<td style='text-align: center' width='90px' data-name='tuanPrice'>" + item.TuanPrice + "</td>";
            trHtml += "<td style='text-align: center' width='90px' data-name='tuanStock'>" + item.Stock + "</td>";
            trHtml += "<td style='text-align: center' width='135px' data-name='tuanStartDate'>" + item.TuanStartTime + "</td>";
            trHtml += "<td style='text-align: center' width='135px' data-name='tuanEndDate'>" + item.TuanEndTime + "</td>";
            trHtml += "<td style='text-align: center' width='70px' data-name='tuanStatus'>" + statusNamehtml + "</td>";
            trHtml += "<td style='text-align: center' width='70px' data-name='tuanShelfStatus'>" + item.ShelfStatusName + "</td>";

            trHtml += "<td style='text-align: center' width='80px'><a class='btn btn-xs default black' onclick='Edit.delTuan(this)'><i class='icon-trash'></i>删除</a></td>";
            trHtml += "</tr>";
            $("#selectedGoodsList").append(trHtml);
        }
    }
    //删除团购（TR）
    var delTuan = function (elem) {
        if (confirm("确认要删除该记录？")) {
            var tuanID = $(elem).parents("tr").find('td[data-name="tuanId"]').text();

            //数据数据集合中该条数据
            arrTuanData.forEach(function (value, i) {
                if (value.TuanId == tuanID) {
                    if (value.State == 1) {
                        arrTuanData[i].State = 3;  //删除
                    }
                    else if (value.State == 2) {
                        arrTuanData[i].State = 4; //新增的则改为丢弃的
                    }
                }
            });
            var tuanIndex = $.inArray(tuanID, tuanCheckIdList);
            if (tuanIndex >= 0) {
                tuanCheckIdList.splice(tuanIndex, 1);
            }

            $(elem).parents("tr").remove();
        }
    }
    //验证选择商品信息
    var validTuanData = function () {
        var id = $('#id').val();
        if (id == 0 && arrTuanData.length<=0) {
            return false;
        }
        return true;
    }
    //初始化团购信息
    var initTuaninfo = function () {
        var activityId = $("#id").val();
        arrTuanData = new Array();
        tuanAllIdList = new Array();
        tuanCheckIdList = new Array();
        if (activityId > 0 && $(".originalTuanId").length > 0) {
            $(".originalTuanId").each(function () {
                var trtuanId = $(this).text();
                if ($.inArray(trtuanId, tuanCheckIdList) < 0) {
                    tuanCheckIdList.push(trtuanId);

                    var trdata = {};
                    var trSelected = $(this).parent();
                    trdata.TuanId = trtuanId;//团购Id 
                    trdata.TuanName = trSelected.find('td[data-name="tuanName"]').text();
                    trdata.CategoryName = trSelected.find('td[data-name="categoryName"]').text();
                    trdata.TypeName = trSelected.find('td[data-name="typeName"]').text();
                    trdata.TuanPrice = trSelected.find('td[data-name="tuanPrice"]').text();
                    trdata.Stock = trSelected.find('td[data-name="tuanStock"]').text();
                    trdata.TuanStartTime = trSelected.find('td[data-name="tuanStartDate"]').text();
                    trdata.TuanEndTime = trSelected.find('td[data-name="tuanEndDate"]').text();
                    trdata.StatusName = trSelected.find('td[data-name="tuanStatus"] span').text();
                    trdata.ShelfStatusName = trSelected.find('td[data-name="tuanShelfStatus"]').text();
                    trdata.State = 1;//原有的
                    arrTuanData.push(trdata);
                    tuanAllIdList.push(trtuanId);
                }
            })
        }
    }
    //选择团购以及取消选择
    var editTuanData = function (elem) {
        var trSelected = $(elem).parents("tr");
        var tuanID = trSelected.find(".tuan_goods_ID").text();
        var isChecked = $(elem).is(':checked');
        //本次操作
        if ($.inArray(tuanID, operateTuanIdList) < 0) {
            operateTuanIdList.push(tuanID);
        }
        var tuanCheckIndex = $.inArray(tuanID, tuanCheckIdList);
        var tuanArrIndex = $.inArray(tuanID, tuanAllIdList);
        //选中
        if (isChecked) {

            var checkedLength = $('input:checkbox[name=TuanIdCheckbox]:checked').length;
            if (checkedLength >= 10) {
                $("#selectAll").prop("checked", true);
            }
            if (tuanCheckIndex < 0) {
                tuanCheckIdList.push(tuanID);
            }
            if (tuanArrIndex < 0) {
                var trdata = {};
                trdata.TuanId = tuanID;//团购Id
                trdata.TuanName = trSelected.find(".tuan_goods_Name").text();
                trdata.CategoryName = trSelected.find(".tuan_goods_Category").text();
                trdata.TypeName = trSelected.find(".tuan_goods_TypeName").text();
                trdata.TuanPrice = trSelected.find(".tuan_goods_Price").text();
                trdata.Stock = trSelected.find(".tuan_goods_Stock").text();
                trdata.TuanStartTime = trSelected.find(".tuan_goods_StartTime").html();
                trdata.TuanEndTime = trSelected.find(".tuan_goods_EndTime").html();
                trdata.StatusName = trSelected.find('td[data-name="tuanStatus"] span').text();
                trdata.StatusName = trSelected.find(".tuan_goods_Status").text();
                trdata.ShelfStatusName = trSelected.find(".tuan_goods_ShelfStatus").text();
                trdata.State = 2;//1原有的，2新增的，3删除的
                arrTuanData.push(trdata);
                tuanAllIdList.push(tuanID);
            }
            else {
                var tuanInfo = arrTuanData[tuanArrIndex];
                if (tuanInfo.State == 3) {
                    arrTuanData[tuanArrIndex].State = 1;
                }
                else if (tuanInfo.State == 4) {
                    arrTuanData[tuanArrIndex].State = 2;
                }
            }
        }
        //取消
        else {
            if ($("#selectAll").is(':checked')) {
                $("#selectAll").prop("checked", false);
            }
            if (tuanCheckIndex >= 0) {
                tuanCheckIdList.splice(tuanCheckIndex, 1);
            }
            if (tuanArrIndex >= 0) {
                var tuanInfo = arrTuanData[tuanArrIndex];
                if (tuanInfo.State == 2) {
                    arrTuanData[tuanArrIndex].State = 4;//新增改为丢弃的
                }
                else if (tuanInfo.State ==1) {
                    arrTuanData[tuanArrIndex].State = 3;
                }
            }
        }
    }

    //根据类型显示内容
    var typeChanged = function () {
        var activityType = $('#type').val();
        //拼团成团人数
        if (activityType == 1) {
            $("#ruleSetting").show();
        }
        else {
            $("#ruleSetting").hide();
        }
       
    }
    //清空本次操作
    var clearCurrentOperationData = function () {
        if (operateTuanIdList != null && operateTuanIdList.length > 0) {
            $.each(operateTuanIdList, function (index, value) {
                var tuanId = value;
                var tuanArrIndex = $.inArray(tuanId, tuanAllIdList);
                var tuanCheckIndex = $.inArray(tuanId, tuanCheckIdList);
                if (tuanArrIndex >= 0) {
                    var tuanInfo = arrTuanData[tuanArrIndex];
                    if (tuanInfo.State == 2) {
                        arrTuanData[tuanArrIndex].State = 4;//本次新增改为丢弃的
                        if (tuanCheckIndex >= 0) {
                            tuanCheckIdList.splice(tuanCheckIndex, 1);
                        }
                    }
                    else if (tuanInfo.State == 3) {
                        arrTuanData[tuanArrIndex].State = 1;
                        tuanCheckIdList.push(tuanId);
                    }
                    else if (tuanInfo.State == 4) {
                        arrTuanData[tuanArrIndex].State = 2;
                        tuanCheckIdList.push(tuanId);
                    }
                }
            });
            //清空
            operateTuanIdList = new Array();
        }
    }


    //初始化数据
    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TagName: {
                    required: true,
                },
                Type: {
                    checkType: true
                },
                KindLimit: {
                    digits: true,
                    kindLimitCondition: true,
                },
                ChanceLimit: {
                    digits: true,
                    ChanceLimitCondition: true,
                },
                ExtraChanceDesc: {
                    ExtraChanceDescCondition: true
                }
            },
            messages: {
                TagName: {
                    required: "标签名称不能为空",
                },
                Type: {
                    checkType: "请选择营销活动分类"
                },
                KindLimit: {
                    digits: "活动商品商品种类限购为整数",
                    kindLimitCondition: "请输入大于0的整数"
                },
                 ChanceLimit: {
                     digits: "活动商品购买机会限购为整数",
                     ChanceLimitCondition: "请输入大于等于0的整数"
                },
                ExtraChanceDesc: {
                    ExtraChanceDescCondition:"请输入额外参与机会获得的方式"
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
        //保存
        $('#btnSave').click(function () {
            postData();
        });
        //营销活动分类
        $('#type').change(function () {
            typeChanged();
        });
        //选中团购商品列表
        $("#btnConfirmGoods").click(function () {
            $("#keyword").val("");
            operateTuanIdList = new Array();
            //清空
            $("#selectedGoodsList").empty();
            //遍历
            $.each(arrTuanData, function (index, item) {
                if (item.State == 1 || item.State == 2) {
                    addTuanTr(item);
                }
            });
            $("#divShowTuan").modal("hide");
        });
        //点击查询按钮
        $("#btnSearchGoods").click(function () {
            getGoodsList(1);
        });
        //刷新
        $("#btnrefresh").click(function () {
            $("#keyword").val("");
            initTuaninfo();
            getGoodsList(1);
        });
        //弹出框清除按钮
        $("#btnClearGoods").click(function () {
            $("#keyword").val("");
            clearCurrentOperationData();
        });
        //弹出框关闭
        $("#btnCloseGoods").click(function () {
            $("#keyword").val("");
            clearCurrentOperationData();
        });

        //活动商品种类限购
        $("input[name='GoodsLimitType']").change(function () {
            var value = $(this).val();
            if (value == "1") {
                $(".kindLimitClass").show();
                $(".changeLimitClass").hide();
                $("#extraChanceDescDiv").hide();
            }
            else if(value == "2") 
            {
                $(".changeLimitClass").show();
                $(".kindLimitClass").hide();
                $("#extraChanceDescDiv").show();
            }
        });


        //全选
        $("#tuangoodstable").on("click", "#selectAll", function () {
            var isAllChecked = $(this).prop("checked");

            $("input[name='TuanIdCheckbox']").each(function () {
                //所属行
                var trSelected = $(this).parents("tr");
                var tuanID = trSelected.find(".tuan_goods_ID").text();

                //本次操作
                if ($.inArray(tuanID, operateTuanIdList) < 0) {
                    operateTuanIdList.push(tuanID);
                }
                var checkIndex = $.inArray(tuanID, tuanCheckIdList);
                var allIndex = $.inArray(tuanID, tuanAllIdList);
                if (isAllChecked) {
                    if (checkIndex< 0) {
                        $(this).prop("checked", isAllChecked);
                        tuanCheckIdList.push(tuanID);
                    }

                    if (allIndex < 0) {
                        tuanAllIdList.push(tuanID);
                        var trdata = {};
                        trdata.TuanId = tuanID;//团购Id
                        trdata.TuanName = trSelected.find(".tuan_goods_Name").text();
                        trdata.CategoryName = trSelected.find(".tuan_goods_Category").text();
                        trdata.TypeName = trSelected.find(".tuan_goods_TypeName").text();
                        trdata.TuanPrice = trSelected.find(".tuan_goods_Price").text();
                        trdata.Stock = trSelected.find(".tuan_goods_Stock").text();
                        trdata.TuanStartTime = trSelected.find(".tuan_goods_StartTime").html();
                        trdata.TuanEndTime = trSelected.find(".tuan_goods_EndTime").html();
                        trdata.StatusName = trSelected.find('td[data-name="tuanStatus"] span').text();
                        trdata.StatusName = trSelected.find(".tuan_goods_Status").text();
                        trdata.ShelfStatusName = trSelected.find(".tuan_goods_ShelfStatus").text();
                        trdata.State = 2;//1原有的，2新增的，3删除的，4丢弃的
                        arrTuanData.push(trdata);
                    }
                    else {
                        var tuanDataState = arrTuanData[allIndex].State;
                        if (tuanDataState == 3) {
                            arrTuanData[allIndex].State = 1;
                        }
                        else if (tuanDataState == 4) {
                            arrTuanData[allIndex].State = 2;
                        }
                    }
                }
                //全不选
                else {
                    $(this).prop("checked", isAllChecked);
                    if (checkIndex>=0) {
                        tuanCheckIdList.splice(checkIndex, 1);
                    }
                    if (allIndex >= 0) {
                        var tuanDataState = arrTuanData[allIndex].State;
                        if (tuanDataState == 1) {
                            arrTuanData[allIndex].State = 3;
                        }
                        else if (tuanDataState == 2) {
                            arrTuanData[allIndex].State = 4;
                        }
                    }
                }
            });
        });
        jQuery.validator.addMethod("kindLimitCondition", function (value, element) {
            var goodsLimitType = $('input:radio[name="GoodsLimitType"]:checked').val();
            if ($('#type').val() == 1 && goodsLimitType==1) {
                var kind = $('#kindLimit').val();
                if (kind == "" || parseInt(kind) <= 0) {
                    return false;
                }
                return true;
            }
            return true;
        }, "请输入大于0的整数");

        jQuery.validator.addMethod("ChanceLimitCondition", function (value, element) {
            var goodsLimitType = $('input:radio[name="GoodsLimitType"]:checked').val();
            if ($('#type').val() == 1 && goodsLimitType==2) {
                var chance = $('#chanceLimit').val();
                if (chance == "" || parseInt(chance) < 0) {
                    return false;
                }
                return true;
            }
            return true;
        }, "请输入大于等于0的整数");

        jQuery.validator.addMethod("ExtraChanceDescCondition", function (value, element) {
            var goodsLimitType = $('input:radio[name="GoodsLimitType"]:checked').val();
            if ($('#type').val() == 1 && goodsLimitType == 2) {
                var chance = $('#chanceLimit').val();
                var extraChanceDesc = $('#extraChanceDesc').val();

                if (parseInt(chance) == 0 && extraChanceDesc=='' ) {
                    return false;
                }
                return true;
            }
            return true;
        }, "请输入额外参与机会获得的方式");


        jQuery.validator.addMethod("checkType", function (value, element) {
            if ($('#type').val() != 1) {
                return false;
            }
            return true;
        }, "请选择营销活动分类");    
    }
    return {
        init: function () {
            handleEdit();
            getActivityRuleList();
        },
        addTuan: addTuan,
        delTuan: delTuan,
        validTuanData: validTuanData,
        editTuanData: editTuanData,
        getGoodsList: getGoodsList,
        getActivityRuleList: getActivityRuleList,
        initTuaninfo: initTuaninfo,
        clearCurrentOperationData: clearCurrentOperationData
    };
}();