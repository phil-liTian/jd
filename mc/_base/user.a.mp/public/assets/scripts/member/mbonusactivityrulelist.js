var MBonusActivityRuleList = function () {

    var form = $('#formList');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + Tools.GetParam("mallID");
        rqData += "&RuleLevel=" + $("#RuleLevel").val();
        rqData += "&divCategory=" + $("#divCategory").val();
        rqData += "&ShopID=" + $("#ShopID").val();
        rqData += "&cardConfig=" + $("#cardConfig").val();
        rqData += "&RuleName=" + $("#RuleName").val().trim();
        rqData += "&id=" + $("#id").val().trim();
        rqData += "&status=" + $("#Status").val();


        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/MBonusActivityRuleListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                    initTable();
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }
    //
    var initTable = function () {
        //var table = $('#tableExpanded');
        var table = $('#divList').find(".table");

        /* Formatting function for row expanded details */
        function fnFormatDetails(oTable, nTr) {
            var aData = oTable.fnGetData(nTr);
            var sOut = aData[11];
            //var sOut = '<table>';
            //sOut += '<tr><td>Platform(s):</td><td>' + aData[2] + '</td></tr>';
            //sOut += '<tr><td>Engine version:</td><td>' + aData[3] + '</td></tr>';
            //sOut += '<tr><td>CSS grade:</td><td>' + aData[4] + '</td></tr>';
            //sOut += '<tr><td>Others:</td><td>' + aData[8] + '</td></tr>';
            //sOut += '</table>';

            return sOut;
        }

        /*
         * Insert a 'details' column to the table
         */
        var nCloneTh = document.createElement('th');
        nCloneTh.className = "table-checkbox";

        var nCloneTd = document.createElement('td');
        nCloneTd.innerHTML = '<span class="row-details row-details-close"></span>';

        table.find('thead tr').each(function () {
            this.insertBefore(nCloneTh, this.childNodes[0]);
        });

        table.find('tbody tr.xtr').each(function () {
            //if ($(this.childNodes[0]).hasClass('hidden')) {
            //    return false;
            //}
            this.insertBefore(nCloneTd.cloneNode(true), this.childNodes[0]);
        });

        var oTable = table.dataTable({

            // Internationalisation. For more info refer to http://datatables.net/manual/i18n
            "language": {
                "aria": {
                    "sortAscending": ": activate to sort column ascending",
                    "sortDescending": ": activate to sort column descending"
                },
                "emptyTable": "暂无数据....",//"No data available in table",
                "info": "共 _TOTAL_ 条数据",//"Showing _START_ to _END_ of _TOTAL_ entries",
                "infoEmpty": "",//"No entries found",
                "infoFiltered": "(filtered1 from _MAX_ total entries)",
                "lengthMenu": "Show _MENU_ entries",
                "search": "Search:",
                "zeroRecords": "No matching records found",
                "paginate": {
                    "previous": "« ",
                    "next": "»",
                    "last": "尾页",
                    "first": "首页"
                },
            },

            "columnDefs": [
                {
                    "orderable": false,
                    "targets": [0]
                },
                //{
                //    "orderable": false,
                //    "targets": [1]
                //}
            ],
            "order": [
                //[1, 'asc']
            ],
            "lengthMenu": [
                [5, 15, 20, -1],
                [5, 15, 20, "All"] // change per page values here
            ],
            // set the initial value
            "pageLength": 10,
            "pagingType": "full_numbers"
        });

        var tableWrapper = $('#sample_4_wrapper'); // datatable creates the table wrapper by adding with id {your_table_jd}_wrapper
        var tableColumnToggler = $('#sample_4_column_toggler');

        /* modify datatable control inputs */
        tableWrapper.find('.dataTables_length select').select2(); // initialize select2 dropdown

        /* Add event listener for opening and closing details
         * Note that the indicator for showing which row is open is not controlled by DataTables,
         * rather it is done here
         */
        table.on('click', ' tbody td .row-details', function () {
            var nTr = $(this).parents('tr')[0];
            if (oTable.fnIsOpen(nTr)) {
                /* This row is already open - close it */
                $(this).addClass("row-details-close").removeClass("row-details-open");
                oTable.fnClose(nTr);
            } else {
                /* Open this row */
                $(this).addClass("row-details-open").removeClass("row-details-close");
                oTable.fnOpen(nTr, fnFormatDetails(oTable, nTr), 'details');
            }
        });

        /* handle show/hide columns*/
        $('input[type="checkbox"]', tableColumnToggler).change(function () {
            /* Get the DataTables object again - this is not a recreation, just a get of the object */
            var iCol = parseInt($(this).attr("data-column"));
            var bVis = oTable.fnSettings().aoColumns[iCol].bVisible;
            oTable.fnSetColumnVis(iCol, (bVis ? false : true));
        });

        $('#divList').find('.row:first').remove();
    }

    var initShop = function (value) {
        var optionStr = "";
        $("#ShopID").html("");
        $("#s2id_ShopID").find('.select2-chosen').text("请选择");
        $("#ShopID").html("<option value=''>Loading...</option>");
        var postData = {
            MallId: $("#MallID").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetShopListByMall"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.shopList, function (i, item) {
                        if (value) {
                            if (value == item.ID) {
                                optionStr += "<option selected value='" + item.ID + "'>" + item.Name + "</option>";
                                $("#s2id_ShopID").find('.select2-chosen').text(item.Name);
                            } else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        } else { optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>"; }
                        $("#ShopID").html(optionStr);
                    });

                }
            },
            error: function (res) {
            }
        });

    }

    //删除明细
    var changeDeleteStatus = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeDeleteStatus_MAR?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        }));
    }

    //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_MAR?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.showTips(res.success ? "启用成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        }));
    }

    //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_MAR?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.showTips(res.success ? "禁用成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        }));
    }

    $("#ShopID").change(function () {
        $("#ShopName").val($("#s2id_ShopID").find('.select2-chosen').text());
    });

    $('#btnSearch').click(function () {
        searchData();
    });

    return {
        //main function to initiate the module
        init: function () {
            initShop();

            window.searchData = searchData;
            window.changeDeleteStatus = changeDeleteStatus;
            window.changeEnabledStatus = changeEnabledStatus;
            window.changeDisabledStatus = changeDisabledStatus;
            searchData();
        }
    };

}();
