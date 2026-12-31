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
            activityType: 1,
            name: "",
            beginTime: "",
            endTime: "",
            joinType: 1,
            ruleType: ["1"],
            joinItems: [],
            rules: []
        },
        joinItems: [],
        mallId: 0,
        medalList: [],//商场勋章集合
        medalSel: [],
        medals: [],
        pageHtml: "",
        isEdit: true,
        isEditChange: false
    },
    watch: {
        "form.ruleType": function (oldVal, newVal) {
            //setTimeout(function () {
            //    $.uniform.update($(':checkbox[name="ruleType"]'));
            //}, 1000)
            //if (this.form.ruleType.length == 0) {
            //    App.showTips("活动规则必选", 500)
            //    this.form.ruleType = ["1"];
            //    setTimeout(function () {
            //        $(':checkbox[name="ruleType"][value="1"]').click();
            //    }, 1000)
            //}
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

        },
        "form.joinType": function (newVal, oldVal) {
            if (!this.isEditChange) {
                this.form.joinItems = [];
                this.joinItems = [];
            } else {
                this.isEditChange = false;

            }

        },
        "medals": {
            handler(val,oldVal) {
                for (var i = 0; i < this.medals.length; i++) {
                    if (this.medals[i].promotionType + "" == "2") {
                        this.medals[i].money = "";
                    } else {
                        this.medals[i].discount = "";
                    }
                    
                }
            },

            deep: true
        }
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
            this.isEditChange = true;

            this.getInfo();
        }
        this.isEdit = isEdit;

    },
    methods: {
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
            if (this.form.ruleType.length == 0) {
                App.showTips("请选择活动规则");
                return;
            }
            if (this.form.ruleType.length > 1) {
                this.form.ruleType = 3;
            } else {
                this.form.ruleType = this.form.ruleType[0];
            }
            if (!this.form.rules) {
                App.showTips("请添加参与规则");
                return;
            }
            var that = this;
            $.ajax({
                type: "POST",
                data: this.form,
                url: "/MemberActivity/SaveMedal?mallId=" + this.mallId,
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
                        App.showTips("获取商场勋章失败");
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
            let data = new Date(parseInt(time.replace(/.*Date\([^\d]*(\d+)[^\d]*\).*/, '$1')))
            if (data == null) {
                return null
            }
            let dt = new Date(data)
            let yyyy = dt.getFullYear()
            let MM = (dt.getMonth() + 1).toString().padStart(2, '0')
            let dd = dt.getDate().toString().padStart(2, '0')
            let HH = dt.getHours().toString().padStart(2, '0')
            let mm = dt.getMinutes().toString().padStart(2, '0')
            let ss = dt.getSeconds().toString().padStart(2, '0')
            let timeStr = format.replace("yyyy", yyyy).replace("MM", MM).replace("dd", dd)
                .replace("HH", HH).replace("mm", mm).replace("ss", ss)
            return timeStr
        },
        getInfo() {
            var that = this;
            $.ajax({
                type: "POST",
                data: { ActivityId: this.form.id },
                url: "/MemberActivity/GetMedal?mallId=" + this.mallId,
                success: function (res) {
                    if (res.Code != 1 || !res.Data) {
                        App.showTips("获取活动失败");
                        return;
                    }
                    that.form.name = res.Data.Name;
                    that.form.activityType = res.Data.ActivityType;
                    that.form.joinType = res.Data.JoinType + "";

                    that.$nextTick(() => {
                        $.uniform.update($(':radio[name="joinType"]'));
                    })
                    $("#BeginTime").val(that.formatTime(res.Data.BeginTime));
                    $("#EndTime").val(that.formatTime(res.Data.EndTime));
                    if (res.Data.RuleType == 3) {
                        that.form.ruleType = ["1", "2"];
                    } else {
                        that.form.ruleType = [res.Data.RuleType + ""];
                    }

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
                    that.form.rules = [];
                    for (var i = 0; i < res.Data.RuleDtos.length; i++) {
                        var it = res.Data.RuleDtos[i];
                        var list = [];
                        for (var j = 0; j < it.ConditionList.length; j++) {
                            list.push(
                                { id: it.ConditionList[j].Id, name: it.ConditionList[j].Name })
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
                       
                    }
                    /*that.$set(this.medals, that.medals)*/
                    that.$nextTick(() => {
                        $.uniform.update($(':checkbox[name="ruleType"]'));
                    })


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
                endTime: $("#EndTime").val()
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
        }
   
    }
})


window.confirmOk = app.selectProductOk;