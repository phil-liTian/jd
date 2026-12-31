var page = {
    MallID: $mid,
    UID: util.getCookie("_uid"),
    PageIndex: 1,
    PageSize: 12,
    TotalRecord: 0,
    OrderField: "PointDate",
    OrderType: "DESC",
    BeginDate: "",//yyyy-MM-dd
    EndDate: "",//new Date().addDate(1).format("yyyy-MM-dd"),
    Statis: 100000001,
    QueryScope: 0,
    OperationTypes: { 100000000: "行为获赠", 100000001: "退单积分", 100000002: "基础积分", 100000003: "促销积分", 100000004: "积分换礼", 100000005: "积分调整", 100000006: "取消换礼", 100000007: "积分过期", 100000008: "宽限期积分", 100000009: "宽限期积分过期", 100000010: "待审批", 100000011: "审批不通过", 100000012: "退单不同意返还", 100000013: "促销换礼(优惠分换礼)", 100000014: "促销换礼" },
    init: function (mallid, uid) {
        this.MallID = mallid;
        this.UID = uid;
    },
    GetPointHistory: function (isAppend, callback) {
        if (isAppend === undefined) {
            isAppend = false;
        }
        if (!isAppend) {
            this.PageIndex = 1;
        }
        var postData = { MallID: this.MallID, UID: this.UID, BeginDate: page.BeginDate, EndDate: page.EndDate, PageIndex: this.PageIndex, PageSize: this.PageSize, OrderField: this.OrderField, OrderType: this.OrderType };
        invokeAPI($SiteDomain_API + "hl/GetPointHistory", postData, {
            successCallback: function (res) {
                var data = res.d;
                if (data !== null) {
                    //console.log(data);
                    var str = doT.template($('#point_list_temp').html())(data.PointRecords);
                    if (util.isNullOrEmpty(str)) {
                        str = '<div class="scorevip taC nodata"><img src="../../assets/hl/images/nodata.png" width="180px" class="imgpic2"><p class="font16 f_color666">暂无记录</p></div>';
                    }
                    if (isAppend) {
                        $('#point_list').append(str);
                    } else {
                        $('#point_list').html(str);
                    }
                    if (data.PointRecords != null && data.PointRecords.length > 0) {
                        page.PageIndex++;
                        page.TotalRecord += data.PointRecords.length;
                    }
                    if (typeof callback === "function") {
                        callback(page.TotalRecord >= data.RecordCount);
                    }
                }
                lib.hideLoading();
            },
            errorCallback: function (res) {
                lib.hideLoading();
                if (res.m === 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
                if (typeof callback === "function") {
                    callback(false);
                }
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    SwitchMonths: function (month, callback) {
        if (month !== undefined) {
            page.BeginDate = new Date().addMonth(month).format('yyyy-MM-dd');
        } else {
            page.BeginDate = "";
        }
        this.PageIndex = 0;
        page.GetPointHistory(false, callback);
    }
};