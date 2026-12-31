var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            productName: "",
            isOnline: "",
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        updWorkShopForm: {
            actID: 0,
            workShop: 1001,
            mallId: 0
        },
        qyWxConfigID: 0,
        qyWxAuth:false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.updWorkShopForm.mallId = mallId;
        this.getList(1);
        this.qyWxAuth = _qyWxAuth;
        this.getQyWxConfig();
    },
    methods: {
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
        upd(url, id) {
            var that = this;
            $.post(url + "?mallID=" + this.formData.mallId, { actId: id, mallID: this.formData.mallId }, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 1000);
                    that.getList(1);
                } else {
                    App.showTips("操作失败：" + res.Message, 1000);
                }
            })
        },
        online(id) {
            var that = this;
            App.showConfirm({
                msg: "确认上线么？", yesBtnShow: true, yesBtnCallback: function () {
                    that.upd("/CustomActivity/Online", id);
                }, cancelBtnShow: true
            })
        },
        offline(id) {
            var that = this;
            App.showConfirm({
                msg: "确认下线么？", yesBtnShow: true, yesBtnCallback: function () {
                    that.upd("/CustomActivity/Offline", id);
                }, cancelBtnShow: true
            })
        },
        del(id) {
            var that = this;
            App.showConfirm({
                msg: "确认删除么？", yesBtnShow: true, yesBtnCallback: function () {
                    that.upd("/CustomActivity/Del", id);
                }, cancelBtnShow: true
            })
        },
        addSelect() {
            $("#select_product").modal("show");
        },
        selectQyWx() {
            var that = this;
            initQyWxUtil(that.formData.mallId, that.qyWxConfigID, function (configId) {
                that.qyWxConfigID = configId;
                that.saveQyWxConfig(configId);
            });
        },
        saveQyWxConfig(configId) {
            var that = this;
            $.post("/MallConfig/SaveQyWxConfig", { QyWxConfigID: configId, mallID: this.formData.mallId }, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功", 1000);
                    
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
            })

        },
        getQyWxConfig() {
            var that = this;
            $.post("/MallConfig/GetQyWxConfig" + "?mallID=" + this.formData.mallId, {}, function (res) {
                that.qyWxConfigID = res.Data || 0;
            })
        },
        confimActType() {
            var type = $("input[name='ActType']:checked").val();
            type = parseInt(type);
            var url = "";
            switch (type) {
                case 1:
                    url = "/CustomActivity/Config?mallId=" + mallId;
                    break;
                case 2:
                case 3:
                case 4:
                case 5:
                    url = "/CustomActivity/ConfigSpec?mallId=" + mallId + "&type=" + type;
                    break;
                default:
                    App.showTips("请选择商品类型");
                    break;
            }

            if (url) {
                window.open(url);
            }
        },
        updWorkShopType(actId, workShop) {
            this.updWorkShopForm.actID = actId;
            this.updWorkShopForm.workShop = workShop || 1001;
            $("#select_workshop").modal("show");

            var that = this;
            this.$nextTick(() => {
                $("input[name='workShop'][value=" + that.updWorkShopForm.workShop + "]").prop("checked",true);
                $.uniform.update();
            });

        },
        confimWorkShopType() {
            var that = this;
            this.updWorkShopForm.workShop = $("input[name='workShop']:checked").val();
            $.post("/CustomActivity/UpdateActWorkShop", this.updWorkShopForm, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 1000);
                    that.getList(1);
                    $("#select_workshop").modal("hide");
                } else {
                    App.showTips("操作失败：" + res.Message, 1000);
                }
            })

        },
    }
})