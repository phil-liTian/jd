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
        },
        //品鉴会活动新增弹窗组件
        tastingactconfig: tastingactconfig
    },
    data: {
        formData: {
            ID: "",
            mallId: 0,
            ApplicantMobile: "",
            Sponsor: "",
            Mobile: "",
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        detail: {
            info: {},
            list: [],
        },
        handling: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.handle();
        this.getList(1);
    },
    methods: {
        //获取分页列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/WineTasteActivity/GetWineTasteActList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                App.unblockUI(pageContent);
            })
        },
        //刷新
        refresh() {
            this.getList(this.productTable.pageIndex);
        },
        //导出excel
        exportExcel() {
            if (this.handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var pageContent = $('#divList');
            this.handling = true;
            var that = this;
            $.ajax({
                type: "POST",
                timeout: 2000,
                data: this.formData,
                url: "/WineTasteActivity/ExportExcel",
                success: function (res) {

                },
                error: function (res) {
                    App.showTips("操作失败");
                },
                complete: function (xhr, ts) {
                    that.handling = false;
                    App.unblockUI(pageContent);
                    App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 60000);
                }
            });
        },
        //新增活动弹窗
        addTastingActConfig(item) {
            //弹出新建活动弹窗
            this.$refs.tastingactconfigRef.addTastingActConfig(item.ID);
            //默认经销商
            this.$refs.tastingactconfigRef.formConfigData.OrganizerType = 2;
            this.$refs.tastingactconfigRef.formConfigData.Mobile = item.Mobile;
            //禁用主办方信息
            this.$refs.tastingactconfigRef.banOrganizer();
        },
        //新增活动成功后续处理
        addConfigFollowHandle(tacID, wtaID) {
            var data = {
                MallID: mallId,
                WtaID: wtaID,
                TacID: tacID
            }
            $.post("/WineTasteActivity/SaveAddConfigSuccess", data, function (res) { })
        },
        //查看活动
        viewTastingAct(item) {
            var url = "/TastingActivity/Index?mallId=" + mallId + "&id=" + item.TacID;
            window.open(url);
        },
        //记载初始化处理
        handle() {

        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        }
    }
})