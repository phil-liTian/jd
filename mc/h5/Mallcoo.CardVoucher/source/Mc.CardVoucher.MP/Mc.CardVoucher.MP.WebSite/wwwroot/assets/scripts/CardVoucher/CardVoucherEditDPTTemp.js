//每日可用时段模板js
var dptTempEdit = function () {
    var dptEditTemp = null;

    //新增时段
    function addDPT(dptObj) {
        //新增一行时段供用户填写
        var dptEditTempHtml = dptEditTemp(dptObj);
        $("#div_DPTList").append(dptEditTempHtml);
        $("#div_DPTList").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }

    //删除时段
    function deleteDPT(ele) {
        $(ele).parent().parent().parent().parent().parent().remove();

        var dptDivList = getDPTDivList();

        //当可用时段全部删除时，去掉“设置每日可用时段”的勾选
        if (dptDivList.length == 0) {
            $("#cb_DailyPartTime").trigger('click');
        }
    }

    //获取指定周的每日可用时段对象集合
    function getDPTListByWeek(week) {
        //如果不设置每日时段，则没必须要做每日时段的提取
        if (!($("#cb_DailyPartTime").is(":checked"))) {
            return;
        }

        var timeBeginString = [];
        var timeEndString = [];
        $("#div_DPTList input[name='txt_TimeBegin']").each(function (index, item) {
            timeBeginString.push($(item).val());
        });
        $("#div_DPTList input[name='txt_TimeEnd']").each(function (index, item) {
            timeEndString.push($(item).val());
        });

        var weekDPTList = [];
        for (var i = 0; i < timeBeginString.length; i++) {
            var dailyPartTime = {
                Week: week,
                TimeBegin: timeBeginString[i],
                TimeEnd: timeEndString[i]
            };
            weekDPTList.push(dailyPartTime);
        }

        return weekDPTList;
    }

    //编辑时初始化每日可用时段展示
    function initUpdateData(dptList) {
        if (dptList == null || dptList.length == 0) { return; }

        var timeBeginList = [];
        var timeEndList = [];
        //获取不重复的每日可用时段并填充到集合中
        $(dptList).each(function (index, item) {
            if (timeBeginList.indexOf(item.TimeBegin) == -1) {
                timeBeginList.push(item.TimeBegin);
                timeEndList.push(item.TimeEnd);
            }
        });

        //动态创建html元素并展示
        for (var i = 0; i < timeBeginList.length; i++) {
            var dptObj = {
                TimeBegin: timeBeginList[i],
                TimeEnd: timeEndList[i]
            };
            addDPT(dptObj);
        }

        //每日可用时段选中
        $("#cb_DailyPartTime").trigger('click');
        setTimeout(function () {
            $("#btn_AddDPTTime").show();
        }, 2000);
    }

    //获取所有 每日可用时段的 DIV集合
    function getDPTDivList() {
        return $("#div_DPTList").children("div");
    }

    //验证每日可用时段的输入
    function verificationDailyPartTime() {
        var checked = $("#cb_DailyPartTime").is(":checked");
        if (!checked) {
            return false;
        }

        var dptDivList = getDPTDivList();

        if (dptDivList.length == 0) {
            ShowErrMess('【可用时段】请至少选择一天', true);
            return true;
        }

        //开始时间集合
        var timeBeginDateList = [];
        //结束时间集合
        var timeEndDateList = [];
        for (var i = 0; i < dptDivList.length; i++) {
            var timeBeginString = $(dptDivList[i]).find("input[name='txt_TimeBegin']").val();
            var timeEndString = $(dptDivList[i]).find("input[name='txt_TimeEnd']").val();

            var indexDesc = "第" + (i + 1) + "行"

            if (timeBeginString == null || timeBeginString == "") {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】的[开始时间]不能为空', true);
                return true;
            }
            if (timeEndString == null || timeEndString == "") {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】的[结束时间]不能为空', true);
                return true;
            }

            var timeBeginDate = new Date("2019-10-28 " + timeBeginString);
            timeBeginDateList.push(timeBeginDate);
            var timeEndDate = new Date("2019-10-28 " + timeEndString);
            timeEndDateList.push(timeEndDate);

            var date = timeEndDate - timeBeginDate;
            if (date < 0) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能大于[结束时间]', true);
                return true;
            }

            if (date == 0) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能等于[结束时间]', true);
                return true;
            }

            if (date < 1800000) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，开始和结束时间的间隔不能小于30分钟', true);
                return true;
            }
        }

        //多个时段输入重复的判断
        timeBeginDateList = timeBeginDateList.sort();
        timeEndDateList = timeEndDateList.sort();
        for (var i = 1; i < timeBeginDateList.length; i++) {
            if (timeBeginDateList[i] <= timeEndDateList[i - 1]) {
                ShowErrMess('【每日可用时段（第' + i + '行）】输入错误，两个时段不能重叠', true);
                return true;
            }
        }
    }

    return {
        //设置每日可用时段初始化
        init: function () {
            //每日可用时段模板
            dptEditTemp = doT.template($("#dptEditTemp").html());

            //新增每日可用时段 按钮点击事件
            $(document).delegate("#btn_AddDPTTime", "click", function () {
                addDPT(null);
            });

            //删除每日可用时段 按钮点击事件
            $(document).delegate("button[name='btn_DeleteDPT']", "click", function () {
                deleteDPT(this);
            });

            //每日可用时段点击事件（选中/取消）
            $(document).delegate("#cb_DailyPartTime", "click", function (e) {
                var theEvent = window.event || e;
                var theObj = theEvent.target || theEvent.srcElement;
                if (theObj.checked == true) {
                    $("#btn_AddDPTTime").show();
                    $("#div_DPTList").show();

                    var dptDivList = getDPTDivList();
                    //当可用时段还没有时，增加一个默认的
                    if (dptDivList.length == 0) {
                        addDPT(null);
                    }
                } else {
                    $("#btn_AddDPTTime").hide();
                    $("#div_DPTList").hide();
                }
            });
        },
        //编辑时初始化每日可用时段展示
        initUpdateData: initUpdateData,
        //验证每日可用时段的输入
        verificationDailyPartTime: verificationDailyPartTime,
        //获取指定周的每日可用时段对象集合
        getDPTListByWeek: getDPTListByWeek
    }
}();