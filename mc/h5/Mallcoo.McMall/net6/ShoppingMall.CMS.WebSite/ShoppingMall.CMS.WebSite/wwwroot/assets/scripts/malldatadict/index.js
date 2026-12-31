var vm = new Vue({
    el: '#app',
    components: {
        pager: {
            data() {
                return {
                    pageIndex: 1,
                    pageSize: 10,
                    pageCount: 0,
                    total: 0,
                    lastIndex: 0,
                    firstIndex: 0,
                }
            },
            template: "#pager",
            props: ['pindex', 'psize', 'ptotal'],
            created() {
                this.calculate();
            },
            watch: {
                "ptotal": {
                    deep: true, //深度监听设置为 true
                    handler: function (newV, oldV) {
                        this.calculate();
                    }
                },
                'pindex': function (oldVal, newVal) {
                    if (oldVal != newVal) {
                        this.calculate();
                    }
                }


            },
            methods: {
                getPageList(index) {
                    this.pageIndex = index;
                    this.pageCount = 1;
                    this.$parent.getList(index)
                },
                calculate() {
                    this.pageIndex = this.pindex;
                    this.pageSize = this.psize;
                    this.total = this.ptotal;
                    this.pageCount = parseInt(this.ptotal / this.pageSize);
                    if (this.pageCount == 0) {
                        this.pageCount = 1;
                    }
                    if (this.pageCount * this.pageSize < this.ptotal) this.pageCount++;
                    if (this.pageIndex < 1) { this.pageIndex = 1; }
                    else if (this.pageIndex > this.pageCount) { this.pageIndex = this.pageCount; }
                    this.firstIndex = this.pageIndex - 5;
                    this.lastIndex = this.pageIndex + 5;
                    if (this.firstIndex < 1) { this.firstIndex = 1; }
                    if (this.pageIndex < 7) { this.lastIndex = 10; }
                    if (this.lastIndex > this.pageCount) { this.lastIndex = this.pageCount; }
                }
            }
        }
    },
    data: {
        formData: {
            mallId: 0,
            dictType: "1",
            pageIndex: 1,
            pageSize: 10,
        },
        table: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        saveFrom: {
            id: 0,
            mallId: 0,
            dictType: "1",
            content: "",
        },
        handling: false,

    },
    mounted() {
        this.formData.mallId = mallId;
        this.saveFrom.mallId = mallId;
        this.getList(1);
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.table.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.table.pageSize;
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/MallDataDict/GetPageList?mallID=" + this.formData.mallId,
                success: function (res) {
                    if (res.Code == 1) {
                        that.table.list = res.Data;
                        that.table.total = res.Count;
                    } else {
                        App.showTips("获取失败：" + res.Message, 1000);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                }
            });

        },
        show_modal(obj = null) {
            if (obj != null) {
                this.saveFrom.content = obj.Content;
                this.saveFrom.id = obj.ID;
            } else {
                this.saveFrom.content = "";
                this.saveFrom.id = 0;
            }
            $("#form_modal").modal("show");
        },
        saveConfig() {
            var that = this;
            if (this.handling) {
                return;
            }
            this.handling = true;

            $.post("/MallDataDict/SaveData", this.saveFrom, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功");
                    $("#form_modal").modal("hide");
                    that.getList(1);
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
                that.handling = false;
            })
        },
        updStatus(id,status) {
            var that = this;
            if (this.handling) {
                return;
            }
            this.handling = true;
            $.post("/MallDataDict/UpdateDate", {
                mallId: this.formData.mallId,
                id: id,
                status: status
            }, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功");
                    $("#form_modal").modal("hide");
                    that.getList(that.formData.pageIndex);
                } else {
                    App.showTips("操作失败：" + res.Message, 1000);
                }
                that.handling = false;
            })
        },
        delData(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                    that.updStatus(id, -1);
                }, cancelBtnShow: true
            })
        },
        formateTime(val) {
            return formatSpecTime(val)
        },
    }
})