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
            TacID: "",
            mallId: 0,
            ActMobile: "",
            ActUserID: "",
            ActStatus: 0,
            ComposedTimeStart: "",
            ComposedTimeEnd: "",
            OrganizerName: "",
            OrganizerMobile: "",
            OrganizerType: 0,
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        form: {
            mallID: 0,
            WaID: 0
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
        //获取酒局列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/TastingActivity/GetTastingActList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                App.unblockUI(pageContent);
            })
        },
        //获取参与人明细列表
        getDatail(item) {
            this.detail.info = item;
            $("#shardDetail_modal").modal("show");
            var that = this;
            $.post("/TastingActivity/GetTastingPartListByTa?mallID=" + mallId, { MallID: mallId, TaID: item.ID }, function (res) {
                if (res.Code == 1) {
                    that.detail.list = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //导出酒局记录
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
                url: "/TastingActivity/ExportTastingActListExcel",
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
        //记载初始化处理
        handle() {
            //查询条件-组局完成时间-开始时间
            $('#ComposedTimeStart').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0
            }).on("hide", function (ev) {
                vm.formData.ComposedTimeStart = $("#ComposedTimeStart").val();
            });
            //查询条件-组局完成时间-结束时间
            $('#ComposedTimeEnd').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0
            }).on("hide", function (ev) {
                vm.formData.ComposedTimeEnd = $("#ComposedTimeEnd").val();
            });

            if (tacID && tacID != "") {
                this.formData.TacID = tacID;
            }
        },
        clearComposedTimeStart() {
            $("#ComposedTimeStart").val("");
            vm.formData.ComposedTimeStart = "";
        },
        clearComposedTimeEnd() {
            $("#ComposedTimeEnd").val("");
            vm.formData.ComposedTimeEnd = "";
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        }
    }
})