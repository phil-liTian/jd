var pageLoad = function () {

    var Initial = function () {
        $('[data-toggle="tooltip"]').tooltip();
        var datenow = new Date();
        var start = new Date(datenow.getFullYear(), datenow.getMonth() + 1, datenow.getDate() - 31);
        $(".date-picker").datetimepicker({
            format: 'yyyy-mm-dd',
            todayHighlight: true,
            //initialDate: datenow,
            autoclose: true,
            forceParse: true,
            minView: "month",  //选择日期后，不会再跳转去选择时分秒 
            language: 'cn',
            dateFormat: 'yyyy-mm-dd',//日期显示格式
            //timeFormat: 'hh:ii',//时间显示格式
            todayBtn: 1,
            //minView: 0,  //0表示可以选择小时、分钟   1只可以选择小时
            //minuteStep: 1//分钟间隔1分钟
        });
        loadDateTime();
    };

    var dateFormat = function (fmt, date) {
        var ret;
        date = new Date(date);
        const opt = {
            "y+": date.getFullYear().toString(),        // 年
            "m+": (date.getMonth() + 1).toString(),     // 月
            "d+": date.getDate().toString(),            // 日
            "H+": date.getHours().toString(),           // 时
            "M+": date.getMinutes().toString(),         // 分
            "S+": date.getSeconds().toString()          // 秒
            // 有其他格式化字符需求可以继续添加，必须转化成字符串
        };
        for (let k in opt) {
            ret = new RegExp("(" + k + ")").exec(fmt);
            if (ret) {
                fmt = fmt.replace(ret[1], (ret[1].length == 1) ? (opt[k]) : (opt[k].padStart(ret[1].length, "0")));
            };
        };
        return fmt;
    };

    var dateChange = function (num = 1, date = false) {
        if (!date) {
            date = new Date();//没有传入值时,默认是当前日期
            date = date.getFullYear() + '-' + (date.getMonth() + 1) + '-' + date.getDate();
        }
        //date += " 00:00:00";//设置为当天凌晨12点
        date = Date.parse(new Date(date)) / 1000;//转换为时间戳
        date += (86400) * num;//修改后的时间戳
        var newDate = new Date(parseInt(date) * 1000);//转换为时间
        return newDate;
    };

    var loadDateTime = function () {
        $("#StartTime").val(dateFormat("yyyy-mm-dd", dateChange(-31)));
        $("#EndTime").val(dateFormat("yyyy-mm-dd", dateChange(0)));
    };

    var loadList = function () {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();
        if (postData.StartTime && postData.EndTime) {
            var start = new Date(Date.parse(postData.StartTime));
            var end = new Date(Date.parse(postData.EndTime));
            var day = 1 * 24 * 60 * 60 * 1000;
            var redday = (end - start) / day;
            if (redday < 0) {
                App.showTips("开始时间必须小于结束时间", 3000);
                loadDateTime();
                return;
            }
            if (redday > 31) {
                App.showTips("仅支持查询31天内的记录", 3000);
                loadDateTime();
                return;
            }
        }
        App.blockUI(pageContent, false);
        console.log(postData);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ChengDuYanlord/MallTradeStatisticSourceView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res !== null && res !== "") {
                    $('#divList').html(res);
                    tabMergeCell("tableID", 2, 0, 0);
                    tabCss("tableID", 0);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    };

    var tabMergeCell = function (tableId, startRow, endRow, col) {
        var tb = document.getElementById(tableId).firstElementChild;
        if (col >= tb.rows[0].cells.length) {
            return;
        }
        //当检查第0列时检查所有行
        if (col === 0) {
            endRow = tb.rows.length - 1;
        }
        for (var i = startRow; i < endRow; i++) {
            //subCol:已经合并了多少列
            var subCol = tb.rows[0].cells.length - tb.rows[startRow].cells.length;
            //程序是自左向右合并，所以下一行一直取第0列
            if (tb.rows[startRow].cells[col - subCol].innerHTML === tb.rows[i + 1].cells[0].innerHTML) {
                //如果相同则删除下一行的第0列单元格
                tb.rows[i + 1].removeChild(tb.rows[i + 1].cells[0]);
                //更新rowSpan属性
                tb.rows[startRow].cells[col - subCol].rowSpan = (tb.rows[startRow].cells[col - subCol].rowSpan | 0) + 1;
                //当循环到终止行前一行并且起始行和终止行不相同时递归(因为上面的代码已经检查了i+1行，所以此处只到endRow-1)
                if (i === endRow - 1 && startRow !== endRow) {
                    tabMergeCell(tableId, startRow, endRow, col + 1);
                }
            } else {
                //起始行，终止行不变，检查下一列
                tabMergeCell(tableId, startRow, i, col + 1);
                //增加起始行
                startRow = i + 1;
            }
        }
    };

    var tabCss = function (tableId, endRow) {
        var tb = document.getElementById(tableId).firstElementChild;
        endRow = tb.rows.length - 1;
        for (var i = 0; i < endRow; i++) {
            for (var t = 0; t < tb.rows[i + 1].cells.length; t++) {
                var td = tb.rows[i + 1].cells[t];
                if (td.rowSpan !== 1) {
                    var heg = parseFloat(td.rowSpan || 0) * 35;
                    td.style.height = heg + "px";
                    $(td).css("line-height", heg + "px");
                }
            }
        }
    };

    var logListExport = function () {
        var postData = $('#formSearch').serializeObject();
        if (postData.StartTime && postData.EndTime) {
            var start = new Date(Date.parse(postData.StartTime));
            var end = new Date(Date.parse(postData.EndTime));
            var day = 1 * 24 * 60 * 60 * 1000;
            var redday = (end - start) / day;
            if (redday < 0) {
                App.showTips("开始时间必须小于结束时间", 3000);
                loadDateTime();
                return;
            }
            if (redday > 31) {
                App.showTips("仅支持导出31天内的电商交易订单", 3000);
                loadDateTime();
                return;
            }
        }
        var rqData = "";
        var formJson = $('#formSearch').serializeObject();
        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/ChengDuYanlord/ExportTradeStatistics?" + rqData;

    };

    return {
        init: function () {
            Initial();
        },
        loadList: loadList,
        logListExport: logListExport
    };
}();