var List = function () {
    var form = $('#formScore');
    var formRank = $("#formRank");
    //设置排序字段变量
    var sortField = "";
    //设置排序方式：升序；降序
    var sortDirection = "";

    var pageIndex = 1;

    //渲染商户列表表格
    var renderShopTable = function (response) {
        var data = response.d;
        if (!data || !data.data) {
            $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
            return;
        }

        // 如果返回的是JSON格式数据，使用Nunjucks模板渲染
        if (typeof response === 'object' && response.m === 1 && response.d && response.d.data) {
            var template = $('#ShopListTemplate').html();
            data.data.map(item => {
                item.PhotoUrl = item.Photo ? formatImgUrl(item.Photo) : App.FullDefaultSrc
                item.LogoUrl = item.Logo ? formatImgUrl(item.Logo) : App.FullDefaultSrc
            })
            var templateData = {
                data: data.data,
                sf: data.SortFiled || '',
                sd: data.SortDirection || '',
                hasEdit: true,
                hasDelete: true,
                mallId: $('#mallID').val()
            };
            var strHtml = nunjucks.renderString(template, templateData);
            $('#divList').html(strHtml);

            // 初始化分页控件
            $("#pageContainer").mcPager({
                pageIndex: data.pageIndex,
                pageSize: data.pageSize,
                className: "pagination",
                totalPageCount: data.totalCount,
                ajaxProviderFormat: "List.searchData({0})"
            });

            // 处理权限控制
            $('[data-permission-cell]').each(function() {
                var $element = $(this);
                var permission = $element.data('permission');
                if (permission) {
                    checkPermission([permission], $element[0]);
                }
            });

            // 固定列处理
            // fixedTableColumn();

            // 绑定全选事件
            selectAll();
        } else if (typeof response === 'string') {
            // HTML格式数据，直接显示（兼容旧格式）
            $('#list').html(response);
            fixedTableColumn();
            selectAll();
        }
    };

    //搜索
    var searchData = function (pageIndex0) {
        pageIndex = pageIndex0 || 1;

        var postData = {
            keyword: $('#keyword').val(),
            status: $('#status').val(),
            mallid: $('#mallID').val(),
            shopType: $('#shopType').val(),
            commercialTypeID: $('#commercialTypeID').val(),
            infoID: $("#infoID").val(),
            shopCode: $("#shopCode").val(),
            shelfOffStatus: $("#selShelfOffStatus").val(),
            opStatus: $("#selOpStatus").val(),
            sf: sortField,
            sd: sortDirection,
            pageIndex: pageIndex,
            pageSize: 20,
            jsFunc: "searchData"
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: postData,
            // data: JSON.stringify(postData),
            // contentType: "application/json",
            url: "/api/mp/Shop/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        renderShopTable(res);
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#list').html(res);
                        fixedTableColumn();
                        selectAll();
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //排序逻辑
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        //根据当前操作以及排序方式来判断本次排序方式
        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc sorting_disabled");
            sortDirection = "asc";
            
        } else {
            $(elem).attr("class", "sorting_desc sorting_disabled");
            sortDirection = "desc";
        }
        //设置最新的排序字段信息
        sortField = name;
        //根据排序方式进行重新排序查询
        searchData();
    }

    //修改酷评弹出
    var showChangeScore = function (shopId, shopName, score) {
        $("#ID").val(shopId);
        $("#Name").val(shopName);
        $("#Score").val(score);

        $("#divShowScore").modal("show");
    }

    //编辑
    var changeScore = function () {
        if (form.validate().form()) {

            if ($("#Score").val() < 0 || $("#Score").val() > 10) {
                alert("请输入酷评(0~10分，最多保留一位小数)")
                return;
            }
            else if ($("#Score").val() < 10) {
                if ($("#Score").val().length > 3) {
                    alert("请输入酷评(0~10分，最多保留一位小数)")
                    return;
                }
            }

            var postData = {
                id: $("#ID").val(),
                score: $("#Score").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/Shop/ChangeScore",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "酷评修改成功！" : res.err);
                            //
                            searchData();
                            $("#divShowScore").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    ////执行启用操作
    //var changeEnabledStatus = function (id) {
    //    $('#divEnabled').modal('show');
    //    $("#btnEnabled").click(function () {
    //        var rqData = {
    //            id: id
    //        };

    //        $.ajax({
    //            type: "POST",
    //            data: rqData,
    //            url: "/Shop/ChangeEnabledStatus",
    //            success: function (res) {
    //                App.showTips(res.success ? "启用成功！" : res.err);
    //                searchData();
    //            },
    //            error: function (res) {
    //                App.showTips('启用失败，请重试!');
    //            }
    //        });
    //    });
    //}

    ////执行禁用操作
    //var changeDisabledStatus = function (id) {
    //    $('#divDisabled').modal('show');
    //    $("#btnDisabled").one("click", function () {
    //        var rqData = {
    //            id: id
    //        };

    //        $.ajax({
    //            type: "POST",
    //            data: rqData,
    //            url: "/Shop/ChangeDisabledStatus",
    //            success: function (res) {
    //                App.showTips(res.success ? "禁用成功！" : res.err);
    //                searchData();
    //            },
    //            error: function (res) {
    //                App.showTips('禁用失败，请重试!');
    //            }
    //        });
    //    });
    //}


    var FrozenShopShow = function () {
        var arrData = [];
        $("#divList  .chkId").each(function (k, v) {
            if ($(v).is(':checked')) {
                arrData.push($(v).val());
            }
        });
        if (arrData.length <= 0) {
            App.showTips("请勾选商户项。");
        }
        else {
            $("#divDisabled2").modal('show');
        }
    };
    var selectAll = function () {
        $("#chkAll").click(function () {
            var chk = $("#divList  .chkId");
            if ($(this).is(':checked')) {
                $(chk).prop('checked', true);
            }
            else {
                $(chk).prop('checked', false);
            }
        })

    }
    var FrozenShop = function (mid)
    {
        if ( !mid ) {
            mid = Tools.GetParam('mallID')
        }
        var arrData = [];
        $("#divList  .chkId").each(function (k, v) {
            if ($(v).is(':checked')) {
                arrData.push($(v).val());
            }
        });

        $.ajax({
            type: "POST",
            data: JSON.stringify({ mallid: mid, sid: arrData }),
            contentType: "application/json",
            url: "/api/mp/Shop/FrozenShop",
            success: function (res) {
                if (res != null && res != "" && res.m == 1) {
                    App.showTips(res.m == 1 ? "禁用成功！" : res.err);
                    searchData(pageIndex);
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips("禁用失败，请重试!");
            }
        });


    }


    //修改状态
    var showChangeStatus = function (mallid,i,sname) {
        $("#selShopID").val(mallid)
        $("#divUpdateStatus").modal("show");
        $("#sname").html(decodeURIComponent(sname));
        if (i==1) {
            $("#btnNormal").hide();
            $("#btnFreezed").show();
            $("#sStatus").html("冻结");
        } else if (i == 0) {
            $("#btnNormal").show();
            $("#btnFreezed").hide();
            $("#sStatus").html("正常");
        }
    }

    var changeShopStatus = function (status) {
        var postData = {
            mallid: $('#mallID').val(),
            shopid: $("#selShopID").val(),
            status: status
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/Shop/UpdateShopStatus",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.m == 1 ? "修改状态成功！" : res.err);
                    if (res.m == 1) {
                        searchData(pageIndex);
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    //修改展示状态
    var showShelfOff = function (shopid, i, sname) {
        $("#shelfSelShopID").val(shopid)
        $("#divUpdateShelfOff").modal("show");
        $("#shelfSname").html(decodeURIComponent(sname));
        if (i.toLocaleLowerCase() == 'true') {
            $("#btnShelfOn").show();
            $("#btnShelfOff").hide();
            $("#shelfStatus").html("上架");
        } else  {
            $("#btnShelfOn").hide();
            $("#btnShelfOff").show();
            $("#shelfStatus").html("下架");
        }
    }

    var changeShelfOff = function (status) {
        var postData = {
            mallid: $('#mallID').val(),
            shopid: $("#shelfSelShopID").val(),
            shelfOff: status
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/Shop/UpdateShopShelfOff",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "修改展示状态成功！" : res.err);
                    if (res.m === 1) {
                        searchData(pageIndex);
                    }
                }
            },
            error: function (res) {
                App.showTips("修改展示状态失败，请重试!");
            }
        });
    }

    //执行删除操作
    var changeStatus = function (id,shopname) {
        $('#divConfirm').modal('show');
        $("#deletetip").html(decodeURIComponent(shopname));
        $("#btnConfirm").click(function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData),
                contentType: "application/json",
                url: "/api/mp/Shop/ChangeStatus",
                success: function (res) {
                    App.showTips(res.m === 1 ? "删除成功！" : res.err);
                    searchData(pageIndex);
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        });
    }

    var updateShopConfigStatus = function () {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            url: "/api/mp/Shop/UpdateShopConfigStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.success ? "同步成功！" : res.mess);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('同步失败：' + res.mess);
            }
        });
    }

    //导出
    var exportShopList = function () {

        var rqData = "keyword=" + encodeURIComponent($('#keyword').val());
        rqData += "&status=" + $('#status').val();
        rqData += "&mallid=" + $('#mallID').val();
        rqData += "&shoptype=" + $('#shopType').val();
        rqData += "&commercialTypeID=" + $('#commercialTypeID').val();
        rqData += "&infoID=" + $("#infoID").val();
        rqData += "&shopCode=" + $("#shopCode").val();
        rqData += "&shelfOffStatus=" + $("#selShelfOffStatus").val();
        rqData += "&opStatus=" + $("#selOpStatus").val();
        rqData += "&" + Math.random();
        window.open("/api/mp/Shop/DownSearchExcel?" + rqData);
    }

    //导出商家Logo
    var exportShopLogo = function () {

        var rqData = "keyword=" + encodeURIComponent($('#keyword').val());
        rqData += "&status=" + $('#status').val();
        rqData += "&mallID=" + $('#mallID').val();
        rqData += "&shoptype=" + $('#shopType').val();
        rqData += "&commercialTypeID=" + $('#commercialTypeID').val();
        rqData += "&infoID=" + $("#infoID").val();
        rqData += "&shopCode=" + $("#shopCode").val();
        rqData += "&" + Math.random();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/api/mp/Shop/DownShopLogo?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.d.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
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

    //弹框Cube
    var showCubeShopModal = function (shopID, shopName) {
        $("#hdShopID").val(shopID);
        //$("#hdShopName").val(shopName);
        getCubeShopList(1);
        $("#divShowCubeShop").modal("show");
    }

    //获取Cube列表
    var getCubeShopList = function (pageIndex) {

        var pageContent = $('#cubeShopList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            //shopID: $("#hdShopID").val(),

            jsFunc: "getCubeShopList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/Shop/CubeShopUpdate",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#cubeShopList').html(res);
                } else {
                    $('#cubeShopList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    //保存cubeShop
    var btnSaveCubeShop = function () {
        $("#btnSaveCubeShop").attr("disabled", "disabled");
        var cbData = "mallID=" + $("#mallID").val() + "&shopID=" + $("#hdShopID").val() + getCubeListData();

        //var cubeShopJson = $("#formCubeShop").serializeObject();
        //cubeShopJson.MallID = $("#MallID").val();
        //cubeShopJson.ShopID = $("#hdShopID").val();
        //cubeShopJson.shopName = $("#hdShopName").val();

        $.ajax({
            type: "POST",
            data: cbData,
            url: "/api/mp/Shop/CubeShopDoUpdate",
            success: function (res) {
                $("#btnSaveCubeShop").removeAttr("disabled");

                if (res != null && res != "") {
                    if (res.success) {
                        $("#divShowCubeShop").modal("hide");
                        App.showTips("保存成功！");
                    } else {
                        showTips("divCubeErr", res.err);

                        //App.showTips(res.err);
                    }

                    //if (res.success) {
                    //    setTimeout(function () { window.location.reload(); }, 500);
                    //}
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }

    //提示信息
    var showTips = function (id, msg, shwoTime, callback) {
        shwoTime = shwoTime || 2000;
        $('#' + id).html(msg);
        setTimeout(function () {
            $('#' + id).html("");
            if (callback) {
                callback();
            }
        }, shwoTime);
    }

    //cube数据
    var getCubeListData = function () {
        var floorListData = "";
        var dataArray = [];

        if ($("#tblCube tbody tr").length > 0) {
            $("#tblCube tbody tr").each(function (i) {
                var info = {};
                var objInputs = $(this).find("input");
                info.ID = objInputs.eq(0).val();
                info.CubeID = objInputs.eq(1).val();
                info.PosID = objInputs.eq(2).val();
                //var selector = $(this).find("select");
                //if (selector != null && selector.length > 0) {
                //    info.IsHavePark = selector[0].value;
                //}
                dataArray.push(info);
            });

            floorListData = "&cubedata=" + encodeURIComponent(JSON.stringify(dataArray));
        }


        return floorListData;
    }

    //添加cube
    var addCubeShop = function () {
        var str = '<tr>'
                + '<td data-name="CubeID"><input type="hidden" class="form-control input-xsmall" value="0" name="ID" autocomplete="off"><input type="text" class="form-control" value="" name="CubeID" autocomplete="off"></td>'
                + '<td data-name="PosID"><input type="text" class="form-control" value="" name="PosID" autocomplete="off"></td>'
                + '<td><a class="btn btn-danger" onclick="delCubeShop(this)"><i class="icon-minus icon-white"></i>删除</a></td>';
        $("#tblCube tbody").append(str);
    }

    //删除cube
    var delCubeShop = function (obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();

            var id = $(obj).parents("tr").find("input[name='ID']").val();
            if (id > 0) {
                //$(obj).parents("tr").attr("style", "display:none");
                $.ajax({
                    type: "POST",
                    data: "id=" + id,
                    url: "/api/mp/Shop/CubeShopDelete",
                    success: function (res) {

                        if (res != null && res != "") {
                            getCubeShopList(1);
                        }
                    },
                    error: function (res) {
                        App.showTips("保存失败，请重试!");
                    }
                });
            }
        }
    }

    ////导出项目cube
    //var cubeShopDownExcel = function () {
    //    location.href = "/Shop/CubeShopDownExcel?mallID=" + $("#mallID").val();
    //}

    //修改排序权重
    var showChangeRank = function (shopId, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(shopId);
        });
    }

    //编辑排序权重
    var doChangeRank = function (shopId) {

        if (formRank.validate().form()) {

            var postData = {
                id: shopId,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json",
                url: "/api/mp/Shop/ChangeRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips(res.e === 'success' ? "排序权重修改成功！" : res.err);
                            //
                            searchData();
                            $("#divShowRank").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //编辑排序权重
    var createShopAccounts = function () {

        if (confirm("确定进行“批量开通商户CMS账号”操作？该功能慎用！") == true) {

            var pageContent = $('#divRow');
            App.blockUI(pageContent, false);

            var postData = {
                mallID: $("#mallID").val()
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json",
                url: "/api/mp/Shop/AddMallCMSUsers",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "操作成功！" : res.err);
                            App.unblockUI(pageContent);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }


    //处理表单
    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Score: {
                    number: true,
                    required: true
                }
            },

            messages: {
                Score: {
                    number: "请输入数字",
                    required: "请输入酷评(0~10分，最多保留一位小数)"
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

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    digits: true,
                    required: true
                }
            },

            messages: {
                Rank: {
                    digits: "请输入不小于0的整数",
                    required: "请输入排序权重"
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

        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });

        //搜索
        $('#btnSearch').click(function () {
            searchData();
        });

        //修改酷评
        $("#btnPost").click(function () {
            changeScore();
        });

        //导出商家信息
        $("#btnExport").click(function () {
            exportShopList();
        });

        //导出商家Logo
        $("#btnExportLogo").click(function () {
            exportShopLogo();
        });

        //修改酷评
        $("#btnSaveCubeShop").click(function () {
            btnSaveCubeShop();
        });

        $("#btnNormal").click(function () {
            changeShopStatus(1);
        });

        $("#btnFreezed").click(function () {
            changeShopStatus(0);
        });

        $("#btnShelfOn").click(function () {
            changeShelfOff(false);
        });

        $("#btnShelfOff").click(function () {
            changeShelfOff(true);
        });


        var fixedTable = function () {
            //$('.fixed_table tr').find('td:last').addClass
        }

    }


    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showChangeScore = showChangeScore;
            window.changeScore = changeScore;;
            window.changeStatus = changeStatus;
            window.showChangeStatus = showChangeStatus;
            window.showShelfOff = showShelfOff;
            //window.changeEnabledStatus = changeEnabledStatus;
            //window.changeDisabledStatus = changeDisabledStatus;

            window.getCubeShopList = getCubeShopList;
            window.showCubeShopModal = showCubeShopModal;
            window.addCubeShop = addCubeShop;
            window.delCubeShop = delCubeShop;
            window.showChangeRank = showChangeRank;
            //window.cubeShopDownExcel = cubeShopDownExcel;
            window.createShopAccounts = createShopAccounts;
            window.updateShopConfigStatus = updateShopConfigStatus;
        },
        searchData,
        FrozenShop: FrozenShop,
        FrozenShopShow:FrozenShopShow,
        toggleSort: toggleSort,
        xx: sortDirection
    };
}();