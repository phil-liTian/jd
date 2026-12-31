var Edit = function () {
    var formInfo = $("#configform");

    var handleBasicInfo = function () {
        var error = $(".alert-danger", formInfo);
        var success = $(".alert-success", formInfo);
        formInfo.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                BuyToolTip: {
                    required: true,
                    rangelength: [1, 400]
                }
            },

            messages: {
                BuyToolTip: {
                    required: "请设置默认购买提示语"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-6'));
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


        // 初始化上传控件
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemPhoto", "上传", 56, 25, "div_QueueForUploadify_ItemPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 1280 || ph != 200) {
                            window.alert("请上传尺寸为1280PX*200PX的图片");
                            return false;
                        }

                        imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath,390,60);
                        $("#img_ItemPhoto").attr("src", imgSrc);
                        $("#hi_ItemPhoto").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemoveItemPhoto').click(function () {
            $("#img_ItemPhoto").attr("src", App.FullDefaultSrc);
            $("#hi_ItemPhoto").val('');
        });

        $("#img_Item1Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_Item1Photo", "上传", 56, 25, "div_QueueForUploadify_Item1Photo", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 686 || ph != 320) {
                            window.alert("请上传尺寸为686PX*320PX的图片");
                            return false;
                        }

                        imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 390, 60);
                        $("#img_Item1Photo").attr("src", imgSrc);
                        $("#hi_Item1Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemoveItem1Photo').click(function () {
            $("#img_Item1Photo").attr("src", App.FullDefaultSrc);
            $("#hi_Item1Photo").val('');
        });


        upDowmScrollPicRow("table_ScrollPic");
        upDowmScrollPicRow("divPluginType_table");
        upDowmScrollPicRow("divHotPlugin_table");
    }

    var saveConfig = function () {
        if (formInfo.validate().form()) {
            if (confirm("确认保存？")) {
                var data = formInfo.serializeObject();
                // 滚屏图片
                var scrollpics = $("#table_ScrollPic tbody tr");
                var scrollList = [];
                if (scrollpics.length>0)
                {
                    scrollpics.each(function (index, item) {
                        if ($(item).find("img").length > 0) {
                            $(item).find("img").each(function (index, item1) {

                            })
                        }
                        scrollList.push({
                            ID: $(item).find("td:eq(0)").data("id"),
                            Sort: $(item).find("td:eq(0)").text(),
                            Picture1: $($(item).find("img")[0]).data("src"),
                            Picture: $($(item).find("img")[1]).data("src"),
                            Title: $(item).find("td:eq(3) span").text(),
                            OutLink: $(item).find("td:eq(4)").attr("title")
                        });
                    });
                }

                data.ScrollPictureList = scrollList;
                // 应用分类
                var pluginTypes = $("#divPluginType_table tbody tr");
                var pluginTypeList = [];
                if (pluginTypes.length > 0) {
                    pluginTypes.each(function (index, item) {
                        pluginTypeList.push({
                            ID: $(item).find("td:eq(0)").data("id"),
                            Sort: $(item).find("td:eq(0)").text(),
                            Name: $.trim($(item).find("td:eq(1)").text()),
                        });
                    });
                }
                data.PluginTypeList = pluginTypeList;

                // 热门推荐
                var hotPlugins = $("#divHotPlugin_table tbody tr");
                var hotPluginList = [];
                if (hotPlugins.length > 0) {
                    hotPlugins.each(function (index, item) {
                        hotPluginList.push({
                            ID: $(item).find("td:eq(0)").data("id"),
                            Sort: $(item).find("td:eq(0)").text(),
                            PluginID: $(item).find("td:eq(1)").text().trim(),
                            PluginName: $(item).find("td:eq(2)").text().trim()
                        });
                    });
                }
                data.HotPluginList = hotPluginList;

                var pageContent = $('.portlet-body');
                App.blockUI(pageContent, false);

                $.ajax({
                    url: "/BasicConfig/DoSave",
                    type: "POST",
                    data: data,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips('保存成功', 1500, function () {
                                setTimeout(function () { window.location.href = "/BasicConfig/Index"; }, 500);
                            });
                        }
                        else {
                            App.showTips(res.message || '操作失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        }
    }

    var addScrollPic = function () {
        if ($("#table_ScrollPic tbody tr").length>=5)
        {
            App.showTips("添加失败，最多5张滚屏图片");
            return;
        }
        $("#divScrollPic input[type='text']").val("");
        
        $("input[name='PicRowID']").val("");
        $("input[name='PRowID']").val("");
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_Item1Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#divScrollPic").modal("show");
    }

    var confirmScrollPic = function()
    {
        var item = $("#formScrollPic").serializeObject();

        // 图片 
        if ((item.Picture == "" || item.Picture == null) && (item.Picture1 == "" || item.Picture1 == null)) {
            App.showTips("滚屏图片必填一张");
            return;
        }

        var template = $("#scrollPic_Template").html();
        // 判断已存在数量
        var _Num = $("#table_ScrollPic tbody tr").length + 1;
        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0)
        {
            _Num = item.PicRowID;
        }
        var html = new EJS({ text: template }).render({ data: item, num: _Num });
        
        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0)//编辑
        {
            var $currRow = $("#table_ScrollPic tbody tr:eq(" + (item.PicRowID - 1) + ")");
            $currRow.after($(html));
            $currRow.remove();
        }
        else
        {
            $("#table_ScrollPic tbody").append($(html)[0]);
        }
        upDowmScrollPicRow("table_ScrollPic");
      
        $("#divScrollPic").modal("hide");
    }

    var upDowmScrollPicRow = function (tableId)
    {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        // 重置tr上移下移动状态
        if (allTrs.length > 1) {
            // 全部置为可移动
            allTrs.find("td[data-name='UpDownIcon'] a").removeAttr("disabled");
            var firstTr = $("#" + tableId + " tbody").find("tr:first");
            firstTr.find("td[data-name='UpDownIcon'] a:first").attr("disabled", "disabled");
            var lastTr = $("#" + tableId + " tbody").find("tr:last");
            lastTr.find("td[data-name='UpDownIcon'] a:last").attr("disabled", "disabled");
        }
    }

    var refreshTable = function (tableId)
    {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        if (allTrs.length > 0)
        {
            allTrs.each(function (index,item) {
                $(item).find("td:first").text((index+1));
            });
        }
        upDowmScrollPicRow(tableId);
    }

    var moveUpSrollPic = function(target,type)
    {
        var $tr = $(target).parents("tr");
        if ($tr.index() != 0) {
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.prev().find("td:first").text());
            $tr.prev().find("td:first").text(currRowNum);
            $tr.prev().before($tr);
            
        }
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }


    var moveDownSrollPic = function (target, type) {
        var $tr = $(target).parents("tr");
        $tr.fadeOut().fadeIn();
        var currRowNum = $tr.find("td:first").text();
        $tr.find("td:first").text($tr.next().find("td:first").text());
        $tr.next().find("td:first").text(currRowNum);
        $tr.next().after($tr);
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }

    var editSrollPic = function(target)
    {
        //初始赋空
        $("#formScrollPic").find("input").val("");
        $("#img_ItemPhoto").attr("defaultsrc", "");
        $("#img_Item1Photo").attr("defaultsrc", "");

        var $tr = $(target).parents("tr");
        $("input[name='PicRowID']").val($tr.find("td:eq(0)").text());
        $("input[name='PRowID']").val($tr.find("td:eq(0)").data("id"));
        $("input[name='Title']").val($tr.find("td:eq(3)").find("span").text());
        $("input[name='OutLink']").val($tr.find("td:eq(4)").attr("title"));
        $("#img_Item1Photo").attr("defaultsrc", $tr.find("td:eq(1)").find("img").attr("src")).attr("src", $tr.find("td:eq(1)").find("img").attr("src"));
        $("#img_ItemPhoto").attr("defaultsrc", $tr.find("td:eq(2)").find("img").attr("src")).attr("src", $tr.find("td:eq(2)").find("img").attr("src"));
        $("input[name='Picture1']").val($tr.find("td:eq(1)").find("img").data("src"));
        $("input[name='Picture']").val($tr.find("td:eq(2)").find("img").data("src"));
        $("#divScrollPic").modal("show");
    }

    var delSrollPic = function(target)
    {
        $(target).parents("tr").remove();
        refreshTable("table_ScrollPic");
    }

    var addPluginType = function()
    {
        $("#divPluginType input[type='text']").val("");
        $("input[name='TypeRowID']").val("");
        $("input[name='TRowID']").val("");
        $("#divPluginType").modal("show");
    }


    var confirmPluginType = function () {
        var item = $("#formPluginType").serializeObject();

        // 判断名称
        if (item.TypeName == "" || item.TypeName == null) {
            App.showTips("分类名称必填");
            return;
        }

        var template = $("#pluginType_Template").html();
        // 判断已存在数量
        var _Num = $("#divPluginType_table tbody tr").length + 1;
        if (item.TypeRowID != "" && item.TypeRowID != null && item.TypeRowID > 0) {
            _Num = item.TypeRowID;
        }
        var html = new EJS({ text: template }).render({ data: item, num: _Num });

        if (item.TypeRowID != "" && item.TypeRowID != null && item.TypeRowID > 0)//编辑
        {
            var $currRow = $("#divPluginType_table tbody tr:eq(" + (item.TypeRowID - 1) + ")");
            $currRow.after($(html));
            $currRow.remove();
        }
        else {
            $("#divPluginType_table tbody").append($(html)[0]);
        }
        upDowmScrollPicRow("divPluginType_table");

        $("#divPluginType").modal("hide");
    }

    var editPluginType = function (target) {
        var $tr = $(target).parents("tr");
        $("input[name='TypeRowID']").val($tr.find("td:eq(0)").text());
        $("input[name='TRowID']").val($tr.find("td:eq(0)").data("id"));
        $("input[name='TypeName']").val($.trim($tr.find("td:eq(1)").text()));
        $("#divPluginType").modal("show");
    }

    var delHotPlugin = function (target) {
        var currentRow = $(target).parents("tr");
        currentRow.remove();
        refreshTable("divHotPlugin_table");
    }
    var delPluginType = function (target) {
        if (confirm("确认删除？")) {
            var currentRow = $(target).parents("tr");
            var currentId = currentRow.find("td:first").data("id");
            if (currentId == "" || currentId == null) {
                currentRow.remove();
                refreshTable("divPluginType_table");
                return;
            }

            // 判断是否被使用   + 是否又二级分类
            $.ajax({
                url: "/BasicConfig/IsPluginTypeUsed",
                type: "POST",
                data: { typeId: currentId, id: $("#ID").val() },
                success: function (res) {
                    if (res.success) {
                        currentRow.remove();
                        refreshTable("divPluginType_table");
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

    //显示二级分类
    var twoType = function (tid)
    {
        getTwoTypeData(tid, function (res) {

            if (typeof (res) == "string") {
                var html = "<div id='twoTypeList'>"+res+"</div>";
                showConfirm(html, function (r) {
                    if (confirm("确认保存？")) {
                        // 应用二级分类
                        var TwopluginTypes = $("#TwoTypeList tbody tr");
                        var TwopluginTypeList = [];
                        if (TwopluginTypes.length > 0) {
                            TwopluginTypes.each(function (index, item) {
                                TwopluginTypeList.push({
                                    ID: $(item).find("td:eq(0)").data("id"),
                                    Sort: $(item).find("td:eq(0)").text(),
                                    Name: $.trim($(item).find("td:eq(1)").text()),
                                    ParentID: $("#TwoPrentID").val()
                                });
                            });
                        }

                        var pageContent = $('.portlet-body');
                        App.blockUI(pageContent, false);

                        $.ajax({
                            url: "/BasicConfig/TwoEdit",
                            type: "POST",
                            data: { Id: $("#ID").val(), tId: $("#TwoPrentID").val(), listPlugin: TwopluginTypeList },
                            success: function (res) {
                                App.unblockUI(pageContent);
                                if (res.success) {
                                    App.showTips(res.message || '操作成功');
                                    $("#TwoPluginType").modal("hide");
                                    getTwoTypeData(res.parentId, function (res) {
                                        $("#twoTypeList").html("");
                                        $("#twoTypeList").html(res);
                                    });
                                }
                                else {
                                    App.showTips(res.message || '操作失败');
                                }

                            },
                            error: function () {
                                App.unblockUI(pageContent);
                                App.showTips('操作失败，请重试！');
                            }
                        });
                    }

                }, { title: "编辑二级分类" });

            }
            else {
                App.showTips(res.message || '获取失败');
            }

        });

       
    }


    var getTwoTypeData = function (tid,callbak)
    {
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            url: "/BasicConfig/TwoType",
            type: "POST",
            data: { Id: $("#ID").val(), tId: tid },
            success: function (res) {
                App.unblockUI(pageContent);
                callbak(res);
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    }

    var getPluginList = function () {
        var postData = {
            pageIndex:1,
            pageSize: 20,
            jsFunc: "List.getList",
            name: $("#Name").val() || "",
            status: $("#Status").val()||"",
            pluginTypeID: $("#PluginTypeID").val()||"",
            twoPluginTypeID: $("#TwoPluginTypeID").val()||"",
            sortBy: "",
            sortDir: ""
        };

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/BasicConfig/PluginList",
            success: function (res) {
                $("#hotRecommend_body").html(res);
                $("#hotRecommend_dialog").modal('show');
                debugger
            },
            error: function (res) {
                App.unblockUI(pageContent.closest('.portlet'));
                App.showTips('操作失败，请重试！');
            }
        });

    }


    var moveSoer = function (v, target) {
        var $tr = $(target).parents("tr");
        if ($tr.index() != 0 && v==1) {
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.prev().find("td:first").text());
            $tr.prev().find("td:first").text(currRowNum);
            $tr.prev().before($tr);
        }
        if (v == 2)
        {
            var $tr = $(target).parents("tr");
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.next().find("td:first").text());
            $tr.next().find("td:first").text(currRowNum);
            $tr.next().after($tr);
        }
     
        upDowmScrollPicRow("TwoTypeList");


    };

    var twoShow = function (_t, titleName) {
        $("#twoTypeTitle").text(titleName)
        if (_t == null) {
            $("#TwoName").val("");
            $("#SortNo").val("");
            $("#_ID_").val("");
        } else {
            var $tr = $(_t).parents("tr");
            $("#TwoName").val($tr.find("td").eq(1).text());
            $("#SortNo").val($tr.find("td").eq(0).text());
            $("#_ID_").val($tr.find("td").eq(0).data("id"));

        }
        $("#TwoPluginType").modal("show");
    };

    var twoEdit = function () {

        var item = { TypeName: $("#TwoName").val(), TypeRowID: $("#SortNo").val(), TRowID: $("#_ID_").val() };

        // 判断名称
        if (item.TypeName == "" || item.TypeName == null) {
            App.showTips("分类名称必填");
            return;
        }

        var template = $("#twoPluginType_Template").html();
        //// 判断已存在数量
        var _Num = $("#TwoTypeList tbody tr").length + 1;
        if (item.TypeRowID != "" && item.TypeRowID != null && item.TypeRowID > 0) {
            _Num = item.TypeRowID;
        }

        var html = new EJS({ text: template }).render({ data: item, num: _Num });

        if (item.TypeRowID != "" && item.TypeRowID != null && item.TypeRowID > 0)//编辑
        {
            var $currRow = $("#TwoTypeList tbody tr:eq(" + (item.TypeRowID - 1) + ")");
            $currRow.after($(html));
            $currRow.remove();
        }
        else {
            $("#TwoTypeList tbody").append($(html)[0]);
        }
        upDowmScrollPicRow("TwoTypeList");

        $("#TwoPluginType").modal("hide");


    };


    var twoDel = function (target) {

        if (confirm("确认删除？")) {

            var currentRow = $(target).parents("tr");
            var currentId = currentRow.find("td:first").data("id");
            if (currentId == "" || currentId == null) {
                currentRow.remove();
                refreshTable("divPluginType_table");
                return;
            }

            // 判断是否被使用
            $.ajax({
                url: "/BasicConfig/twoDel",
                type: "POST",
                data: { typeId: currentId },
                success: function (res) {
                    if (res.success) {
                        currentRow.remove();
                        refreshTable("TwoTypeList");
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



    /****
      * 弹出框 -> 弹出内容 | 确定回调事件 | 作者：景江涛 |拷贝新版app js里面的方法
     ****/
    var showConfirm = function (_body, callback, options) {
        var _this = this;
        var _options = {
            title: "警告",
            body: "" || _body,
            onOk: callback,
            onClose: Close,
            btnOk: "确认",
            hideOk: false,
            btnClose: "取消",
            hideClose: false,
            clickShow: false
        };
        $.extend(_options, options);

        var _dialog = $("#confirm_dialog");
        var _btnOk = _dialog.find("#confirm_btn_ok");
        var _btnClose = _dialog.find("#confirm_btn_Cancel");
        var _body = _dialog.find("#confirm_body");
        var _title = _dialog.find("#confirm_title");

        $(_title).html(_options.title);
        $(_body).html(_options.body);
        $(_btnOk).html(_options.btnOk);
        $(_btnClose).html(_options.btnClose);
        $(_dialog).modal('show');
        if (_options.hideOk) {
            $(_btnOk).hide();
        }
        if (_options.hideClose) {
            $(_btnClose).hide();
        }
        $("#confirm_btn_ok").unbind().bind("click", function () {
            if (!_options.clickShow) {
                $('#confirm_dialog').modal('hide');
            }
            _options.onOk(_options);
        });
        $("#confirm_btn_Cancel").unbind().bind("click", function () {
            _options.onClose();
        });

        function Close() {
            $('#confirm_dialog').modal('hide');

        };

    }
    var comfirm = function () {
        debugger;
        selectedPluginList = [];
        var checks = $("#pluginList").closest("tbody").find("i.icon-check");
        for (var i = 0; i < checks.length; i++) {
            var selectedPlugin = $(checks[i]).closest("td").siblings("td");
            selectedPluginList.push({ ID: $(selectedPlugin[0]).text(), Name: $(selectedPlugin[1]).text() });
        }
        var template = $("#hotPlugin_Template").html();
        // 判断已存在数量
        var _Num = $("#divHotPlugin_table tbody tr").length + 1;
        // 判断重复
        if ($("#divHotPlugin_table tbody tr").length > 0)
        {
            for (var k = 0; k < $("#divHotPlugin_table tbody tr").length; k++)
            {
                debugger
                var id = $($($("#divHotPlugin_table tbody tr")[k]).find("td")[1]).text().trim();
                for (var j = 0; j < selectedPluginList.length; j++) {
                    if (selectedPluginList[j].ID == id)
                    {
                        App.showTips("["+selectedPluginList[j].Name+"]已添加!,请勿重复添加");
                        return;
                    }
                }
            }
        }
        var html = new EJS({ text: template }).render({ data: selectedPluginList, num: _Num });

        $("#divHotPlugin_table tbody").append(html);
        $("#hotRecommend_dialog").modal('hide');
        upDowmScrollPicRow("divHotPlugin_table");

    }



    return {
        init: function () {
            handleBasicInfo();
        },
        twoDel:twoDel,
        twoEdit:twoEdit,
        twoShow:twoShow,
        MoveSoer:moveSoer,
        TwoType:twoType,
        saveConfig: saveConfig,
        addScrollPic: addScrollPic,
        confirmScrollPic: confirmScrollPic,
        moveUpSrollPic: moveUpSrollPic,
        moveDownSrollPic: moveDownSrollPic,
        editSrollPic: editSrollPic,
        delSrollPic: delSrollPic,
        addPluginType: addPluginType,
        confirmPluginType: confirmPluginType,
        editPluginType: editPluginType,
        delPluginType: delPluginType,
        getPluginList:getPluginList,
        comfirm: comfirm,
        delHotPlugin: delHotPlugin
    };

}();