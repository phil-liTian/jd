var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            shopId: 0,
            name: "",
            desc: "",
            status: "",
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        saveForm: {
            id: 0,
            mallId: 0,
            shopId: 0,
            name: "",
            sort: 0,
            desc: "",
        }
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.shopId = shopId;
        this.getList(1);
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/Category/GetList", this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
        add() {
            this.saveForm.id = 0;
            this.saveForm.name = "";
            this.saveForm.desc = "";
            this.saveForm.sort =0;
            $("#addCagegory_modal").modal("show");
        },
        edit(obj) {
            this.saveForm.id = obj.ID;
            this.saveForm.name = obj.Name;
            this.saveForm.desc = obj.Desc;
            this.saveForm.sort = obj.Sort;
            $("#addCagegory_modal").modal("show");
        },
        save() {
            this.saveForm.mallId = this.formData.mallId;
            this.saveForm.shopId = this.formData.shopId;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var that = this;
            $.post("/Category/SaveData", this.saveForm, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 2000);
                    $("#addCagegory_modal").modal("hide");
                    that.getList(1);
                } else {
                    App.showTips("操作失败：" + res.Message, 2000);
                }
                App.unblockUI(pageContent);
            })

        },
        online(id) {
            var that = this;
            App.showConfirm({
                msg: "确认启用么？", yesBtnShow: true, yesBtnCallback: function () {
                    that.upd("/Category/Online", id);
                }, cancelBtnShow: true
            })
        },
        offline(id) {
            var that = this;
            App.showConfirm({
                msg: "确认禁用么？", yesBtnShow: true, yesBtnCallback: function () {
                    that.upd("/Category/Offline", id);
                }, cancelBtnShow: true
            })
        },
        upd(url, id) {
            var that = this;
            $.post(url , { id: id, mallID: this.formData.mallId, shopId: this.formData.shopId }, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 2000);
                    that.getList(1);
                } else {
                    App.showTips("操作失败：" + res.Message, 2000);
                }
            })
        },
        timeFormate(val) {
            return formatSpecTime(val)
        }
    }
})