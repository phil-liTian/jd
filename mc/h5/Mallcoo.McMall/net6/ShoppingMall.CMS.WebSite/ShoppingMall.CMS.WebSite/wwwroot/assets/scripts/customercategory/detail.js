var ProductChosenCategoryList = function () {
    var formCategory = $('#formCategory');
    var formItem = $('#formItem');
    var maxNodeLevel = 1;   //商品分类最大支持层级数

    //新增分类
    var addCategory = function () {

        var nodeLevel = $("#NodeLevel").val();
        if (nodeLevel >= maxNodeLevel) {
            App.showTips("所选的分类下不允许添加子类。（分类层级不能超过" + maxNodeLevel + "级）", 1000);
            return;
        }

        $("#C_ID").val("0");
        $("#ContentType").val("");
        toggleContentType();
        $("#ContentType").attr("disabled", false);
        $("#btnDelCategory").hide();
        $('#divEditHeader').show();
        $('#divCaption').html('<i class="icon-reorder"></i>新增分类');
        $('#divItemEdit').hide();

        if ($('#divCategoryEdit').is(':hidden')) {
            $('#divCategoryEdit').show();
        } else {
            $('#divCategoryEdit').hide();
        }

        formCategory.validate().resetForm();
        //formCategory.validate().form();
    }

    //点击“选择”按钮，显示商品/品牌检索列表
    var showItemModalClick = function () {

        //判断当前item是商品还是品牌
        if ($("#I_ContentType").val() == "1") {
            if ($('#lblSelTitle').html() != '选择商品') {
                $('#list').html("");
            }
            $('#lblSelTitle').html('选择商品');
            $('#keyword').attr('placeholder', "商品编码、商品名称");
        } else if ($("#I_ContentType").val() == "2") {
            if ($('#lblSelTitle').html() != '选择品牌') {
                $('#list').html("");
            }
            $('#lblSelTitle').html('选择品牌');
            $('#keyword').attr('placeholder', "品牌名称、英文名、拼音");
        }

    }

    //新增商品/品牌
    var addItem = function () {

        if ($("#ContentType").val() == "1") {
            $('#divCaption').html('<i class="icon-reorder"></i>新增商品');
            $('#lblI_CodeCaption').html('商品编码：<span class="required">*</span>');
            $('#lblI_NameCaption').html('商品名称：<span class="required">*</span>');
            $('#divMarketPrice').show();
            $('#divPrice').show();
        } else if ($("#ContentType").val() == "2") {
            $('#divCaption').html('<i class="icon-reorder"></i>新增品牌');
            $('#lblI_CodeCaption').html('英文名：');
            $('#lblI_NameCaption').html('品牌名称：<span class="required">*</span>');
            $('#divMarketPrice').hide();
            $('#divPrice').hide();
        }
        $("#I_ContentType").val($("#ContentType").val());

        var nodeLevel = $("#NodeLevel").val();
        if (nodeLevel != maxNodeLevel) {
            App.showTips("必须选中一个" + maxNodeLevel + "级分类，才允许新增商品！", 1000);
            return;
        }

        $("#I_ID").val("0");
        $("#btnDelItem").hide();
        $('#divEditHeader').show();

        $("#I_ItemID").val("0");
        $("#I_Price").val("");
        $('#lblI_Price').html("");
        $('#lblI_Code').html("");
        $('#lblI_Name').html("");
        $('#I_Code').val("");
        $('#I_Name').val("");

        if ($("#IsDisplayOnIndex").is(':checked') == true) {
            $("#IsDisplayOnIndex").click();
        }
        //toggleIsDisplayOnIndex();
        $('#I_Title').val("");
        $('#I_ModelTitle').val("");
        $("#imgPhoto").attr("src", "");
        $("#I_Photo").val('');
        $('#divCategoryEdit').hide();

        if ($('#divItemEdit').is(':hidden')) {
            $('#divItemEdit').show();
        } else {
            $('#divItemEdit').hide();
        }

        formItem.validate().resetForm();
    }

    //编辑分类
    var editCategory = function () {

        var pageContent = $('#formCategory');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#C_ID").val(),
            mallId: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Chosen/GetChosenCategory",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.model != null) {
                    $("#C_Name").val(res.model.Name);
                    $("#C_ParentID").val(res.model.ParentID);
                    $("#ContentType").val(res.model.ContentType);
                    toggleContentType();
                    $("#ContentType").attr("disabled", true);
                    $("#DisplayType").val(res.model.DisplayType);
                    $("#oldDisplayType").val(res.model.DisplayType);
                    //“显示方式”对应的图片
                    $(".CategoryPhoto").hide();
                    $("#displayTypephoto" + $("#DisplayType").val()).show();
                    //
                    $("#I_CategoryID").val(res.model.ID);        //供商品/品牌新增使用
                    $("#I_CategoryName").val(res.model.Name);    //供商品/品牌新增使用
                }
            },
            error: function (res) {
            }
        });
    }

    //编辑商品/品牌
    var editItem = function () {

        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#I_ID").val(),
            mallId: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Chosen/GetItemChosen",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.model != null) {
                    $("#I_CategoryID").val(res.model.CategoryID);
                    $("#I_CategoryName").val(res.model.CategoryName);
                    $("#I_ItemID").val(res.model.ItemID);
                    $("#I_ContentType").val(res.model.ContentType);
                    $("#I_Price").val(res.model.Price);
                    if (res.model.Price != null) {
                        $('#lblI_Price').html(res.model.Price.toFixed(2));
                    }
                    if (res.model.ContentType == "1") {
                        $('#divCaption').html('<i class="icon-reorder"></i>编辑商品');
                        $('#divMarketPrice').show();
                        $('#divPrice').show();
                        $('#lblI_CodeCaption').html('商品编码：<span class="required">*</span>');
                        $('#lblI_NameCaption').html('商品名称：<span class="required">*</span>');
                    } else if (res.model.ContentType == "2") {
                        $('#divCaption').html('<i class="icon-reorder"></i>编辑品牌');
                        $('#lblI_CodeCaption').html('英文名：');
                        $('#lblI_NameCaption').html('品牌名称：<span class="required">*</span>');
                        $('#divMarketPrice').hide();
                        $('#divPrice').hide();
                    }
                    $("#lblI_Code").html(res.model.Code);
                    $("#lblI_Name").html(res.model.Name);
                    $("#I_Code").val(res.model.Code);
                    $("#I_Name").val(res.model.Name);
                    if (res.model.IsDisplayOnIndex != $("#IsDisplayOnIndex").is(':checked')) {
                        $("#IsDisplayOnIndex").click();
                    }
                    //toggleIsDisplayOnIndex();
                    $('#I_Title').val(res.model.Title);
                    $("#I_ModelTitle").val(res.model.ModelTitle);
                    $("#I_Photo").val(res.model.Photo);
                    if (res.model.Photo != null && res.model.Photo != "") {
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/mc/" + App.getNewImage(res.model.Photo, 200, 1));
                    } else {
                        $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //调整分类节点顺序
    var ChangeCategorySort = function (node1, node2,type) {

        var result = false;
        var pageContent = $('#formCategory');
        App.blockUI(pageContent, false);

        var postData = {
            id1: node1.id,
            id2: node2.id,
            type:type
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Chosen/ChangeCategorySort",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.result == true) {
                    result = res.result;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

        if (result == false) {
            App.showTips('处理失败');
        }
        return result;
    }

    //调整分类节点顺序
    var ChangeItemSort = function (node1, node2) {

        var result = false;
        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);

        var postData = {
            id1: node1.id.replace("item", ""),
            id2: node2.id.replace("item", "")
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Chosen/ChangeItemSort",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.result == true) {
                    result = res.result;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

        if (result == false) {
            App.showTips('处理失败');
        }
        return result;
    }

    //新增、编辑分类
    var postCategoryData = function () {

        if (formCategory.validate().form()) {

            var pageContent = $('#formCategory');
            App.blockUI(pageContent, false);

            var formData = formCategory.serializeObject();

            $.ajax({
                type: "POST",
                async: false,
                data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/Chosen/DoChosenCategoryEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips("保存成功！", 1500, function () {
                                //添加或编辑Tree Node
                                if (res.backCategory != null && $('#C_ID').val() <= "0")//新增
                                {
                                    InsertNode(res.backCategory.ID, "（" + (res.backCategory.ContentType == "1" ? "商品" : "品牌") + "） " + res.backCategory.Name, res.backCategory.ParentID);
                                    //新增之后清空录入项
                                    $('#C_Name').val("");
                                    $("#ContentType").val("");
                                    toggleContentType();
                                    $("#ContentType").attr("disabled", false);
                                    $('#DisplayType').val("");
                                    $("#oldDisplayType").val("");
                                    //“显示方式”对应的图片
                                    $(".CategoryPhoto").hide();
                                    $("#displayTypephoto" + $("#DisplayType").val()).show();
                                    window.location.reload();
                                }
                                if (res.backCategory != null && $('#C_ID').val() > "0")//编辑
                                {
                                    EditNode(res.backCategory.ID, "（" + (res.backCategory.ContentType == "1" ? "商品" : "品牌") + "） " + res.backCategory.Name, res.backCategory.ParentID);
                                    $("#oldDisplayType").val($('#DisplayType').val());
                                }

                            });
                        }
                        else {
                            App.showTips(res.err, 2500);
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

    //新增、编辑商品/品牌
    var postItemData = function () {

        if (formItem.validate().form()) {

            var pageContent = $('#formItem');
            App.blockUI(pageContent, false);

            var formData = formItem.serializeObject();
            formData.ContentType = $('#I_ContentType').val();

            $.ajax({
                type: "POST",
                async: false,
                data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/Chosen/DoItemChosenEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips("保存成功！", 1500, function () {
                                //添加或编辑Tree Node
                                if (res.backItem != null && $('#I_ID').val() <= "0")//新增
                                {
                                    window.location.href = "/Chosen/ProductChosenCategoryList?mallID=" + $('#MallID').val();

                                    //InsertNode("item" + res.backItem.ID, res.backItem.Code + " " + res.backItem.Name, res.backItem.CategoryID);
                                    ////新增之后清空录入项
                                    //$("#I_ItemID").val("0");
                                    //$("#I_Price").val("");
                                    //$('#lblI_Price').html("");
                                    //$('#lblI_Code').html("");
                                    //$('#lblI_Name').html("");
                                    //$('#I_Code').val("");
                                    //$('#I_Name').val("");
                                    //if ($("#IsDisplayOnIndex").is(':checked') == true) {
                                    //    $("#IsDisplayOnIndex").click();
                                    //}
                                    //$(".DisplayOnIndexConfig").hide();
                                    //$('#I_Title').val("");
                                    //$('#I_ModelTitle').val("");
                                    //$("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
                                    //$("#I_Photo").val('');
                                }
                                if (res.backItem != null && $('#I_ID').val() > "0")//编辑
                                {
                                    EditNode("item" + res.backItem.ID, res.backItem.Code + " " + res.backItem.Name, res.backItem.CategoryID);
                                }

                            });
                        }
                        else {
                            App.showTips(res.err, 2500);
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

    //搜索商品/品牌 未开始
    var searchItemData = function (pageIndex) {

        var postUrl = "";
        //判断当前item是商品还是品牌
        if ($("#I_ContentType").val() == "1") {
            postUrl = "/Chosen/ProductListView";
        } else if ($("#I_ContentType").val() == "2") {
            //postUrl = "/Chosen/BrandListView";
            postUrl = "/Chosen/ProductListView";
        }

        var pageContent = $('#list');
        //App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            keyword: $("#keyword").val(),
            jsFunc: "searchItemData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: postUrl,
            success: function (res) {
                //App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    var toggleContentType = function () {

        if ($("#ContentType").val() == "1") {
            $(".ShowForItem").show();
        } else {
            $(".ShowForItem").hide();

            //选择“商品”以外的内容类型时，将显示类型设置不选中任何值（也不等于""，这样在form提交时不会提交元素,为了暂不修改DisplayType为nullable，待UI确定在修改此逻辑）
            //$("#DisplayType").val("-999");

        }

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

        var postData = {
            mallId: $("#MallID").val()
        };
        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);
        $.ajax({
            async: true,
            type: 'POST',
            data: postData,
            url: "/Chosen/GetCategoryTree",
            success: function (data) {
                App.unblockUI(pageContent);
                treeNodes = data.Data;   //把后台封装好的简单Json格式赋给treeNodes  
                //var treeNodes = [
                //    { id: "1", pareId: 0, name: "（商品） 测试", open: false, isParent: true },
                //    { id: "2", pareId: 0, name: "（商品） 测试2", open: false, isParent: true },
                //    { id : "0", pareId : -1, name :"聚合分类", open : true, isParent : true }
                //];
                $.fn.zTree.init($("#divCategoryTree"), setting, treeNodes);
                var treeObj = $.fn.zTree.getZTreeObj("divCategoryTree");
                var nodes = treeObj.getNodes();
                if (nodes.length > 0) {
                    treeObj.selectNode(nodes[0]);
                }
            },
            error: function () {//请求失败处理函数  
                App.unblockUI(pageContent);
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
        //点击根节点
        if (treeNode.level == 0) {

            $("#C_ID").val("0");
            $("#I_ID").val("0");
            $("#C_ParentID").val("0");
            $("#I_CategoryID").val("0");
            $("#I_CategoryName").val("");
            $("#C_Name").val("");
            $("#ContentType").val("");
            toggleContentType();
            $("#ContentType").attr("disabled", false);
            $("#DisplayType").val("");
            $("#oldDisplayType").val("");
            //“显示方式”对应的图片
            $(".CategoryPhoto").hide();
            $("#displayTypephoto" + $("#DisplayType").val()).show();

            $('#divEditHeader').show();
            $('#divCaption').html('<i class="icon-reorder"></i>新增分类');
            $('#divItemEdit').hide();
            $('#divCategoryEdit').show();
            //显示删除按钮
            $("#btnDelCategory").hide();
            $("#btnDelItem").hide();

        } else if (treeNode.level == 1) {
            //点击一级节点
            $("#C_ID").val(treeNode.id);
            $("#I_ID").val("0");
            //加载编辑页面数据
            editCategory();

            $('#divEditHeader').show();
            $('#divCaption').html('<i class="icon-reorder"></i>编辑分类');
            $('#divItemEdit').hide();
            $('#divCategoryEdit').show();
            //显示删除按钮
            $("#btnDelCategory").show();
            $("#btnDelItem").hide();
            formCategory.validate().form();
        } else if (treeNode.level == 2) {
            //点击2级节点(商品/品牌)
            $("#I_ID").val(treeNode.id.replace("item", ""));
            editItem();

            $('#divEditHeader').show();
            $('#divItemEdit').show();
            $('#divCategoryEdit').hide();
            //显示删除按钮
            $("#btnDelItem").show();
            formItem.validate().form();
        }
    }

    //Add Node
    var InsertNode = function (nodeId, name, pareId) {
        zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");

        var newNode;
        if (pareId == 0) {
            var newNode = { id: nodeId, name: name, pareId: pareId, isParent: true };
        }
        else {
            var newNode = { id: nodeId, name: name, pareId: pareId };
        }
        var parentNode = zTree1.getNodeByParam("id", pareId, null);
        zTree1.addNodes(parentNode, newNode);
    }

    // Edit Node
    var EditNode = function (nodeId, name, pareId) {
        zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");
        var node = zTree1.getNodeByParam("id", nodeId, null);
        node.name = name;
        zTree1.updateNode(node);
    }

    // 上移
    var MoveUpNode = function () {

        if ($("#NodeLevel").val() == "0") {
            App.showTips('当前选中的是根节点');
            return;
        }

        if ($("#NodeLevel").val() == "1") {
            //商品分类
            zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");
            var node = zTree1.getNodeByParam("id", $("#C_ID").val(), null);
            var prenode = node.getPreNode();
            if (prenode != null) {
                if (ChangeCategorySort(prenode, node,"up") == true) {
                    zTree1.moveNode(prenode, node, "prev");
                }
            } else {
                App.showTips('不能上移');
            }
        } else if ($("#NodeLevel").val() == "2") {
            //商品/品牌
            zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");
            var node = zTree1.getNodeByParam("id", "item" + $("#I_ID").val(), null);
            var prenode = node.getPreNode();
            if (prenode != null) {
                if (ChangeItemSort(prenode, node) == true) {
                    zTree1.moveNode(prenode, node, "prev");
                }
            } else {
                App.showTips('不能上移');
            }
        }

    }

    // 下移
    var MoveDownNode = function () {

        if ($("#NodeLevel").val() == "0") {
            App.showTips('当前选中的是根节点');
            return;
        }

        if ($("#NodeLevel").val() == "1") {
            //商品分类
            zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");
            var node = zTree1.getNodeByParam("id", $("#C_ID").val(), null);
            var nextnode = node.getNextNode();
            if (nextnode != null) {
                if (ChangeCategorySort(nextnode, node,"down") == true) {
                    zTree1.moveNode(nextnode, node, "next");
                }
            } else {
                App.showTips('不能下移');
            }
        } else if ($("#NodeLevel").val() == "2") {
            //商品/品牌
            zTree1 = $.fn.zTree.getZTreeObj("divCategoryTree");
            var node = zTree1.getNodeByParam("id", "item" + $("#I_ID").val(), null);
            var nextnode = node.getNextNode();
            if (nextnode != null) {
                if (ChangeItemSort(nextnode, node) == true) {
                    zTree1.moveNode(nextnode, node, "next");
                }
            } else {
                App.showTips('不能下移');
            }
        }
    }

    //Get Select Node
    var GetSelectNode = function () {
        var zT = $.fn.zTree.getZTreeObj("divCategoryTree");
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
        $("#C_ParentID").val(0);
        $("#I_CategoryID").val(0);
        $("#I_CategoryName").val("");

    }
    /*----------------ZTREE END-----------------*/



    /*----------------商品管理 BEGIN -----------------*/

    var toggleIsDisplayOnIndex = function () {

        var isDisplayOnIndex = $("#IsDisplayOnIndex").is(":checked");
        if (isDisplayOnIndex) {
            $(".DisplayOnIndexConfig").show();
        } else {
            $(".DisplayOnIndexConfig").hide();
        }

    }

    /*----------------商品管理 END -----------------*/

    var handleUploadify = function () {
        var folder = "mc";

        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadify", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                    $("#I_Photo").val(folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //“选择”按钮
    var selectItem = function (itemId, code, name, price,photourl,url) {

        $("#I_ItemID").val(itemId);
        $("#I_Price").val(price);
        $("#lblI_Price").html(price);
        $('#lblI_Code').html(code);
        $('#lblI_Name').html(name);
        $('#I_Code').val(code);
        $('#I_Name').val(name);
        $("#imgPhoto").attr("src", photourl);
        $("#I_Photo").val(url);
        $('#itemSelectModal').modal("hide");
        $("#I_ModelTitle").val(name);
        $("#I_Title").val(name);
        formItem.validate().form();

    }

    var handleEdit = function () {
        var error = $('.alert-danger', formCategory);
        var success = $('.alert-success', formCategory);



        $('#btnRemovePhoto').click(function () {
            $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#I_Photo").val('');
        });

        $('#btnSaveCategory').click(function () {

            var nodeLevel = $("#NodeLevel").val();
            if ($('#C_ID').val() <= "0" && nodeLevel >= maxNodeLevel) {
                App.showTips("分类不能超过" + maxNodeLevel + "级，无法添加！", 1000);
                return;
            }

            postCategoryData();
        });

        $('#btnDelCategory').click(function () {

            if (window.confirm('确认删除该分类？')) {

                var result = false;
                var pageContent = $('#formCategory');
                App.blockUI(pageContent, false);

                var postData = {
                    id: $("#C_ID").val(),
                    mallId: $("#MallID").val()
                };
                $.ajax({
                    type: "POST",
                    async: false,
                    data: postData,
                    url: "/Chosen/DeleteCategory",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res.result == true) {
                            result = res.result;
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });

                if (result == false) {
                    App.showTips('删除失败');
                } else {
                    App.showTips('删除成功');
                    RefreshTree();
                    $('#divEditHeader').hide();
                    $("#NodeLevel").val("0");
                    //删除之后清空录入项
                    $("#C_ID").val("0");
                    $('#C_Name').val("");
                    $("#ContentType").val("");
                    toggleContentType();
                    $("#ContentType").attr("disabled", false);
                    $('#DisplayType').val("");
                    $("#oldDisplayType").val("");
                    //“显示方式”对应的图片
                    $(".CategoryPhoto").hide();
                    $("#displayTypephoto" + $("#DisplayType").val()).show();
                }
            }
        });

        $('#btnSaveItem').click(function () {

            var nodeLevel = $("#NodeLevel").val();
            if ($('#I_ID').val() <= "0" && nodeLevel != 1) {
                App.showTips("必须选中一个" + maxNodeLevel + "级分类，才允许新增商品！", 1000);
                return;
            }

            postItemData();
        });

        $('#btnDelItem').click(function () {

            if (window.confirm('确认删除该记录？')) {

                var result = false;
                var pageContent = $('#formItem');
                App.blockUI(pageContent, false);

                var postData = {
                    id: $("#I_ID").val(),
                    mallID: $("#MallID").val()
                };
                $.ajax({
                    type: "POST",
                    async: false,
                    data: postData,
                    url: "/Chosen/DeleteItem",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res.result == true) {
                            result = res.result;
                        }
                    },
                    error: function (res) { 
                        App.unblockUI(pageContent);
                    }
                });

                if (result == false) {
                    App.showTips('删除失败');
                } else {
                    App.showTips('删除成功');
                    RefreshTree();
                    $('#divEditHeader').hide();
                    //删除之后清空录入项
                    $('#I_ID').val("0");
                    $("#I_ItemID").val("0");
                    $("#I_Price").val("");
                    $('#lblI_Price').html("");
                    $('#lblI_Code').html("");
                    $('#lblI_Name').html("");
                    $('#I_Code').val("");
                    $('#I_Name').val("");
                    if ($("#IsDisplayOnIndex").is(':checked') == true) {
                        $("#IsDisplayOnIndex").click();
                    }
                    $(".DisplayOnIndexConfig").hide();
                    $('#I_Title').val("");
                    $('#I_ModelTitle').val("");
                    $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
                    $("#I_Photo").val('');
                }
            }
        });
        //显示方式
        $("#DisplayType").change(function () {

            //编辑的时候修改显示方式进行提示
            if ($('#C_ID').val() > "0" && $("#DisplayType").val() != $("#oldDisplayType").val()) {
                if (window.confirm('修改显示方式，会导致此分类下商品显示用图片丢失。是否继续？')) {

                } else {
                    $("#DisplayType").val($("#oldDisplayType").val());
                }
            }

            //“显示方式”对应的图片
            $(".CategoryPhoto").hide();
            $("#displayTypephoto" + $("#DisplayType").val()).show();

        });

        //内容类型
        $("#ContentType").change(function () {

            toggleContentType();

        });

        $("#btnSearchItem").click(function () {
            searchItemData();
        });


    }

    return {
        init: function () {         
            handleEdit();
            handleUploadify();
            LoadTree();//加载Tree

            window.LoadTree = LoadTree;
            window.RefreshTree = RefreshTree;
            window.editCategory = editCategory;
            window.editItem = editItem;
            window.postCategoryData = postCategoryData;
            window.postItemData = postItemData;

            window.addCategory = addCategory;       //used
            window.addItem = addItem;
            window.MoveUpNode = MoveUpNode;
            window.MoveDownNode = MoveDownNode;
            window.ChangeCategorySort = ChangeCategorySort;
            window.ChangeItemSort = ChangeItemSort;
            window.searchItemData = searchItemData;
            window.selectItem = selectItem;
            window.toggleContentType = toggleContentType;
            window.showItemModalClick = showItemModalClick;

            //商品管理
            window.toggleIsDisplayOnIndex = toggleIsDisplayOnIndex;
        }
    };
}();