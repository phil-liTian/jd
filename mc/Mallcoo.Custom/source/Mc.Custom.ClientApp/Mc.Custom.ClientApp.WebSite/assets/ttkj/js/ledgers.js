var page = {
    init: function () {
        var date = new Date();
        var year = date.getFullYear();
        var month = date.getMonth();
        this.getList(year, month + 1);
    },
    getList: function (year, month) {
        var _this = this;
        var beginDate = year + "-" + ("0" + month).slice(-2) + "-01";

        var end = new Date(new Date(year, month, 1).getTime() - 1);
        var endDate = new Date(end.getFullYear(), end.getMonth(), end.getDate());
        endDate = end.getFullYear() + "-" + ("0" + (end.getMonth() + 1)).slice(-2) + "-" + end.getDate();

        var postData = { MallID: $mid, beginDate: beginDate, endDate: endDate };
        invokeAPI($SiteDomain_API + 'svc/QuerySvcLedgers', postData, {
            successCallback: function (res) {
                var data = JSON.parse(res.d).ledger_list;
                
                var _p = 0;
                var _n = 0;
                $.each(data, function (index, item) {
                    if (item.action == "充值") {
                        _p += parseFloat(item.amount);
                    }
                    else {
                        _n += parseFloat(item.amount);
                    }
                })

                $("#total").text("消费￥" + _n.toFixed(2) + " 充值￥" + _p.toFixed(2));
                var list = doT.template($('#list').html());
                var str = list(data);

                $(".jf-list").html(str);
            }, errorCallback: function (res) {
                //lib.showError(res.e);
                var str = "<div class=\"nodata\">暂无数据</div>";
                $(".jf-list").html(str);
            }
        });
    },
    eventBind: function () {
        var _this = this;

        var date = new Date();
        var year = date.getFullYear();
        var arr = [];
        for (i = 0; i < 3; i++) {
            arr.push(year);
            year--;
        }
        $("#picker").picker({
            title: "日期选择",
            cols: [
			  {
			      textAlign: 'center',
			      values: arr
			  },
			  {
			      textAlign: 'center',
			      values: ['01', '02', '03', '04', '05', '06', '07', '08', '09', '10', '11', '12']
			  }
            ],
            value: ["2017", "09"],
            onClose: function (data) {
                $(".datetime").text(data.value[0] + "年" + parseInt(data.value[1]) + "月");
                $(".jf-list").empty();
                $("#total").empty();
                _this.getList(parseInt(data.value[0]), parseInt(data.value[1]));
            }
        });
    }
}