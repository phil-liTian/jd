var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            bcOrderNo: "",
            productName: "",
            bcReturnStatus: 0,
            userName: "",
            mobile: "",
            applyStartTime: "",
            applyEndTime: "",
            completeStartTime: "",
            completeEndTime: "",
            pageIndex: 1,
            pageSize: 10,
        },
        table: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        rejectForm: {
            returnOrderID: "",
            mallId: 0,
            reason:""
        },
        rejectReasonForm: {
            time: "",
            reason:""
        },
        handling: false,
        authReturnExamine: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.rejectForm.mallId = mallId;
        
        this.initDateTimePicker("applyStartTime");
        this.initDateTimePicker("applyEndTime");
        this.initDateTimePicker("completeStartTime");
        this.initDateTimePicker("completeEndTime");
        this.authReturnExamine = isReturnExamine;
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
            this.formData.applyStartTime = $("#applyStartTime").val();
            this.formData.applyEndTime = $("#applyEndTime").val();
            this.formData.completeStartTime = $("#completeStartTime").val();
            this.formData.completeEndTime = $("#completeEndTime").val();
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/BCustomReturnOrder/GetPageList?mallID=" + this.formData.mallId,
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
        showReject_modal(returnOrderID) {
            this.rejectForm.returnOrderID = returnOrderID;
            this.rejectForm.reason = "";
            $("#reject_modal").modal("show");
        },
        approve( returnOrderID) {
            var that = this;
            App.showConfirm({
                msg: "确定审核通过么？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: {
                            mallID:that.formData.mallId,
                            returnOrderID
                        },
                        url: "/BCustomReturnOrder/Approve",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("审核成功",);
                            } else {
                                App.showTips("审核失败：" + res.Message, 1000);
                            }
                            that.getList(that.formData.pageIndex);
                            $("#reject_modal").modal("hide");
                            App.unblockUI(pageContent);
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })

        },
        reject() {
            var that = this;
            App.showConfirm({
                msg: "确定审核驳回么？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: that.rejectForm,
                        url: "/BCustomReturnOrder/Reject",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("驳回成功",);
                            } else {
                                App.showTips("驳回失败：" + res.Message, 1000);
                            }
                            that.getList(that.formData.pageIndex);
                            App.unblockUI(pageContent);
                            $("#reject_modal").modal("hide");
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })

        },
        delivered( returnOrderID) {
            var that = this;
            App.showConfirm({
                msg: "确认打款么？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: {
                            mallId:that.formData.mallId,
                            returnOrderID
                        },
                        url: "/BCustomReturnOrder/Delivered",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("打款成功",);
                            } else {
                                App.showTips("打款失败：" + res.Message, 1000);
                            }
                            that.getList(that.formData.pageIndex);
                            App.unblockUI(pageContent);
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })

        },
        formateTime(val) {
            return formatSpecTime(val)
        },
        exportExcel() {
            if (this.handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var that = this;
            var pageContent = $('#divList');
            this.handling = true;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                timeout: 2000,
                data: this.formData,
                url: "/BatchCustomOrder/Export",
                success: function (res) {

                },
                error: function (res) {
                    App.showTips("操作失败");
                },
                complete: function (xhr, ts) {
                    that.handling = false;
                    App.unblockUI(pageContent);
                    App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 5000);
                }
            });

        },
        initDateTimePicker(id) {
            $('#' + id).datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            });
        },
        clearTime(id) {
            $("#" + id).val("");
        },
        reasonShow(obj) {
            var that = this;
            that.$nextTick(() => {
                that.rejectReasonForm.time = obj.RejectTime;
                that.rejectReasonForm.reason = obj.RejectReason;
            });
            $("#reject_reason_modal").modal("show");
        }
    }
})