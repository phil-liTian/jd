/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../../plugins/jquery-1.12.4.min.js" />

var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //数据
    PageData: [],
    //是否有编辑权限
    PermissionEdit: true,
    //初始化
    init: function () {
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        //加载数据
        //Index.LoadData();
        Index.PageSelect(1);

        //确认发券
        $(document).delegate("#btn_Send", "click", function () {
            var mppicrID = $("#btn_Send").data("mppicrid");
            Index.JoinQueue(mppicrID);
        });

        //发券按钮点击事件
        $(document).delegate("a[name='a_list_send']", "click", function () {
            var id = $(this).data("id");
            Index.sendConfirm(id);
        });
    },
    //加载数据
    LoadData: function () {
        $("#tbody_Data").html("");
        if (Index.PageData.Data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>");
        }
        //加载分页
        $("#div_Page").html(Index.PageData.Page);
        //循环加载列表
        $(Index.PageData.Data).each(function (index, item) {
            var html = $($("#template_MPPICR").text()).clone();
            html.find('td:eq(0)').html(item.Id);
            html.find('td:eq(1)').html(item.Title);
            html.find('td:eq(1)').attr("style", "max-width: 180px;min-width: 100px;overflow: hidden;white-space: nowrap;text-overflow: ellipsis;");
            html.find('td:eq(1)').attr("title", item.Title);
            html.find('td:eq(2)').html(Index.GetThirdTypeDesc(item.ThirdType));
            html.find('td:eq(3)').html(Index.GetMPPutInStateName(item.PutInState));
            html.find('td:eq(3)').css("color", Index.GetMPPutInStateColor(item.PutInState));
            if (item.PutInTimeEnd) {
                var putInTimeEnd = (moment(item.PutInTimeEnd).format("YYYY-MM-DD HH:mm:ss"));
                putInTimeEnd = (putInTimeEnd.indexOf("0001-01-01") >= 0 ? " " : putInTimeEnd);
                html.find('td:eq(4)').html(putInTimeEnd);
            } else {
                html.find('td:eq(4)').html('');
            }

            html.find('td:eq(5)').html(item.SuccessCount);
            html.find('td:eq(6)').html(Number(item.FailCount) + Number(item.ExceptionCount));

            if (item.Desc) {
                var desc = item.Desc.substring(0, 8);
                if (item.Desc.length > 8) {
                    desc += "...";
                }
                html.find('td:eq(7)').html(desc);
                html.find('td:eq(7)').attr("title", item.Desc);
            }

            html.find('td:eq(8)').html((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + item.UpdateName);
            html.find('td:eq(9) a:eq(0)').data("id", item.Id);
            if (item.PutInState != 5) {
                html.find('td:eq(9) a:eq(0)').hide();
            }

            //编辑
            html.find('td:eq(9) a:eq(1)').click(function () {
                window.location.href = "/a/coupon/MPPutInCoupon/Edit?mppicrID=" + item.Id + "&groupID=1&mallID=" + Menu.mallID;
            });

            if (item.PutInState != 5 && item.PutInState != 7) {
                html.find('td:eq(9) a:eq(1)').html("查看");
            } if (item.PutInState == 1 || item.PutInState == 2 || item.PutInState == 3) {
                //发券详细
                html.find('td:eq(9) a:eq(2)').click(function () {
                    //Index.MPPutInCouponInfoExport(item.ID);
                    html.find('td:eq(9) a:eq(2)').attr("href", "/a/coupon/MPPutInCoupon/InfoList?mppicrID=" + item.Id + "&groupID=1&mallId=" + item.MallID);
                });
            } else {
                html.find('td:eq(9) a:eq(2)').hide();
            }
            $("#tbody_Data").append(html);
        });
    },
    //分页查询
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_MPPIC :input");
        postData.MallID = Menu.mallID;
        Index.PageIndex = pageIndex;
        postData.PageIndex = Index.PageIndex;
        postData.PageSize = Index.PageSize;
        if (postData.PutInTimeEnd_End != "") {
            postData.PutInTimeEnd_End = postData.PutInTimeEnd_End + " 23:59:59";
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/API/MPPutInCoupon/GetMPPutInCouponRulePageList/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    Index.PageData = res;
                    Index.LoadData();
                    $("#div_Page").mcPager({
                        pageIndex: pageIndex,
                        totalPageCount: res.Count,
                        pageSize: 20,
                        ajaxProviderFormat: "Index.PageSelect({0})"
                    });

                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //获取渠道描述
    GetThirdTypeDesc: function (thirdType) {
        var desc = "";
        switch (thirdType) {
            case 0:
            case 2:
                desc = "后台发券";
                break;
            case 1:
                desc = "BI发券";
                break;
            case 3:
                desc = "营销计划发券";
                break;
        }
        return desc;
    },
    //获取投放状态名称
    GetMPPutInStateName: function (putInState) {
        switch (putInState) {
            case 1:
            case 2:
            case 3:
                return "已投放";
            case 4:
                return "投放中";
            case 5:
                return "待投放";
            case 6:
                return "投放中";
            case 7:
                return "锁定";
            case 8:
                return "处理失败";
            case 9:
                return "处理中";
            case 10:
                return "待处理";
            default:
                return "未知";
        }
    },
    //获取投放状态颜色
    GetMPPutInStateColor: function (putInState) {
        switch (putInState) {
            case 1:
            case 2:
            case 3:
                return "#000000";
            case 4:
                return "#009dd9";
            case 5:
                return "#008000";
            case 6:
                return "#009dd9";
            case 7:
                return "#666666";
            case 8:
                return "#ff0000";
            case 9:
                return "#ff9900";
            case 10:
                return "#ff9900";
            default:
                return "#000000";
        }
    },
    //把任务加入开始投放的队列
    JoinQueue: function (mppicrID) {
        $("#div_SendConfirm").modal("hide");
        //加载等待
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.MPPICRID = mppicrID;
        postData.MallID = Menu.mallID;
        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/coupon/API/MPPutInCoupon/JoinQueue/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    ShowError(res.Message);
                    Index.PageSelect(Index.PageIndex);
                    return;
                }
                ShowError(res.Message);
                Index.PageSelect(Index.PageIndex);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //发券前确认提示
    sendConfirm: function (mppicrID) {
        $("#div_SendConfirmTitle").hide();
        $("#btn_Send").data("mppicrid", mppicrID);

        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: Tools.GetParam("mallID"),
            MPPICRID: mppicrID
        };
        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/coupon/API/MPPutInCoupon/GetCouponCountByMPPICR",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#div_SendConfirm").modal("show");
                if (res.Code == 1 && res.Data < 30) {
                    $("#div_SendConfirmTitle").show();
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    // 导出发券详情
    MPPutInCouponInfoExport: function (mppicrID) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.MPPICRID = mppicrID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/Export",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
};