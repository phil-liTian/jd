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
            ActMobile: "",
            ActUserID: "",
            ActStatus: 0,
            ActNo: "",
            ComposedTimeStart: "",
            ComposedTimeEnd: "",
            pageIndex: 1,
            pageSize: 10,
        },
        formConfigData: {
            StoreCount: 0,
            StoreOverCount: 0,
            RoundNo: "",
            UserLimitCount: 2,
            ActStartTime: "",
            ActEndTime: ""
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
            $.post("/WineActivity/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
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
            $.post("/WineActivity/GetWinePartListByWa?mallID=" + mallId, { MallID: mallId, WaID: item.ID }, function (res) {
                if (res.Code == 1) {
                    that.detail.list = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //获取酒局配置信息
        getWineActConfig() {
            $("#showConfig_Modal").modal("show");
            var that = this;
            $.post("/WineActivity/GetWineActConfig?mallID=" + mallId, { MallID: mallId }, function (res) {
                if (res.Code == 1) {
                    if (res.Data) {
                        that.formConfigData = res.Data;
                        if (vm.formConfigData.ActStartTime.indexOf("0001") >= 0) {
                            vm.formConfigData.ActStartTime = "";
                        }
                        if (vm.formConfigData.ActEndTime.indexOf("0001") >= 0) {
                            vm.formConfigData.ActEndTime = "";
                        }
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
                url: "/WineActivity/ExportExcel",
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
        //保存酒局配置信息
        saveWineActConfig() {
            if (this.formConfigData.StoreCount < 0) {
                App.showTips("活动投放库存不能小于0", 3000);
                return;
            }
            if (this.formConfigData.UserLimitCount <= 0) {
                App.showTips("组局人参与次数限制不能小于等于0", 3000);
                return;
            }
            if (!this.formConfigData.RoundNo || this.formConfigData.RoundNo == "") {
                App.showTips("活动批次号不能为空", 3000);
                return;
            }
            if (!this.formConfigData.ActStartTime || this.formConfigData.ActStartTime == "" || !this.formConfigData.ActEndTime || this.formConfigData.ActEndTime == "") {
                App.showTips("单次活动有效期不能为空", 3000);
                return;
            }

            var pageContent = $('#btn_showConfig_ok');
            App.blockUI(pageContent, false);

            var that = this;
            $.post("/WineActivity/SaveWineActConfig?mallID=" + mallId, this.formConfigData, function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    that.formConfigData.StoreOverCount = res.Data.StoreOverCount;
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
                $("#showConfig_Modal").modal("hide");
            })
        },
        //重置库存
        resetStore() {
            var that = this;
            App.showConfirm({
                msg: "确认要重置库存么？", yesBtnShow: true, yesBtnCallback: function () {
                    $.post("/WineActivity/ResetWineActStore?mallID=" + mallId, this.formConfigData, function (res) {
                        $('#modal_tip').modal('hide');
                        if (res.Code == 1) {
                            that.formConfigData.StoreCount = res.Data.StoreCount;
                            that.formConfigData.StoreOverCount = res.Data.StoreOverCount;
                        } else {
                            App.showTips("操作失败：" + res.Message, 3000);
                        }
                    });
                }, cancelBtnShow: true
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



            //酒局配置-活动开始时间
            laydate.render({
                elem: '#ActStartTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.ActStartTime = value;
                }
            });
            //酒局配置-活动结束时间
            laydate.render({
                elem: '#ActEndTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.ActEndTime = value;
                }
            });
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
            let dt = new Date(parseInt(time.replace(/.*Date\([^\d]*(\d+)[^\d]*\).*/, '$1')))
            if (dt == null) {
                return null
            }
            return this.formateDate(dt, format);
        },
        formateDate(dt, format = "yyyy-MM-dd HH:mm:ss") {
            let yyyy = dt.getFullYear()
            let MM = (dt.getMonth() + 1).toString().padStart(2, '0')
            let dd = dt.getDate().toString().padStart(2, '0')
            let HH = dt.getHours().toString().padStart(2, '0')
            let mm = dt.getMinutes().toString().padStart(2, '0')
            let ss = dt.getSeconds().toString().padStart(2, '0')
            let timeStr = format.replace("yyyy", yyyy).replace("MM", MM).replace("dd", dd)
                .replace("HH", HH).replace("mm", mm).replace("ss", ss)
            return timeStr
        }
    }
})