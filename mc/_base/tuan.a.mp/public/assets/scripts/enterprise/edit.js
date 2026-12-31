var Edit = function () {
    var form = $('#formConfig');
    var getting = false;
    // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
            // 表单数据
            var formData = form.serializeObject();
            formData.MallId = $("#mallId").val();
            formData.ID = $("#id").val();
            formData.PeriodType = $("#cboxLongTerm").is(':checked') == true ? 2 : 1;


            var businessConfigId = parseInt($("#businessConfigId").val());
            if (businessConfigId <= 0 || businessConfigId == null) {
                ShowError("请选择企微二维码");
                App.unblockUI(pageContent);
                return false;
            }

            if ($("#cboxLongTerm").is(':checked') == false) {
                var beginTimeDate = $.trim($("#showBeginTime").val());
                var endTimeDate = $.trim($("#showEndTime").val());
                var reg = /^(\d{4})-(\d{2})-(\d{2})\s(\d{2}):(\d{2})$/;
                if (!reg.test(beginTimeDate) || !reg.test(endTimeDate)) {
                    ShowError("展示有效期格式不正确,请重新选择");
                    App.unblockUI(pageContent);
                    return false;
                }
            }

            //企微二维码配置Id
            formData.BusinessConfigId = businessConfigId;
           
            var tuanInfoRule = new Array();

            //全部团购参与为2，限定团购参与为1
            var joinType = $("#isAllTuan").is(':checked') == true ? 2 : 1;
            formData.Type = joinType;
            var showPages = new Array();

            $("input[name='CbxShowPages']:checked").each(function (i, o) {
                if ($.inArray($(this).val(), tuanCheckIdList) < 0) {
                    showPages.push($(this).val() );
                }
            });

            if (showPages.length <= 0) {
                ShowError("请勾选展示入口");
                App.unblockUI(pageContent);
                return false;
            }
            formData.AllowShowPages = showPages;

            if (joinType == 1) {
                for (var i = 0; i < arrTuanData.length; i++) {
                    if (arrTuanData[i].State == 2 || arrTuanData[i].State == 1) {
                        var trdata = {};
                        trdata.TuanId = arrTuanData[i].TuanId;
                        trdata.State = arrTuanData[i].State;
                        //放入集合
                        tuanInfoRule.push(trdata);
                    }
                }
                if (tuanInfoRule.length <= 0) {
                    ShowError("请先选择团购，再保存。");
                    App.unblockUI(pageContent);
                    return false;
                }

            }
            var postData = {
                formData: encodeURIComponent(JSON.stringify(formData)),
                tuanData: JSON.stringify(tuanInfoRule),
                initVersion: $('#initVersion').val(),//验证多人同时修改
                mallID: Tools.GetParam("mallid")
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/tuan/Enterprise/DoEnterpriseEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.err == undefined ? "保存成功" : res.err, 1500, function () {
                                if ($('#id').val() > 0)
                                    window.close();
                                else
                                    location.href = "/Enterprise/List" + location.search;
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
    //弹出选择团购窗口
    var addTuan = function () {
        $('#divShowTuan').modal('show');
        getGoodsList(1);
    }
    //获待选择的商品列表
    var getGoodsList = function (pageIndex) {
        //全选按钮
        $("#selectAll").prop("checked", false);
        var id = $("#id").val();
        var postData = {
            mallID: $("#mallId").val(),
            name: $("#keyword").val(),
            type: "",
            id: id,
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var pageContent = $('#divShowTuanInfo');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/tuan/Enterprise/GetTuanGoodsList",
            success: function (res) {
                if (res.m != 1)
                    return;
                App.unblockUI(pageContent);
                var strHtml = doT.template($("#tuanConfigGoods").html())(res.d);;
                $('#divShowTuanInfo').html(strHtml);
                var checkNum = 0;
                //设置列表显示内容
                $(".cboptuanGoods").each(function () {
                    var trSelected = $(this).parent().parent();
                    var trtuanId = trSelected.find(".tuan_goods_ID").text();
                    if ($.inArray(trtuanId, tuanCheckIdList) >= 0) {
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
    //获取规则列表
    var getRuleList = function () {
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
            url: "/a/tuan/Enterprise/TuanListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.success && res.d && res.d.data) {
                        // 使用Nunjucks模板渲染数据
                        console.log('a', $("#enterpriseTuanListTemplate").html());

                        var strHtml = nunjucks.renderString($("#enterpriseTuanListTemplate").html(), res.d);
                        
                        $('#selectedGoodsList').html(strHtml);
                    } else if (typeof res === 'string') {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                } else {
                    $('#selectedGoodsList').html("暂无数据");
                }
                getting = false;
                initTuaninfo();
            },
            error: function (res) {
                $('#selectedGoodsList').html("加载失败");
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
        if (id == 0 && arrTuanData.length <= 0) {
            return false;
        }
        return true;
    }
    //初始化团购信息
    var initTuaninfo = function () {
        var configId = $("#id").val();
        arrTuanData = new Array();
        tuanAllIdList = new Array();
        tuanCheckIdList = new Array();
        if (configId > 0 && $(".originalTuanId").length > 0) {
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
                else if (tuanInfo.State == 1) {
                    arrTuanData[tuanArrIndex].State = 3;
                }
            }
        }
    }

    //全部团购
    $('#isAllTuan').click(function () {
        var type = $("#isAllTuan").is(':checked') == true ? 2 : 1;
        //全部团购
        if (type == 2) {
            $("#divList").hide();
            $("#addTuanBtn").attr("disabled", true);
        }
        else {
            $("#divList").show();
            $("#addTuanBtn").removeAttr("disabled");
        }
    });

    //长期有效
    $('#cboxLongTerm').click(function () {
        var type = $("#cboxLongTerm").is(':checked') == true ? 2 : 1;
        //长期有效
        if (type == 2) {
            $("#showTime").attr("disabled", true);
            $('#showBeginTime').val("0001-01-01");
            $('#showEndTime').val("0001-01-01");
            $('#showTime').val("");
        }
        else {
            $("#showTime").removeAttr("disabled");
        }
    });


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


    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "showTime";
            startName = startName || "ShowBeginTime";
            endName = endName || "ShowEndTime";

            var initStartDate = new Date().dateAdd("d", -6);
            var initEndDate = new Date().dateAdd("d", 1);


            if ($("#cboxLongTerm").is(':checked') == false) {
                var beginTimeDate = $.trim($("#showBeginTime").val());
                var endTimeDate = $.trim($("#showEndTime").val());
                var reg = /^(\d{4})-(\d{2})-(\d{2})\s(\d{2}):(\d{2})$/;
                if (reg.test(beginTimeDate) && reg.test(endTimeDate) && beginTimeDate != "0001-01-01 00:00" && endTimeDate !="0001-01-01 00:00") {
                     initStartDate = new Date(beginTimeDate);
                     initEndDate = new Date(endTimeDate);
                }
            }

            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "重置",
                    "format": "YYYY/MM/DD HH:mm",
                    "fromLabel": "开始时间",
                    "toLabel": "结束时间"
                },
                "startDate": initStartDate,
                "endDate": initEndDate
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm'));
                $("#" + inputId).val(start.format('YYYY/MM/DD HH:mm') + ' 至 ' + start.format('YYYY/MM/DD HH:mm'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY/MM/DD HH:mm') + ' 至 ' + picker.endDate.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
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
                Name: {
                    required: true,
                },
                MainTitle: {
                    required: true,
                },
                SubTitle: {
                    required: true,
                }
            },

            messages: {
                Name: {
                    required: "名称不能为空",
                },
                MainTitle: {
                    required: "展示主标题不能为空"
                },
                SubTitle: {
                    required: "展示副标题不能为空",
                },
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

        timer.initTimer("showTime", "ShowBeginTime", "ShowEndTime");


        $('.form-actions').on('click', '#btnSave', function () {
            postData();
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
                    if (checkIndex < 0) {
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
                    if (checkIndex >= 0) {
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


        $('#chooseCode').click(function () {
            var mallid = $("#mallId").val();
            qyUtil.init({
                iframeId: 'modalID',
                iframeUrl: Menu.$SiteDomain_MP + "a/commpage/wecom/selectcode?mallID=" + mallid,
                confirmBtnId: 'btnConfirm',
                data: {
                    businessConfigId: $("#businessConfigId").val(),
                    businessCode: $("#hideBusinessCode").val(),
                },
                confirm: function (e) {
                    $("#businessConfigId").val(e.businessConfigId);
                    $("#qrCodeLabel").text(e.businessConfigId+" (已选择)");
                }
            })
        });
    }

    return {
        init: function () {
            handleEdit();
            getRuleList();
        },
        addTuan: addTuan,
        delTuan: delTuan,
        validTuanData: validTuanData,
        editTuanData: editTuanData,
        getGoodsList: getGoodsList,
        getRuleList: getRuleList,
        initTuaninfo: initTuaninfo,
        clearCurrentOperationData: clearCurrentOperationData
    };
}();