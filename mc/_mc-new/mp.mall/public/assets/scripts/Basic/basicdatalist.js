
var BasicDataList = function () {
    var form = $('#formBasicDict');
    var isEdit = false;
    var isFirst = true;

    //新增
    var addBasicData = function () {
        var nodeLevel = $("#NodeLevel").val();
        //if (nodeLevel >= 2) {
        //    App.showTips("字典分类不能超过两级，无法添加！", 2500);
        //}
        //else {
            form.validate().resetForm();
            isEdit = false;
            clearText();
            if (nodeLevel == 1) {
                var postData = {
                    parentId: $("#ParentID").val(),
                    jsFunc: "LoadGrid",
                    pageIndex: 1,
                    //pageSize: App.PageSize //App.PageSize大小仅仅只有10
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/api/mp/Basic/BasicGetMaxCode",
                    success: function (res) {
                        if (typeof res === 'object' && res.m === 1 && res.d) {
                            $('#Code').val(res.d);
                            //document.getElementById("EditCode").style.visibility = "hidden";
                        } else if (typeof res === 'string') {
                            $('#Code').val(res);
                        } else {
                            $('#Code').val("1")
                        }

                    },
                    error: function (res) {
                        ;
                    }
                });
            }
            $('#divShowBasicDict').modal('show');
        }
    //}

    //编辑
    var editBasicData = function (elem) {
        var nodeLevel = $("#NodeLevel").val();
        form.validate().resetForm();
        isEdit = true;
        editTr = $(elem).parents("tr");

        var BasicDict = {
            ID: $(editTr).find('span[data-name="ID"]').text(),
            Name: $(editTr).find('span[data-name="Name"]').text(),
            SortNum: $(editTr).find('span[data-name="SortNum"]').text(),
            Desc: $(editTr).find('span[data-name="Desc"]').text(),
            Code: $(editTr).find('span[data-name="Code"]').text()
        };

        $("#ID").val(BasicDict.ID);
        $("#Name").val(BasicDict.Name);
        $("#OldName").val(BasicDict.Name);
        $("#SortNum").val(BasicDict.SortNum);
        $("#Desc").val(BasicDict.Desc);
        $("#Code").val(BasicDict.Code);
        $("#OldCode").val(BasicDict.Code);
        if (nodeLevel == 1) {
            document.getElementById("EditCode").style.visibility = "hidden";
        } else if (nodeLevel == 0) {
            document.getElementById("EditCode").style.visibility = "";
        }
        
        $('#divShowBasicDict').modal('show');
    }
    //删除
    var delBasicData = function (id) {
        if (confirm("确认要删除？")) {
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
            url: "/api/mp/Basic/UpdateStatus",
            success: function (res) {
                if (typeof res === 'object' && res.m === 1) {
                    LoadGrid();
                    LoadTree();
                } else if (typeof res === 'boolean' && res == true) {
                    LoadGrid();
                    LoadTree();
                } else {
                    App.showTips(res.Message || '操作失败');
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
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
            var postData = {
                postData: encodeURIComponent(JSON.stringify(formData)),
                similarCode: similarCode,
                similarName: similarName,
            };
            $.ajax({
                type: "POST",
                async: false,
                data: postData,
                url: "/api/mp/Basic/BasicDataDoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (typeof res === 'object' && res.m === 1 && res.d) {
                        if (res.d.success) {
                            $('#divShowBasicDict').modal('hide');
                            App.showTips("保存成功！", 1500, function () {
                                //添加或编辑Tree Node
                                if (res.d.backBasicDict != null && isEdit == false)//新增
                                {
                                    InsertNode(res.d.backBasicDict.ID, res.d.backBasicDict.Name, res.d.backBasicDict.ParentID);
                                }
                                if (res.d.backBasicDict != null && isEdit == true)//编辑
                                {
                                    EditNode(res.d.backBasicDict.ID, res.d.backBasicDict.Name, res.d.backBasicDict.ParentID);
                                }
                                //加载列表
                                LoadGrid();
                            });
                        }
                        else {
                            App.showTips(res.d.err, 2500);
                        }
                    } else if (typeof res === 'object' && res.success) {
                        // 兼容旧格式
                        $('#divShowBasicDict').modal('hide');
                        App.showTips("保存成功！", 1500, function () {
                            if (res.backBasicDict != null && isEdit == false)//新增
                            {
                                InsertNode(res.backBasicDict.ID, res.backBasicDict.Name, res.backBasicDict.ParentID);
                            }
                            if (res.backBasicDict != null && isEdit == true)//编辑
                            {
                                EditNode(res.backBasicDict.ID, res.backBasicDict.Name, res.backBasicDict.ParentID);
                            }
                            LoadGrid();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //保存当前分类顺序
    var saveBasicDictSortData = function () {

        var pageContent = $('#divList');
        var array = new Array();

        $("#tableBasicDict tbody tr").each(function (i, item) {
            if ($(item).find('span[data-name="ID"]').text() != "") {
                var BasicDict = {
                    ID: $(item).find('span[data-name="ID"]').text(),
                    Name: $(item).find('span[data-name="Name"]').text(),
                    SortNum: $(item).find('span[data-name="SortNum"]').text(),
                };

                array.push(BasicDict);
            }
        });

        //如果数据为空则不处理
        if (array.length > 0) {
            var postDatas = {
                postData: JSON.stringify(array)
            }

            $.ajax({
                type: "POST",
                async: false,
                data: postDatas,
                url: "/api/mp/Basic/BasicDataSortSave",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (typeof res === 'object' && res.m === 1 && res.d) {
                        if (res.d.success) {
                            App.showTips("保存成功！", 1500, function () {
                                //加载列表
                                RefreshTree();
                            });
                        }
                        else {
                            App.showTips(res.d.err, 2500);
                        }
                    } else if (typeof res === 'object' && res.success) {
                        // 兼容旧格式
                        App.showTips("保存成功！", 1500, function () {
                            RefreshTree();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试！');
                }
            });
        }
        else {
            App.unblockUI(pageContent);

            App.showTips('分类列表中没有需要保存的数据！');
        }
    }

    //清空数据
    var clearText = function () {
        $("#ID").val(0);
        $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
        $("#Photo").val("");
        $("#Name").val("");
        $("#SortNum").val("1");
        $("#Status").val(1);
        $("#Desc").val("");
        $("#Code").val("");
        document.getElementById("EditCode").style.visibility = "visible";
    }

    //加载商品分类数据
    var LoadGrid = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            parentId: $("#ParentID").val(),
            jsFunc: "LoadGrid",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            //pageSize: App.PageSize //App.PageSize大小仅仅只有10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Basic/BasicDataListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                    // JSON格式数据，使用Nunjucks模板渲染
                    var template = $('#BasicDataListTemplate').html();
                    var strHtml = nunjucks.renderString(template, {data:res.d.data});
                    $('#divList').html(strHtml);
                    
                    // 初始化拖拽排序
                    $('.listPosAct').listPos();
                } else if (typeof res === 'string') {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //action
                fixedTableColumn('', '', '2');
            },
            error: function (res) {
                ;
            }
        });
    }



    /*----------------ZTREE Begin-----------------*/
    var zTree1;
    var setting;
    var treeNodes;

    //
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


    var LoadTree = function () {
        $.ajax({
            async: true,
            type: 'POST',
            url: "/api/mp/Basic/GetBasicDataTree",
            success: function (data) { //请求成功后处理函数。    
                treeNodes = data;   //把后台封装好的简单Json格式赋给treeNodes  
                $.fn.zTree.init($("#divBasicDictTree"), setting, treeNodes);
                var treeObj = $.fn.zTree.getZTreeObj("divBasicDictTree");
                var nodes = treeObj.getNodes();
                if (nodes.length > 0) {
                    treeObj.selectNode(nodes[0]);
                }

            },
            error: function () {//请求失败处理函数  
                App.showTips("请求失败");
            }
        });
    }

    //OnClick
    var zTreeOnClick = function (event, treeId, treeNode) {
        zTree1 = $.fn.zTree.getZTreeObj(treeId);
        if (treeNode.level == 0 && treeNode.open) {
        }
        else {
            zTree1.expandNode(treeNode);
        }
        //
        $("#NodeLevel").val(treeNode.level);
        //
        $("#ParentID").val(treeNode.id);
        $("#Code").val(treeNode.Code);
        LoadGrid(1);
    }

    //Add Node
    var InsertNode = function (typeId, name, pareId) {
        zTree1 = $.fn.zTree.getZTreeObj("divBasicDictTree");

        var newNode;
        if (pareId == 0) {
            var newNode = { id: typeId, name: name, pareId: pareId, isParent: true };
        }
        else {
            var newNode = { id: typeId, name: name, pareId: pareId };
        }
        var parentNode = zTree1.getNodeByParam("id", pareId, null);
        zTree1.addNodes(parentNode, newNode);
    }

    // Edit Node
    var EditNode = function (typeId, name, pareId) {
        zTree1 = $.fn.zTree.getZTreeObj("divBasicDictTree");
        var node = zTree1.getNodeByParam("id", typeId, null);
        node.name = name;
        zTree1.updateNode(node);
    }

    //Get Select Node
    var GetSelectNode = function () {
        var zT = $.fn.zTree.getZTreeObj("divBasicDictTree");
        if (zT.getSelectedNodes()[0]) {
            var nodes = zT.getSelectedNodes()[0];
            return nodes.id;
        }
        else {
            return 0;
        }
    }

    var RefreshTree = function () {
        LoadTree();
        $("#ParentID").val(0);
        LoadGrid(1);
    }
    /*----------------ZTREE END-----------------*/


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
                    required: true
                   
                },
                SortNum: {
                    required: true
                },
                Desc: {
                    required: true
                },
                Code: {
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
                    required: "请输入Code",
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


        $('#btnRemovePhoto').click(function () {
            $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#Photo").val('');
        });

        $('#btnSave').click(function () {
            postData();//单商户
        });


    }


    return {
        init: function () {
            handleEdit();
            LoadTree();//加载Tree
            LoadGrid();//加载List

            window.LoadTree = LoadTree;
            window.LoadGrid = LoadGrid;
            window.RefreshTree = RefreshTree;
            window.addBasicData = addBasicData;
            window.editBasicData = editBasicData;
            window.delBasicData = delBasicData;
            window.postData = postData;
            window.saveBasicData = saveBasicDictSortData;
        }
    };
}();



