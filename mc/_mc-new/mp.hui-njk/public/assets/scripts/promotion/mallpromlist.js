var List = function () {
    var formRank = $("#formRank");
    var formBonusScaler = $("#formBonusScaler");
    const isActivty = window.location.pathname.includes('ActivityList');
 
    
    var pageSize = 20;
    var currentPage = 1;
    var total = 100;
    var currentData = [];
    let activeFixedTable = false


    //获取分页列表
    var getPromotionList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        currentPage = pageIndex || 1;
        var postData = {
            usedForType: $("#usedForType").val(),
            MallId: $("#MallID").val(),
            Status: $("#Status").val(),

            StartTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[0] + "00:00:00",      //($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
            EndTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[1] + " 23:59:59",   //($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            Name: $("#Name").val(),
            ID: $("#ID").val(),
            CategoryID: $("#CategoryID").val(),
            SubCategoryID: $("#SubCategoryID").val(),
            NotShowInList: $("#NotShowInList").val(),
            Plane: $("#Plane").val(),
            SessionType: parseInt($("#sessionType").val()),
            sf: sortField,
            sd: sortDirection,
            pageIndex: currentPage,
            pageSize: pageSize
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/hui/Promotion/MallPromListView?groupID=" + App.getQueryStringByName('groupID'),
            // dataType: 'json',
            contentType: 'application/json;charset=utf-8',
            success: function (res) {
                App.unblockUI(pageContent);

                // 调整数据结构访问方式，移除d层嵌套
                if (res != null && res.m === 1 && res.d.List) {
                    currentData = res.d.List;
                    total = res.d.TotalCount;
                    renderTable();
                    renderPagination();
                } else {
                    renderTable();
                    $('#dataTables_info').text('');
                    $('#dataTables_paginate ul').html('');
                    $('.DTFC_RightBodyLiner').remove();
                }
                // 仅当容器使用旧的 fixed_table（DataTables FixedColumns）方案时才初始化，
                // 使用 table-sticky（纯 CSS 吸附）的页面不需要，重复初始化会克隆出重复的操作按钮
                if ($('#divList').hasClass('fixed_table')) {
                    fixedTableColumn('', '', 1);
                    activeFixedTable = true;
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    var renderTable = function() {
        var usedForTypeVal = $("#usedForType").val();
        var typeString = usedForTypeVal == 1 ? "活动" : "优惠";
        var isActivity = usedForTypeVal == 1;

        var html = '<table class="table table-striped table-bordered table-hover">' +
            '<thead>' +
            '<tr>' +
            '<th class="sorting" onclick="List.toggleSort(this,\'_id\')"><span>' + typeString + 'ID<i class="sorticon"></i></span></th>' +
            '<th>' + typeString + '名称</th>' +
            '<th>一级分类</th>' +
            '<th>二级分类</th>' +
            '<th>列表展示</th>' +
            '<th>' + typeString + '阶段</th>' +
            '<th class="sorting" onclick="List.toggleSort(this, \'Rank\')"><span>排序权重<i class="sorticon"></i></span></th>' +
            '<th class="sorting" onclick="List.toggleSort(this, \'StartTime\')"><span>' + typeString + '时间<i class="sorticon"></i></span></th>' +
            '<th>展示时间</th>';

        if (isActivity) {
            html += '<th>需报名</th>' +
                '<th>场次类型</th>' +
                '<th>需审核</th>';
        }

        html += '<th>最后修改</th>' +
            '<th>状态</th>' +
            '<th>操作</th>' +
            '</tr>' +
            '</thead>' +
            '<tbody id="tableBody">';

        if (!currentData || currentData.length === 0) {
            var colspan = isActivity ? 15 : 12;
            html += '<tr><td colspan="' + colspan + '" style="text-align: center;">暂无数据</td></tr>';
        } else {
            currentData.forEach(function(item) {
                var stage = getStage(item.StartTime, item.EndTime);
                var sessionTypeDesc = getSessionTypeDesc(item.SessionType);
                var statusClass = getStatusClass(item.Status);
                var statusText = getStatusText(item.Status);

                html += '<tr>' +
                    '<td>' + item.ID + '</td>' +
                    '<td class="esip-250" title="' + item.Name + '">' + item.Name + '</td>' +
                    '<td>' + item.CategoryName + '</td>' +
                    '<td>' + (item.SubCategoryName ? item.SubCategoryName : '-') + '</td>' +
                    '<td>' + (item.NotShowInList ? "隐藏" : "展示") + '</td>' +
                    '<td>' + stage + '</td>' +
                    '<td><a onclick="showChangeRank(' + item.ID + ',' + item.Rank + ');" style="cursor:pointer">' + item.Rank + '</a></td>' +
                    '<td>' + item.StartTime + '<br />' + (item.EndTime || '-') + '</td>' +
                    '<td>' + (item.ShowStartTime ? item.ShowStartTime : '-') + '<br />' + (item.ShowEndTime ? item.ShowEndTime : '') + '</td>';

                if (isActivity) {
                    html += '<td>' + (item.IsNeedSign ? "是" : "否") + '</td>' +
                        '<td>' + sessionTypeDesc + '</td>' +
                        '<td>' + (item.IsAudit ? "是" : "否") + '</td>';
                }

                html += '<td>' + item.UpdateTime + '，' + (item.Updator || item.Creator) + '</td>' +
                    '<td><span style="cursor:pointer" class="label label-sm ' + statusClass + '" onclick="List.updateStatus(this,' + item.ID + ',' + item.Status + ',\'' + encodeURIComponent(item.Name) + '\')">' + statusText + '</span></td>' +
                    '<td>' + renderActions(item) + '</td>' +
                    '</tr>';
            });
        }

        html += '</tbody></table>';
        $('#divList').html(html);
    }

    var renderPagination = function() {
        var totalPages = Math.ceil(total / pageSize);
        var ul = $('#dataTables_paginate ul');
        
        // 显示分页信息，参考原 Pager.cs 的实现
        $('#dataTables_info').text('共' + total + '条数据，共' + totalPages + '页');
        
        // if (totalPages <= 1) {
        //     ul.html('');
        //     return;
        // }
        
        var html = '';
        
        // 计算分页范围，参考 Pager.cs 的 GetJumper 方法
        var iFirst = currentPage - 2;
        var iLast = currentPage + 2;
        if (iFirst < 1) { iFirst = 1; }
        if (currentPage < 3) { iLast = 5; }
        if (iLast > totalPages) { iLast = totalPages; }
        
        var isFirst = currentPage <= 1;
        var isLast = currentPage >= totalPages;
        
        // 首页和上一页
        html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getPromotionList(1)"') + ' title="转到首页">首页</a></li>';
        html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getPromotionList(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
        
        // 页码显示
        for (var i = iFirst; i <= iLast; i++) {
            if (i === currentPage) {
                html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
            } else {
                html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="List.getPromotionList(' + i + ')">' + i + '</a></li>';
            }
        }
        
        // 下一页和尾页
        html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getPromotionList(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
        html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getPromotionList(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
        
        ul.html(html);
    }

    var getStage = function(startTime, endTime) {
        var now = new Date();
        var start = new Date(startTime);
        var end = new Date(endTime);
        
        if (start > now) return '即将开始';
        if (end < now) return '已结束';
        return '进行中';
    }

    var getSessionTypeDesc = function(type) {
        switch(type) {
            case 0: return '';
            case 1: return '单场次';
            case 2: return '多场次';
            case 3: return '周期性';
            default: return '';
        }
    }

    var getStatusClass = function(status) {
        switch(status) {
            case 0: return 'label-warning';
            case 1: return 'label-success';
            case -1: return 'label-danger';
            case 2: return 'label-warning';
            case 99: return 'label-danger';
            default: return 'label-default';
        }
    }

    var getStatusText = function(status) {
        switch(status) {
            case 0: return '禁用';
            case 1: return '启用';
            case -1: return '删除';
            case 99: return '已删除';
            default: return '未知';
        }
    }

    var renderActions = function(item) {
        var usedForTypeVal = $("#usedForType").val();
        var editAction = List.editAction || "PromotionEdit"; // 默认使用 PromotionEdit
        var hasEdit = true; // 假设有编辑权限，可根据实际情况调整
        var html = '';
        
        if (!hasEdit) {
            return html;
        }
        
        // 二维码的 activityType: Activity=1, 其他=2
        var activityType = usedForTypeVal == 1 ? 1 : 2;
        
        if (usedForTypeVal == 1) {
            // Activity 类型
            if (item.IsNeedSign) {
                var signListUrl = item.Version >= 2 
                    ? "/a/hui/Activity/SignList?mallID=" + item.MallID + "&activityId=" + item.ID
                    : "/a/hui/promotion/PromotionSignList?mallID=" + item.MallID + "&activityId=" + item.ID;
                html += '<a href="' + signListUrl + '" target="_blank" class="btn default btn-xs purple">报名列表</a>';
            }
        
            html += '<a href="/a/mp/PQR/PQRCode/PQRSceneEdit?mallID=' + item.MallID + '&activityId=' + item.ID + '&activityName=' + encodeURIComponent(item.Name) + '&activityEndTime=' + item.EndTime + '&activityStartTime=' + item.StartTime + '&activityType=' + activityType + '&appid=5&_its=4&groupID=1" class="btn default btn-xs purple">生成二维码</a>';
            
            // 编辑按钮
            if (item.Version >= 2) {
                html += '<a href="/a/hui/Activity/ActivityEdit?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>';
            } else if (editAction == "PromotionEdit") {
                html += '<a href="/a/hui/promotion/PromotionEdit?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>';
            } else {
                html += '<a onclick="List.showOldActivityTips(' + item.ID + ')" class="btn default btn-xs purple">编辑</a>';
            }
            
            // 复制活动和查看订单（仅 Activity 且 Version >= 2）
            if (item.Version >= 2) {
                html += '<a href="/a/hui/Activity/ActivityCopy?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple" target="_blank">复制活动</a>';
                if (item.IsNeedSign) {
                    html += '<a href="/a/hui/Activity/OrderList?acitivityID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple" target="_blank">查看订单</a>';
                }
            }
        } else {
            // 非 Activity 类型（优惠券等）
            html += '<a href="/a/mp/PQR/PQRCode/PQRSceneEdit?mallID=' + item.MallID + '&activityId=' + item.ID + '&activityName=' + encodeURIComponent(item.Name) + '&activityEndTime=' + item.EndTime + '&activityStartTime=' + item.StartTime + '&activityType=' + activityType + '&appid=5&_its=4&groupID=1" class="btn default btn-xs purple">生成二维码</a>';
            html += '<a href="/a/hui/promotion/PromotionEdit?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>';
            html += '<a href="/a/hui/promotion/PromotionCopy?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple" target="_blank">复制</a>';
            html += '<a href="/a/hui/promotion/ReceiveList?promotionID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + App.getQueryStringByName('groupID') + '" class="btn default btn-xs purple" target="_blank">领取记录</a>';
        }
        
        return html;
    }

    var updateStatus = function (t, id, status,name) {
        //var name = $(t).parent().parent().find("td").eq(1).text();
        if (status == 1) {
            changeDisabledStatus(name, id)
        }
        if (status == 0) {
            changeEnabledStatus(name, id);
        }

    }
    var ActiveCopy = function (id)
    {
        alert(id);

    }


    //执行启用操作
    var changeEnabledStatus = function (name, id) {
        name = decodeURIComponent(name);
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click",function () {
            var rqData = {
                id: id,
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/hui/Promotion/ChangeEnabledStatus",
                success: function (res) {
                    App.showTips(res.m === 1 ? "启用成功！" : res.e);
                    getPromotionList();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (name, id) {
        name = decodeURIComponent(name);
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click",function () {
            var rqData = {
                id: id,
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/hui/Promotion/ChangeDisabledStatus",
                success: function (res) {
                    App.showTips(res.m === 1 ? "禁用成功！" : res.e);
                    getPromotionList();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

    //删除
    var deletePromotion = function (name,id) {
        $('#divConfirm').modal('show');
        $('#deletetip').html(name);
        $("#btnConfirm").click(function () {
            doDeletePromotion(id);
        });
    }

    // 加载一级分类
    var loadCategories = function() {
        $.ajax({
            type: "GET",
            data: { mallID: Tools.GetParam("mallid"), usedForType: isActivty ? 1: 2 },
            url: "/api/hui/Promotion/PromotionCategoryList",
            success: function(res) {
                if (res && res.m === 1 && res.d) {
                    var optionStr = "<option value=''>请选择</option>";
                    $.each(res.d, function(i, item) {
                        optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#CategoryID").html(optionStr);
                }
            },
            error: function(res) {
                console.error("加载一级分类失败", res);
            }
        });
    }

    // 加载二级分类
    var loadSubCategories = function(parentId) {
        var rqData = {
            mallId:$("#MallID").val(),
            categoryID: $("#CategoryID").val(),
            usedForType: $("#usedForType").val(),
        };
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/hui/Promotion/GetPromotionCategoryBySubID?SubCategoryID=" + parentId,
            success: function(res) {
                if (res && res.m === 1 && res.d) {
                    var optionStr = "<option value=''>请选择</option>";
                    $.each(res.d, function(i, item) {
                        optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#SubCategoryID").html(optionStr);
                } else {
                    $("#SubCategoryID").html("<option value=''>请选择</option>");
                }
            },
            error: function(res) {
                console.error("加载二级分类失败", res);
                $("#SubCategoryID").html("<option value=''>请选择</option>");
            }
        });
    }

    //执行删除操作
    var doDeletePromotion = function (id) {

        var rqData = {
            id: id,
            mallID: Tools.GetParam("mallid")
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/hui/Promotion/DeletePromotion",
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.err);
                getPromotionList();
            },
            error: function (res) {
                App.showTips('删除失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        //根据当前操作以及排序方式来判断本次排序方式
        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc sorting_disabled");
            sortDirection = "asc";

        } else {
            $(elem).attr("class", "sorting_desc sorting_disabled");
            sortDirection = "desc";
        }
        sortField = name;

        getPromotionList();
    }

    var handlePromotion = function () {

        $('#demo3').daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        }
        //, function(start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        //}
        );

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getPromotionList();
            }
        });

        $("#btnSearch").click(function () {
            getPromotionList();
        });

    }

    //修改排序权重
    var showChangeRank = function (promotionid, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(promotionid);
        });
    }

    //编辑排序权重
    var doChangeRank = function (promotionid) {

        if (formRank.validate().form()) {

            var postData = {
                id: promotionid,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/hui/Promotion/ChangeRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips(res.d ? "排序权重修改成功！" : res.err);
                            //
                            getPromotionList();
                            $("#divShowRank").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }



    //配置积分换算
    var showBonusScaler = function (promotionid, rank) {
        $("#divShowBonusScaler").modal("show");

        $("#btnPostBonusScaler").unbind("click").bind("click", function () {
            doBonusScaler();
        });
    }

    //配置积分换算
    var doBonusScaler = function () {

        if (formBonusScaler.validate().form()) {

            var postData = {
                mallId: $("#MallID").val(),
                scaler: $("#BonusScaler").val(),
                amount: parseInt(Number($("#AmountScaler").val())* 100)
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/hui/Activity/BonusScalerEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips(res.m === 1 ? "操作成功！" : res.err);
                            $("#divShowBonusScaler").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }

    // 点击编辑老的活动时提示
    var showOldActivityTips = function (id) {
        $("#hidOldActivityID").val(id);
        $("#divShowOldActivityTips").modal('show');
    }

    //处理表单
    var handleForm = function () {

        var error = $('.alert-danger', formRank);
        var success = $('.alert-success', formRank);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    digits: true,
                    required: true,
                }
            },

            messages: {
                Rank: {
                    digits: "请输入不小于0的整数",
                    required: "请输入排序权重",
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


        var error = $('.alert-danger', formBonusScaler);
        var success = $('.alert-success', formBonusScaler);

        formBonusScaler.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                BonusScaler: {
                    digits: true,
                    required: true,
                    min: 1,
                },
                AmountScaler: {
                    offsetAmount: true,
                    required: true,
                    min: 0.01,
                }
            },

            messages: {
                BonusScaler: {
                    digits: "积分必须为正整数",
                    required: "积分必须为正整数",
                    min: "积分必须为正整数"
                },
                AmountScaler: {
                    offsetAmount: "抵现金额为大于0且最多两位小数",
                    required: "请输金额值",
                    min: "请输入不小于0.01的两位小数"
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
        jQuery.validator.addMethod("offsetAmount", function (value, element) {
            var myReg = /^(?=.*[1-9])\d{0,5}(?:\.\d{1,2})?$/;
            return myReg.test(value);
        }, "抵现金额为大于0且最多两位小数");
    };

    var activityListExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            usedForType: $("#usedForType").val(),
            MallId: $("#MallID").val(),
            Status: $("#Status").val(),
            StartTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[0] + " 00:00:00",      //($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
            EndTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[1] + " 23:59:59",   //($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            Name: $("#Name").val(),
            ID: $("#ID").val(),
            CategoryID: $("#CategoryID").val(),
            SubCategoryID: $("#SubCategoryID").val(),
            NotShowInList: $("#NotShowInList").val(),
            Plane: $("#Plane").val(),
            SessionType: parseInt($("#sessionType").val()),
            sf: sortField,
            sd: sortDirection,
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/hui/Activity/ExportActivityList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    showTipsMess(res.d);
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.d);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("导出异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }
    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };
    return {
        //main function to initiate the module
        init: function () {
            handleForm();
            $("#btnContinueEdit").click(function () {
                window.open("/Promotion/ActivityEdit/" + $("#hidOldActivityID").val() +"?mallID=" + $("#MallID").val() + "&groupID=1");
            });
            
            // 初始化一级分类
            loadCategories();
            
            // 一级分类变更事件
            $("#CategoryID").change(function () {
                var categoryId = $(this).val();
                if (categoryId != "") {
                    // 启用二级分类下拉框
                    $("#SubCategoryID").prop("disabled", false);
                    loadSubCategories(categoryId);
                } else {
                    // 禁用二级分类下拉框并清空选项
                    $("#SubCategoryID").prop("disabled", true).html("<option value=''>请选择</option>");
                }
            });
            
            // 初始化时禁用二级分类
            $("#SubCategoryID").prop("disabled", true);
            
            getPromotionList();
            handlePromotion();

            $("#btnExport").click(function () {
                activityListExport();
            });

            window.showChangeRank = showChangeRank;
            window.getPromotionList = getPromotionList;
            window.showBonusScaler = showBonusScaler;
        },
        getPromotionList: getPromotionList,
        deletePromotion: deletePromotion,
        toggleSort: toggleSort,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus,
        updateStatus: updateStatus,
        ActiveCopy: ActiveCopy,
        showOldActivityTips: showOldActivityTips,
        showBonusScaler
    };

}();