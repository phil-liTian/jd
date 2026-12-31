var selectTopicTempelte = null;
var selectedDataFunc = function () { }
var closeModalFunc = function () { }
var choiceDataList = null;
var TopicDialog = function () {
    var that = $(this);
    var _sortType = 0;

    //获取模板
    var getTemplete = function () {
        if (selectTopicTempelte == null) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "Get",
                dataType: "html",
                url: "/JMCommunity/SelectTopic",
                async: false,
                success: function (res) {
                    selectTopicTempelte = res;
                    $("#divSelectTopicList").html(selectTopicTempelte);
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    //绑定事件
    var bindEvent = function () {
        //查询
        $("#btnSearchTopic").on("click", function () {
            geTopicList();
        });
    }

    //选择
    function choiceTopic(that) {
            var data = $(that).data("model");
            var ischoice = false;
            if (choiceDataList != null && choiceDataList.length > 0) {
                $.each(choiceDataList, function (index, item) {
                    if (item.ID == data.ID) {
                        ischoice = true;
                        return;
                    }
                })
            }
            if (ischoice) {
                App.showTips("此话题已经被选择,请选择其他话题");
                return;
            }
            selectedData = selectedDataFunc;
            selectedData(data);
    }

    function closeTopicModal(that)
    {
        closeModal = closeModalFunc
        closeModal(that);
    }

    //排序
    var sort = function (type) {
        //偶数倒序，奇数正序
        _sortType = type % 3 == 2 ? type + 1 : type - 1;
        that.geTopicList();
    }

    //获取分页列表
    var geTopicList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            topicName: $.trim($("#txtToicname").val()),
            sortType: _sortType,
            jsFunc: "TopicDialog().geTopicList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/JMCommunity/GetTopicList?mallID=" + Menu.mallID,
            async: false,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.data) {
                    var list = doT.template($("#tmplSelctTopic").html());
                    $("#tbTopicList").html(list(res.data));
                    $("#pageList").html(res.pager);
                } else {
                    $('#tbTopicList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }
    that.sort = sort;
    that.geTopicList = geTopicList;
    that.choiceTopic = choiceTopic;
    that.choiceTopicList = null;
    that.closeTopicModal = closeTopicModal;
    //显示模态框
    that.ShowDialog = function (selectedData, closeModal) {
        selectedDataFunc = selectedData;
        closeModalFunc = closeModal
        choiceDataList = that.choiceTopicList;
        getTemplete();
        bindEvent();
        geTopicList();
        $("#divShowTopic").modal("show");
    }
    return that;
};