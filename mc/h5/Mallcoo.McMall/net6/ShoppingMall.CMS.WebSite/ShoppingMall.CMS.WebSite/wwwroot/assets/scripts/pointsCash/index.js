var handling = false;
var app = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            name: "",
            OnlineStatus: "0",
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        cardLevelList: [],
        preCardLevelList: [],
        plusCardName: "",
        rateForm: {
            mallId: 0,
            rateMoney: "",
            ratePoints: "",
            cardRateList: [],
        }
    },
    mounted() {
        this.formData.mallId = mallId;
        this.rateForm.mallId = mallId;
        this.getList(1);
        //this.getConfig();
        this.getCardLevel();
    },
    methods: {
        formatToTwoDecimalPlaces(propertyName1, propertyName2, indux = null) {
            if (indux != null) {
                if (!/^(\d+|\d+\.\d{1,2})$/.test(this[propertyName1][indux][propertyName2])) {
                    this[propertyName1][indux][propertyName2] = this[propertyName1][indux][propertyName2].replace(/[^\d.]/g, '')
                        .replace(/^\./g, '')
                        .replace(/\.(\d*)\./g, '.$1')
                        .replace(/(\d+\.\d{2})\d*$/, '$1');
                }
            } else {
                if (!/^(\d+|\d+\.\d{1,2})$/.test(this[propertyName1][propertyName2])) {
                    this[propertyName1][propertyName2] = this[propertyName1][propertyName2].replace(/[^\d.]/g, '')
                        .replace(/^\./g, '')
                        .replace(/\.(\d*)\./g, '.$1')
                        .replace(/(\d+\.\d{2})\d*$/, '$1');
                }
            }
        },
        formatToNumberPlaces(propertyName1, propertyName2, indux = null) {
            if (indux != null) {
                this[propertyName1][indux][propertyName2] = this[propertyName1][indux][propertyName2].replace(/[^0-9]/g, ''); // 移除非数字字符
                if (this[propertyName1][indux][propertyName2] === '' || /^\d+$/.test(this[propertyName1][indux][propertyName2])) {
                    // 如果为空或全为数字，则允许
                } else {
                    // 否则可以清空输入框或设置错误状态
                    this[propertyName1][indux][propertyName2] = this[propertyName1][indux][propertyName2].slice(0, -1); // 移除最后一个字符
                    // 或者显示错误消息
                }
            } else {
                this[propertyName1][propertyName2] = this[propertyName1][propertyName2].replace(/[^0-9]/g, ''); // 移除非数字字符
                if (this[propertyName1][propertyName2] === '' || /^\d+$/.test(this[propertyName1][propertyName2])) {
                    // 如果为空或全为数字，则允许
                } else {
                    // 否则可以清空输入框或设置错误状态
                    this[propertyName1][propertyName2] = this[propertyName1][propertyName2].slice(0, -1); // 移除最后一个字符
                    // 或者显示错误消息
                }
            }

        },
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.ajax({
                type: "POST",
                data: JSON.stringify(that.formData),
                contentType: "application/json",
                dataType: "json",
                url: "/PointsCash/GetList",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            })
        },
        online(id) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {},
                contentType: "application/json",
                dataType: "json",
                url: "/PointsCash/Online?mallId=" + mallId + "&id=" + id,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    App.showTips("上线成功", 2000)
                    that.getList(that.formData.pageIndex);
                },
                error: function (res) {
                    App.showTips('提交数据失败!');
                    App.unblockUI(pageContent);
                }
            })
        },
        offline(id) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {},
                contentType: "application/json",
                dataType: "json",
                url: "/PointsCash/Offline?mallId=" + mallId + "&id=" + id,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    App.showTips("下线成功", 2000)
                    that.getList(that.formData.pageIndex);
                },
                error: function (res) {
                    App.showTips('提交数据失败!');
                    App.unblockUI(pageContent);
                }
            })
        },
        del(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: {},
                        contentType: "application/json",
                        dataType: "json",
                        url: "/PointsCash/Del?mallId=" + mallId + "&id=" + id,
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res.Code != 1) {
                                App.showTips(res.Message, 2000)
                                return;
                            }
                            App.showTips("下线成功", 2000)
                            that.getList(that.formData.pageIndex);
                        },
                        error: function (res) {
                            App.showTips('提交数据失败!');
                            App.unblockUI(pageContent);
                        }
                    })
                }, cancelBtnShow: true
            })

        },
        exportData() {
            if (handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            handling = true;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                timeout: 2000,
                //data: this.formData,
                data: JSON.stringify(this.formData),
                url: "/PointsCash/Export",
                contentType: "application/json",
                dataType: "json",
                success: function (res) {

                },
                error: function (res) {
                    App.showTips("操作失败");
                },
                complete: function (xhr, ts) {
                    handling = false;
                    App.unblockUI(pageContent);
                    App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 5000);
                }
            });

        },
        showCardLevelConfig() {
            this.getConfig();
            $("#cardLevelConfig").modal("show");
        },
        getCardLevel() {
            var that = this;
            $.ajax({
                type: "post",
                url: "/PointsCash/GetMallCardLevel?mallId=" + mallId,
                contentType: "application/json",
                data: {},
                success: function (res) {
                    that.cardLevelList = [];
                    that.preCardLevelList = [];
                    for (var i = 0; i < res.MallCardLevelList.length; i++) {
                        var item = res.MallCardLevelList[i];
                        var ratePoints = "";
                        var rateMoney = "";
                        //for (var j = 0; j < that.rateForm.cardRateList.length; j++) {
                        //    if (that.rateForm.cardRateList[j].CardLevelID == item.ID && !that.rateForm.cardRateList[j].IsPlus) {
                        //        ratePoints = that.rateForm.cardRateList[j].RatePoints;
                        //        rateMoney = that.rateForm.cardRateList[j].RateMoney;
                        //        break;
                        //    }
                        //}
                        that.cardLevelList.push({
                            cardLevelId: item.ID,
                            name: item.Title,
                            ratePoints: ratePoints,
                            rateMoney: rateMoney,
                            isPlus: false
                        })
                    }
                    that.plusCardName = res.MemberCardConfig.Name;
                    for (var i = 0; i < res.MemberCardConfig.CardLevelList.length; i++) {
                        var item = res.MemberCardConfig.CardLevelList[i];
                        var ratePoints = "";
                        var rateMoney = "";
                        //for (var j = 0; j < that.rateForm.cardRateList.length; j++) {
                        //    if (that.rateForm.cardRateList[j].CardLevelID == item.ID && that.rateForm.cardRateList[j].IsPlus) {
                        //        ratePoints = that.rateForm.cardRateList[j].RatePoints;
                        //        rateMoney = that.rateForm.cardRateList[j].RateMoney;
                        //        break;
                        //    }
                        //}
                        that.preCardLevelList.push({
                            cardLevelId: item.ID,
                            name: item.CardLevelName,
                            ratePoints: ratePoints,
                            rateMoney: rateMoney,
                            isPlus: true
                        })
                    }
                },
                error: function () {

                }
            })

        },
        getConfig() {
            var that = this;
            ajaxPost("/PointsCash/GetConfig?mallId=" + mallId, {}, function (res) {
                that.rateForm.rateMoney = res.Data.RateMoney;
                if (that.rateForm.rateMoney == 0) {
                    that.rateForm.rateMoney = "";
                }
                that.rateForm.ratePoints = res.Data.RatePoints;
                if (that.rateForm.ratePoints == 0) {
                    that.rateForm.ratePoints = "";
                }
                that.rateForm.cardRateList = res.Data.CardRateList;
                for (var j = 0; j < that.rateForm.cardRateList.length; j++) {
                    for (var i = 0; i < that.cardLevelList.length; i++) {
                        var item = that.cardLevelList[i];
                        if (that.rateForm.cardRateList[j].CardLevelID == item.cardLevelId && that.rateForm.cardRateList[j].IsPlus == item.isPlus) {
                            item.ratePoints = that.rateForm.cardRateList[j].RatePoints;
                            item.rateMoney = that.rateForm.cardRateList[j].RateMoney;
                            break;
                        }
                    }
                    for (var i = 0; i < that.preCardLevelList.length; i++) {
                        var item = that.preCardLevelList[i];
                        if (that.rateForm.cardRateList[j].CardLevelID == item.cardLevelId && that.rateForm.cardRateList[j].IsPlus == item.isPlus) {
                            item.ratePoints = that.rateForm.cardRateList[j].RatePoints;
                            item.rateMoney = that.rateForm.cardRateList[j].RateMoney;
                            break;
                        }
                    }
                }
            }, function (res) {

            })
        },
        saveConfig() {
            var that = this;
            var tempList = []
            for (var i = 0; i < that.cardLevelList.length; i++) {
                var item = that.cardLevelList[i];
                if (!item.ratePoints && item.rateMoney) {
                    App.showTips("积分兑换比例配置不完整")
                    return;
                } else if (item.ratePoints && !item.rateMoney) {
                    App.showTips("积分兑换比例配置不完整")
                    return;
                }
                tempList.push({
                    cardLevelId: item.cardLevelId,
                    name: item.name,
                    ratePoints: item.ratePoints,
                    rateMoney: item.rateMoney,
                    isPlus: false
                })
            }
            for (var i = 0; i < that.preCardLevelList.length; i++) {
                var item = that.preCardLevelList[i];
                if (!item.ratePoints && item.rateMoney) {
                    App.showTips("积分兑换比例配置不完整")
                    return;
                } else if (item.ratePoints && !item.rateMoney) {
                    App.showTips("积分兑换比例配置不完整")
                    return;
                }
                tempList.push({
                    cardLevelId: item.cardLevelId,
                    name: item.name,
                    ratePoints: item.ratePoints,
                    rateMoney: item.rateMoney,
                    isPlus: true
                })
            }
            this.rateForm.cardRateList = tempList;
            ajaxPost("/PointsCash/SaveConfig", this.rateForm, function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message, 2000);
                    return;
                }
                App.showTips("保存成功", 2000)
                $("#cardLevelConfig").modal("hide");
            }, function (res) {
                App.showTips("保存失败", 2000)

            })
        }
    },
})