var currentData = [];
var total = 0;
var pageSize = 10;
var pageIndex = 1;

var List = function () {
    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    var getList = function (pageIndexParam) {
        // 更新全局 pageIndex
        if (pageIndexParam != null) {
            pageIndex = pageIndexParam;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#hidPromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("优惠ID格式不正确");

            return false;
        }

        var postData = {
            MallID: $("#hidMallID").val(),
            PromotionID: $("#hidPromotionID").val(),
            UserMobile: $("#txtMobile").val(),
            UserName: $("#txtUserName").val(),
            ReceiveStatus: $("#selReceiveStatus").val(),

            StartTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[0],
            EndTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[1],

            JsFunc: "List.getList",
            pageIndex: pageIndex,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/hui/Promotion/ReceiveListView?groupID=" + App.getQueryStringByName('groupID'),
            dataType: 'json',
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.m === 1) {
                    currentData = res.d.List;
                    total = res.d.TotalCount;
                    renderTable();
                    renderPagination();
                } else {
                    $('#tableBody').html("<tr><td colspan='9' style='text-align: center;'>暂无数据</td></tr>");
                    $('#dataTables_info').text('');
                    $('#dataTables_paginate ul').html('');
                }

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };
    /* 导出领取记录 */
    var exportReceiveList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#hidPromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("优惠ID格式不正确");

            return false;
        }
        var postData = {
            MallID: $("#hidMallID").val(),
            PromotionID: $("#hidPromotionID").val(),
            UserMobile: $("#txtMobile").val(),
            UserName: $("#txtUserName").val(),
            ReceiveStatus: $("#selReceiveStatus").val(),

            StartTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[0],
            EndTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[1]
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/hui/Promotion/ExportReceiveList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m === 1) {
                    showTipsMess('导出成功');
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.e);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("导出异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };

    var loadDateRange = function (obj) {

        $(obj).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        });


        $(obj).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    };

    var handForm = function () {
        // 加载时间选择框
        loadDateRange($("#txtReceiveTime"));

        $("#btnSearch").click(function () {
            getList();
        });
        /* 导出领取记录 */
        $("#btnExportReceiveList").click(function () {
            exportReceiveList();
        });

        $("#txtReceiveTime").val($("#hidReceiveTime").val());

        List.getList(1);
    };

    var renderTable = function() {
        var html = '';
        
        if (currentData && currentData.length > 0) {
            $.each(currentData, function(index, item) {
                // item.ReceiveStatusDesc = promotionReceiveStatus[item.ReceiveStatus];

                html += '<tr>' +
                    '<td>' + item.OrderID + '</td>' +
                    '<td>' + item.PromotionName + '</td>' +
                    '<td>' + (item.UserName || '') + '</td>' +
                    '<td>' + (item.UserMobile || '') + '</td>' +
                    '<td>' + (item.CVRName || '--') + '</td>' +
                    '<td>1</td>' +
                    '<td>' + (item.ReceiveTime || '') + '</td>' +
                    '<td>' + (item.ReceiveStatusDesc || '') + '</td>' +
                    '<td>' + (item.ErrMess || '') + '</td>' +
                    '</tr>';
            });
        } else {
            html = '<tr><td colspan="9" style="text-align: center;">暂无数据</td></tr>';
        }
        
        $('#tableBody').html(html);
    };

    var renderPagination = function() {
        var totalPages = Math.ceil(total / pageSize);
        var ul = $('#dataTables_paginate ul');
        
        // 显示分页信息
        $('#dataTables_info').text('共' + total + '条数据，共' + totalPages + '页');
        
        if (totalPages <= 1) {
            ul.html('');
            return;
        }
        
        // 生成分页HTML
        var paginationHtml = '';
        
        // 上一页
        if (pageIndex > 1) {
            paginationHtml += '<li><a href="javascript:void(0);" onclick="List.goToPage(' + (pageIndex - 1) + ')">上一页</a></li>';
        } else {
            paginationHtml += '<li class="disabled"><span>上一页</span></li>';
        }
        
        // 页码
        var startPage = Math.max(1, pageIndex - 2);
        var endPage = Math.min(totalPages, pageIndex + 2);
        
        if (startPage > 1) {
            paginationHtml += '<li><a href="javascript:void(0);" onclick="List.goToPage(1)">1</a></li>';
            if (startPage > 2) {
                paginationHtml += '<li class="disabled"><span>...</span></li>';
            }
        }
        
        for (var i = startPage; i <= endPage; i++) {
            if (i === pageIndex) {
                paginationHtml += '<li class="active"><span>' + i + '</span></li>';
            } else {
                paginationHtml += '<li><a href="javascript:void(0);" onclick="List.goToPage(' + i + ')">' + i + '</a></li>';
            }
        }
        
        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                paginationHtml += '<li class="disabled"><span>...</span></li>';
            }
            paginationHtml += '<li><a href="javascript:void(0);" onclick="List.goToPage(' + totalPages + ')">' + totalPages + '</a></li>';
        }
        
        // 下一页
        if (pageIndex < totalPages) {
            paginationHtml += '<li><a href="javascript:void(0);" onclick="List.goToPage(' + (pageIndex + 1) + ')">下一页</a></li>';
        } else {
            paginationHtml += '<li class="disabled"><span>下一页</span></li>';
        }
        
        ul.html(paginationHtml);
    };

    var goToPage = function(page) {
        if (page < 1 || page > Math.ceil(total / pageSize)) return;
        pageIndex = page;
        List.getList(pageIndex);
    };

    return {
        init: function () {
            handForm();
        },
        getList: getList,
        goToPage: goToPage
    }
}();