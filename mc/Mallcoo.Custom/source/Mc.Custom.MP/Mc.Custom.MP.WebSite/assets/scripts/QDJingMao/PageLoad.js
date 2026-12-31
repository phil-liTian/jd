var pageLoad = function () {

    var Initial = function () {
        $('[data-toggle="tooltip"]').tooltip();
        var datenow = new Date();
        $(".date-picker").datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            todayHighlight: true,
            //initialDate: datenow,
            autoclose: true,
            forceParse: true,
            /* minView: "month",  *///选择日期后，不会再跳转去选择时分秒 
            language: 'cn',
            dateFormat: 'yyyy-mm-dd',//日期显示格式
            timeFormat: 'hh:ii',//时间显示格式
            todayBtn: 1,
            minView: 0,  //0表示可以选择小时、分钟   1只可以选择小时
            minuteStep: 1//分钟间隔1分钟
        });
        $(".seller_tag").click(function () {
            pageLoad.selectTags();
        });
    };

    var opShop;

    var selectTags = function () {
        App.blockUI(opShop, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/QDJinMao/SelectTags?mallID=" + Tools.GetParam("mallID") + "&ruleid=" + Tools.GetParam("ruleid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(opShop);
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(opShop);
            }
        });
    };

    var addTags = function (sids) {
        $(".has-Business-Select-Num").attr("data-tagsid", JSON.stringify(sids)).attr("data-tagsname", JSON.stringify(sids)).html(sids.length);
        var html = "";
        $(sids).each(function (index, item) {
            if (index < 35) {
                html += "<button type='button' class='btn btn-sm btn-default gactive btn-tag seller_tag' style='margin:0 10px 10px 0;' data-tagid='" + item.TagID + "' data-tagname='" + item.TagTypeID + "'>" + item.TagName + "</button>";
            }
        });
        $(".selectTagList").html(html);
    };

    var pageContent = $('#formTemplate');

    var doSave = function () {
        var postData = $('#formTemplate').serializeObject();
        var json = $('#formTemplate').find(".has-Business-Select-Num").attr("data-tagsid");
        if (json) {
            postData.Tags = JSON.parse(json);
            if (postData.Tags.length === 0) {
                App.showTips("未选择个人标签");
                return false;
            }
        } else {
            App.showTips("未选择个人标签");
            return false;
        }
        if (postData.RuleTitle === "") {
            App.showTips("请输入规则标题");
            return false;
        }
        if (postData.BounsTimes === "") {
            App.showTips("请输入积分倍数");
            return false;
        }
        if (postData.ExpirStartTime === "" || postData.ExpirEndTime === "") {
            App.showTips("请输入积分倍数");
            return false;
        }
        App.blockUI(pageContent, false);

        var pData = {
            fromdata: JSON.stringify(postData)
        };
        console.info(pData);
        $.ajax({
            type: "POST",
            data: pData,
            url: "/QDJinMao/TagsBonusRuleAdd?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    App.showTips('操作成功！');
                } else {
                    App.showTips(res.Meg);
                }
                window.location.href = "/QDJinMao/TagsBonusRuleList?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var doUpdate = function () {
        var postData = $('#formTemplate').serializeObject();
        var json = $('#formTemplate').find(".has-Business-Select-Num").attr("data-tagsid");
        if (json) {
            postData.Tags = JSON.parse(json);
            if (postData.Tags.length === 0) {
                App.showTips("未选择个人标签");
                return false;
            }
        } else {
            App.showTips("未选择个人标签");
            return false;
        }
        if (postData.RuleTitle === "") {
            App.showTips("请输入规则标题");
            return false;
        }
        if (postData.BounsTimes === "") {
            App.showTips("请输入积分倍数");
            return false;
        }
        if (postData.ExpirStartTime === "" || postData.ExpirEndTime === "") {
            App.showTips("请输入积分倍数");
            return false;
        }
        App.blockUI(pageContent, false);

        var pData = {
            fromdata: JSON.stringify(postData)
        };
        console.info(pData);
        $.ajax({
            type: "POST",
            data: pData,
            url: "/QDJinMao/TagsBonusRuleEdit?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    App.showTips('操作成功！');
                } else {
                    App.showTips(res.Meg);
                }
                window.location.href = "/QDJinMao/TagsBonusRuleList?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var loadTagsList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        App.blockUI(pageContent, false);

        postData.jsFunc = "pageLoad.loadTagsList";
        postData.pageIndex = (pageIndex === null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/QDJinMao/TagsBonusRuleListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    $('[data-toggle="tooltip"]').tooltip();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    };

    var updateTags = function (id, status) {
        var postData = {
            ID: id,
            Status: status
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/QDJinMao/UpdateTagsBonusRule",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    pageLoad.loadTagsList();
                    App.showTips("更新成功", 1500);
                } else {
                    App.showTips("更新失败", 1500);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    var doMaxTimesSave = function () {
        var postData = $('#formTemplate').serializeObject();
        if (postData.MaxTimes === "") {
            App.showTips("请输入最大积分倍数");
            return false;
        }
        if (postData.ID == "") {
            postData.ID = 0;
        }
        App.blockUI(pageContent, false);
        var pData = {
            fromdata: JSON.stringify(postData)
        };
        console.info(pData);
        $.ajax({
            type: "POST",
            data: pData,
            url: "/QDJinMao/TagsBonusMax?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    pageLoad.getMaxTimes();
                    App.showTips('操作成功！');
                } else {
                    App.showTips(res.Meg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var getMaxTimes = function () {
        var postData = {
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/QDJinMao/GetTagsBonusMax",
            success: function (res) {
                console.info(res);
                if (res.Code === 1 && res.Data !== null) {
                    $("#ID").val(res.Data.ID);
                    $("#MaxTimes").val(res.Data.MaxTimes);
                }
            },
            error: function (res) {

            }
        });
    };

    var cancel = function () {
        window.location.href = "/QDJinMao/TagsBonusRuleList?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
    };

    return {
        init: function () {
            Initial();
        },
        selectTags: selectTags,
        addTags: addTags,
        doSave: doSave,
        loadTagsList: loadTagsList,
        updateTags: updateTags,
        doMaxTimesSave: doMaxTimesSave,
        getMaxTimes: getMaxTimes,
        doUpdate: doUpdate,
        cancel: cancel
    };
}();