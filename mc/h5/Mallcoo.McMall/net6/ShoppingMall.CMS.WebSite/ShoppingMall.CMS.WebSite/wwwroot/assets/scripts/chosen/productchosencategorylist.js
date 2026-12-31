var ProductChosenCategoryList = function () {
    var formCategory = $('#formCategory');
    var formItem = $('#formItem');
    var maxNodeLevel = 1;   //商品分类最大支持层级数
    var isMallClickPCLCategory = false;//当前是否为商场层选中公共库分类
    var isMallClickPCLProduct = false;//当前是否为商场层选中公共库精选商品
    //初始化系统功能组件
    var resIDList = [];

    //新增分类
    var addCategory = function () {
        $("#copyDiv").hide();
        var nodeLevel = $("#NodeLevel").val();
        if (nodeLevel >= maxNodeLevel) {
            App.showTips("所选的分类下不允许添加子类。（分类层级不能超过" + maxNodeLevel + "级）", 1000);
            return;
        }

        $("#C_ID").val("0");
        $("#ContentType").val("");
        toggleContentType();
        $("#ContentType").attr("disabled", false);
        $('#divEditHeader').show();
        $('#divCaption').html('<i class="icon-reorder"></i>新增分类');
        $('#divItemEdit').hide();

        if ($('#divCategoryEdit').is(':hidden')) {
            $('#divCategoryEdit').show();
        }
        //else {
        //    $('#divCategoryEdit').hide();
        //}

        $("#imgPhoto_Decorate").attr("src", "");
        $("#I_Photo_Decorate").val('');

        formCategory.validate().resetForm();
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
            if (!$("#IsDisplayOnIndex").is(':checked')) {
                $("#IsDisplayOnIndex").click();
            }
        } else if ($("#ContentType").val() == "2") {
            $('#divCaption').html('<i class="icon-reorder"></i>新增品牌');
            $('#lblI_CodeCaption').html('英文名：');
            $('#lblI_NameCaption').html('品牌名称：<span class="required">*</span>');
            $('#divMarketPrice').hide();
            $('#divPrice').hide();
            if ($("#IsDisplayOnIndex").is(':checked')) {
                $("#IsDisplayOnIndex").click();
            }
        }
        $("#I_ContentType").val($("#ContentType").val());

        var nodeLevel = $("#NodeLevel").val();
        if (nodeLevel != maxNodeLevel) {
            App.showTips("必须选中一个" + maxNodeLevel + "级分类，才允许新增子分类！", 5000);
            return;
        }

        if (isMallClickPCLCategory) {
            App.showTips("当前分类禁止添加精选商品", 5000);
            return;
        }

        //隐藏商品编码，商品名称，市场价，价格，积分字段，显示导入商品按钮
        $("#btn_ChosenProduct").show();
        $("#div_Sysfunction").show();
        $("#divCode").hide();
        $("#divName").hide();
        $("#divMarketPrice").hide();
        $("#divPrice").hide();
        $("#divPoint").hide();

        $("#I_ID").val("0");
        $("#btnDelItem").hide();
        $('#divEditHeader').show();

        $("#I_ItemID").val("0");
        $("#I_Price").val("");
        $("#I_Point").val("");
        $("#I_MarketPrice").val("");
        $('#lblI_Price').html("");
        $("#lblI_Point").html("");
        $("#lblI_MarketPrice").html("");
        $('#lblI_Code').html("");
        $('#lblI_Name').html("");
        $('#I_Code').val("");
        $('#I_Name').val("");



        $('#I_Title').val("");
        //$('#I_ModelTitle').val("");
        $("#imgPhoto").attr("src", "");
        $("#I_Photo").val('');
        $('#divCategoryEdit').hide();

        if ($('#divItemEdit').is(':hidden')) {
            $('#divItemEdit').show();
        }
        //else {
        //    $('#divItemEdit').hide();
        //}
        sysfunctionData = "";
        sysfunctionInit();//初始化 跳转链接 控件

        //formItem.validate().resetForm();
    }

    //获取点击的分类信息
    var editCategory = function () {
        $("#copyDiv").show();
        var pageContent = $('#formCategory');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#C_ID").val(),
            mallId: $("#MallID").val()
        };
        var url = "/Chosen/GetChosenCategory";
        if (isPcl == 1) {
            url = "/Chosen/GetChosenCategoryPCL";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(url),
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

                    if (res.model.IsDisplayOnIndex != $("#IsDisplayOnIndexType").is(':checked')) {
                        $("#IsDisplayOnIndexType").click();
                    }
                    $("input[name='DisplayOnIndexCount']").val(res.model.DisplayOnIndexCount);

                    ///商场层，禁止编辑公共库聚合分类内容
                    if (res.model.MallID > 0 && res.model.LinkedID > 0) {
                        isMallClickPCLCategory = true;
                        $("#C_Name").attr("disabled", true);
                        $("input[name='DisplayOnIndexCount']").attr("disabled", true);
                        $("#DisplayType").attr("disabled", true);
                        $("#btnDelCategory").hide();
                        $("#updloadBtnDiv_Decorate").hide();

                        $("#AddProductChoson").attr("disabled", true);
                        $("#AddProductChoson").attr('class', 'btn default btn-sm');
                    }
                    else {
                        isMallClickPCLCategory = false;
                        $("#C_Name").removeAttr("disabled");
                        $("input[name='DisplayOnIndexCount']").removeAttr("disabled");
                        $("#DisplayType").removeAttr("disabled");
                        $("#btnDelCategory").show();
                        $("#updloadBtnDiv_Decorate").show();

                        $("#AddProductChoson").attr("disabled", false);
                        $("#AddProductChoson").attr('class', 'btn default btn-sm blue');
                    }

                    $("#MoveUpNode").attr("disabled", false);
                    $("#MoveUpNode").attr('class', 'btn default btn-sm purple');
                    $("#MoveDownNode").attr("disabled", false);
                    $("#MoveDownNode").attr('class', 'btn default btn-sm purple');

                    $("#I_Photo_Decorate").val(res.model.Photo_Decorate);
                    if (res.model.Photo_Decorate != null && res.model.Photo_Decorate != "") {
                        $("#imgPhoto_Decorate").attr("src", App.ImgBaseURL + "/mc/" + App.getNewImage(res.model.Photo_Decorate, 200, 1));
                    } else {
                        $("#imgPhoto_Decorate").attr("src", "");
                    }

                    $("#uploadifive-PhotoUploadify_Decorate").css("float", "left");
                    var copyUrl = m_url + "chosenlist?mid=" + res.model.MallID +"&cid=" + res.model.ID;
                    $(".copyBtn").attr("data-clipboard-text", copyUrl);
                    $("#copyVal").val(copyUrl);
                    var clipboard = new Clipboard('.copyBtn');
                    clipboard.on('success', function (e) {
                        App.showTips("复制成功");
                    });
                }
            },
            error: function (res) {
            }
        });
    }

    //获取选择的 商品/品牌 信息
    var editItem = function (type) {

        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#I_ID").val(),
            mallId: $("#MallID").val()
        };
        var url = "/Chosen/GetItemChosen";
        if (isPcl == 1) {
            url = "/Chosen/GetItemChosenPCL";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.model != null) {
                    $("#I_CategoryID").val(res.model.CategoryID);
                    $("#I_CategoryName").val(res.model.CategoryName);
                    $("#I_ItemID").val(res.model.ItemID);
                    $("#I_ContentType").val(res.model.ContentType);
                    $("#I_Type").val(res.model.Type);

                    var price = res.model.Price.toFixed(2);
                    var point = res.model.Point.toFixed(0);
                    var marketPrice = res.model.MarketPrice.toFixed(2);
                    $("#I_Price").val(price);
                    $('#lblI_Price').html(price);
                    $("I_Point").val(point);
                    $("#lblI_Point").html(point);
                    $("#I_MarketPrice").html(marketPrice);
                    $("#lblI_MarketPrice").html(marketPrice);

                    if (res.model.ContentType == "1") {
                        $('#divCaption').html('<i class="icon-reorder"></i>编辑商品');
                        $("#divCode").show();
                        $("#divName").show();
                        $("#divMarketPrice").show();
                        $("#divPrice").show();
                        $("#divPoint").show();
                        $('#lblI_CodeCaption').html('商品编码：<span class="required">*</span>');
                        $('#lblI_NameCaption').html('商品名称：<span class="required">*</span>');
                    } else if (res.model.ContentType == "2") {
                        $('#divCaption').html('<i class="icon-reorder"></i>编辑品牌');
                        $('#lblI_CodeCaption').html('英文名：');
                        $('#lblI_NameCaption').html('品牌名称：<span class="required">*</span>');
                        $('#divMarketPrice').hide();
                        $('#divPrice').hide();
                        $("#divCode").show();
                        $("#divName").show();
                        $("#divPoint").show();
                    }

                    if (res.model.Type == "1") {//纯商品展示
                        $("#divCode").show();
                        $("#divName").show();
                        $("#divMarketPrice").show();
                        $("#divPrice").show();
                        $("#divPoint").show();
                        $("#div_Sysfunction").hide();
                    }
                    else if (res.model.Type == "2") {//广告位展示
                        $("#divCode").hide();
                        $("#divName").hide();
                        $("#divMarketPrice").hide();
                        $("#divPrice").hide();
                        $("#divPoint").hide();
                        $("#div_Sysfunction").show();

                        if (res.sysfunctionData && res.sysfunctionData != "") {

                            sysfunctionData = JSON.parse(res.sysfunctionData);

                            //初始化 跳转链接 控件
                            sysfunctionInit();
                        }
                    }

                    $("#lblI_Code").html(res.model.Code);
                    $("#lblI_Name").html(res.model.Name);
                    $("#I_Code").val(res.model.Code);
                    $("#I_Name").val(res.model.Name);
                    if (res.model.IsDisplayOnIndex != $("#IsDisplayOnIndex").is(':checked')) {
                        $("#IsDisplayOnIndex").click();
                    }

                    $('#I_Title').val(res.model.Title);
                    //$("#I_ModelTitle").val(res.model.ModelTitle);
                    $("#I_Photo").val(res.model.Photo);
                    if (res.model.Photo != null && res.model.Photo != "") {
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/mc/" + App.getNewImage(res.model.Photo, 200, 1));
                    } else {
                        $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
                    }

                    ///商场层，禁止编辑公共库聚合分类内容
                    if (res.model.MallID > 0 && res.model.LinkedID > 0) {
                        $("#I_Title").attr("disabled", true);
                        $("#btnDelItem").hide();
                        $("#updloadBtnDiv").hide();

                        $("#MoveUpNode").attr("disabled", true);
                        $("#MoveUpNode").attr('class', 'btn default btn-sm');
                        $("#MoveDownNode").attr("disabled", true);
                        $("#MoveDownNode").attr('class', 'btn default btn-sm');
                        $("#AddProductChoson").attr("disabled", true);
                        $("#AddProductChoson").attr('class', 'btn default btn-sm');
                    }
                    else {
                        $("#I_Title").attr("disabled", false);
                        $("#btnDelItem").show();
                        $("#updloadBtnDiv").show();

                        $("#MoveUpNode").attr("disabled", false);
                        $("#MoveUpNode").attr('class', 'btn default btn-sm purple');
                        $("#MoveDownNode").attr("disabled", false);
                        $("#MoveDownNode").attr('class', 'btn default btn-sm purple');

                        $("#AddProductChoson").attr("disabled", false);
                        $("#AddProductChoson").attr('class', 'btn default btn-sm blue');
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //调整分类节点顺序
    var ChangeCategorySort = function (node1, node2, type) {

        var result = false;
        var pageContent = $('#formCategory');
        App.blockUI(pageContent, false);

        var postData = {
            id1: node1.id,
            id2: node2.id,
            type: type,
            MallID: $("#MallID").val()
        };
        var url = "/Chosen/ChangeCategorySort";
        if (isPcl == 1) {
            url = "/Chosen/ChangeCategorySortPCL";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(url),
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
        var resultMessage = "处理失败";
        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);

        var postData = {
            id1: node1.id.replace("item", ""),
            id2: node2.id.replace("item", ""),
            MallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Chosen/ChangeItemSort"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.result == true) {
                    result = res.result;
                }
                else if (res.msg != null) {
                    resultMessage = res.msg;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

        if (result == false) {
            App.showTips(resultMessage);
        }
        return result;
    }

    //新增、编辑分类
    var postCategoryData = function () {
        if (!formCategory.validate().form()) { return; }

        var formData = formCategory.serializeObject();
        formData.Name = $("#C_Name").val();
        formData.DisplayType = $("#DisplayType").val();
        formData.DisplayOnIndexCount = $("input[name='DisplayOnIndexCount']").val();

        //分类的“首页展示”
        formData.IsDisplayOnIndex = $("#IsDisplayOnIndexType").is(':checked');
        if (formData.IsDisplayOnIndex) {
            if (!formData.DisplayOnIndexCount || formData.DisplayOnIndexCount < 2 || formData.DisplayOnIndexCount > 64) {
                App.showTips("首页展示数量 请设置在 2 - 64 之间！");
                return;
            }
        }
        var pageContent = $('#formCategory');
        App.blockUI(pageContent, false);
        var url = "/Chosen/DoChosenCategoryEdit";
        if (isPcl == 1) {
            url = "/Chosen/DoChosenCategoryPCLEdit";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips("保存成功！", 1500, function () {
                            //添加或编辑Tree Node
                            if (res.backCategory != null && $('#C_ID').val() <= "0")//新增
                            {
                                //InsertNode(res.backCategory.ID, "（" + (res.backCategory.ContentType == "1" ? "商品" : "品牌") + "） " + res.backCategory.Name, res.backCategory.ParentID);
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

    //新增、编辑商品
    var postItemData = function (sysfuncRes) {

        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);

        var formData = $("#formItem").ToMVCData();
        //var formData = formItem.serializeObject();
        formData.ContentType = $('#I_ContentType').val();
        formData.Title = $('#I_Title').val();
        if (formData.IsDisplayOnIndex == "on") {
            formData.IsDisplayOnIndex = true;
        }

        if ($('#I_ID').val() <= "0") {//新增，目前新增时，一定只能新增的广告位展示，商品的新增时通过“导入商品”来新增
            formData.Type = 2;
        }
        var url = "/Chosen/DoItemChosenEdit";
        if (isPcl == 1) {
            url = "/Chosen/DoItemChosenPCLEdit";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: { postData: formData, sysfunctionRes: sysfuncRes },
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips("保存成功！", 1500, function () {
                            //添加或编辑Tree Node
                            if (res.backItem != null && $('#I_ID').val() <= "0")//新增
                            {
                                //var url = "/Chosen/ProductChosenCategoryList?mallID=" + $('#MallID').val();
                                //window.location.href = urlChange(url);
                                if (IsPcl) {
                                    window.location.href = "/PCL/Chosen/ProductChosenCategoryListPCL?mallID=" + $('#MallID').val();
                                }
                                else {
                                    window.location.href = "/Chosen/ProductChosenCategoryList?mallID=" + $('#MallID').val();
                                }
                            }
                            if (res.backItem != null && $('#I_ID').val() > "0")//编辑
                            {
                                var name = res.backItem.Code + " " + res.backItem.Name;
                                if (res.backItem.Type == 2) {
                                    name = res.backItem.Title;
                                }
                                EditNode("item" + res.backItem.ID, name, res.backItem.CategoryID);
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

    //全部-勾选精选商品
    var checkboxAll = function (e) {
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }
    //单个-勾选精选商品
    var checkboxOne = function (e) {
        var checkThis = null;
        if (e.tagName == "INPUT") {
            checkThis = $(e).parent().parent().find("input[type='checkbox']");
            $(e).parent().find("input[type='checkbox']").prop("checked", !($(e).parent().find("input[type='checkbox']").prop("checked")));
        }
        else if (e.tagName == "TD") {
            checkThis = $(e).parent().find("input[type='checkbox']");
        }
        checkThis.prop("checked", !(checkThis.prop("checked")));
        var isChecked = false;   //“勾选全部”当前的选择状态
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            if ($(item).prop("checked")) {
                isChecked = true;
                return false;
            }
        });
        $("#chk_allCheck").prop("checked", isChecked);
    }
    //批量新增精选商品
    var batchAddItem = function () {
        var postDataList = [];
        $.each($("#table_selectProduct tbody input[type='checkbox']:checked"), function (index, item) {
            var name = $(item).parent().parent().find("td[name='td_ProductName']").text();
            var postData = {
                ItemID: $(item).data("id"),
                Title: name, //$(item).data("name"), //注：不用是因为做了转义，导致存入的商品名称有问题
                Name: name,  //$(item).data("name"),
                Code: $(item).data("code"),
                Photo: $(item).data("url"),
                ContentType: 1,
                Type: 1,
                Price: $(item).data("price"),
                Point: $(item).data("points"),
                MarketPrice: $(item).data("marketprice"),
                CategoryID: $("#I_CategoryID").val(),
                CategoryName: $("#I_CategoryName").val(),
                MallID: $("#MallID").val(),
                MallName: $("#MallName").val(),
                IsDisplayOnIndex: true,//默认开启首页展示
                ProductSource: $(item).data("productsource"),
            }
            postDataList.push(postData);
        });

        if (postDataList.length == 0) {
            App.showTips("请至少勾选一个商品");
            return;
        }

        batchAddItemDataPost(postDataList);
    };

    //批量新增精选商品 PostData
    var batchAddItemDataPost = function (postDataList) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var url = "/Chosen/DoItemChosenBacheAdd";
        if (isPcl == 1) {
            url = "/Chosen/DoItemChosenBachePCLAdd";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: "postDataList=" + encodeURIComponent(JSON.stringify(postDataList)),
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                //表示一个都没成功
                if (!res.Data || res.Data.length == 0) {
                    App.showConfirm({ msg: res.Message });
                    return;
                }
                else { //表示至少有一个成功了
                    //App.showConfirm({
                    //    msg: res.Message, yesBtnShow: true, yesBtnCallback: function () {
                    //        window.location.href = "/Chosen/ProductChosenCategoryList?mallID=" + $('#MallID').val();
                    //    }
                    //});
                    //TODO：临时处理，不刷新，也不对左边的树结构做更新
                    App.showConfirm({ msg: res.Message });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }

    //搜索商品/品牌 未开始
    var searchItemData = function (pageIndex) {
        var pageContent = $('#list');
        //App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            shopID: $("select[name='shops']").val(),
            ChannnelId: $("select[name='pclChannnels']").val(),
            ChannelType: $("select[name='channelType']").val(),
            keyword: $("#keyword").val(),
            jsFunc: "searchItemData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 30
        };
        var url = "/Chosen/ProductListView";
        if (isPcl == 1) {
            url = "/Chosen/ProductListViewPCL";
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(url),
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
            if ($("#IsDisplayOnIndexType").is(':checked')) {
                $("#IsDisplayOnIndexType").click();
            }
            //选择“商品”以外的内容类型时，将显示类型设置不选中任何值（也不等于""，这样在form提交时不会提交元素,为了暂不修改DisplayType为nullable，待UI确定在修改此逻辑）
            //$("#DisplayType").val("-999");
        }

    }

    /*----------------ZTREE Begin-----------------*/
    var zTree1;
    var setting;
    var treeNodes;
    var isCheck = isPcl != "1";
    //
    setting = {
        view: {
            dblClickExpand: false,
            selectedMulti: false,
            showLine: true,
            showIcon: true,
            addDiyDom: addDiyDom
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
        check: {
            enable: isCheck,
            chkStyle: "checkbox",
            chkboxType: { "Y": "ps", "N": "s" }
        },
        edit: {
            drag: {
                isCopy: false,
                isMove: true,
                prev: true,
                next: false,
                inner: false,
                autoOpenTime: 0,
                minMoveSize: 10
            },
            enable: true,
            editNameSelectAll: true,
            //removeTitle: "删除节点",
            //renameTitle: "编辑节点名称",
            showRemoveBtn: false,
            showRenameBtn: false,
        },
        callback: {
            beforeDrop: beforeDrop,
            onClick: function (event, treeId, treeNode) {
                zTreeOnClick(event, treeId, treeNode);
            }
        }
    };

    function addDiyDom(treeId, treeNode) {
        var spaceWidth = 5;
        var switchObj = $("#" + treeNode.tId + "_switch"),
            icoObj = $("#" + treeNode.tId + "_ico");
        switchObj.remove();
        icoObj.parent().before(switchObj);
        var spantxt = $("#" + treeNode.tId + "_span").html();
        if (spantxt.length > 25) {
            spantxt = spantxt.substring(0, 24) + "...";
            $("#" + treeNode.tId + "_span").html(spantxt);
        }
    }

    //预留被拖拽的回调函数
    function beforeDrop(treeId, treeNode, targetNode, moveType) {
        var moveNode = treeNode[0];

        //根节点和分类节点禁止拖拽
        if (moveNode.level != 2) {
            App.showTips('该节点禁止拖拽');
            return false;
        }

        //只允许商品互相拖拽
        switch (moveType) {
            case "prev":
                if (moveNode.pareId == targetNode.pareId) {
                    if (ChangeItemSort(moveNode, targetNode)) {
                        return true;
                    }
                    return false;
                }
                break;
            case "inner":
                return false;//禁止拖拽成为子节点
                break;
            default:
                return false;
                break;
        }

        return false;
    }


    var LoadTree = function () {

        var postData = {
            mallId: $("#MallID").val()
        };
        var pageContent = $('#formItem');
        App.blockUI(pageContent, false);
        var url = "/Chosen/GetCategoryTree";
        if (isPcl == 1) {
            url = "/Chosen/GetCategoryTreePCL";
        }
        $.ajax({
            async: true,
            type: 'POST',
            data: postData,
            url: urlChange(url),
            success: function (data) {
                App.unblockUI(pageContent);
                treeNodes = data.Data;   //把后台封装好的简单Json格式赋给treeNodes  
                //var treeNodes = [
                //    { id: "1", pareId: 0, name: "（商品） 测试", open: false, isParent: true },
                //    { id: "2", pareId: 0, name: "（商品） 测试2", open: false, isParent: true },
                //    { id : "0", pareId : -1, name :"聚合分类", open : true, isParent : true }
                //];
                for (var i = 0; i < treeNodes.length; i++) {
                    if (treeNodes[i].isParent || treeNodes[i].isPcl) {
                        treeNodes[i].nocheck = true;
                    }
                }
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
            ////显示删除按钮
            //$("#btnDelCategory").show();
            $("#btnDelItem").hide();
            formCategory.validate().form();
        } else if (treeNode.level == 2) {
            //点击2级节点(商品/品牌)
            $("#I_ID").val(treeNode.id.replace("item", ""));
            $("#btn_ChosenProduct").hide();
            $("#div_Sysfunction").hide();
            editItem();

            $('#divEditHeader').show();
            $('#divItemEdit').show();
            $('#divCategoryEdit').hide();
            //显示删除按钮
            //$("#btnDelItem").show();
            //formItem.validate().form();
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
                if (ChangeCategorySort(prenode, node, "up") == true) {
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
                if (ChangeItemSort(node, prenode) == true) {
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
                if (ChangeCategorySort(nextnode, node, "down") == true) {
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

    var DelNode = function () {
        var treeObj = $.fn.zTree.getZTreeObj("divCategoryTree");;
        var checkedList = treeObj.getCheckedNodes(true);
        if (checkedList.length == 0) {
            App.showTips("请选择需要删除的商品");
            return;
        }
        var productIds = [];
        for (var i = 0; i < checkedList.length; i++) {
            var node = checkedList[i];
            if (node.level != 2) { continue; }
            productIds.push(node.id.replace("item", ""))
        }
        if (productIds.length == 0) {
            App.showTips("请选择需要删除的商品");
            return;
        }
        App.showConfirm({
            msg: "确认删除选择的商品", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divCategoryTree');
                App.blockUI(pageContent, false);
                var url = "/Chosen/DeleteBatch";
                if (isPcl == 1) {
                    url = "/Chosen/DeleteBatchPCL";
                }
                $.ajax({
                    type: "POST",
                    async: false,
                    data: {
                        mallId: $("#MallID").val(),
                        itemIds: productIds
                    },
                    url: url,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code == 1) {
                            App.showTips('删除成功');
                            for (var i = 0; i < productIds.length; i++) {
                                var node = treeObj.getNodeByParam("id", "item" + productIds[i], null);
                                treeObj.removeNode(node);
                            }

                            return;
                        }
                        App.showTips(res.Message);
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });


            }, cancelBtnShow: true
        })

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

        App.uploadifive("PhotoUploadify_Decorate", "上传", 56, 25, "divQueueForUploadify_Decorate", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 640 || ph != 640) {
                            window.alert("图片宽度必须是" + 640 + "高度" + 640);
                            return false;
                        }
                        if (resJSON.fileSize > 1024 * 1024) {
                            window.alert("图片大小必须小于1M");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 640, 1);
                        $("#imgPhoto_Decorate").attr("src", src);
                        $("#I_Photo_Decorate").val(folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //删除图片
        $(document).delegate("#PhotoDelete_Decorate", "click", function () {
            $("#imgPhoto_Decorate").attr("src", "");
            $("#I_Photo_Decorate").val("");
        });
    }

    //“选择”按钮
    var selectItem = function (itemId, code, name, marketPrice, price, point, photourl, url) {

        var price_Pro = price.toFixed(2);
        var point_Pro = point.toFixed(0);
        var marketPrice_Pro = marketPrice.toFixed(2);

        $("#I_ItemID").val(itemId);
        $("#I_Price").val(price_Pro);
        $("#I_Point").val(point_Pro);
        $("#I_MarketPrice").val(marketPrice_Pro);
        $("#lblI_Price").html(price_Pro);
        $("#lblI_Point").html(point_Pro);
        $("#lblI_MarketPrice").html(marketPrice_Pro);
        $('#lblI_Code').html(code);
        $('#lblI_Name').html(name);
        $('#I_Code').val(code);
        $('#I_Name').val(name);
        $("#imgPhoto").attr("src", photourl);
        $("#I_Photo").val(url);
        $('#itemSelectModal').modal("hide");
        //$("#I_ModelTitle").val(name);
        $("#I_Title").val(name);

        formItem.validate().form();

    }

    //初始化 跳转链接 控件
    var sysfunctionInit = function () {
        $(".sysfunction").commonSysfunction({
            domain: Menu.siteUrl_MP,//MP后台的域名http://mp-t.mallcoo.cn
            mallID: Menu.mallID,//MallID
            isEdit: $("#I_ID").val() > 0,//新增还是编辑
            showNoOption: false,////显示“无”选项
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: resIDList,//资源ID列表
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来

            }
        });

        //新增/修改 默认选中
        var sysID = 1;
        if (typeof (sysfunctionData) != "undefined" && sysfunctionData) {
            sysID = sysfunctionData.ID;
        } else {
            sysfunctionData = "";
        }
        $(".sysfunction").setCommonSysfunction(0, sysfunctionData, sysID);
        if (!sysfunctionData) {
            $(".mc-sysfunction-first").val("");
        }

    }

    var handleEdit = function () {

        var error = $('.alert-danger', formCategory);
        var success = $('.alert-success', formCategory);

        formCategory.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 15
                },
                DisplayType: {
                    required: true      // function () { return $("#ContentType").val() == "1"; }
                },
                ContentType: {
                    required: true
                },
                DisplayOnIndexCount: {
                    min: 2,
                    max: 64
                }
            },
            messages: {
                Name: {
                    required: "请输入分类名称",
                    maxlength: "分类名称最多支持15个字符",
                },
                DisplayType: {
                    required: "请选择显示方式",
                },
                ContentType: {
                    required: "请选择内容类型",
                },
                DisplayOnIndexCount: {
                    min: "输入值不能小于 2",
                    max: "输入值不能大于 64"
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
            submitHandler: function (formCategory) {
                success.show();
                error.hide();
            }

        });


        var error = $('.alert-danger', formItem);
        var success = $('.alert-success', formItem);

        formItem.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Code: {
                    required: function () { return $("#I_ContentType").val() == "1"; }
                },
                Name: {
                    required: true
                },
                //ModelTitle: {
                //    required: true// function () { return $("#IsDisplayOnIndex").is(':checked') == true; }
                //},
                Title: {
                    required: true//  function () { return $("#IsDisplayOnIndex").is(':checked') == true; }
                },
                Photo: {
                    required: true//  function () { return $("#IsDisplayOnIndex").is(':checked') == true; }
                }
            },
            messages: {
                Code: {
                    required: "",
                },
                Name: {
                    required: function () { return $("#I_ContentType").val() == "1" ? "请选择商品" : "请选择品牌"; },
                },
                //ModelTitle: {
                //    required: "请输入类型标题",
                //},
                Title: {
                    required: "请输入标题",
                },
                Photo: {
                    required: "请上传图片",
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
            submitHandler: function (formItem) {
                success.show();
                error.hide();
            }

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
            App.showConfirm({
                msg: "确认删除该分类", yesBtnShow: true, yesBtnCallback: function () {
                    var resultMag = "删除失败";
                    var result = false;
                    var pageContent = $('#formCategory');
                    App.blockUI(pageContent, false);

                    var postData = {
                        id: $("#C_ID").val(),
                        mallId: $("#MallID").val()
                    };
                    var url = "/Chosen/DeleteCategory";
                    if (isPcl == 1) {
                        url = "/Chosen/DeleteCategoryPCL";
                    }
                    $.ajax({
                        type: "POST",
                        async: false,
                        data: postData,
                        url: url,
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res != null && res.result == true) {
                                result = res.result;
                            }
                            else (res.msg != null)
                            {
                                resultMag = res.msg;
                            }
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });

                    if (result == false) {
                        App.showTips(resultMag);
                    }
                    else {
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

                        $("#imgPhoto_Decorate").attr("src", $("#imgPhoto_Decorate").attr("defaultSrc"));
                        $("#I_Photo_Decorate").val('');
                    }
                }, cancelBtnShow: true
            })
        });

        $('#btnSaveItem').click(function () {

            var nodeLevel = $("#NodeLevel").val();
            if ($('#I_ID').val() <= "0" && nodeLevel != 1) {
                App.showTips("必须选中一个" + maxNodeLevel + "级分类，才允许新增商品！", 1000);
                return;
            }
            if ($('#I_ID').val() <= "0" || $('#I_Type').val() == "2") {//精选商品展示逻辑时，判断sysfunc
                var sysfunctionID = 0;
                if (sysfunctionData != "" && sysfunctionData.ID > 0) {
                    sysfunctionID = sysfunctionData.ID;
                }
                sysfunctionData = $(".sysfunction").getSysfunctionResult();
                sysfunctionData.ID = sysfunctionID;
                //TODO：因为 控件JS中有bug，所以需要额外加上“sysfuncRes.CmsType > 0”
                if (sysfunctionData.CmsType > 0 && sysfunctionData.success == false) {//选了系统功能或自定义链接，但是又没选完时提示
                    App.showTips(sysfunctionData.err);
                    return;
                }
            }
            postItemData(sysfunctionData);
        });

        $('#btnDelItem').click(function () {
            App.showConfirm({
                msg: "确认删除该记录", yesBtnShow: true, yesBtnCallback: function () {
                    var resultMag = "删除失败";
                    var result = false;
                    var pageContent = $('#formItem');
                    App.blockUI(pageContent, false);

                    var postData = {
                        id: $("#I_ID").val(),
                        mallID: $("#MallID").val()
                    };
                    var url = "/Chosen/DeleteItem";
                    if (isPcl == 1) {
                        url = "/Chosen/DeleteItemPCL";
                    }
                    $.ajax({
                        type: "POST",
                        async: false,
                        data: postData,
                        url: url,
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res != null && res.success == true) {
                                result = res.success;
                            }
                            else (res.msg != null)
                            {
                                resultMag = res.msg;
                            }
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });

                    if (result == false) {
                        App.showTips(resultMag);
                    }
                    else {
                        App.showTips('删除成功');
                        var treeObj = $.fn.zTree.getZTreeObj("divCategoryTree");
                        var node = zTree1.getNodeByParam("id", "item" + $("#I_ID").val(), null);
                        treeObj.removeNode(node);

                        $('#divEditHeader').hide();
                        //删除之后清空录入项
                        $('#I_ID').val("0");
                        $("#I_ItemID").val("0");
                        $("#I_Price").val("");
                        $("#I_Point").val("");
                        $("#I_MarketPrice").val("");
                        $('#lblI_Price').html("");
                        $("#lblI_Point").html("");
                        $("#lblI_MarketPrice").html("");
                        $('#lblI_Code').html("");
                        $('#lblI_Name').html("");
                        $('#I_Code').val("");
                        $('#I_Name').val("");
                        if ($("#IsDisplayOnIndex").is(':checked') == true) {
                            $("#IsDisplayOnIndex").click();
                        }
                        //$(".DisplayOnIndexConfig").hide();
                        $('#I_Title').val("");
                        //$('#I_ModelTitle').val("");
                        $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
                        $("#I_Photo").val('');
                    }
                }, cancelBtnShow: true
            })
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

        $(document).delegate("#IsDisplayOnIndexType", "switchChange.bootstrapSwitch", function () {
            if ($(this).is(':checked')) {
                $("#div_DisplayOnIndexCount").show();
            }
            else {
                $("#div_DisplayOnIndexCount").hide();
            }
        });

        //$('#ckbHasQtyLimit').on('', function (event, state) {
        //    if ($("#ckbHasQtyLimit").is(':checked') == true) {
        //        $('#DivQtyLimit').show();
        //        $("#HasQtyLimit").val("true");
        //    } else {
        //        $('#DivQtyLimit').hide();
        //        $('#QtyLimit').val(0);
        //        $("#HasQtyLimit").val("false");
        //    }
        //});
    }

    return {
        init: function () {

            //sysfunctionInit();//初始化 跳转链接 控件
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
            window.DelNode = DelNode;
            window.ChangeCategorySort = ChangeCategorySort;
            window.ChangeItemSort = ChangeItemSort;
            window.searchItemData = searchItemData;
            window.selectItem = selectItem;
            window.toggleContentType = toggleContentType;
            window.showItemModalClick = showItemModalClick;

            //商品管理
            window.toggleIsDisplayOnIndex = toggleIsDisplayOnIndex;

            //多选精选商品
            window.checkboxAll = checkboxAll;
            //单选精选商品
            window.checkboxOne = checkboxOne;
            //选择精选商品-确定保存
            window.batchAddItem = batchAddItem;
        }
    };
}();