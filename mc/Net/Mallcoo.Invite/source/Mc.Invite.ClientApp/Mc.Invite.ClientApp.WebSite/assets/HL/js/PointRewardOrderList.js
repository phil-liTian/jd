var page = {
    IsShowUnClaimed: false,
    AllRecordList: {},
    RedemptionList: [],
    UnClaimedRedemptionList: [],
    MallID: $mid,
    UID: util.getCookie("_uid"),
    PageIndex: 1,
    PageSize: 50,
    TotalRecord: 0,
    OrderField: "BookEndDate",
    OrderType: "DESC",
    BeginDate: "",//yyyy-MM-dd
    EndDate: new Date().addDate(1).format("yyyy-MM-dd"),
    Status: { 100000001: '已领取', 100000002: '已取消', 100000003: '已过期', 100000005: '待领取', 100000006: '已使用' },
    init: function (mallid, uid) {
        this.MallID = mallid;
        this.UID = uid;
    },
    GetRewardHistory: function (isAppend, callback) {
        if (isAppend === undefined) {
            isAppend = false;
        }
        if (!isAppend) {
            this.PageIndex = 1;
        }
        var postData = { MallID: this.MallID, UID: this.UID, BeginDate: page.BeginDate, EndDate: page.EndDate, PageIndex: this.PageIndex, PageSize: this.PageSize, OrderField: this.OrderField, OrderType: this.OrderType };
        invokeAPI($SiteDomain_API + "hl/GetRedemptionHistory", postData, {
            successCallback: function (res) {
                if (res.d !== null) {
                    var data = res.d;
                    //console.log(data);
                    page.RedemptionList = page.RedemptionList.concat(data.RedemptionList);
                    page.UnClaimedRedemptionList = page.UnClaimedRedemptionList.concat(data.UnClaimedRedemptionList);
                    var _tempList = data.RedemptionList.concat(data.UnClaimedRedemptionList);
                    var sortFunc = function (b, a) {
                        var ta = new Date(a.BookBeginDate);
                        var tb = new Date(b.BookBeginDate);
                        if (ta.toString() === tb.toString()) {
                            return 0;
                        }
                        if (ta.toString() === "Invalid Date" || ta.toString() === "Invalid Date") {
                            return ta.toString() === "Invalid Date" ? -1 : 1;
                        } else {
                            return ta - tb;
                        }
                    };
                    _tempList.sort(sortFunc);
                    //$.each(_tempList, function () {
                    //    page.AllRecordList[this.RedempCode] = this;
                    //});
                    //全部
                    var tempFunc = doT.template($('#goods_list_temp').html());
                    var str = "";
                    if (page.IsShowUnClaimed === true) {
                        str = tempFunc(data.UnClaimedRedemptionList);
                    } else {
                        str = tempFunc(_tempList);
                    }
                    if (util.isNullOrEmpty(str)) {
                        str = '<div class="scorevip taC nodata"><img src="../../assets/hl/images/nodata.png" width="180px" class="imgpic2"><p class="font16 f_color666">暂无记录</p></div>';
                    }
                    page.PageIndex++;
                    page.TotalRecord += data.RedemptionList.length;
                    page.TotalRecord += data.UnClaimedRedemptionList.length;
                    if (isAppend) {
                        $('#goods_list').append(str);
                    } else {
                        $('#goods_list').html(str);
                    }
                    if (typeof callback === "function") {
                        callback(page.TotalRecord >= data.RecordCount);
                    }
                }
                lib.hideLoading();
            },
            errorCallback: function (res) {
                lib.hideLoading();
                if (res.Code === 320) { app.gotoPage($login_url); return false; }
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
        page.GetRewardHistory(false, callback);
    },
    SwitchStatus: function (isShowUnClaimed, callback) {
        page.IsShowUnClaimed = isShowUnClaimed;
        this.GetRewardHistory(false, callback);
    }
};