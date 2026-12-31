var List = function () {
    //获取分页列表
    var getRelateedList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Tools.GetParam('mallID'),
            MarketingProductID: $("#MarketingProduct").val(),
            RuleNo: $("#RuleNo").val(),
            jsFunc: "List.getRelateedList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/xcwy/RelatedCouponListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    handleFancybox();

                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }

    var Initial = function () {
        $('#EffectiveTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().add(-1, 'days').format('YYYY-MM-DD')],
                '上周': [moment().add(-6, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '当月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
            },
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#EffectiveTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#EffectiveTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $('#EffectiveTime').val('');

        $('#btnSearch').click(function () {
            getRelateedList();
        });

        $('#exportexcel').click(function () {
            showExport();
        })

        uploadifive({mallid });
    }

    //导出
    var showExport = function () {

        var rqData = "mallId=" + $('#mallID').val();
        rqData += "&startTime=" + $('#ApplyTimeStart').val();
        rqData += "&endTime=" + $('#ApplyTimeEnd').val();
        rqData += "&userid=" + $('#userid').val();
        rqData += "&mobile=" + $("#mobile").val();
        rqData += "&" + Math.random();

        location.href = "/Apply/ExportMallApplyByCondition?" + rqData;
    }

    var handleFancybox = function () {
        if (!jQuery.fancybox) {
            return;
        }

        if (jQuery(".fancybox-button").size() > 0) {
            jQuery(".fancybox-button").fancybox({
                groupAttr: 'data-rel',
                prevEffect: 'none',
                nextEffect: 'none',
                closeBtn: true,
                helpers: {
                    title: {
                        type: 'inside'
                    }
                }
            });
        }
    }

    //完成券编号和券名称的自动补全,暂不考虑做更详细的封装
    function initAutoComplete(complete) {
        complete.input.select2({
            ajax: {
                url: complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.data };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    };
    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //初始化券编号
        initAutoComplete({
            input: $("#RuleNo"),
            url: Menu.siteUrl_CardVoucherMP + "/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.ruleno == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.ruleno;
                }
                var markup = repo.ruleno + "[" + repo.name + "]";;
                return markup;
            },
            formatSelection: function (repo) {
                $("#RuleNo").val(repo.ruleno);
                if (repo.id != "-1") {
                    $("#s2id_CouponName").find(".select2-chosen").text(repo.name);
                    $("#CouponName").val(repo.name);
                } else {
                    $("#s2id_CouponName").find(".select2-chosen").text("");
                    $("#CouponName").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化商户
        initAutoComplete({
            input: $("#MarketingProduct"),
            url: "/XCWY/SearchMarketingProductByKey",
            data: function (params) {
                return {
                    "Name": params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    mainPrjID: $("#PrjMainID").val()
                };
            },
            formatResult: function (repo) {
                if (repo.id == "") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                console.log(repo)
                if (repo.id == "") {
                    $("#MarketingProduct").val("");
                }
                return repo.name;
            }
        });

        //初始化券名称
        initAutoComplete({
            input: $("#CouponName"),
            url: Menu.siteUrl_CardVoucherMP + "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name + "[" + repo.ruleno + "]";
                return markup;
            },
            formatSelection: function (repo) {
                $("#CouponName").val(repo.name);
                if (repo.id != "-1") {
                    $("#s2id_RuleNo").find(".select2-chosen").text(repo.ruleno);
                    $("#RuleNo").val(repo.ruleno);
                } else {
                    $("#s2id_RuleNo").find(".select2-chosen").text("");
                    $("#RuleNo").val("");
                }
                return repo.name;
            }
        });
    }

    var changeStatus = function (id, status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if (confirm(msg)) {
            $.ajax({
                url: "/XCWY/UpdateRelatedCouponStatus",
                type: "POST",
                data: { id: id, status: status },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getRelateedList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var refreshBindCoupon = function (id) {
        if (confirm("请确认是否重新生成数据?")) {
            $.ajax({
                url: "/XCWY/RefreshBindCoupon",
                type: "POST",
                data: { id: id },
                success: function (res) {
                    if (res.success) {
                        App.showTips(res.message, 2500, function () {

                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }

    }

    var refreshUploadVerifyData = function (id) {
        $('#importModal').modal('show');
        $("#bindID").val(id)
        $('#modal_file').data('uploadifive').settings.formData = { mallid, bid: $("#bindID").val() };
    }

    function uploadifive(formData) {
        $('#modal_file').uploadifive({
            'auto': true,
            'multi': false,
            'buttonText': "选择Excel文件并导入",
            'buttonClass': 'button-size',//自定义样式
            'width': 135,
            'height': 38,
            //'queueID': ,
            //'fileType':'*.xls',
            'removeCompleted': true,
            'formData': formData,
            'uploadScript': '/xcwy/ImportVerifyCoupons?mallid=' + mallid,
            'onSelect': function () {
            },
            'onError': function () {
                if (arguments[3] != null) {
                    window.alert('上传错误请重试，代码：' + arguments[3].info);
                }
            },
            'onUploadComplete': function (file, data) {
                if (data != null) {
                    data = JSON.parse(data);
                    if (data.Success) {
                        if (data.err) {
                            App.showTips("导入失败-" + data.err, 5000);
                            var html = "";
                            $(data.data).each(function () {
                                html += this + "<br />";
                            })
                            $('#modal_err').html(html);
                        }
                        else {
                            App.showTips("数据导入中,请5分钟后查验", 3000, function () {
                                $('#importModal').modal('hide');
                            });

                        }
                    }
                    else {
                        App.showTips("导入失败-" + data.err, 5000);
                    }
                }
            }
        });
    };

    return {
        init: function () {
            Initial();
            initAutoCompleteForPage();
            getRelateedList()
        },
        getRelateedList: getRelateedList,
        ChangeStatus: changeStatus,
        RefreshBindCoupon: refreshBindCoupon,
        refreshUploadVerifyData: refreshUploadVerifyData
    };

}();