var ArticleCategory = function () {

    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph != 380) { App.showTips("请上传750PX*380PX的图片"); return; }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 750, 380));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        App.uploadifive("PhotoSmallUploadify", "上传", 56, 25, "divQueueForUploadify1", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 88 || ph != 88) { App.showTips("请上传88PX*88PX的图片"); return; }
                        $("#imgPhotoSmall").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 88, 88));
                        $("#PhotoSmall").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //图片上传控件的删除功能
    var delHTMLPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + "82de37a0-db14-4c23-aca9-58900758c2e7_300x155_1_0_0.jpg");
        $("#Photo").val("");
    }
    //图片上传控件的删除功能
    var delHTMLPhotoSmall = function () {
        $("#imgPhotoSmall").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + "82de37a0-db14-4c23-aca9-58900758c2e7_100x100_1_0_0.jpg");
        $("#PhotoSmall").val("");
    }

    var getCategoryList = function () {

        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val() },
            url: "/api/content/article/category/getCategoryList",
            success: function (res) {
                if (res?.d?.data) {
                    createCategoryList(res.d.data);
                } else {
                    App.showTips("获取内容分类列表失败，请重试!");
                }
            },
            error: function (res) {
                App.showTips("获取内容分类列表失败，请重试!");
            }
        });
    }
    var falg = true;
    var createCategoryList = function (obj) {
        var data1 = new Array();
        data1.push(obj);
        // 初始化
        var mjstree = function (data1) {
            this.init(data1);
        }
        mjstree.prototype = {
            init: function (data1) {
                $("#tree_3").jstree({
                    "core": {
                        "themes": {
                            "responsive": false
                        },
                        // so that create works
                        "check_callback": true,
                        'data': data1
                    },
                    "types": {
                        "default": {
                            "icon": false
                        },
                        "file": {
                            "icon": "fa fa-file icon-state-warning icon-lg"
                        }
                    },
                    "state": { "key": "demo2" },
                    "plugins": ["state", "types"]
                });
            }
        }
        $("#tree_3").bind("loaded.jstree", function (e, data) {
            //data.instance.open_all();//展开所有
            //展开一级菜单
            var rootID = data.instance.get_children_dom("#")[0].id;
            data.instance.open_node(rootID);
        });
        new mjstree(data1);
        if (falg == true) {
            // 添加节点
            function mjstree_create() {
                var ref = $('#tree_3').jstree(true),
                    sel = ref.get_selected();
                if (ref.get_node("0")) { alert('您之前创建的分类尚未保存'); return false; }
                $("#divCategoryID").hide();
                var parentId;
                var selectedNode = $(".jstree-node[id='" + sel + "']").find('a i');
                if (selectedNode.hasClass("root")) {
                    $("#ParentID").val(0);
                    //创建节点，取消所有选中，然后选中新节点，初始化编辑页面
                    sel = ref.create_node(sel, { "id": "0", "text": "", "icon": "onetree" });

                } else if (selectedNode.hasClass("onetree")) {
                    $("#ParentID").val(sel);
                    //创建节点，取消所有选中，然后选中新节点，初始化编辑页面
                    sel = ref.create_node(sel, { "id": "0", "text": "", "icon": "twotree" });
                } else { //选中第2级节点不允许新增
                    return false;
                }
                if (sel) {
                    ref.deselect_all();
                    ref.select_node(sel);//在选取事件处理方法中进行初始化编辑页面
                }

                ClearForm();
                form.show();
            };
            // 删除节点
            function mjstree_delete() {
                var ref = $('#tree_3').jstree(true),
                    sel = ref.get_selected(),
                    this_val = '';
                if (!sel.length) { return false; }
                if (sel[0] == 0) {
                    ref.delete_node(sel);//删除节点
                    ref.refresh();
                    return false;
                }
                _this_val = "#" + sel[0];
                var _this = $(_this_val),
                    _sel = _this.find('jstree-anchor');

                if (_this.find('.jstree-children').children().length == 0) {
                    if (confirm("是否确认删除？")) {
                        deleteArticleCategory(_this.attr("id"));
                    }
                } else {
                    App.showTips("该分类下有内容，无法删除!");
                }
            };
            // 上移下移是否启用
            function Myjstree_disabled() {
                var ref = $('#tree_3').jstree(true),
                    sel = ref.get_selected(),
                    _this_val = '';
                if (!sel.length) { return false; }
                _this_val = "#" + sel[0];
                var _this = $(_this_val),
                    _index = _this.index();
                var _count = _this.parent().children().length - 1;

                if (_index == 0) {
                    $('#upCategory').attr({ "disabled": true }).addClass('disabled');
                } else {
                    $('#upCategory').attr({ "disabled": false }).removeClass('disabled');
                }
                if (_index == _count) {
                    $('#downCategory').attr({ "disabled": true }).addClass('disabled');
                } else {
                    $('#downCategory').attr({ "disabled": false }).removeClass('disabled');
                }
            }

            function Myjstree_move(option) {
                var ref = $('#tree_3').jstree(true),
                     sel = ref.get_selected(),
                     _this_val = '';
                if (!sel.length) { return false; }
                _this_val = "#" + sel[0];
                var _this = $(_this_val),
                    _id = parseInt(_this.attr('id') - 2),
                    _index = _this.index(),
                    _count = _this.parent().children().length - 1,
                    _prev = _this.prev(),
                    _next = _this.next();
                if (option == "up") {
                    if (_index == _count) {
                        _this.removeClass('jstree-last');
                        _prev.addClass('jstree-last');
                        _this.insertBefore(_prev);
                    } else {
                        _this.insertBefore(_prev);
                    }
                }
                if (option == "down") {
                    if (_index == (_count - 1)) {
                        _this.addClass('jstree-last');
                        _next.removeClass('jstree-last');
                        _this.insertAfter(_next);
                    } else {
                        _this.insertAfter(_next);
                    }
                }
            }

            function setJson() {
                var sortNum = [],
                _dom = '#tree_3>ul>li>';
                _dom += "ul>li";
                $(_dom).each(function (index, e) {
                    var that = $(this),
                        obj = {},
                        _id = that.attr("id");
                    obj.id = _id;
                    obj.sortNum = index + 1;
                    if (that.find("ul").length) {
                        sortNum.push(obj);
                        _dom += ">ul>li";
                        $(_dom).each(function (ind) {
                            var that1 = $(this),
                                obj1 = {},
                                _id1 = that1.attr("id");
                            obj1.ID = _id1;
                            obj1.SortNum = ind + 1;
                            sortNum.push(obj1);
                        });
                    } else {
                        sortNum.push(obj);
                    }
                });

                $.ajax({
                    type: "POST",
                    data: JSON.stringify({articleCategoryRequests: sortNum}),
                    contentType: 'application/json',
                    url: "/api/content/article/category/updateSortNum",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res?.d) {
                            if (res.d?.bizCode == 1) {
                                App.showTips("保存成功！", 1500, function () {
                                    setTimeout(function () { getCategoryList(); }, 500);
                                });
                            }
                            else {
                                App.showTips(res.d?.msg || "保存失败！");
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips("保存失败，请重试!");
                    }
                });
            }

            var qrcode1 = new QRCode('imgArticleCategoryQueryString', {
                text: '',
                width: 150,
                height: 150,
                typeNumber: -1,
                colorDark: '#000000',
                colorLight: '#ffffff',
                correctLevel: QRCode.CorrectLevel.H
            });
            var qrcode2 = new QRCode('imgArticleQueryString', {
                text: '',
                width: 150,
                height: 150,
                typeNumber: -1,
                colorDark: '#000000',
                colorLight: '#ffffff',
                correctLevel: QRCode.CorrectLevel.H
            });

            // 显示二维码
            function Myjstree_showQr() {
                var ref = $('#tree_3').jstree(true),
                sel = ref.get_selected(),
                this_val = '';
                if (!sel.length) { return false; }
                _this_val = "#" + sel[0];
                var _this = $(_this_val),
                    _sel = _this.children('a');
                if (_sel.children().hasClass('root')) {
                    $("#categoryList", "#CopyOverviewModal").show().addClass("col-md-offset-3");
                    $("#articleList", "#CopyOverviewModal").hide();
                }
                else if (_sel.children().hasClass('onetree')) {
                    $("#categoryList", "#CopyOverviewModal").show().removeClass("col-md-offset-3");
                    $("#articleList", "#CopyOverviewModal").show().removeClass("col-md-offset-3");
                } else {
                    $("#categoryList", "#CopyOverviewModal").hide();
                    $("#articleList", "#CopyOverviewModal").show().addClass("col-md-offset-3");
                }
                //分类地址
                var url = $("#hidArticleCategoryQueryString").val().replace("vmid", $("#MallID").val()).replace("vpid", $("#ID").val()) + "&showart=1&t=" + encodeURIComponent(_sel.text());
                qrcode1.makeCode(url);

                 $("#articleCategoryQueryString").val(url);

                //内容地址
                var url2 = $("#hidArticleQueryString").val().replace("vmid", $("#MallID").val());
                if (_sel.children().hasClass('onetree')) {
                    url2 = url2.replace("vcid", $("#ID").val()).replace("vscid", null) + "&showart=1";
                }
                else {
                    url2 = url2.replace("vcid", $("#ParentID").val()).replace("vscid", $("#ID").val()) + "&showart=1";
                }
                url2 += "&t=" + encodeURIComponent(_sel.text());
                qrcode2.makeCode(url2);

                $("#articleQueryString").val(url2);

                $("#CopyOverviewModal").modal("show");
            }

            //清除表单上的内容
            function ClearForm() {
                $("#ID").val("0");
                //console.log($("#ID").val());
                $("#Title").val("");
                $("#txtID").val("");
                $("#SubTitle").val("");
                delHTMLPhoto();
                delHTMLPhotoSmall();
                $(":checkbox[name='IsHide']").attr("checked", false);
                $(":checkbox[name='IsHide']").parent("span").removeClass("checked");
                $(":checkbox[name='ISDisplayTitle']").attr("checked", true);
                $(":checkbox[name='ISDisplayTitle']").parent("span").addClass("checked");
                setModel(0, 0);
            }

            // 点击事件
            $('body').on('click', '.jstree-anchor', function () {
                Myjstree_disabled();
            });
            $('#addCategory').click(function () {
                mjstree_create();
            });
            $('#delCategory').click(function () {
                mjstree_delete();
            });
            $('#upCategory').click(function () {
                var up = "up";
                Myjstree_move(up);
                Myjstree_disabled();
            });
            $('#downCategory').click(function () {
                var down = "down";
                Myjstree_move(down);
                Myjstree_disabled();
            });
            $('#btnSaveCategoryLocation').off().on("click", function () {
                setJson();
            });
            $('#preCategory').click(function () {
                Myjstree_showQr();
            });

            function nodeSelected(e, data) {
                var ref = $('#tree_3').jstree(true);
                var categoryId = data.selected[0];
                var sel = ref.get_selected();
                var parentID = ref.get_parent(data.selected);
                $('#ParentID').val(parentID);
                setCategoryData(categoryId);

                var selectedNode = $(".jstree-node[id='" + categoryId + "']").find('a i');
                if (selectedNode.hasClass("root")) { //根节点
                    //ClearForm();
                    //$("#ParentID").val(0);
                    //form.show();
                    setFormInLevel(0);
                }
                else if (selectedNode.hasClass("onetree")) {
                    setFormInLevel(1);
                }
                else {
                    setFormInLevel(2);
                }
                //if (selectedNode.hasClass("root") || selectedNode.hasClass("onetree")) { //根节点或一级分类
                //    $("#addCategory").show();
                //} else {
                //    $("#addCategory").hide();
                //}
                //if (categoryId === "j1_1") { //选中的是全部分类
                //    ClearForm();
                //    $("#ParentID").val(0);
                //    form.show();
                //} else {
                //    var category = getArticleCategory(categoryId);
                //    if (category) {
                //        form.show();
                //        $("#ID").val(category.ID);
                //        $("#Title").val(category.Title);
                //        $("#SubTitle").val(category.SubTitle);
                //        $("#imgLogo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(category.Photo, 750, 380));
                //        $("#Photo").val(category.Photo);
                //        $(":checkbox[name='IsHide']").attr("checked", category.IsHide);
                //        if (category.IsHide) {
                //            $(":checkbox[name='IsHide']").parent("span").addClass("checked");
                //        } else {
                //            $(":checkbox[name='IsHide']").parent("span").removeClass("checked");
                //        }
                //        $(":checkbox[name='ISDisplayTitle']").attr("checked", category.ISDisplayTitle);
                //        if (category.ISDisplayTitle) {
                //            $(":checkbox[name='ISDisplayTitle']").parent("span").addClass("checked");
                //        } else {
                //            $(":checkbox[name='ISDisplayTitle']").parent("span").removeClass("checked");
                //        }
                //        $("#ParentID").val(category.ParentID);
                //    }
                //}
            }
            //填充数据
            function setCategoryData(categoryId) {
                ClearForm();
                var category = getArticleCategory(categoryId);
                if (category) {
                    console.log(category)
                    form.show();
                    $("#ID").val(category.ID);
                    $("#txtID").val(category.ID);
                    if(category.ID) $("#divCategoryID").show();
                    $("#Title").val(category.Title);
                    $("#SubTitle").val(category.SubTitle);
                    if (category.Photo != null && category.Photo != "") {
                        $("#imgLogo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(category.Photo, 750, 380));
                        $("#Photo").val(category.Photo);
                    }
                    if (category.PhotoSmall != null && category.PhotoSmall != "") {
                        $("#imgPhotoSmall").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(category.PhotoSmall, 88, 88));
                        $("#PhotoSmall").val(category.PhotoSmall);
                    }
                    $(":checkbox[name='IsHide']").attr("checked", category.IsHide);
                    if (category.IsHide) {
                        $(":checkbox[name='IsHide']").parent("span").addClass("checked");
                    } else {
                        $(":checkbox[name='IsHide']").parent("span").removeClass("checked");
                    }
                    $(":checkbox[name='ISDisplayTitle']").attr("checked", category.ISDisplayTitle);
                    if (category.ISDisplayTitle) {
                        $(":checkbox[name='ISDisplayTitle']").parent("span").addClass("checked");
                    } else {
                        $(":checkbox[name='ISDisplayTitle']").parent("span").removeClass("checked");
                    }
                    $("#ParentID").val(category.ParentID);

                    setModel(category.CategoryModel, category.ContentModel);
                    form = $("#formInfo")
                    form.validate().form();
                }
                //else { ClearForm(); }
            }
            $("#tree_3").bind("select_node.jstree", nodeSelected);
        }
        falg = false;
    }
    //设置展示方式
    var setModel = function (categoryModelVal, contentModelVal) {
        $("input[name='conModle']").each(function (index) {
            $(this).parent("span").removeClass("checked");
        })
        $("input[name='conModle'][value=" + categoryModelVal + "]").parent("span").addClass("checked");
        $("input[name='conModle1']").each(function (index) {
            $(this).parent("span").removeClass("checked");
        })
        $("input[name='conModle1'][value=" + contentModelVal + "]").parent("span").addClass("checked");
        $(".modle-con").children().each(function (index) {
            $(this).hide();
        })
        $(".modle-con1").children().each(function (index) {
            $(this).hide();
        })
        $(".modle-con").children().eq(categoryModelVal).show();
        $(".modle-con1").children().eq(contentModelVal).show();
    }
    //设置form元素 不同层级显示不同
    var setFormInLevel = function (level) {
        switch (level) {
            case 1:
                $("#addCategory").show();
                $("#divSubTitle").show();
                $("#divPhoto").show();
                $("#divPhotoSmall").show();
                $("#divIsHide").show();
                $("#divCategoryModel").show();
                $("#divContentModel").show();
                $('#helpOne').attr("data-original-title", "对所选分类节点的信息及其在根节点下的分类列表中展示的信息进行配置。");
                $('#helpList').attr("data-original-title", "对所选分类节点下的分类列表、内容列表中涉及的分类、内容的样式进行配置。");
                break;
            case 2:
                $("#addCategory").hide();
                $("#divSubTitle").show();
                $("#divPhoto").show();
                $("#divPhotoSmall").show();
                $("#divIsHide").show();
                $("#divCategoryModel").hide();
                $("#divContentModel").show();
                $('#helpOne').attr("data-original-title", "对所选分类节点的信息及其在上一级分类下的分类列表中展示的信息进行配置。");
                $('#helpList').attr("data-original-title", "对所选分类节点下的内容列表中涉及的内容的样式进行配置。");
                break;
            default:
                $("#addCategory").show();
                $("#divSubTitle").hide();
                $("#divPhoto").hide();
                $("#divPhotoSmall").hide();
                $("#divIsHide").hide();
                $("#divCategoryModel").show();
                $("#divContentModel").hide();
                $('#helpOne').attr("data-original-title", "对根节点的名称进行设置。修改后，根节点下的分类列表的标题随之改变。");
                $('#helpList').attr("data-original-title", "对根节点下的分类列表中涉及的一级分类的样式进行配置。");
        }
    }

    var form = $("#formInfo");
    var pageContent = $("#category_list");
    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            Title: {
                required: true,
                maxlength: 8
            },
            SubTitle: {
                //required: true,
                maxlength: 15
            },
            Photo: {
                checkPhoto: true
            }
        };

        var messageList = {
            Title: {
                required: "请填写标题",
                maxlength: "标题请控制在8个字以内"
            },
            SubTitle: {
                //required: "请填写副标题",
                maxlength: "副标题请控制在15个字以内"
            },
            Photo: {
                checkPhoto: "请填上传图片",
            }
        };

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: ruleList,
            messages: messageList,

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

        $("#btnSave").click(function () {
            form = $("#formInfo")
            if (form.validate().form()) {

                var postData = form.serializeObject();

                postData.CategoryModel = $("input[name='conModle']").parent('.checked').children(0).val();
                postData.ContentModel = $("input[name='conModle1']").parent('.checked').children(0).val();
                postData.ISDisplayTitle = $('.modle-con-pic0').find("div .checker").find('span').hasClass("checked");

                $.ajax({
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    url: "/api/content/article/category/editArticleCategory",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res?.d) {
                            if (res.d?.bizCode==1) {
                                App.showTips("保存成功！", 1500, function () {
                                    setTimeout(function () { window.location.reload(); }, 500);
                                });
                            }
                            else {
                                App.showTips(res.d?.msg || "保存失败");
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips("保存失败，请重试!");
                    }
                });
            }
        });

        jQuery.validator.addMethod("checkPhoto", function (value, element) {
            var pid = $("#ParentID").val();
            if (pid > 0 && $("#Photo").val() == "") {
                return false;
            }
            return true;
        }, "请填上传图片");
    }
    //删除
    var deleteArticleCategory = function (id) {
        $.ajax({
            type: "POST",
            data: { id: parseInt(id) },
            url: "/api/content/article/category/delete",
            success: function (res) {
                if (res?.d) {
                    if (res.d.bizCode == 1) {
                        App.showTips("删除成功！", 1500, function () {
                            setTimeout(function () { window.location.reload(); }, 500);
                        });
                    }
                    else {
                        App.showTips(res.d.msg);
                    }
                }
            },
            error: function (res) {
                App.showTips("删除失败，请重试!");
            }
        });
    }

    function getArticleCategory(categoryId) {
        var result;
        $.ajax({
            type: "POST",
            async: false,
            data: { categoryId: categoryId },
            url: "/api/content/article/category/getArticleCategoryById",
            success: function (res) {
                result = res?.d?.data || {};
            },
            error: function (res) {
                App.showTips("获取分类详情失败，请重试!");
            }
        });

        return result;
    }

    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }
    return {
        init: function () {
            form = $("#formInfo")
            form.hide();
            handleUploadify();
            handleBasicInfo();
            getCategoryList();

            $("#btnCopyCategoryID").click(function () {
                $("#txtID").select();
                document.execCommand("Copy");
                alert("复制成功");
            });
            $('.modle-check .radio-inline').click(function () {

                var _this = $(this),
                    _index = _this.index();
                _this.parent().next().children("div").hide();
                _this.parent().next().children("div").eq(_index).show();
                $('.modle-con-pic0').find("div .checker").children(0).addClass('checked');
            });

            window.delHTMLPhoto = delHTMLPhoto;
            window.delHTMLPhotoSmall = delHTMLPhotoSmall;
        },
        copyAddress: copyAddress
    }
}();