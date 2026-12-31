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
            MallID: 0,
            OrganizerName: "",
            Mobile: "",
            OrganizerType: 0,
            ConfigStatus: 0,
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
            TaID: 0
        },
        detail: {
            info: {},
            list: [],
        },
        handling: false,
    },
    mounted() {
        this.formData.MallID = mallId;
        this.formData.ID = tacID;
        this.handle();
        this.getList(1);
    },
    methods: {
        //获取活动配置列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/TastingActivity/GetTastingActConfigList?mallID=" + this.formData.MallID, this.formData, function (res) {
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
        //获取酒局配置信息
        getTastingActConfig(tacID) {
            $("#showConfig_Modal").modal("show");
            var that = this;
            var data = {
                MalID: mallId,
                TacID: tacID
            }

            var pageContent = $('#form2');
            App.blockUI(pageContent, false);

            $.post("/TastingActivity/GetTastingActConfig?mallID=" + mallId, data, function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    if (res.Data) {
                        that.$refs.tastingactconfigRef.formConfigData = res.Data;
                        $("input[name='IsUniqueCode'][value='" + that.$refs.tastingactconfigRef.formConfigData.IsUniqueCode + "']").click();
                        $.uniform.update($(':radio[name="IsUniqueCode"]'));
                        that.$refs.tastingactconfigRef.formConfigData.TacID = tacID;

                        //编辑禁止变更活动主体
                        that.$refs.tastingactconfigRef.formDisable.OrganizerTypeDisabled = true;
                        that.$refs.tastingactconfigRef.formDisable.UniqueCodeDisabled = true;

                        that.$forceUpdate();
                    }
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
                url: "/TastingActivity/ExportConfigExcel",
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
        addTastingActConfig() {
            this.$refs.tastingactconfigRef.addTastingActConfig(null);
        },
        //上下线
        onOffLine(item) {
            var data = {
                MalID: mallId,
                TacID: item.ID,
                OnlineState: item.OnlineState == 1 ? 2 : 1
            }
            var that = this;
            App.showConfirm({
                msg: "确认要" + this.formatLineDesc(item) + "么？", yesBtnShow: true, yesBtnCallback: function () {
                    $.post("/TastingActivity/OnOffLine?mallID=" + mallId, data, function (res) {
                        $('#modal_tip').modal('hide');
                        if (res.Code == 1) {
                            that.getList(that.productTable.pageIndex);
                        } else {
                            App.showTips("操作失败：" + res.Message, 3000);
                        }
                    });
                }, cancelBtnShow: true
            });
        },
        //申请记录列表
        applyActList() {
            var url = "/WineTasteActivity/Index?mallId=" + mallId;
            window.open(url);
        },
        //用户参与记录列表 / 查看参与记录
        actRecordList(item) {
            var url = "ActivityIndex?mallId=" + mallId;
            if (item) {
                url = url + "&tacID=" + item.ID;
            }
            window.open(url);
        },
        //复制链接
        copyUrl(item) {
            var url = SDP_TastingAct_MiniAppUrl_Tamp.replace("[mallid]", mallId).replace("[tacid]", item.ID);
            $(".copyBtn").attr("data-clipboard-text", url);
            var clipboard = new Clipboard('.copyBtn');
            clipboard.on('success', function (e) {
                App.showTips("复制成功");
            });
        },
        //导出台卡素材
        exportImg(item) {
            var data = {
                MalID: mallId,
                TacID: item.ID
            }
            var pageContent = $("#divList");
            App.blockUI(pageContent, false);

            $.post("/TastingActivity/ExportTableCard?mallID=" + mallId, data, function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    window.open("DownLoadFile?mallID=" + mallId + "&url=" + res.Data);
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
            });
        },
        formatLineDesc(item) {
            var lineDesc = item.OnlineState == 1 ? "下线" : "上线";
            return lineDesc;
        },
        //记载初始化处理
        handle() {

        }
    }
})