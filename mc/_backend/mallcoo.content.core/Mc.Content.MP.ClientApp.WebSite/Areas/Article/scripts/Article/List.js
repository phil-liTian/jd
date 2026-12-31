var ArticleList = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "ArticleList.getList",
            keyword: $("#Keyword").val() || "",
            mallId: $("#MallID").val(),
            categoryId: $("#Category").val(),
            subCategoryId: $("#SubCategory").val(),
            status: $("#Status").val(),
            publishStartTime: $("#StartTime").val(),
            publishEndTime: $("#EndTime").val(),
            creator: $("#Creator").val(),
            sortBy: sortBy,
            sortDirection : sortDirection
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Article/Article/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var ForzenArticle = function (articleId) {

        if (confirm("确认要冻结此文吗？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Article/Article/FrozenArticle",
                data: { articleId: articleId },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('内容已冻结');
                        getList();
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
        }
    }

    var formRank = $("#formRank");
    var handleForm = function () {
        var error = $('.alert-danger', formRank);
        var success = $('.alert-success', formRank);

        formRank.validate({
            errorElement: 'span',
            erroeClass: 'help-block',
            focusInvalid: true,
            ignore: '',
            rules: {
                Rank: {
                    number: true,
                    required: true
                }
            },
            messages: {
                Rank: {
                    number: "请输入数字",
                    required: "请输入排序权重"
                }
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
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

        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    language: 'cn'
        //});

        $('#demo3').daterangepicker({
//            "autoApply": true,
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD",
            },
            "startDate": new Date(),
            "endDate": new Date(),
            // "startDate": "2017-02-01",
            //"endDate": "2017-02-20"
        }
      /*  , function (start, end, label) {
            $("#StartTime").val(start.format('YYYY-MM-DD'));
            $("#EndTime").val(end.format('YYYY-MM-DD'));
        }*/
        );

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            $("#StartTime").val(picker.startDate.format('YYYY-MM-DD'));
            $("#EndTime").val(picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $("#StartTime").val('');
            $("#EndTime").val('');
        });



        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
        });
    }

    var UpdateRank = function (articleId) {
        if (formRank.validate().form()) {
            $.ajax({
                url: "/Article/Article/UpdateRank",
                data: { articleId: articleId, rank: $("#Rank").val() },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('权重修改成功');
                        $("#divShowRank").modal("hide");
                        getList();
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
        }
    }

    var getSubCategory = function (mallId, parentId) {

        $("#SubCategory").html("");

        if (!parentId) {
            $("#SubCategory").val("");
            $("#SubCategory").append("<option value=''>全部</option><option value='0'>未归类</option>");
        }
        else {
            $.ajax({
                url: "/Article/ArticleCategory/GetSubCategory",
                type: "POST",
                data: { mallId: mallId, parentId: parentId },
                success: function (res) {
                    if (res.success && res.data.length > 0) {
                        $("#SubCategory").append("<option value=''>全部</option><option value='0'>未归类</option>");

                        $.each(res.data, function (index, item) {
                            $("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
                        });
                    } else {
                        $("#SubCategory").append("<option value=''>全部</option><option value='0'>未归类</option>");
                    }
                },
                error: function () {
                    App.showTips("获取二级分类列表失败");
                }
            });
        }
    }

    var showChangeRank = function (id, rank) {
        $("#Rank").val(rank);
        $('#divShowRank').modal('show');
        $("#btnPostRank").off().on('click', function () {
            UpdateRank(id);
        });
    }

    var sortBy = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortBy = name;

        getList();
    }

    var copyAddress = function (id) {
        debugger;
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("内容地址已复制到剪切板。");
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        showChangeRank: showChangeRank,
        ForzenArticle: ForzenArticle,
        getList: getList,
        toggleSort: toggleSort,
        copyAddress: copyAddress
    };
}();