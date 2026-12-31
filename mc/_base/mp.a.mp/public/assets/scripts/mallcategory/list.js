;
var List = function () {
    var form = $('#formTheAllCategory');
    var formOrder = $("#formOrder");

    var pageIndex = 1;

    //获取分页列表
    var getMallCategoryList = function (pageIndex0) {

        pageIndex = pageIndex0 || 1;

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            name: $("#name").val(),
            parentCode: $("#level1").val(),
            level: $("#categorylevel").val(),
            pageIndex: pageIndex,
            pageSize: App.PageSize
        };
        
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/mallCategory/pageMallCategories",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d) {
                        var categories = res.d.data || [];
                        categories.forEach(function (item) {
                            item.formatIcon = item.Icon ? formatImgUrl(item.Icon) : '';
                        });

                        var template = $('#MallCategoryListTemplate').html();
                        var strHtml = nunjucks.renderString(template, {
                            mallCategoryList: categories,
                            parentCategoryNames: window.mallCategoryParentNames || {}
                        });
                        $('#tbMallCategoryList').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: postData.pageIndex,
                            pageSize: postData.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getMallCategoryList({0})"
                        });
                        
                        // 处理权限控制
                        $('[data-permission-cell]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });
                    } else {
                        App.showTips(res.e || '获取业态列表失败');
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('获取业态列表失败，请重试!');
            }
        });
    }

    //执行启用操作
    var changeEnabledStatus = function (name,id) {
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click",function () {
            var rqData = {
                categoryId: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/mallCategory/enableMallCategory",
                success: function (res) {
                    App.showTips(res.m === 1 ? "启用成功！" : (res.e || '启用失败'));
                    if (res.m === 1) getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (name,id) {
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click",function () {
            var rqData = {
                categoryId: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/mallCategory/disableMallCategory",
                success: function (res) {
                    App.showTips(res.m === 1 ? "禁用成功！" : (res.e || '禁用失败'));
                    if (res.m === 1) getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

    //执行删除操作
    var deleteMallCategory = function (name,id) {
        $('#divConfirm').modal('show');
        $('#deletetip').html(name);
        $("#btnConfirm").off('click.mallCategoryDelete').one('click.mallCategoryDelete', function () {
            var rqData = {
                categoryId: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/mallCategory/deleteMallCategory",
                success: function (res) {
                    App.showTips(res.m === 1 ? "删除成功！" : (res.e || '删除失败'));
                    if (res.m === 1) getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        });
    }


    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            categoryId: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/mallCategory/changeMallCategoryStatus",
            success: function (res) {
                if (res.m === 1) {
                    getMallCategoryList(pageIndex);
                } else {
                    App.showTips(res.e || '状态修改失败，请重试!');
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

    }

    //查询当前项目业态
    var getMallCategory = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallId: $("#mallID").val(),
        };

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/mallCategory/checkMallCategoriesExist",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.m === 1) {
                        if (res.d && res.d.success === 1) {
                            $("#divShowCopy").modal("show");
                        }
                        else {
                            if (confirm("确认要复制吗？")) {
                                mallCategoryCopy(0);
                            }
                        }
                    } else {
                        App.showTips(res.e || '检查失败');
                    }
                }
            },
            error: function (res) {
                App.showTips('检查失败，请重试!');
            }
        });
    }

    //复制猫酷业态
    var mallCategoryCopy = function (isDelete) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallID: $("#mallID").val(),
            isDelete: isDelete,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/MallCategory/Copy",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.m === 1 ? "复制成功！" : res.e, 1500, function () {
                    window.location.reload();
                });
            },
            error: function (res) {
                App.showTips('复制失败，请重试!');
            }
        });
    }

    //提交页面—配置【全部】图标
    var postEditAllIcon = function () {
        if (form.validate().form()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var rqData = {
                mallId: Number($("#mallID").val()),
                icon: $("#c_Icon").val()
            };
            $.ajax({
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(rqData),
                url: "/api/mp/mallCategory/saveAllMallCategoryIcon",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.m === 1) {
                        $("#divEditAllIcon").modal("hide");
                        App.showTips("保存成功！", 1500, function () {
                            getMallCategoryList(pageIndex);
                        });
                    } else {
                        App.showTips(res.e || '保存失败');
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //配置【全部】图标
    var editAllIcon = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallId: $("#mallID").val(),
        };

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/mallCategory/getAllMallCategoryIcon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.m === 1 && res.d) {
                        $("#c_Icon").val(res.d.iconUrl || '');
                        $("#photoUrl").attr("src", res.d.iconUrl
                            ? formatImgUrl(res.d.iconUrl)
                            : (App.FullDefaultSrc || '/a/mp/assets/img/default-category-icon.png'));
                        $("#divEditAllIcon").modal("show");
                    } else {
                        App.showTips(res.e || '加载配置失败');
                    }
                }
            },
            error: function (res) {
                App.showTips('加载配置失败，请重试!');
            }
        });
    }

    //修改排序权重
    var showChangeRank = function (id, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(id);
        });
    }

    //编辑排序权重
    var doChangeRank = function (id) {

        if (formOrder.validate().form()) {

            var postData = {
                categoryId: id,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/mp/mallCategory/changeMallCategoryRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips("排序权重修改成功！");
                            getMallCategoryList(pageIndex);
                            $("#divShowRank").modal("hide");
                        } else {
                            App.showTips(res.e || '修改失败');
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //处理上传
    var handleUploadify = function () {
        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                    window.alert("图片格式不正确！");
                    return false;
                }
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 60 || ph != 60) {
                            var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#c_Icon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", App.FullDefaultSrc || '/a/mp/assets/img/default-category-icon.png');
            $("#c_Icon").val("");
        });
    }

    //导出
    var exportMallCategoryList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            name: $("#name").val(),
            parentCode: $("#level1").val(),
            level: $("#categorylevel").val()
        };

        fetch("/api/mp/mallCategory/exportMallCategories", {
            method: "POST",
            body: new URLSearchParams(rqData),
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            }
        })
        .then(response => {
            if (!response.ok) {
                throw new Error('导出失败');
            }
            if (!response.headers.get('Content-Type')?.includes('spreadsheetml')) {
                return response.text().then(function (message) {
                    throw new Error(message || '没有可以导出的数据');
                });
            }
            // 从响应头获取文件名，如果没有则使用默认名
            var contentDisposition = response.headers.get('Content-Disposition');
            var filename = 'export.xlsx';
            if (contentDisposition) {
                var filenameMatch = contentDisposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
                if (filenameMatch && filenameMatch[1]) {
                    filename = decodeURIComponent(filenameMatch[1].replace(/['"]/g, ''));
                }
            }
            return response.blob().then(blob => ({ blob, filename }));
        })
        .then(({ blob, filename }) => {
            App.unblockUI(pageContent);
            // 创建下载链接
            var url = window.URL.createObjectURL(blob);
            var a = document.createElement('a');
            a.href = url;
            a.download = filename;
            document.body.appendChild(a);
            a.click();
            window.URL.revokeObjectURL(url);
            document.body.removeChild(a);
        })
        .catch(function (error) {
            App.unblockUI(pageContent);
            App.showTips(error.message || '导出失败，请重试!');
        });
    }

    var handleECard = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        $('#name').keypress(function (e) {
            if (e.which == 13) {
                getMallCategoryList();
            }
        });

        $("#btnSearch").click(function () {
            getMallCategoryList();
        });

        $("#btnPostCopy").click(function () {
            $("#divShowCopy").modal("hide");
            var isDelete = $('input:radio[name="RdCopy"]:checked').val();

            mallCategoryCopy(isDelete);
        });

        $("#btnPostEditAllIcon").click(function () {
            postEditAllIcon();
        });

        $('#c_Color').colorpicker({
            format: 'hex'
        });

        $("#btnExport").click(function () {
            exportMallCategoryList();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //c_Name: {
                //    required: true
                //}
            },

            messages: {
                //c_Name: {
                //    required: "请输入显示名称"
                //}
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        formOrder.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    digits: true,
                    required: true,
                    maxlength:9
                }
            },

            messages: {
                Rank: {
                    digits: "请输入不小于0的整数",
                    required: "请输入排序权重",
                    maxlength:"最长输入9位"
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

        var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4);
        $("#spanTips_photoUrl").html("1."+tips);
    }

    return {
        init: function () {
            handleECard();
            handleUploadify();
            getMallCategoryList();
            window.changeStatus = changeStatus;
            window.showChangeRank = showChangeRank;
        },

        getMallCategoryList: getMallCategoryList,
        getMallCategory: getMallCategory,
        mallCategoryCopy: mallCategoryCopy,
        editAllIcon: editAllIcon,
        postEditAllIcon: postEditAllIcon,
        deleteMallCategory: deleteMallCategory,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
    };

}();
