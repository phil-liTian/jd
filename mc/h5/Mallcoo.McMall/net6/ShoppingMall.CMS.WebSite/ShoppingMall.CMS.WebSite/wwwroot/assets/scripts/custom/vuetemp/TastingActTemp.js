//新增品鉴会活动组件
var tastingactconfig = {
    template: "#tastingactconfig",
    data() {
        return {
            formConfigData: {
                TacID: "",
                OrganizerType: 1,
                Mobile: "",
                StoreCount: 0,
                StoreOverCount: 0,
                UserLimitCount: 1,
                ActStartTime: "",
                ActEndTime: "",
                EnChatCodeID: "",
                RefID: "",
                IsUniqueCode: false
            },
            //组件启用/禁用控制
            formDisable: {
                OrganizerTypeDisabled: false,
                MobileDisabled: false,
                UniqueCodeDisabled: false
            },
            //组件显示/隐藏控制
            formShow: {
                MobileShow: false,
                UniqueCodeShow: true
            }
        }
    },
    watch: {
        // 每当 formConfigData.OrganizerType 改变时，这个函数就会执行
        "formConfigData.OrganizerType"(newVal, oldVal) {
            //平台
            if (newVal == 1) {
                this.formConfigData.Mobile = "";
                this.formShow.MobileShow = false;
                this.formShow.UniqueCodeShow = true;
            }
            //经销商
            else {
                this.formShow.MobileShow = true;
                this.formShow.UniqueCodeShow = false;
                this.formConfigData.IsUniqueCode = false;

            }
        }
    },
    mounted() {
        this.handle();
    },
    methods: {
        //保存酒局配置信息
        saveTastingActConfig() {
            if (this.formConfigData.OrganizerType <= 0) {
                App.showTips("活动主办方类型不能为空", 3000);
                return;
            }
            if (this.formConfigData.OrganizerType == 2) {
                if (!this.formConfigData.Mobile || this.formConfigData.Mobile == "") {
                    App.showTips("联系人手机号不能为空", 3000);
                    return;
                }
            }
            if (this.formConfigData.StoreCount < 0) {
                App.showTips("活动投放库存不能小于0", 3000);
                return;
            }
            if (this.formConfigData.UserLimitCount <= 0) {
                App.showTips("组局人参与次数限制不能小于等于0", 3000);
                return;
            }
            if (!this.formConfigData.ActStartTime || this.formConfigData.ActStartTime == "" || !this.formConfigData.ActEndTime || this.formConfigData.ActEndTime == "") {
                App.showTips("单次活动有效期不能为空", 3000);
                return;
            }
            if (!this.formConfigData.EnChatCodeID || this.formConfigData.EnChatCodeID == "") {
                App.showTips("企微码ID不能为空", 3000);
                return;
            }

            var pageContent = $('#btn_showConfig_ok');
            App.blockUI(pageContent, false);

            var that = this;
            //当前时段是否已经有相同主办方创建了活动的校验
            $.post("/TastingActivity/CheckConfigOverlap?mallID=" + mallId, this.formConfigData, function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    that.callSave();
                } else if (res.Code == 5003) {
                    var msgKeyDesc = isNullOrEmpty(that.formConfigData.TacID) ? "创建" : "编辑";
                    App.showConfirm({
                        msg: "当前时段相同主办方已经创建了活动，是否继续" + msgKeyDesc + "？", yesBtnShow: true, yesBtnCallback: function () {
                            that.callSave();
                        }, cancelBtnShow: true
                    });
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
            });
        },
        //调用保存方法
        callSave() {
            var pageContent = $('.modal-content');
            App.blockUI(pageContent, false);

            var that = this;
            $.post("/TastingActivity/SaveTastingActConfig?mallID=" + mallId, this.formConfigData, function (res) {
                App.unblockUI(pageContent);
                //确保两层级的弹窗都能被正确关闭
                $("#modal_tip").modal("hide");
                if (res.Code == 1) {
                    $("#showConfig_Modal").modal("hide");
                    App.showTips("操作成功", 3000);
                    //如果还需要其它处理就处理
                    if (that.$parent.addConfigFollowHandle) {
                        that.$parent.addConfigFollowHandle(res.Data.ID, res.Data.RefID);
                    }
                    //如果需要刷新就刷新
                    if (that.$parent.refresh) {
                        that.$parent.refresh();
                    }
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
            })
        },
        //新增活动弹窗
        addTastingActConfig(refID) {
            this.handleBanOrganizer(false);
            this.formDisable.UniqueCodeDisabled = false;
            this.formConfigData.RefID = refID;
            //新增时清理弹窗输入内容
            this.clearFormConfigData();

            $("#showConfig_Modal").modal("show");
        },
        //清理新增弹窗的输入内容
        clearFormConfigData() {
            this.formConfigData.TacID = "";
            this.formConfigData.OrganizerType = 1;
            this.formConfigData.Mobile = "";
            this.formConfigData.StoreCount = 0;
            this.formConfigData.StoreOverCount = 0;
            this.formConfigData.UserLimitCount = 1;
            this.formConfigData.ActStartTime = "";
            this.formConfigData.ActEndTime = "";
            this.formConfigData.EnChatCodeID = "";
            this.formConfigData.IsUniqueCode = false;
        },
        //禁止变更主办方相关信息
        banOrganizer() {
            this.handleBanOrganizer(true);
        },
        handleBanOrganizer(flag) {
            this.formDisable.OrganizerTypeDisabled = flag;
            this.formDisable.MobileDisabled = flag;
        },
        selectQyWx() {
            var that = this;
            initQyWxUtil(mallId, that.formConfigData.EnChatCodeID, function (configId) {
                that.formConfigData.EnChatCodeID = configId;
            });
        },
        //组件初始化相关处理
        handle() {
            //酒局配置-活动开始时间
            laydate.render({
                elem: '#ActStartTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.$refs.tastingactconfigRef.formConfigData.ActStartTime = value;
                }
            });
            //酒局配置-活动结束时间
            laydate.render({
                elem: '#ActEndTime'
                , type: 'datetime'
                , done: function (value) {
                    vm.$refs.tastingactconfigRef.formConfigData.ActEndTime = value;
                }
            });
        }
    }
}