var SalesData = function () {

    var pageContent = $('#divList');
    
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "SalesData.getList",
            mallId: $("#mallID").val(),
            incomeDate: $('#incomeDate').val(),
            name: $("#shopName").val(),
            shopGroupID: $("#ShopGroupID").val(),
        }
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataMonthly/DataListView",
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
    
    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        //$('#Keyword').keypress(function (e) {
        //    if (e.which == 13) {
        //        getList();
        //    }
        //});

        $("#btnSearch").click(function () {
            getList();
        });

        $("#shopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear:true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#mallID").val(),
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
                $('#shopName').val(shop.Name);
                return shop.Name;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                console.log(m);
                $('#shopName').val("");
                return m;
            }
        })
        //.on("change", function () { console.log("close"); });

    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
    };
}();