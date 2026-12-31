var List = function () {
    var form = $('#formInfo');
    var formRank = $('#formRank');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&id=" + $('#formInfo #ID').val().trim();
        rqData += "&status=" + $('#status').val();
        rqData += "&mobile=" + encodeURIComponent($('#Mobile').val().trim());
        rqData += "&cardtypeid=" + $('#cardTypeID').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&bonusstart=" + $('#BonusStart').val();
        rqData += "&bonusend=" + $('#BonusEnd').val();
        rqData += "&isbinduser=" + $('#IsBindUser').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&dataSource=" + $("#DataSource").val();
        rqData += "&refid=" + $('#RefId').val().trim();
        rqData += "&createtimestart=" + $('#CreateTimeStart').val();
        rqData += "&createtimeend=" + $('#CreateTimeEnd').val();
        rqData += "&sourceMallID=" + $('#SourceMallID').val();
        rqData += "&activeTimeStart=" + $('#ActiveTimeStart').val();
        rqData += "&activeTimeEnd=" + $('#ActiveTimeEnd').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";
      

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/MallMemberListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    const { List, MallCardSetting, MallCardSnsUidList, MallConfig, MallList, MemberCardConfigList, Membertaglist, Userinfolist, Count, PageIndex, PageSize } = res.Data
                    let _list = []
                    if(MallCardSetting.ProfileFieldsList?.length > 0){
                        _list = [..._list, ...MallCardSetting.ProfileFieldsList]
                    }
                    if(MallCardSetting.RequiredFieldsList?.length > 0){
                        _list = [..._list, ...MallCardSetting.RequiredFieldsList]
                    }
                    const mockData = {
                        list: List,
                        totalCount: Count,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        memberCardConfigList: MemberCardConfigList,
                        mallcardfieldssettinglist: _list,
                        mallList: MallList,
                        membertaglist: Membertaglist,
                        isAliPay: false,
                        isSMobile: true,
                        isHasDetail: window.checkPermission && window.checkPermission(['MallMemberDetail']),
                        isHas: window.checkPermission && window.checkPermission(['MallMemberEdit']),
                        groupID,
                        OpenMamberCardSourceDict,
                        userinfolist: Userinfolist,
                        CredentialsTypeDict,
                        GenderTypeDicts,
                        EducationDicts,
                        MaritalDicts,
                        HasChildrenDicts,
                        IncomeDicts,
                        ConveyanceDicts,
                        IsPostalDicts,
                        HobbyDicts,
                        FocusInfoDicts,
                        AcceptInfoTypeDicts,
                        ShoppingInterestDicts,
                        ActiveInterestDicts,
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || mockData.pageIndex,
                        pageSize: mockData.pageSize || 10,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
                fixedTableColumn('','','2');
                App.initAjax()
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&id=" + $('#formInfo #ID').val().trim();
        rqData += "&status=" + $('#status').val();
        rqData += "&mobile=" + encodeURIComponent($('#Mobile').val().trim());
        rqData += "&cardtypeid=" + $('#cardTypeID').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&bonusstart=" + $('#BonusStart').val();
        rqData += "&bonusend=" + $('#BonusEnd').val();
        rqData += "&isbinduser=" + $('#IsBindUser').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&dataSource=" + $("#DataSource").val();
        rqData += "&refid=" + $('#RefId').val().trim();
        rqData += "&createtimestart=" + $('#CreateTimeStart').val();
        rqData += "&createtimeend=" + $('#CreateTimeEnd').val();
        rqData += "&sourceMallID=" + $('#SourceMallID').val();
        rqData += "&activeTimeStart=" + $('#ActiveTimeStart').val();
        rqData += "&activeTimeEnd=" + $('#ActiveTimeEnd').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/ExportMallMembersByCondition?" + rqData),
            timeout:2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.Message);
                $("#divTipsForm").modal('show');
            },
            complete : function(XMLHttpRequest,status){ //请求完成后最终执行参数
                if(status=='timeout'){//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }


    //处理表单
    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                r_cardTypeID: {
                    required: true,
                }
            },
            messages: {
                r_cardTypeID: {
                    required: "请输入手机号",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit 
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#BonusStart").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#BonusEnd").inputmask("decimal", { digits: 0, allowMinus: false });

        $("#btnPostRank").click(function () {
            doChangeRank($("#curid").val());
        });

        $('#exportexcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
        
    }

    //修改会员等级
    var showChangeRank = function (ID, CardNo, Mobile, Bonus, ApplyTime, CardType) {
        $("#r_CardNo").html(CardNo);
        $("#r_Mobile").html(Mobile);
        $("#r_Bonus").html(Bonus);
        $("#r_ApplyTime").html(ApplyTime);
        $("#r_CardType").html(CardType);
        $("#r_cardTypeID").val();
        $("#divShowRank").modal("show");
        $("#curid").val(ID);

    }

    //编辑会员等级
    var doChangeRank = function (ID) {



        if (formRank.validate().form()) {

            var postData = {
                id: ID,
                mallid:$("#Mall_ID").val(),
                cardtypeid: $("#r_cardTypeID").val(),
                cardtype: $("#r_cardTypeID").find("option:selected").text()

            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeCardType"),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "会员等级修改成功！" : res.Message);
                            //
                            searchData();
                            $("#divShowRank").modal("hide");
                        } else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click", (function () {
            var rqData = {
                id: id,
                mallID: $("#Mall_ID").val()
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_Member"),
                success: function (res) {
                    App.showTips(res.success ? "恢复成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('恢复失败，请重试!');
                }
            });
        }));
    }

    //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click", (function () {
            var rqData = {
                id: id,
                mallID: $("#Mall_ID").val()
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_Member"),
                success: function (res) {
                    App.showTips(res.success ? "冻结成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('冻结失败，请重试!');
                }
            });
        }));
    }


    return {
        init: function () {
            handleForm();
            searchData();
            // window.searchData = searchData;
            // window.showChangeRank = showChangeRank;
            // window.changeDisabledStatus = changeDisabledStatus;
            // window.changeEnabledStatus = changeEnabledStatus;
            // window.showExport = showExport;
        },
        searchData,
    };
}();