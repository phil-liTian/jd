var List = function () {
    /* 满赠列表 */
    var getList = function (pageIndex) {
        var tableContainer = document.getElementById('divList');
        var template = document.getElementById('b-template').innerHTML;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var selDateTime = $("#txt_EnableTime").val();
        var dateArr = selDateTime.split('~');

        var postData = {};
        postData.param = {
            MallID: $("#MallID").val(),
            MGroupID: $("#mGroupID").val(),
            Name: $("#txt_RuleName").val(),
            JsFunc: "List.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        };
        
        if (dateArr.length == 2) {
            postData.param.StartTime = dateArr[0];
            postData.param.EndTime = dateArr[1];
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: "/api/incentive/Group/Incentive/ListView",
            success: function (res) {
                // App.unblockUI(pageContent);
                // if (res != null && res != "") {
                //     $('#divList').html(res);
                // } else {
                //     $('#divList').html("暂无数据");
                // }
                // fixedTableColumn();
                // 渲染表格
                if(res.Code!=1 || !(res.Data&&res.Data.List&&res.Data.List.length)){
                    $('#divList').html("暂无数据");
                }else{
                    let list = res.Data.List||[]
                    // 状态
                    const stateJson = {
                        '-1':'已删除',
                        '1':'正常',
                        '2':'冻结',
                        '3':'锁定',
                    }
                    list.forEach(x => {
                        x.StateDesc=stateJson[x.State]
                        // 计算规则
                        x.ConsumeRule = GetCalcuRuleDesc(x)
                        // 计算方式
                        x.ModeRule = GetCalcuWayDesc(x)

                        const showBeginTimeDate = new Date(x.ShowBeginTime)
                        const enableBeginTimeDate = new Date(x.EnableBeginTime)
                        const nowDate = new Date()
                        x.incentiveIsStart = enableBeginTimeDate < nowDate || showBeginTimeDate < nowDate
                        x.candelete = !x.incentiveIsStart || x.State==3
                    });
                    
                    const mockData = {
                        List:res.Data.List||[],
                        IsEdit:res.Data.Permissions.includes('Group_Incentive_Edit'),
                        IsDel:res.Data.Permissions.includes('Group_Incentive_Del'),
                        IsJoinRecord:res.Data.Permissions.includes('Group_Incentive_JoinRecord'),
                        mallID: Tools.GetParam('MallId'),
                        GroupID: Tools.GetParam('mGroupID'),
                        SiteProxy: window.ENV.SiteProxy
                    }
                    var a = nunjucks.renderString(template, mockData);
                    tableContainer.innerHTML = a
                    // 表格分页
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.Data.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "List.getList({0})"
                    });

                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 复制 */
    var copyIncentive = function (baseId) {
        $("#divOneMsg").html("确定复制吗？");
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            App.blockUI($("#btnOneSure"), false);
            window.location.href = window.ENV.SiteProxy+"/GiveGift/Edit?mGroupID=" + Tools.GetParam("mGroupID") + "&baseId=" + baseId + "&__its=1&groupID=1";
        });
    }
    /* 删除 */
    var delIncentive = function (id) {
        $("#divOneMsg").html("一旦删除后不可恢复，确认删除吗?");
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                ruleId: id,
                status: -1
            };
            $.ajax({
                type: "POST",
                contentType: 'application/json',
                url: "/api/incentive/Incentive/ModifyStatus?ruleId="+id+'&status=-1',
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divOneShow").modal('hide');
                    if (res.Code != 1) {
                        $("#divMsg2").html("删除失败");
                        $('#divShow').modal('show');
                    } else {
                        $("#divMsg2").html("删除成功");
                        $('#divShow').modal('show');
                        window.setTimeout(function () {
                            $("#divShow").modal('hide');
                        }, 2000);
                        getList(1);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });
        });
    }
    /* 更改状态 */
    var changeStatus = function (id, status, mess) {
        $("#divOneMsg").html(mess);
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                ruleId: id,
                status: status
            };
            $.ajax({
                type: "POST",
                contentType: 'application/json',
                url: "/api/incentive/Incentive/ModifyStatus?ruleId="+id+'&status='+status,
                success: function (res) {
                    $("#divOneShow").modal('hide');
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        $("#divMsg2").html(res.Message);
                        $('#divShow').modal('show');
                    } else {
                        $("#divMsg2").html("更改成功");
                        $('#divShow').modal('show');
                        window.setTimeout(function () {
                            $("#divShow").modal('hide');
                        }, 2000);
                        getList(1);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });
        });
    }
    /* 初始化 */
    var handForm = function () {
        /* 活动展示时间 */
        $('#txt_EnableTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 搜索 */
        $("#btnSearch").click(function () {
            getList(1);
        });
        getList(1);
    }
    
    var GetCalcuRuleDesc = function(item){
        if (item.IsActivityHeapConsume)
        {
            return "活动期间累计消费";
        }
        else if (item.IsEverydayHeapConsume)
        {
            return "每日累计消费";
        }
        else if (item.IsSingleConsume)
        {
            return "单笔消费";
        }
    }
    var GetCalcuWayDesc = function(item){
           let desc = "";
        // 按消费额度
        if (item.IsConsumeQuota)
        {
            desc = "消费额度";
            if (item.IsConsumeMoney)
            {
                desc += "(消费金额)";
            }
            else if (item.IsConsumeScore)
            {
                desc += "(积分)";
            }
        }

        // 按消费笔数
        if (item.IsConsumeNumber)
        {
            if (!desc)
            {
                desc = "消费笔数";
            }
            else
            {
                desc += "及消费笔数";
            }
        }

        return desc;
    }

    return {
        init: function () {
            handForm();
            List.getList = getList;
            List.changeStatus = changeStatus;
            List.delIncentive = delIncentive;
            List.copyIncentive = copyIncentive;
        },
        getList:getList
    }
}();