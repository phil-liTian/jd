// 返回选择的商家ID
var seller_shopIdList = [];
// 控件不显示的商家ID
var seller_not_shopIdList = [];

//别的活动已选泽商户
var selected_shopIds = [];
//别的活动已选泽商品
var selected_skuIds = [];
var selected_shopIdForProduct = []


var app = new Vue({
    el: '#app',
    data: {
        form: {
            id: 0,
            activityType: 2,
            name: "",
            beginTime: "",
            endTime: "",
            joinType: 1,
            ruleType: 4,
            joinItems: [],
            rules: [],
            openBudget: false,
            foldConfigList: [],
            totalBudget: 0,
            remainBudget: 0,
            budgetDesc: ""
        },
        joinItems: [],
        mallId: 0,
        medalList: [],//商场勋章集合
        medalSel: [],
        medals: [],
        pageHtml: "",
        isEdit: true,
        cardLevelList: [],
        cardList: [],//卡等级
        vipCard: [],//付费会员卡等级
        cardSel: [],
        vipCardSel: [],
        shouldSkipWatch: true,
        orlRemainBudget: 0,
        orlTotalBudget: 0,
        rultTypeWatch: null,
        oldTotalBuget: 0,
    },
    mounted() {
        this.mallId = $("#MallID").val();
        this.form.id = $("#ID").val();
        $.uniform.update($(':radio[name="activityType"]'));
        $.uniform.update($(':radio[name="joinType"]'));
        $.uniform.update($(':checkbox[name="ruleType"]'));
        $('#BeginTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd HH:mm:00',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });
        $('#EndTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd HH:mm:59',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });
        select_Sku.init(this.mallId);

        //this.$nextTick(() => {
        //    $("div.select2-container").hide();
        //})
        $(document).delegate("#btnConfirmSeller", "click", function () {
            app.form.joinItems = [];
            for (var i = 0; i < seller_shopIdList.length; i++) {
                app.form.joinItems.push({ shopId: seller_shopIdList[i] });
            }
        })
        this.getMallMedal();
        if (parseInt(this.form.id) > 0) {
            this.getInfo();
        } else {
            this.form.activityType = 2;
            this.watchData();
        }
        this.isEdit = isEdit;
  

        this.$nextTick(() => {

            $(':checkbox[name="foldConfig"]').uniform();
            $(':checkbox[name="ruleType"]').uniform();
            $(':checkbox[name="ruleType"]').uniform();
            $(':radio[name="ruleType"]').uniform();
            if (app.form.activityType == 2) {
                $(':radio[name="ruleType"][value="4"]').prop('checked', true);
            }
            $.uniform.update($(':radio[name="ruleType"]'));
            $('#OpenBudget').bootstrapSwitch({
                state: this.form.openBudget,
                onSwitchChange: function (event, state) {
                    // 更新 Vue 数据
                    app.form.openBudget = state;
                },
            });
        });
        if (memberAuth == "False") {
            this.form.activityType = 2;
            this.changeActType();
        }
    },
    methods: {
        watchData() {
            this.$watch('form.totalBudget', (newVal, oldVal) => {

                if (this.form.id == 0) {
                    this.form.remainBudget = newVal;
                    return;
                }
                this.oldTotalBuget = oldVal;
                //if (this.shouldSkipWatch) {
                //    this.shouldSkipWatch = false;
                //    return;
                //}
                //var budget = (newVal * 1000 - this.orlTotalBudget * 1000 + this.orlRemainBudget * 1000) / 1000.0;
                //if (budget < 0) {
                //    App.showTips("活动预算不能低于剩余预算(活动剩余预算为" + this.orlRemainBudget + "元)");
                //    this.form.totalBudget = oldVal;
                //    this.shouldSkipWatch = true;
                //    return;
                //}
                //this.form.remainBudget = budget;
            });
            this.$watch('form.activityType', (newVal, oldVal) => {
                this.changeActType();
            });
            this.$watch('form.joinType', (newVal, oldVal) => {
                // 处理数据变化的逻辑
                this.form.joinItems = [];
                this.joinItems = [];
            });
            this.$watch('medals', (newVal, oldVal) => {
                for (var i = 0; i < this.medals.length; i++) {
                    if (this.medals[i].promotionType + "" == "2") {
                        this.medals[i].money = "";
                    } else {
                        this.medals[i].discount = "";
                    }

                }
            }, { deep: true });

            this.$watch('cardLevelList', (newVal, oldVal) => {
                for (var i = 0; i < this.cardLevelList.length; i++) {
                    for (var j = 0; j < this.cardLevelList[i].ruleList.length; j++) {
                        if (this.cardLevelList[i].ruleList[j].promotionType + "" == "2") {
                            this.cardLevelList[i].ruleList[j].money = "";
                        } else {
                            this.cardLevelList[i].ruleList[j].discount = "";
                        }
                    }

                }
            }, { deep: true });


            this.$watch('cardLevelList', (newVal, oldVal) => {
                for (var i = 0; i < this.medals.length; i++) {
                    if (this.medals[i].promotionType + "" == "2") {
                        this.medals[i].money = "";
                    } else {
                        this.medals[i].discount = "";
                    }

                }
            }, { deep: true });
            this.$watch('form.ruleType', (newVal, oldVal) => {
                if (oldVal.length > 0 && (oldVal.indexOf(1) >= 0 || oldVal.indexOf(2) >= 0 || (newVal == 5 || newVal == 4))) {
                    this.cardLevelList = [];
                } else if (newVal.length > 0 && (newVal.indexOf(1) >= 0 || newVal.indexOf(2) >= 0 || oldVal == 5 || oldVal == 4)) {
                    this.cardLevelList = [];
                }
                if (this.form.ruleType.length == 1 && this.form.ruleType[0] == [1]) {
                    for (var i = 0; i < this.medals.length; i++) {
                        this.medals[i].promotion = "";
                        this.medals[i].promotionLimit = "";
                        this.medals[i].conditionPrice = "";
                        this.medals[i].money = "";
                        this.medals[i].discount = "";
                        this.medals[i].promotionType = 1;
                    }
                }
            });
        },
        budgetChange() {
            var budget = (this.form.totalBudget * 1000 - this.orlTotalBudget * 1000 + this.orlRemainBudget * 1000) / 1000.0;
            if (budget < 0) {
                App.showTips("活动预算不能低于剩余预算(活动剩余预算为" + this.orlRemainBudget + "元)");
                this.form.totalBudget = this.oldTotalBuget;

                return;
            }
            this.form.remainBudget = budget;
        },
        changeActType() {
            if (this.form.activityType == 1) {
                this.form.ruleType = ["1"]
            } else {
                this.form.ruleType = 4;
            }
            this.cardLevelList = [];
            this.medals = [];

            this.$nextTick(() => {
                $('#OpenBudget').bootstrapSwitch({
                    state: app.form.openBudget,
                    onSwitchChange: function (event, state) {
                        // 更新 Vue 数据
                        app.form.openBudget = state;
                    },
                });
                $(':checkbox[name="foldConfig"]').uniform();
                $(':checkbox[name="ruleType"]').uniform();
                $(':checkbox[name="ruleType"]').uniform();
                $(':radio[name="ruleType"]').uniform();
                if (app.form.activityType == 2) {
                    $(':radio[name="ruleType"][value="4"]').prop('checked', true);
                }
                $.uniform.update($(':radio[name="ruleType"]'));
            });
        },
        // 弹出选择商户控件
        initSelShopList() {
            var that = this;
            seller_not_shopIdList = selected_shopIds;
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + $('#MallID').val(),
                success: function (res) {
                    $("#seller_Content").html(res);
                    $('#seller_Modal').modal('show');
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                }
            });
        },
        // 选择按钮
        sellerChoose() {
            this.form.beginTime = $("#BeginTime").val();
            this.form.endTime = $("#EndTime").val();
            if (!this.form.beginTime || !this.form.endTime) {
                App.showTips("请选择活动时间");
                return;
            }
            var that = this;
            this.getSamePeriod().then(res => {
                that.initSelShopList()
            });
        },
        selectProduct() {
            this.form.beginTime = $("#BeginTime").val();
            this.form.endTime = $("#EndTime").val();
            if (!this.form.beginTime || !this.form.endTime) {
                App.showTips("请选择活动时间");
                return;
            }
            var that = this;
            this.getSamePeriod().then(res => {
                that.initSelProduct()
            });
        },
        initSelProduct() {
            var joinedProducts = [];
            var joinedShops = [];

            if (this.form.joinType == 1) {
                for (var i = 0; i < this.form.joinItems.length; i++) {
                    joinedProducts.push(this.form.joinItems[i].skuId);
                }
            } else {
                for (var i = 0; i < this.form.joinItems.length; i++) {
                    joinedShops.push(this.form.joinItems[i].shopId);
                }
            }
            if (!!selected_skuIds) {
                for (var i = 0; i < selected_skuIds.length; i++) {
                    joinedProducts.push(selected_skuIds[i]);
                }
            }
            if (!!selected_shopIdForProduct) {
                for (var i = 0; i < selected_shopIdForProduct.length; i++) {
                    joinedShops.push(selected_shopIdForProduct[i]);
                }
            }
            select_Sku.openModal([], joinedProducts, joinedShops);
        },
        selectProductOk(list) {
            for (var i = 0; i < list.length; i++) {
                var item = list[i];
                this.form.joinItems.push({
                    img: item.PhotoFullUrl,
                    code: item.ProductCode,
                    productId: item.ProductID,
                    productName: item.ProductName,
                    skuName: item.PropertyValueNames,
                    skuId: item.PropertyValueIds,
                    shopId: item.ShopId,
                    shopName: item.ShopName,
                    store: item.StoreCount,
                    sumPrice: item.SumPrice
                });
            }
            this.$set(this.form, 'joinItems', this.form.joinItems)
            this.getItemList(1, 5)
        },
        delJointItem(index) {
            this.form.joinItems.splice(index, 1);
            this.getItemList(1, 5);
        },
        selectMedal() {
            this.medalSel = [];
            $("#select_medal").modal("show");
        },
        selectMedalOk() {
            if (this.medalSel.length == 0) {
                App.showTips("请选择勋章", 1000)
                return;
            }
            var index = this.medals.length;

            // 判重
            for (var i = 0; i < index; i++) {
                var conditions = this.medals[i].conditionList;
                if (conditions.length != this.medalSel.length) {
                    continue;
                } else {
                    var isEqual = true;

                    for (var j = 0; j < conditions.length; j++) {
                        if (this.medalSel.indexOf(conditions[j].id) == -1) {
                            isEqual = false;
                            break;
                        }
                    }
                    if (isEqual) {
                        App.showTips("选择的勋章已存在，请重新选择");
                        return;
                    }
                }
            }

            this.medals[index] = [];
            var list = []
            for (var i = 0; i < this.medalSel.length; i++) {
                for (var j = 0; j < this.medalList.length; j++) {
                    if (this.medalSel[i] == this.medalList[j].Id) {
                        list.push({ id: this.medalList[j].Id, name: this.medalList[j].Name });
                        break;
                    }
                }
            }
            _medals = { conditionList: list, conditionPrice: "", promotionType: 1, money: "", discount: "", promotionLimit: "", promotion: "0" }
            this.$set(this.medals, index, _medals);
            $("#select_medal").modal("hide");
        },
        saveMedal: function () {
            this.form.beginTime = $("#BeginTime").val();
            this.form.endTime = $("#EndTime").val();
            if (!this.form.name) {
                App.showTips("请输入活动名称");
                return;
            }
            if (!this.form.beginTime || !this.form.endTime) {
                App.showTips("请输入活动时间");
                return;
            }
            if (!this.form.joinItems) {
                App.showTips("请选择参与商品/参与商户");
                return;
            }
            for (var i = 0; i < this.medals.length; i++) {
                var item = this.medals[i];
                if (parseInt(item.promotionType) == 1) {
                    item.promotion = item.money;
                } else if (parseInt(item.promotionType) == 2) {
                    item.promotion = item.discount;
                }
            }
            this.form.rules = this.medals;
            if (this.form.activityType == 1) {
                if (this.form.ruleType.length == 0) {
                    App.showTips("请选择活动规则");
                    return;
                }
                if (this.form.ruleType.length > 1) {
                    this.form.ruleType = 3;
                } else {
                    this.form.ruleType = this.form.ruleType[0];
                }
            } else {
                this.form.rules = this.cardLevelList;
                for (var j = 0; j < this.cardLevelList.length; j++) {
                    for (var i = 0; i < this.cardLevelList[j].ruleList.length; i++) {
                        var item = this.cardLevelList[j].ruleList[i];
                        if (parseInt(item.promotionType) == 1) {
                            item.promotion = item.money;
                        } else if (parseInt(item.promotionType) == 2) {
                            item.promotion = item.discount;
                        }
                    }
                }
            }
            if (!this.form.rules) {
                App.showTips("请添加参与规则");
                return;
            }
            var that = this;
            var url = "/MemberActivity/SaveMedal?mallId=" + that.mallId;
            if (that.form.activityType == 2) {
                url = "/MemberActivity/SaveMemebrAct?mallId=" + that.mallId;
            }
            $.ajax({
                type: "POST",
                data: this.form,
                url: url,
                success: function (res) {
                    if (res.Code == 1) {
                        App.showTips("保存成功", 1000)
                        setTimeout(function () {
                            window.location.href = "/MemberActivity/index?mallId=" + that.mallId;
                        }, 500)
                    } else {
                        if (that.form.ruleType == 3) {
                            that.form.ruleType = ["1", "2"]
                        } else {
                            that.form.ruleType = [that.form.ruleType + ""]
                        }
                        App.showTips("保存失败：" + res.Message, 1500)
                    }
                },
                error: function (res) {

                }
            });
        },
        delMedal: function (index) {
            this.medals.splice(index, 1);
        },
        getPageHtml(pageindex = 1, pagesize = 10, total = 0) {
            if (total === 0) {
                return "";
            }
            var pageCount = Math.floor(total / pagesize);
            if (total % pagesize > 0) {
                pageCount += 1;
            }
            pageindex = pageindex < 1 ? 1 : pageindex;
            pageindex = pageindex > pageCount ? pageCount : pageindex;
            var iFirst = pageindex - 2;
            var iLast = pageindex + 3;
            if (iFirst < 1) { iFirst = 1; }
            if (pageindex < 3) { iLast = 5; }
            if (iLast > pageCount) { iLast = pageCount; }
            var pageHtml = "<div style=\"display: flex;\"><ul class=\"pagination pagination-sm fl\">";
            var isFirst = pageindex <= 1;
            var isLast = pageindex >= pageCount;
            pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "app.getItemList(1," + pagesize + ")") + "\"") + ">首页</a></li>";
            pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "app.getItemList(" + (pageindex - 1) + "," + pagesize + ")") + "\"") + ">« </a></li>";
            for (var i = iFirst; i <= iLast; i++) {
                if (i === pageindex) {
                    pageHtml += "<li class=\"active\" title=\"第" + i + "页\"><a href=\"####\">" + i + "</a></li>";
                } else {
                    pageHtml += "<li><a title=\"转到第" + i + "页\" href=\"javascript:void(0);\" onclick=\"app.getItemList(" + i + "," + pagesize + ")\">" + i + "</a></li>";
                }
            }
            pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "app.getItemList(" + (pageindex + 1) + "," + pagesize + ")") + "\"") + ">»</a></li>";
            pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "app.getItemList(" + pageCount + "," + pagesize + ")") + "\"") + ">尾页</a></li>";
            pageHtml += "</ul>";
            pageHtml += "<div style=\"padding:15px; \" class=\"record-count\">共" + total + "条数据, 共" + pageCount + "页</div>";
            pageHtml += "</div>";
            return pageHtml;
        },
        getItemList(pageindex, pagesize = 5) {
            this.joinItems = [];
            for (var i = (pageindex - 1) * pagesize; i < pageindex * pagesize; i++) {
                if (!this.form.joinItems[i]) {
                    break;
                }
                this.joinItems.push(this.form.joinItems[i])
            }
            this.pageHtml = this.getPageHtml(pageindex, pagesize, this.form.joinItems.length);
        },
        clearTime(id) {
            $("#" + id).val("");
        },
        getMallMedal() {
            var that = this;

            $.ajax({
                type: "POST",
                data: null,
                url: "/MemberActivity/GetMallMedals?mallId=" + this.mallId,
                success: function (res) {
                    if (res.Code != 1) {
                        //App.showTips("获取商场勋章失败");
                        return;
                    }
                    that.medalList = res.Data;
                },
                error: function (res) {

                }
            });
        },
        goBack() {
            window.location.href = "/MemberActivity/index?mallId=" + this.mallId;
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        },
        getInfo() {
            var that = this;
            var url = "/MemberActivity/GetMedal?mallId=" + that.mallId;
            if (that.form.activityType == 2) {
                url = "/MemberActivity/GetMemberAct?mallId=" + that.mallId;
            }
            $.ajax({
                type: "POST",
                data: { ActivityId: this.form.id },
                url: url,
                success: function (res) {
                    if (res.Code != 1 || !res.Data) {
                        App.showTips("获取活动失败");
                        return;
                    }
                    that.form.name = res.Data.Name;
                    that.form.activityType = res.Data.ActivityType;
                    that.form.joinType = res.Data.JoinType + "";
                    that.form.foldConfigList = res.Data.FoldConfigList || [];
                    that.form.remainBudget = res.Data.RemainBudget / 100.0;
                    that.orlRemainBudget = res.Data.RemainBudget / 100.0;
                    that.form.totalBudget = res.Data.TotalBudget / 100.0;
                    that.orlTotalBudget = res.Data.TotalBudget / 100.0;
                    that.form.openBudget = res.Data.OpenBudget;
                    that.form.budgetDesc = res.Data.BudgetDesc;

                    that.$nextTick(() => {
                        $.uniform.update($(':radio[name="joinType"]'));
                        $(':checkbox[name="foldConfig"]').uniform();
                    })
                    $("#BeginTime").val(that.formatTime(res.Data.BeginTime));
                    $("#EndTime").val(that.formatTime(res.Data.EndTime));
                    if (res.Data.RuleType == 3) {
                        that.form.ruleType = ["1", "2"];
                    } else if (res.Data.ActivityType == 2) {
                        that.form.ruleType = res.Data.RuleType;
                    }
                    else {
                        that.form.ruleType = [res.Data.RuleType + ""];
                    }
                    //$('#OpenBudget').bootstrapSwitch('state', that.form.openBudget);
                    //$('#OpenBudget').bootstrapSwitch('disabled', true);
                    that.form.joinItems = [];
                    for (var i = 0; i < res.Data.ItemDtos.length; i++) {
                        var item = res.Data.ItemDtos[i];
                        that.form.joinItems.push(
                            {
                                img: item.Url,
                                code: item.ProductCode,
                                productId: item.ProductId,
                                productName: item.ProductName,
                                skuName: item.SkuName,
                                skuId: item.SkuId,
                                shopId: item.ShopId,
                                shopName: item.ShopName,
                                store: item.Store,
                                sumPrice: item.SumPrice
                            })
                        if (that.form.joinType === "2") {
                            seller_shopIdList.push(item.ShopId)
                        }
                    }
                    /*that.$set(this.form, 'joinItems', that.form.joinItems)*/
                    that.getItemList(1, 5);
                    /* that.form.rules = [];*/
                    that.cardLevelList = [];
                    for (var i = 0; i < res.Data.RuleDtos.length; i++) {
                        var it = res.Data.RuleDtos[i];
                        var list = [];
                        for (var j = 0; j < it.ConditionList.length; j++) {
                            list.push(
                                { id: it.ConditionList[j].Id, name: it.ConditionList[j].Name, isPro: it.ConditionList[j].IsPro, title: it.ConditionList[j].Title });
                        }
                        that.medals.push({
                            ruleId: it.RuleId,
                            conditionList: list,
                            conditionPrice: it.ConditionPrice,
                            promotionType: it.PromotionType,
                            money: it.PromotionType == 1 ? it.Promotion : "",
                            discount: it.PromotionType == 2 ? it.Promotion : "",
                            promotionLimit: it.PromotionLimit,
                            promotion: it.Promotion
                        })
                        if (it.RuleList != null && it.RuleList.length > 0) {
                            _ruleList = [];
                            for (var j = 0; j < it.RuleList.length; j++) {
                                var item = it.RuleList[j];
                                _ruleList.push({ conditionPrice: item.ConditionPrice, promotionType: item.PromotionType, money: item.PromotionType == 1 ? item.Promotion : "", discount: item.PromotionType == 2 ? item.Promotion : "", promotionLimit: item.PromotionLimit, promotion: item.Promotion })
                            }
                            that.cardLevelList.push({ ruleId: it.RuleId, conditionList: list, ruleList: _ruleList })
                        }
                    }
                    /*that.$set(this.medals, that.medals)*/
                    that.$nextTick(() => {
                        $.uniform.update($(':checkbox[name="ruleType"]'));
                        $.uniform.update($(':radio[name="ruleType"]'));
                        $.uniform.update($(':radio[name="activityType"]'));
                        that.shouldSkipWatch = false;
                    })
                    that.watchData();
                    if (that.form.activityType == 2) {
                        that.$nextTick(() => {
                            $('#OpenBudget').bootstrapSwitch({
                                state: that.form.openBudget,
                                onSwitchChange: function (event, state) {
                                    // 更新 Vue 数据
                                    that.form.openBudget = state;
                                },
                            });
                            $('#OpenBudget').bootstrapSwitch('state', that.form.openBudget);
                            $('#OpenBudget').bootstrapSwitch('disabled', true);
                        });

                    }

                },
                error: function (res) {

                }
            });
        },
        checkAmount(value, type) {
            if (type == 1) {
                // 订单打折
                let newValue = (value + "").replace(/^(\-)*(\d+)\.(\d).*$/, '$1$2.$3'); //限制一位小数
                if (parseFloat(newValue) > 9.9) {
                    value = 9.9;
                }
                else {
                    value = newValue;
                }
            } else {
                //其它
                value = (value + "").replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //限制两位小数
            }
            return value;
        },
        getSamePeriod() {
            var data = {
                activityId: this.form.id,
                beginTime: $("#BeginTime").val(),
                endTime: $("#EndTime").val(),
                activityType: this.form.activityType
            }
            return new Promise((resolver, reject) => {
                $.ajax({
                    type: "POST",
                    data: data,
                    url: "/MemberActivity/GetSamePeriod?mallId=" + this.mallId,
                    success: function (res) {
                        if (res.Code == 1) {
                            if (res.Data != null && !!res.Data.ShopIDList) {
                                selected_shopIds = res.Data.ShopIDList
                                selected_shopIdForProduct = JSON.parse(JSON.stringify(res.Data.ShopIDList))
                            }
                            if (res.Data != null && !!res.Data.ProductList) {
                                for (var i = 0; i < res.Data.ProductList.length; i++) {
                                    selected_shopIds.push(res.Data.ProductList[i].ShopID);
                                    selected_skuIds.push(res.Data.ProductList[i].SkuID);
                                }
                            }
                            resolver()
                        } else {
                            App.showTips("获取失败：" + res.Message, 1500)
                        }
                        resolver(res)
                    },
                    error: function (res) {

                    }
                });

            });



        },
        changeLimit(i) {
            if (!this.medals[i].promotionLimit) {
                this.medals[i].promotionLimit = 0;
            }
            if (parseFloat(this.medals[i].money) > parseFloat(this.medals[i].promotionLimit) && this.medals[i].promotionType + "" == "1") {
                this.medals[i].promotionLimit = this.medals[i].money;
            }

            if (this.medals[i].promotionType + "" == "1" && (!this.medals[i].conditionPrice || parseFloat(this.medals[i].conditionPrice) == 0)) {
                this.medals[i].promotionLimit = this.medals[i].money;
            }
        },
        getMallCard() {
            var that = this;
            this.cardSel = [];
            this.vipCardSel = [];
            $.ajax({
                type: "POST",
                data: {},
                url: "/MemberActivity/GetCardLevel?mallId=" + this.mallId,
                success: function (res) {
                    if (res.Code != 1 || !res.Data) {
                        App.showTips("获取卡级失败");
                        return;
                    }
                    that.cardList = res.Data.MallCardLevelList;
                    that.vipCard = [];
                    $("#select_card_level").modal("show");

                },
                error: function (res) {

                }
            });
        },
        selectCardLevelOk() {
            if (this.cardSel.length == 0 && this.vipCardSel.length == 0) {
                App.showTips("请选择卡级", 1000)
                return;
            }
            var index = this.cardLevelList.length;

            // 判重
            for (var i = 0; i < index; i++) {
                var conditions = this.cardLevelList[i].conditionList;
                var isEqual = false;

                for (var j = 0; j < conditions.length; j++) {
                    if (this.cardSel.indexOf(conditions[j].id) > -1 && !conditions[j].isPro) {
                        isEqual = true;
                        break;
                    }
                    if (this.vipCardSel.indexOf(conditions[j].id) > -1 && conditions[j].isPro) {
                        isEqual = true;
                        break;
                    }
                }
                if (isEqual) {
                    App.showTips("选择的卡级已存在，请重新选择");
                    return;
                }
            }
            this.cardLevelList[index] = [];
            var list = []

            for (var i = 0; i < this.cardSel.length; i++) {
                for (var j = 0; j < this.cardList.length; j++) {
                    if (this.cardSel[i] == this.cardList[j].ID) {
                        list.push({ id: this.cardList[j].ID, name: this.cardList[j].Title, isPro: false, title: "" });
                        break;
                    }
                }
            }
            for (var i = 0; i < this.vipCardSel.length; i++) {
                for (var j = 0; j < this.vipCard.CardLevelList.length; j++) {
                    if (this.vipCardSel[i] == this.vipCard.CardLevelList[j].ID) {
                        list.push({ id: this.vipCard.CardLevelList[j].ID, name: this.vipCard.CardLevelList[j].CardLevelName, isPro: true, title: this.vipCard.Name });
                        break;
                    }
                }
            }
            _ruleList = [];
            _ruleList.push({ conditionPrice: "", promotionType: 1, money: "", discount: "", promotionLimit: "", promotion: "0" })
            _cardLevelList = { conditionList: list, ruleList: _ruleList }
            this.$set(this.cardLevelList, index, _cardLevelList);
            $("#select_card_level").modal("hide");
        },
        delCardLevel(index) {
            this.cardLevelList.splice(index, 1);
        },
        delCardLevelRule(index, itIndex) {
            if (itIndex == 0) {
                return;
            }
            this.cardLevelList[index].ruleList.splice(itIndex, 1);
        },
        addCardLevelRule(index) {
            //最多只能添加5个
            if (index > 4) {
                return;
            }
            this.cardLevelList[index]
                .ruleList
                .push({ conditionPrice: "", promotionType: 1, money: "", discount: "", promotionLimit: "", promotion: "0" });
        },

    }
})


window.confirmOk = app.selectProductOk;