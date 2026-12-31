var label = function () {
    var mallId = $("#mallId").val();
    var shopId = $("#shopId").val();
    var getLabelSelectData = function () {
        $.get("/Label/GetLabelsForSelect?mallId=" + mallId, function (res) {
            if (res.Code == 1) {
                for (var i = 0; i < res.Data.length; i++) {
                    $("#labelId").append("<option value=" + res.Data[i].Value + ">" + res.Data[i].Text + "</option>");
                }
            }

        })

    }
    var getList = function (pageIndex) {
        var postData = $("#form1").serializeObject();
        postData.pageIndex = pageIndex;
        postData.pageSize = 10;
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        $.post("/Product/GetLabelActivity?shopId=" + shopId, postData, function (res) {
            if (res.Code == 1) {
                var strHtml = "";
                for (var i = 0; i < res.Data2.length; i++) {
                    var item = res.Data2[i];
                    var statusClass = "label-warning";
                    if (item.Status == 1) {
                        statusClass = "label-success";
                    }
                    strHtml += $("#tempTr").html().replace(/\$0/g, item.Name).replace(/\$1/g, item.LabelName).replace(/\$2/g, item.StartTime + "至" + item.EndTime).replace(/\$3/g, item.StatusName).replace(/\$4/g, item.ID).replace(/\$5/g, statusClass);
                }
                if (res.Data2.length == 0) {
                    strHtml = $("#noData").html();
                }
                $("#divList table tbody").html(strHtml);
                
                $("#pageDiv").html(res.Data)
                App.unblockUI(pageContent);
            }
        });
    }

    var editClick = function (id) {
        window.location.href = "/Product/ProductLabelEdit?shopId=" + shopId + "&id=" + id;
    }

    var updStatus = function (id, status) {
        if (status == -1 || status == 0) {
            App.showConfirm({
                msg: "是否确认操作", yesBtnShow: true, yesBtnText: "确定", yesBtnCallback: function () {
                    updFunc(id, status);
                }, cancelBtnShow: true
            });
        } else {
            updFunc(id, status);
        }
     
    }
    var updFunc = function (id, status) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        $.post("/Product/UpdLabelActivityStatus?shopId=" + shopId, { id,status}, function (res) {
            if (res.Code == 1) {
                App.showTips("操作成功", 1000);
                getList(1);
            } else {
                App.showTips("操作失败："+res.Message, 1000)
            }
            App.unblockUI(pageContent);
        })
    }
    var clearDate = function (obj) {
        $(obj).val("")
    }
    return {
        init: function () {
            $('#StartTime,#EndTime').datetimepicker({
                format: 'yyyy-mm-dd hh:ii',
                dateFormat: 'yyyy-mm-dd',
                timeFormat: 'HH:mm',
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0
            });
            getLabelSelectData();
            getList(1);
      
        },
        getList: getList,
        editClick: editClick,
        updStatus: updStatus,
        clearDate: clearDate
    }
}();