var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            Mobile: "",
            UID: "",
            Status: 0,
            Batch: "",
            StartTime: "",
            EndTime: "",
            pageIndex: 1,
            pageSize: 10,
        },
        formConfigData: {
            MallID: 0,
            Qty: 0,
            RemainQty: 0,
            Batch: "",
            ShareQty: 2,
            StartTime: "",
            EndTime: ""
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
        this.formConfigData.MallID = mallId;
        this.handle();
        this.getList(1);
    },
    methods: {
        //获取列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/StaffLaXinActivity/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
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
            $.post("/StaffLaXinActivity/GetItemList?mallID=" + mallId, { MallID: mallId, ActID: item.ID }, function (res) {
                if (res.Code == 1) {
                    that.detail.list = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //获取配置信息
        getActConfig() {
            $("#showConfig_Modal").modal("show");
            var that = this;
            $.get("/StaffLaXinActivity/GetConfig?mallID=" + mallId, {}, function (res) {
                if (res.Code == 1) {
                    if (res.Data) {
                        that.formConfigData = res.Data;
                        if (vm.formConfigData.Qty == 0) {
                            vm.formConfigData.StartTime = "";
                        } else {
                            vm.formConfigData.StartTime = that.formatTime(vm.formConfigData.StartTime)
                        }
                        if (vm.formConfigData.Qty == 0) {
                            vm.formConfigData.EndTime = "";
                        } else {
                            vm.formConfigData.EndTime = that.formatTime(vm.formConfigData.EndTime)

                        }
                    }
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //导出记录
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
                url: "/StaffLaXinActivity/ExportExcel",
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
        //保存配置信息
        saveActConfig() {
            var pageContent = $('#btn_showConfig_ok');
            App.blockUI(pageContent, false);
            var that = this;
            $.post("/StaffLaXinActivity/SaveConfig?mallID=" + mallId, this.formConfigData, function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    App.showTips("操作成功", 3000);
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
                    $.post("/StaffLaXinActivity/ResetActStore?mallID=" + mallId, { mallId }, function (res) {
                        $('#modal_tip').modal('hide');
                        if (res.Code == 1) {
                            that.formConfigData.Qty = res.Data.Qty;
                            that.formConfigData.RemainQty = res.Data.RemainQty;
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
                vm.formData.StartTime = $("#ComposedTimeStart").val();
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
                vm.formData.EndTime = $("#ComposedTimeEnd").val();
            });
            //配置-活动开始时间
            laydate.render({
                elem: '#ActStartTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.StartTime = value;
                }
            });
            //配置-活动结束时间
            laydate.render({
                elem: '#ActEndTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.EndTime = value;
                }
            });
        },
        clearComposedTimeStart() {
            $("#ComposedTimeStart").val("");
            vm.formData.StartTime = "";
        },
        clearComposedTimeEnd() {
            $("#ComposedTimeEnd").val("");
            vm.formData.EndTime = "";
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatSpecTime(time, format);
        }
    }
})