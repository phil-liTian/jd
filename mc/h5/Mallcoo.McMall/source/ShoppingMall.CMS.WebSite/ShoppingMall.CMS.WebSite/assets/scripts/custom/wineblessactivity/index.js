const defaultFormConfigData = {
    RoundNo: "",
    UserLimitCount: "",
    ActStartTime: "",
    ActEndTime: ""
};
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
            props: ['pindex', 'psize', 'ptotal', 'listtype'],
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
                    if (this.listtype == 1) {
                        this.$parent.getSendDetailList(index)
                    }
                    else if (this.listtype == 2) {
                        this.$parent.getAcceptDetailList(index)
                    }
                    else {
                        this.$parent.getList(index)
                    }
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
            Mobile: "",
            NickName: "",
            UserType: 0,
            FirstTimeStart: "",
            FirstTimeEnd: "",
            pageIndex: 1,
            pageSize: 10,
        },
        actConfigList: [],
        formConfigType: 0, //0：新增，1：编辑
        formConfigData: { ...defaultFormConfigData },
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
        sendFormData: {
            pageIndex: 1,
            pageSize: 15,
        },
        sendTable: {
            mallId: 0,
            pageIndex: 1,
            pageSize: 15,
            total: 0,
            list: [],
        },
        acceptFormData: {
            pageIndex: 1,
            pageSize: 15,
        },
        acceptTable: {
            mallId: 0,
            pageIndex: 1,
            pageSize: 15,
            total: 0,
            list: [],
        },
        detailCoupon: {
            sendCount: 0,
            acceptCount: 0
        }
    },
    mounted() {
        this.formData.mallId = mallId;
        this.sendFormData.mallId = mallId;
        this.acceptFormData.mallId = mallId;
        this.handle();
        this.getList(1);
    },
    methods: {
        //获取祝福列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/WineBlessActivity/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                App.unblockUI(pageContent);
            })
        },
        //获取祝福详情
        getDatail(item) {
            let index = 0;
            $("#shardDetail_modal").modal("show");

            this.sendFormData.pageIndex = index;
            this.sendFormData.pageSize = this.sendTable.pageSize;
            this.sendFormData.RoundNo = item.ActConfigRoundNo;
            this.sendFormData.UID = item.UID;
            this.sendFormData.Type = 1;
            this.getSendDetailList(index);

            //祝福收下列表
            this.acceptFormData.pageIndex = index;
            this.acceptFormData.pageSize = this.acceptTable.pageSize;
            this.acceptFormData.RoundNo = item.ActConfigRoundNo;
            this.acceptFormData.UID = item.UID;
            this.acceptFormData.Type = 2;
            this.getAcceptDetailList(index);

            this.getWineBlessCouponDetail(this.sendFormData.mallId, item.ActConfigRoundNo, item.UID);
        },

        //祝福详情 - 发出祝福列表
        getSendDetailList(index) {
            var that = this;
            this.sendFormData.pageIndex = index;
            this.sendTable.pageIndex = index;
            $.post("/WineBlessActivity/GetDetailPageList?mallID=" + this.sendFormData.mallId, this.sendFormData, function (res) {
                if (res.Code == 1) {
                    that.sendTable.list = res.Data;
                    that.sendTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },

        //祝福详情 - 收下祝福列表
        getAcceptDetailList(index) {
            var that = this;
            this.acceptFormData.pageIndex = index;
            this.acceptTable.pageIndex = index;
            $.post("/WineBlessActivity/GetDetailPageList?mallID=" + this.acceptFormData.mallId, this.acceptFormData, function (res) {
                if (res.Code == 1) {
                    that.acceptTable.list = res.Data;
                    that.acceptTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //获取祝福详情得券数量
        getWineBlessCouponDetail(mallId, rounNo, uid) {
            var that = this;
            var data = {
                MallID: mallId,
                RoundNo: rounNo,
                UID: uid
            };
            $.post("/WineBlessActivity/GetWineBlessCouponDetail?mallID=" + mallId, data, function (res) {
                if (res.Code == 1) {
                    that.detailCoupon.sendCount = res.Data.SendBlessCouponCount;
                    that.detailCoupon.acceptCount = res.Data.AcceptBlessCouponCount;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
        },
        //更新活动配置信息
        updateActConfig(type) {
            $("#showConfig_Modal").modal("show");
            var that = this;
            that.formConfigType = type;
            that.formConfigData = { ...defaultFormConfigData };
            if (type == 0) {
                //新增
                //获取下一期数
                $.post("/WineBlessActivity/GetNextActConfigRoundNo?mallID=" + mallId, { MallID: mallId }, function (res) {
                    if (res.Code == 1) {
                        if (res.Data) {
                            that.formConfigData.RoundNo = res.Data;
                        }
                    } else {
                        App.showTips("获取失败：" + res.Message, 3000);
                    }
                })
            } else {
                //编辑
                //获取历史期数
                $.post("/WineBlessActivity/GetActConfigList?mallID=" + mallId, { MallID: mallId }, function (res) {
                    if (res.Code == 1) {
                        if (res.Data) {
                            that.actConfigList = res.Data;
                        }
                    } else {
                        App.showTips("获取失败：" + res.Message, 3000);
                    }
                })
            }
        },
        //导出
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
                url: "/WineBlessActivity/ExportExcel",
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

        //切换活动期数
        roundNoChange(roundNo) {
            let config = this.actConfigList.find(x => x.RoundNo == roundNo);
            this.formConfigData.UserLimitCount = config.UserLimitCount;
            this.formConfigData.ActStartTime = config.ActStartTimeDesc;
            this.formConfigData.ActEndTime = config.ActEndTimeDesc;
        },

        //保存配置信息
        saveWineBlessActConfig() {
            if (this.formConfigData.UserLimitCount <= 0) {
                App.showTips("单人领券数量上限不能小于等于0", 3000);
                return;
            }
            if (!this.formConfigData.RoundNo || this.formConfigData.RoundNo == "") {
                App.showTips("活动期数不能为空", 3000);
                return;
            }
            if (!this.formConfigData.ActStartTime || this.formConfigData.ActStartTime == "" || !this.formConfigData.ActEndTime || this.formConfigData.ActEndTime == "") {
                App.showTips("活动有效期不能为空", 3000);
                return;
            }

            var pageContent = $('#btn_showConfig_ok');

            var that = this;
            if (that.formConfigType == 0) {
                $.post("/WineBlessActivity/UpdateActConfig?mallID=" + mallId, that.formConfigData, function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code == 1) {
                        App.showTips("操作成功！", 3000);
                    } else {
                        App.showTips("操作失败：" + res.Message, 3000);
                    }
                    $("#showConfig_Modal").modal("hide");
                })
            } else {
                App.showConfirm({
                    msg: "为避免客诉，请谨慎编辑？", yesBtnShow: true, yesBtnCallback: function () {
                        App.blockUI(pageContent, false);
                        $.post("/WineBlessActivity/UpdateActConfig?mallID=" + mallId, that.formConfigData, function (res) {
                            App.unblockUI(pageContent);
                            if (res.Code == 1) {
                                App.showTips("操作成功！", 3000);
                            } else {
                                App.showTips("操作失败：" + res.Message, 3000);
                            }
                            $("#showConfig_Modal").modal("hide");
                        })
                    }, cancelBtnShow: true
                });
            }
        },
        //记载初始化处理
        handle() {
            //查询条件-组局完成时间-开始时间
            $('#FirstTimeStart').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0
            }).on("hide", function (ev) {
                vm.formData.FirstTimeStart = $("#FirstTimeStart").val();
            });
            //查询条件-组局完成时间-结束时间
            $('#FirstTimeEnd').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0
            }).on("hide", function (ev) {
                vm.formData.FirstTimeEnd = $("#FirstTimeEnd").val();
            });



            //配置-活动开始时间
            laydate.render({
                elem: '#ActStartTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.ActStartTime = value;
                }
            });
            //配置-活动结束时间
            laydate.render({
                elem: '#ActEndTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.formConfigData.ActEndTime = value;
                }
            });
        },
        clearFirstTimeStart() {
            $("#FirstTimeStart").val("");
            vm.formData.FirstTimeStart = "";
        },
        clearFirstTimeEnd() {
            $("#FirstTimeEnd").val("");
            vm.formData.FirstTimeEnd = "";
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