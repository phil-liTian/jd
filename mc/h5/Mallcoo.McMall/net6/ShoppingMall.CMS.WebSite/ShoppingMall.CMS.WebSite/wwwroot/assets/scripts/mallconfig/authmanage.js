var handling = false;
var app = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            account: "",
            mobile: "",
            nickName: "",
            businessModule: "",
            floorID: "",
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
        cardLevelList: [],
        preCardLevelList: [],
        plusCardName: "",
        dataForm: {
            ID: 0,
            MallID: 0,
            Account: "",
            AccountUserID: 0,
            Mobile: "",
            Name: "",
            Type: "1",
            BusinessModule: [],
            FloorList: [],
            ShopIDList: [],
        },
        selectFloorForm: [],
        mallAccountList: [],
        floorList: [],
        isEdit:false,
    },
    watch: {
        "dataForm.Type": {
            handler(newval, oldval) {
                this.$nextTick(() => {
                    $(":checkbox").uniform();
                })
            },
            deep: true,
            immedicate: true
        },
    },
    mounted() {
        this.formData.mallId = mallId;
        this.dataForm.MallID = mallId;
        this.getAccountList();
        this.getFloorList();
        sel_Shop.init(mallId, []);
        this.getList(1);
        $('#Account').on('change', function (e) {
            if (!app.isEdit) {
                app.accountChange()
            }
        });
    },
    methods: {
        getAccountList() {
            var that = this;
            $.ajax({
                type: "POST",
                data: {},
                contentType: "application/json",
                dataType: "json",
                url: "/MallConfig/GetMallAccount?mallId=" + mallId,
                success: function (res) {
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    that.mallAccountList = res.Data;

                },
                error: function (res) {
                    App.showTips('获取账号列表失败!');
                }
            })
        },
        getFloorList() {
            var that = this;
            $.ajax({
                type: "POST",
                data: {},
                contentType: "application/json",
                dataType: "json",
                url: "/MallConfig/GetMallFloor?mallId=" + mallId,
                success: function (res) {
                    if (res.Code != 1) {
                        App.showTips(res.Message, 2000)
                        return;
                    }
                    that.floorList = res.Data;

                    //that.$nextTick(() => {

                    //})
                },
                error: function (res) {
                    App.showTips('获取账号列表失败!');
                }
            })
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
                url: "/MallConfig/GetAccountList",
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
            this.updateStatus(id, "/MallConfig/NormalStatusChange");

        },
        offline(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认禁用？", yesBtnShow: true, yesBtnCallback: function () {
                    that.updateStatus(id, "/MallConfig/FreezedStatusChange");
                }, cancelBtnShow: true
            })
        },
        del(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                    that.updateStatus(id, "/MallConfig/DeletedStatusChange");
                }, cancelBtnShow: true
            })

        },
        updateStatus(id, url) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            ajaxPost(url, { id, mallId }, function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    App.showTips(res.Message, 2000)
                    return;
                }
                App.showTips("操作成功", 2000)
                that.getList(that.formData.pageIndex);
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
                data: JSON.stringify(this.formData),
                url: "/MallConfig/AccountAuthExport",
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
        showAccountModal() {
            this.selectFloorForm = [];
            this.dataForm.ID = 0;
            this.dataForm.Account = "";
            this.dataForm.AccountUserID = 0;
            this.dataForm.Mobile = "";
            this.dataForm.Name = "";
            //this.dataForm.Type = 1;
            this.dataForm.BusinessModule = [];
            this.dataForm.FloorList = [];
            this.dataForm.ShopIDList = [];
            this.selectFloorForm = [];
            $("#AccountConfig").modal("show");
            $("#Account").val(0).trigger("change");
            $('#AccountConfig').on('shown.bs.modal', function () {
                $(":checkbox").uniform();
                $(":radio").uniform();
                //$('#Account').on('change', function (e) {
                //    app.accountChange()
                //});
            });
        },
        selectShopModal() {
            sel_Shop.openModal(this.dataForm.ShopIDList, app.selectShopCallBack);
        },
        selectShopCallBack(shopIdList) {
            this.dataForm.ShopIDList = shopIdList;
        },
        accountChange() {
            var accountId = $('#Account').val();
            this.dataForm.AccountUserID = accountId;
            for (var i = 0; i < this.mallAccountList.length; i++) {
                var account = this.mallAccountList[i];
                if (account.ID == accountId) {
                    this.dataForm.Mobile = account.Mobile || this.dataForm.Mobile;
                    this.dataForm.Name = account.NickName || this.dataForm.Name;
                    this.dataForm.Account = account.Name;
                    break;
                }
            }
        },
        saveConfig() {
            var that = this;
            var pageContent = $('#divList');
            for (var i = 0; i < this.mallAccountList.length; i++) {
                if (this.mallAccountList[i].ID == this.dataForm.AccountUserID) {
                    this.dataForm.account = this.mallAccountList[i].Name;
                    break;
                }
            }
            this.dataForm.FloorList = [];
            for (var i = 0; i < this.selectFloorForm.length; i++) {
                for (var j = 0; j < this.floorList.length; j++) {
                    if (this.selectFloorForm[i] == this.floorList[j].ID) {
                        this.dataForm.FloorList.push({
                            ID: this.floorList[j].ID,
                            Name: this.floorList[j].Name
                        });
                    }
                }
            }
            App.blockUI(pageContent, false);
            ajaxPost("/MallConfig/SaveAccountAuth", that.dataForm, function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    App.showTips(res.Message, 2000)
                    return;
                }
                App.showTips("保存成功", 2000);
                $("#AccountConfig").modal("hide");
                setTimeout(function () {
                    that.getList(1);
                }, 1500)
            })
        },
        edit(obj) {
            this.dataForm.ID = obj.ID;
            this.dataForm.Account = obj.Account;
            this.dataForm.AccountUserID = obj.AccountUserID;
            this.dataForm.Mobile = obj.Mobile;
            this.dataForm.Name = obj.Name;
            this.dataForm.Type = obj.Type;
            this.dataForm.BusinessModule = obj.BusinessModules || [];
            this.dataForm.FloorList = obj.FloorIDList || [];
            this.dataForm.ShopIDList = obj.ShopIDList || [];
            this.selectFloorForm = obj.FloorIDList || [];
            this.isEdit = true;
            $("#AccountConfig").modal("show");
            $("#Account").val(app.dataForm.AccountUserID).trigger("change");
            $('#AccountConfig').on('shown.bs.modal', function () {
                $(":checkbox").uniform();
                $(":radio").uniform();
                app.isEdit = false;
            });
        },

    },
})