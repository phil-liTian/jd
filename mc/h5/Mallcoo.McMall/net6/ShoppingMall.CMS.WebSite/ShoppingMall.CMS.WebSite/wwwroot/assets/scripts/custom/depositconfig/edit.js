
var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交
    var regNum = /^[0-9]*$/;
    var regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/;
    var regSizeNum = /^[1-9]\d*$/;

    var _GroupItems = []; //只有进入页面时才从db取，其他时间变更都在浏览器端，然后保存时提交到db

    //当前是否正在处理数据
    var isHandleing = false;

    //添加列表项
    function addFuncItem() {
        showFuncItemConfirm();
    }
    function editFuncItem(obj) {

        var num = $(obj).parents("tr").find('input[data-name="Num"]').val();
        var index = num - 1;
        var item = ItemList[index];

        showFuncItemConfirm(item, num);
    }

    //删除列表项
    function delFuncItem(obj) {
        //var index = $($(obj).closest("tr").children()[0]).text() - 1;
        var num = $(obj).parents("tr").find('input[data-name="Num"]').val();
        var index = num - 1;
        $(obj).closest("tr").remove();

        ItemList.splice(index, 1);

        //刷新列表
        reflashFuncItems();
    }

    function sortNumChange(obj) {

        var num = $(obj).parents("tr").find('input[data-name="Num"]').val();
        var index = num - 1;
        var item = ItemList[index];

        var sort = $(obj).parents("tr").find('input[data-name="Sort"]').val();
        item.Sort = sort;

        //刷新列表
        reflashFuncItems();
    }

    //根据类型设置添加选项
    function showFuncItemConfirm(item, editNum) {
        isHandleing = false;

        var action = !item ? "添加" : "编辑";

        GoodPhoto.init($("#divItemPhoto"), "sharePhoto", {
            whType: -1,
            width: 400,
            height: 400,
            mb: 2,
            sugWidth: 0,
            sugHeight: 0,
            fileType: "png,jpeg,jpg"
        }, function (resJSON) {
            $("#itemPhoto").val("mc/" + resJSON.filePath);
        }, function () {
            $("#itemPhoto").val("");
        }, null, "请上传400x400,2M以内的图片")


        $("#FuncItemName").closest("div").show();

        $("#labelFuncItemName").html("<span class='required'>*</span>寄存方式名称：");
        $("#labelFuncItemIntro").html("<span class='required'>*</span>酒窖简介：");
        $("#labelFuncItemDesc").html("<span class='required'>*</span>酒窖说明：");
        $("#labelFuncItemPhoto").html("<span class='required'>*</span>示意图：");
        $("#labelFuncItemAmount").html("<span class='required'>*</span>每瓶酒寄存服务费：");
        $("#labelFuncItemFreeTime").html("免费储存时长：");
        var tips = "建议尺寸：400*400 像素，最多可上传1张";
        $("#divConfirm_FuncItem .side-right-tips").remove();

        //清空
        $("#itemNum").val("");
        $("#itemPhoto").val("");
        $("#FuncItemName").val("");
        $("#FuncItemIntro").val("");
        $("#FuncItemDesc").val("");
        $("#FuncItemAmount").val("");
        $("#FuncItemFreeTime").val("");
        GoodPhoto.setPhotoValue($("#divItemPhoto"), { Photo: "", PhotoWidth: 500, PhotoHeight: 400 });


        if (item) {//编辑
            $("#itemNum").val(editNum);
            $("#itemPhoto").val(item.Photo);
            $("#FuncItemName").val(item.Name);
            $("#FuncItemIntro").val(item.Intro);
            $("#FuncItemDesc").val(item.Desc);
            $("#FuncItemAmount").val(item.UnitFee);
            $("#FuncItemFreeTime").val(item.FreeDuration);
            GoodPhoto.setPhotoValue($("#divItemPhoto"), { Photo: item.Photo, PhotoWidth: 500, PhotoHeight: 400 });
        }

        $("#divConfirm_FuncItem .modal-title").text(action);
        $('#divConfirm_FuncItem').on('shown.bs.modal', function () {
            $('#FuncItemIntro').xheditor({
                tools: 'skin1',
                loadCSS: "https://mem-mpres" + _siteDomain +".com.cn/libs/xheditor/1.1.14/xheditorResetSet.css",
                upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            });
        })
        $("#divConfirm_FuncItem").modal("show");

        isHandleing = false;
    }

    //确认增加或修改列表项
    function confirmFuncItem() {
        if (isHandleing) {
            App.showTips("处理数据中，请稍等！");
            return;
        }
        isHandleing = true;


        var $obj = null;

        $obj = $("#divFuncItems_IndexMenu");

        if ($("#FuncItemName").val().trim() == "") {
            App.showTips("名称不能为空");
            isHandleing = false;
            return;
        }

        if ($("#FuncItemIntro").val().trim() == "") {
            App.showTips("酒窖简介不能为空");
            isHandleing = false;
            return;
        }

        if ($("#FuncItemDesc").val().trim() == "") {
            App.showTips("酒窖说明不能为空");
            isHandleing = false;
            return;
        }

        if ($("#FuncItemAmount").val().trim() == "") {
            App.showTips("请输入酒寄存服务费");
            isHandleing = false;
            return;
        }
        if ($("#itemPhoto").val().trim() == "") {
            App.showTips("请上传图片");
            isHandleing = false;
            return;
        }

        var item = {};
        if ($("#itemNum").val() == "") {//添加
            ItemList.push(item);
        }
        else {//编辑
            var index = $("#itemNum").val() - 1;
            item = ItemList[index];
        }

        item.Name = $("#FuncItemName").val().trim();
        item.Intro = window.filterXSSVal($("#FuncItemIntro").val().trim());
        item.Desc = $("#FuncItemDesc").val().trim();
        item.UnitFee = $("#FuncItemAmount").val().trim();
        item.FreeDuration = $("#FuncItemFreeTime").val().trim()
        item.Photo = $("#itemPhoto").val();
        item.PhotoWidth = 75;
        item.PhotoHeight = 19;

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            reflashFuncItems();
        }
        else {//编辑
            var trIndex = $("#itemNum").val() - 1;
            var editTR = $obj.find("table tbody tr")[trIndex];

            $($(editTR).find('[data-name="Name"]')).html(item.Name);
            $($(editTR).find('[data-name="Desc"]')).html(item.Desc);
            $($(editTR).find('[data-name="Type"]')).html(item.Type);
            $($(editTR).find('[data-name="UniqueID"]')).html(item.UniqueID);
            $($(editTR).find('[data-name="Amount"]')).html(item.UnitFee + "/年/瓶");
            if (item.FreeDuration) {
                $($(editTR).find('[data-name="FreeDuration"]')).html(item.FreeDuration + "个月");
            } else {
                $($(editTR).find('[data-name="FreeDuration"]')).html("---");
            }
            $($(editTR).find('input[data-name="Sort"]')).val(item.Sort);
            $($(editTR).find('.tuijian')).val(item.Type == 2 ? "取消厂长推荐" : "设为厂长推荐");

            var _photo = GoodPhoto.getPhotoSrcByVal(item.Photo, 40, 40);
            $($(editTR).find('[data-name="Photo"] img')).attr("src", _photo);

        }
        $("#divConfirm_FuncItem").modal("hide");
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems() {
        var $obj = $("#divFuncItems_IndexMenu");

        //展现列表项
        $obj.find("table tbody").empty();
        var num = 1;

        $(ItemList).each(function (index, item) {

            var html = $($("#ejsFuncItemTR").text()).clone();
            html.find('input[data-name="Num"]').val(num++);
            html.find('input[data-name="UniqueID"]').val(item.UniqueID);
            html.find('input[data-name="Type"]').val(item.Type);
            html.find('input[data-name="Intro"]').val(item.Intro);
            html.find('[data-name="Name"]').html(item.Name);
            html.find('[data-name="Desc"]').html(item.Desc);
            html.find('[data-name="Amount"]').html(item.UnitFee + "/年/瓶");
            if (item.FreeDuration) {
                html.find('[data-name="FreeDuration"]').html(item.FreeDuration + "个月");
            } else {
                html.find('[data-name="FreeDuration"]').html("--");
            }
            html.find('input[data-name="Sort"]').val(item.Sort);
            html.find('.tuijian').html(item.Type == 2 ? "取消厂长推荐" : "设为厂长推荐");

            var _photo = GoodPhoto.getPhotoSrcByVal(item.Photo, 40, 40);
            html.find('[data-name="Photo"] img').attr("src", _photo);

            $obj.find("table tbody").append(html);
        });
    }

    var isPosting = false; //是否正在提交，防js重复提交
    var doEdit = function () {
        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }
        var postData = $("#form1").serializeObject();
        postData.Items = ItemList;

        var desc = $("#Desc").val();
        postData.Desc = window.filterXSSVal(desc);

        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DepositConfig/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/DepositConfig/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err, 5000);
                    isPosting = false;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
                isPosting = false;
            }
        });
    };

    var handle = function () {

        reflashFuncItems();

        $('#STime,#ETime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });


        $('#Desc').xheditor({
            tools: 'skin1',
            loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }

    var setTuijian = function (obj) {
        var type = $(obj).parents("tr").find('input[data-name="Type"]').val();
        var tips = "是否确认设置为厂长推荐";
        var url = "/DepositConfig/Recommend";
        if (type == 2) {
            tips = "是否确认取消设置为厂长推荐";
            url = "/DepositConfig/CancelRecommend";
        }

        var index = $(obj).parents("tr").find('input[data-name="Num"]').val() - 1;
        item = ItemList[index];
        var UniqueID = $(obj).parents("tr").find('input[data-name="UniqueID"]').val();

        App.showConfirm({
            msg: tips, yesBtnShow: true, yesBtnCallback: function () {
                if (!UniqueID) {
                    item.Type = type == 2 ? 1 : 2;
                    reflashFuncItems();
                    $('#modal_tip').modal('hide');
                } else {
                    var pageContent = $('#selectProductDiv');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        async: false,
                        data: {
                            mallId: $("#MallID").val(),
                            shopId: $("#ShopID").val(),
                            depositConfigId: $("#ID").val(),
                            uniqueID: UniqueID,
                        },
                        url: url,
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res.Code == 1) {
                                App.showTips('操作成功');
                                item.Type = type == 2 ? 1 : 2;
                                reflashFuncItems();
                                return;
                            }
                            App.showTips(res.Message);
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }
            }, cancelBtnShow: true
        })
    }
    return {
        init: function () {
            handle();
            window.addFuncItem = addFuncItem;
            window.editFuncItem = editFuncItem;
            window.delFuncItem = delFuncItem;
            window.sortNumChange = sortNumChange;
            window.confirmFuncItem = confirmFuncItem;
            window.doEdit = doEdit;
        },
        addFuncItem: addFuncItem,
        editFuncItem: editFuncItem,
        delFuncItem: delFuncItem,
        setTuijian: setTuijian,
        sortNumChange,
        doEdit: doEdit,
        confirmFuncItem: confirmFuncItem
    };
}();