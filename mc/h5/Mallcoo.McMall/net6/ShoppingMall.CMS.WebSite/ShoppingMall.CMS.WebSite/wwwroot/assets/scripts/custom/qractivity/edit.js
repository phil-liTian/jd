var vm = new Vue({
    el: '#app',
    data: {
        form: {
            id: 0,
            mallId: 0,
            name: "",
            startTime: "",
            endTime: "",
            batchNum: "",
            desc: "",
            couponName: "",
            couponCode: "",
            couponId: 0,
            stockCount: 0,
            couponType: 0,
            couponTypeDesc: "",
        },
        handling: false,
        selectCoupons: [],
        isDetail: false
    },
    mounted() {
        this.form.mallId = mallId;
        this.form.id = id;
        this.isDetail = isDetail == "True";
        $('#StartTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii:00',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0,
        });

        $('#EndTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii:59',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $('#desc').xheditor({
            tools: 'skin1',
            loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!https://mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        if (id > 0) {
            this.getInfo(id);
        }
    },
    methods: {
        getCouponView() {
            $("#divCouponIframe").attr("src", "/ShopProduct/SelectCouponIframe?mallID=" + mallId + "&type=1,2&platformsToShow=1");
            $('#CouponModal').modal('show');
        },
        getCouponInfo() {
            var item = $("#divCouponIframe")[0].contentWindow.confirmOn();
            this.selectCoupons = [
                {
                    type: item.Type,
                    typeName: item.TypeName,
                    ruleNo: item.RuleNo,
                    name: item.Name,
                    stock: item.StoreOverCount,
                    yxq: item.YXQ,
                    stockCount: 0,
                    stockOverCount: 0,
                }
            ]
            this.form.couponName = item.Name;
            this.form.couponCode = item.RuleNo;
            this.form.couponId = item.ID;
            this.form.couponType = item.Type;
            this.form.stockCount = 0;
            this.form.couponTypeDesc = item.TypeName;

            $('#CouponModal').modal('hide');
        },
        save() {
            var that = this;
            if (!this.selectCoupons || this.selectCoupons.length==0 || this.selectCoupons[0].length == 0) {
                App.showTips("请选择券");
                return;
            }
            if (!this.form.name) {
                App.showTips("请输入规则名称");
                return;
            }
            if (!this.form.batchNum) {
                App.showTips("请输入批次号");
                return;
            }

            this.form.desc = $("#desc").val();
            this.form.startTime = $("#StartTime").val();
            this.form.endTime = $("#EndTime").val();
            if (!this.form.startTime || !this.form.endTime) {
                App.showTips("请选择券投放有效期");
                return;
            }
            if (this.selectCoupons[0].stockCount > this.selectCoupons[0].stock) {
                App.showTips("不能超过券的总库存");
                return;
            }
            this.form.stockCount = this.selectCoupons[0].stockCount;
            $.post("/QRCode/Save?mallID=" + this.form.mallId, this.form, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    window.location.reload();
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
            })
        },
        getInfo(id) {
            var that = this;
            $.post("/QRCode/Get?mallID=" + that.form.mallId + "&actID=" + id, null, function (res) {
                if (res.Code == 1) {
                    that.form.id = res.Data.ID;
                    that.form.name = res.Data.Name;
                    that.form.startTime = res.Data.StartTime;
                    that.form.endTime = res.Data.EndTime;
                    that.form.batchNum = res.Data.BatchNum;
                    that.form.desc = res.Data.Desc;
                    that.form.couponName = res.Data.CouponName;
                    that.form.couponCode = res.Data.CouponCode;
                    that.form.couponId = res.Data.CouponID;
                    that.form.stockCount = res.Data.StockCount;
                    that.form.couponTypeDesc = res.Data.CouponTypeDesc;
                    that.form.couponType = res.Data.CouponType;
                    $('#StartTime').val(that.form.startTime);
                    $('#EndTime').val(that.form.endTime);
                    that.selectCoupons = [
                        {
                            type: that.form.couponType,
                            typeName: that.form.couponTypeDesc,
                            ruleNo: that.form.couponCode,
                            name: that.form.couponName,
                            stock: res.Data.Stock,
                            yxq: res.Data.CouponYXQ,
                            stockCount: res.Data.StockCount,
                            stockOverCount: res.Data.StockOverCount
                        }
                    ]

                    that.$nextTick(() => {
                        $('#desc').val(res.Data.Desc)
                    });
                } else {
                    App.showTips("获取活动失败：" + res.Message, 1000);
                }
            })
        }


    }
})
