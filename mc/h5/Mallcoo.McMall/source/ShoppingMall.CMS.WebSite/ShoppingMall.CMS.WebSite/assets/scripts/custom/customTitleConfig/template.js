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
            titleId:0,
            name: "",
            labelType: 0,
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        titleAuth: false,
        titleOperateAuth: false,
        titleDetailAuth: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.titleId = titleId;
        this.titleAuth = _titleAuth;
        this.titleOperateAuth = _titleOperateAuth;
        this.titleDetailAuth = _titleDetailAuth;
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
            $.post("/CustomTitleConfig/GetTempleList", this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            });
        },
   
        del(id) {
            var that = this;
            var pageContent = $('#divList');
          
            App.showConfirm({
                msg: "确认删除么？", yesBtnShow: true, yesBtnCallback: function () {
                    App.blockUI(pageContent, false);
                    $.post("/CustomTitleConfig/TemplateDel", { mallID: that.formData.mallId, tempID: id }, function (res) {
                        if (res.Code == 1) {
                            that.getList(that.productTable.pageIndex);
                            App.showTips("删除成功")
                        } else {
                            App.showTips(res.Message, 9999999);
                        }
                        App.unblockUI(pageContent);
                    });
                }, cancelBtnShow: true
            })
        },
        online(id) {
            var that = this;
            var pageContent = $('#divList');
            App.showConfirm({
                msg: "确认上架么？", yesBtnShow: true, yesBtnCallback: function () {
                    App.blockUI(pageContent, false);
                    $.post("/CustomTitleConfig/TemplateOnline", { mallID: that.formData.mallId, tempID: id }, function (res) {
                        if (res.Code == 1) {
                            that.getList(that.productTable.pageIndex);
                            App.showTips("上架成功")
                        } else {
                            App.showTips(res.Message, 9999999);
                        }
                        App.unblockUI(pageContent);
                    });
                }, cancelBtnShow: true
            })
        },
        offline(id) {
            var that = this;
            var pageContent = $('#divList');
           
            App.showConfirm({
                msg: "确认下架么？", yesBtnShow: true, yesBtnCallback: function () {
                    App.blockUI(pageContent, false);
                    $.post("/CustomTitleConfig/TemplateOffline", { mallID: that.formData.mallId, tempID: id }, function (res) {
                        if (res.Code == 1) {
                            that.getList(that.productTable.pageIndex);
                            App.showTips("下架成功")
                        } else {
                            App.showTips(res.Message, 9999999);
                        }
                        App.unblockUI(pageContent);
                    });
                }, cancelBtnShow: true
            })
        },
        getImg(val,w=80,h=80) {
            return GoodPhoto.getPhotoSrcByVal(val, w, h);
        },
        timeFormate(val) {
            return formatSpecTime(val)
        }
    }
})