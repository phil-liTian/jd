var SalesData = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 30,
            jsFunc: "SalesData.getList",
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val(),
            status: $("#ApproveStatus").val(),
            incomeDate: $("#IncomeDate").val(),
            shopGroupID: $("#ShopGroupID").val(),
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataDaily/DataListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    };

    var deleteSalesData = function (shopId,incomeDate) {
        if (confirm("将删除所选商户当天所有销售数据，是否继续？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Sales/SalesDataDaily/DataDelete",
                data: { mallId: $("#MallID").val(), shopId: shopId, incomeDate: incomeDate },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功,请联系商户重新上传');
                        //getList();
                        window.location.reload();
                    }
                    else {
                        App.showTips('操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        };
    };

    //显示销售表单
    var showSalesDoc = function (id) {
        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val(), Id: id },
            async: false,
            url: "/Sales/SalesDataDaily/GetSalesOrder",
            success: function (res) {
                var arr = [];
                if (res.code != 1) {
                    App.showTips(res.msg);
                    return;
                }
                if (res.data == null) {
                    App.showTips("暂无销售单！");
                    return;
                }
                else {
                    for (var i = 0; i < res.data.length; i++) {
                        arr.push(res.data[i]);
                    }
                    //图片处理
                    var MCore = new map_core({ box: $('#svgFrame') });
                    MCore.showModalData(arr);
                }
            }
        });
    }


    //审核弹出
    var sid=0;
    var showApprove=function (shopId) {
        sid=shopId;
        $('#divApprove').modal("show");
    }
    //Save
    var saveApprove=function () {
        var status=parseInt($("#radioApproveStatus .radio .checked>input").val());
        var reason=$("#Reason").val();
        if(status==2 && reason==""){
            App.showTips('请填写驳回原因');
            return false;
        }
        if(status!=2){
            reason="";
        }

        var req = {
            mallId: $("#MallID").val(),
            shopId:sid,
            incomeDate:$("#IncomeDate").val(),
            status:status,
            reason:reason
        };

        $.ajax({
            type: "POST",
            data: req,
            async: false,
            url: "/Sales/SalesDataDaily/Approve",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(2500,"操作成功",function(){
                        $('#divApprove').modal("hide");
                        getList();
                    });
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        //审核
        $("#radioApproveStatus input[type='radio']").click(function () {
            if ($(this).val() == 2) {
                $("#divReason").show();
            } else {
                $("#divReason").hide();
            }
        });

        $("#btnSave").click(function () {
            saveApprove();
        });


        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear: true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#MallID").val(),
                        name: term,
                        limit: 10,
                        isNormal: false
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (shop) {
                var folder, markup;
                folder = "mc";
                markup = "<table class='movie-result'><tr><td valign='top'><h5 style='margin-left:5px;'>"  + shop.Name + "</h5></td></tr></table>";
                return markup;
            },
            formatSelection: function (shop) {
                App.blockUI($('.modal-content'), false);
                $('#ShopName').val(shop.Name);
                return shop.Name;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        deleteSalesData: deleteSalesData,
        showSalesDoc: showSalesDoc,
        showApprove: showApprove,
        saveApprove: saveApprove
    };
}();