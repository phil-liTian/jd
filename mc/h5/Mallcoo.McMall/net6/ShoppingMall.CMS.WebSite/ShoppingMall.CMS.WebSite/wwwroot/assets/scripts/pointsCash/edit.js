var seller_shopIdList = [];
var seller_not_shopIdList = [];
var app = new Vue({
    el: '#app',
    data: {
        formData: {
            id:0,
            mallId: 0,
            name: "",
            startTime:"",
            endTime: "",
            joinType:1,
            shopIDList: [],
            openBudget: false,
            totalBudget: "",
            remainBudget:"0",
            budgetDesc:"",
            rateMoney:"",
            ratePoints:"",
            discountRate:"",
            singleOrderMax:"",
            singleDayMax:"",
            activityMax:"",
            dailyLimit:"",
            activityLimit:"",
            orderThreshold:"",
            foldConfigList:[],
            cardLevelConfig:[],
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
        viewType: 1,
        adjustBudgetForm: {
            id:0,
            adjustType: 1,
            adjustBudget: 0,
            mallId:0,
        }
    },
    watch: {
        "formData.totalBudget"(newval, oldval) {
            if (type==1) {
                this.formData.remainBudget = this.formData.totalBudget;
            }
        },
        adjustBudgetForm: {
            handler: function (newval, oldval) {
                if (this.adjustBudgetForm.type == -1) {
                    if (this.formData.remainBudget < this.adjustBudgetForm.adjustBudget) {
                        App.showTips("预算减少不能高于剩余预算");
                    }
                }
            },
            deep: true // 开启深度监控
        },
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.id = id;
        this.adjustBudgetForm.id = id;
        this.adjustBudgetForm.mallId = mallId;
        this.viewType = type;
        this.initHandle();
       
        if (type != 1) {
            this.getInfo();
        }
        //else {
        //    this.getCardLevel();
        //}
    },
    methods: {
        formatToTwoDecimalPlaces(propertyName1, propertyName2) {
            if (!/^(\d+|\d+\.\d{1,2})$/.test(this[propertyName1][propertyName2])) {
                this[propertyName1][propertyName2] = this[propertyName1][propertyName2].replace(/[^\d.]/g, '')
                    .replace(/^\./g, '')
                    .replace(/\.(\d*)\./g, '.$1')
                    .replace(/(\d+\.\d{2})\d*$/, '$1');
            }
        },
        formatToNumberPlaces(propertyName1, propertyName2) {
            this[propertyName1][propertyName2] = this[propertyName1][propertyName2].replace(/[^0-9]/g, ''); // 移除非数字字符
            if (this[propertyName1][propertyName2] === '' || /^\d+$/.test(this[propertyName1][propertyName2])) {
                // 如果为空或全为数字，则允许
            } else {
                // 否则可以清空输入框或设置错误状态
                this[propertyName1][propertyName2] = this[propertyName1][propertyName2].slice(0, -1); // 移除最后一个字符
                // 或者显示错误消息
            }
            if (this[propertyName1][propertyName2] > 100) {
                this[propertyName1][propertyName2] = 100;
            }
        },
        initHandle() {
            $('#StartTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                minuteStep: 1,
                forceParse: 0
            });

            $('#EndTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                minuteStep: 1,
                forceParse: 0
            });
            
            var that = this;
            $(document).delegate("#OpenBudget", "switchChange.bootstrapSwitch", function () {
                if ($("#OpenBudget").bootstrapSwitch('state')) {
                    $(".budgetDiv").show();
                    that.formData.openBudget = true;
                } else {
                    $(".budgetDiv").hide();
                    that.formData.openBudget = false;
                }
            });
            $(document).delegate("#btnConfirmSeller", "click", function () {
                that.formData.shopIDList = seller_shopIdList
            })
        },
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/CustomActivity/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
        sellerChoose() {
            seller_shopIdList = this.formData.shopIDList;
            this.initSelShopList();
        },
        initSelShopList() {
            var pageContent = $('#seller_DivModal');
            var that = this;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + $('#MallID').val(),
                success: function (res) {
                    $("#seller_Content").html(res);
                    App.unblockUI(pageContent);

                    $("#seller_DivModal").addClass('seller_SelShopCss');
                    $('#seller_Modal').modal('show');

                    // 如果是查看，则隐藏 确定 按钮
                    if (that.viewType == 3) {
                        $("#btnConfirmSeller").hide();
                    }
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });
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
                        for (var j = 0; j < that.formData.cardLevelConfig.length; j++) {
                            if (that.formData.cardLevelConfig[j].CardLevelID == item.ID && !that.formData.cardLevelConfig[j].IsPlus) {
                                ratePoints = that.formData.cardLevelConfig[j].RatePoints;
                                rateMoney = that.formData.cardLevelConfig[j].RateMoney;
                                break;
                            }
                        }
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
                        for (var j = 0; j < that.formData.cardLevelConfig.length; j++) {
                            if (that.formData.cardLevelConfig[j].CardLevelID == item.ID && that.formData.cardLevelConfig[j].IsPlus) {
                                ratePoints = that.formData.cardLevelConfig[j].RatePoints;
                                rateMoney = that.formData.cardLevelConfig[j].RateMoney;
                                break;
                            }
                        }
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
        showCardLevelConfig() {
            $("#cardLevelConfig").modal("show");
        },
        clearTime(id) {
            $("#" + id).val("");
        },
        contrimConfig() {
            var that = this;
            //var tempList=[]
            //for (var i = 0; i < that.cardLevelList.length; i++) {
            //    var item = that.cardLevelList[i];
            //    if (!item.ratePoints && item.rateMoney) {
            //        App.showTips("积分兑换比例配置不完整")
            //        return;
            //    } else if (item.ratePoints && !item.rateMoney) {
            //        App.showTips("积分兑换比例配置不完整")
            //        return;
            //    }
            //    tempList.push({
            //        cardLevelId: item.cardLevelId,
            //        name: item.name,
            //        ratePoints: item.ratePoints,
            //        rateMoney: item.rateMoney,
            //        isPlus: false
            //    })
            //}
            //for (var i = 0; i < that.preCardLevelList.length; i++) {
            //    var item = that.preCardLevelList[i];
            //    if (!item.ratePoints && item.rateMoney) {
            //        App.showTips("积分兑换比例配置不完整")
            //        return;
            //    } else if (item.ratePoints && !item.rateMoney) {
            //        App.showTips("积分兑换比例配置不完整")
            //        return;
            //    }
            //    tempList.push({
            //        cardLevelId: item.cardLevelId,
            //        name: item.name,
            //        ratePoints: item.ratePoints,
            //        rateMoney: item.rateMoney,
            //        isPlus: true
            //    })
            //}
            //this.formData.cardLevelConfig = tempList;
            //$("#cardLevelConfig").modal("hide");
        },
        save() {
            var that = this;
            var pageContent = $('#form1');
            App.blockUI(pageContent, false);
            that.formData.startTime = $("#StartTime").val();
            that.formData.endTime = $("#EndTime").val();
            $.ajax({
                type: "POST",
                data: JSON.stringify(that.formData),
                contentType: "application/json",
                dataType: "json",
                url: "/PointsCash/Save",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    App.showTips("保存成功");
                    window.location.reload();
                },
                error: function (res) {
                    App.showTips('数据提交失败!');
                    App.unblockUI(pageContent);
                }
            })

        },
        getInfo() {
            var that = this;
            $.ajax({
                type: "post",
                url: "/PointsCash/GetInfo?mallId=" + mallId + "&id=" + this.formData.id,
                contentType: "application/json",
                data: {},
                success: function (res) {
                    if (res.Code != 1) {
                        App.showTips('加载数据失败!');
                        return;
                    }
                    var data = res.Data;
                    that.formData.name = data.Name;
                    that.formData.budgetDesc = data.BudgetDesc;
                    that.formData.activityLimit = data.ActivityLimit;
                    that.formData.activityMax = data.ActivityMax;
                    that.formData.cardLevelConfig = data.CardLevelConfig;
                    that.formData.dailyLimit = data.DailyLimit;
                    that.formData.discountRate = data.DiscountRate;
                    that.formData.endTime = data.EndTime;
                    that.formData.foldConfigList = data.FoldConfigList;
                    that.formData.joinType = data.JoinType;
                    that.formData.openBudget = data.OpenBudget;
                    that.formData.orderThreshold = data.OrderThreshold;
                    that.formData.rateMoney = data.RateMoney;
                    that.formData.ratePoints = data.RatePoints;
                    that.formData.remainBudget = data.RemainBudget/100;
                    that.formData.shopIDList = data.ShopIDList;
                    that.formData.singleDayMax = data.SingleDayMax;
                    that.formData.singleOrderMax = data.SingleOrderMax;
                    that.formData.startTime = data.StartTime;
                    that.formData.totalBudget = data.TotalBudget / 100;
                    $("#StartTime").val(data.StartTime);
                    $("#EndTime").val(data.EndTime);
                   
                    $("#OpenBudget").bootstrapSwitch('state', data.OpenBudget)
                    $('#OpenBudget').bootstrapSwitch('disabled', true);
                    //that.getCardLevel();
                    that.$nextTick(function () {
                        $.uniform.update();
                    })
                },
                error: function () {

                }
            })
        },
        adjustBudget() {
            $("#adjust_budget").modal("show");
        },
        updateBudget() {
            var that = this;
            var pageContent = $('#form1');
            App.blockUI(pageContent, false);
 
            ajaxPost("/PointsCash/AdjustBudget", that.adjustBudgetForm, function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    App.showTips(res.Message, 2000)
                    return;
                }
                App.showTips("调整成功");
                window.location.reload();
            }, function (res) {
                App.showTips('数据提交失败!');
                App.unblockUI(pageContent);
            })
        },
    }
})
