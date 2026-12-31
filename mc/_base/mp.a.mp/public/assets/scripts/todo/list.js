
var TodoList = function () {
    var form = $('#formTodo');
    var isFirst = true;


    //编辑
    var editTodo = function (elem) {
        form.validate().resetForm();
        editTr = $(elem).parents("tr");
        $("#hxTitle").html("编辑待处理事项");
        var Todo = {
            ID: $(editTr).find('span[data-name="ID"]').text(),
            Name: $(editTr).find('span[data-name="Name"]').text(),
            Desc: $(editTr).find('span[data-name="Desc"]').text(),
            Code: $(editTr).find('span[data-name="Code"]').text(),
            Url: $(editTr).find('span[data-name="Url"]').text()
        };

        $("#ID").val(Todo.ID);
        $("#Name").val(Todo.Name);
        $("#OldName").val(Todo.Name);
        $("#Desc").val(Todo.Desc);
        $("#Code").val(Todo.Code);
        $("#OldCode").val(Todo.Code);
        $("#Url").val(Todo.Url);
        $('#divShowTodo').modal('show');
    }
    //删除
    var delTodo = function (id) {
        if (confirm("删除后将不能恢复,确删除该通知？")) {
            updateStatus(id);
        }
    }

    //执行删除操作
    var updateStatus = function (id) {
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Todo/UpdateStatus",
            success: function (res) {
                if (res == true) {
                    App.showTips("删除成功");
                    searchData();
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }

    //新增
    var addTodo = function () {
        form.validate().resetForm();
        $("#hxTitle").html("新增待处理事项");
        clearText();
        $('#divShowTodo').modal('show');
    }

    $('#btnConfirm').click(function () {
        if (isFirst) {
            isFirst = false;
            postData();
            isFirst = true;
        }
    });

    //新增、编辑
    var postData = function () {      
        if (form.validate().form()) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            var similarCode = false;
            var similarName = false;
            if (formData.Code == formData.OldCode) {
                similarCode = true;
            }
            if (formData.Name == formData.OldName) {
                similarName = true;
            }
            // encodeURIComponent(JSON.stringify(formData))
            var postData = {
                postData: formData,
                similarCode: similarCode,
                similarName: similarName,
            };
            $.ajax({
                type: "POST",
                async: false,
                data: JSON.stringify(postData),
                contentType: "application/json",
                url: "/api/mp/Todo/TodoDoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            $('#divShowTodo').modal('hide');
                            App.showTips("保存成功！", 1500, function () {
                                edit = true;
                                //加载列表
                                searchData();
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips(res.msg, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }


    //清空数据
    var clearText = function () {
        $("#ID").val(0);
        $("#Name").val("");
        $("#Desc").val("");
        $("#Code").val("");
        $("#Url").val("");
    }

    var searchData = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            parentId: $("#ParentID").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
        };

        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/Todo/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#TodoListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#divList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex || 1,
                            pageSize: res.d.pageSize || 20,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });

                        // 处理权限控制
                        $('[data-permission-cell]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据</td></tr></tbody></table></div>');
                }

            },
            error: function (res) {
                App.showTips('加载失败，请重试!', 2500);
            }
        });
    }
    setting = {
        view: {
            dblClickExpand: false,
            selectedMulti: false,
            showLine: true,
            showIcon: true
        },
        data: {
            key: {
                title: "name"
            },
            simpleData: {
                enable: true,
                idKey: "id",
                pIdKey: "pareId"
            }
        },
        callback: {
            onClick: function (event, treeId, treeNode) {
                zTreeOnClick(event, treeId, treeNode);
            }
        }
    };




    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                },
                SortNum: {
                    required: true
                },
                Desc: {
                    required: true
                },
                Code: {
                    required: true,
                },
                Url: {
                    required: true,
                }
            },
            messages: {
                Name: {
                    required: "请输入分类名称",
                    remote: "该分类已存在",
                },
                SortNum: {
                    required: "请输入排序权重",
                },
                Desc: {
                    required: "请输入分类描述",
                },
                Code: {
                    required: "请选择所属类型",
                },
                Url: {
                    required: "请输入跳转链接",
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

        $('#btnSave').click(function () {
            postData();//单商户
        });

    }


    return {
        init: function () {
            handleEdit();
            searchData();//加载List
            window.searchData = searchData;
            window.editTodo = editTodo;
            window.delTodo = delTodo;
            window.postData = postData;
            window.addTodo = addTodo;
        }
    };
}();