var Edit = function () {
    var form = $('#formWeixinMenu');

    //获取菜单列表
    function getButtonList() {
        var buttonList = [];
        var menuList = $("#menuList dl");
        for (var i = 0; i < menuList.length; i++) {
            var $rootItem = $(".root_button").eq(i);
            var rootBtn = getButton($rootItem);
            rootBtn.sub_button = [];

            for (var j = 0; j < menuList.eq(i).find("dd").length; j++) {
                var $item = $rootItem.parents("dl").find(".sub_button").eq(j);
                var subBtn = getButton($item);
                rootBtn.sub_button.push(subBtn);
            }
            buttonList.push(rootBtn);
        }
        return buttonList;
    }

    //获取菜单
    function getButton($item) {
        var button = {};
        button.MenuStatus = $item.find("[name=IsOn]").is(':checked') ? 1 : 0;
        button.Name = $item.attr("data-name");
        button.Type = $item.attr("data-type");
        button.Url = $item.attr("data-url");
        button.CmsType = $item.attr("data-cmsType");
        button.Key = $item.attr("data-key");
        button.RefID = $item.attr("data-refid");
        if (button.RefID == "") {
            button.RefID = 0;
        }
        button.Text = $item.attr("data-text");
        button.ActivityType = $item.attr("data-activitytype");
        button.CategoryID = $item.attr("data-type1");
        button.SubCategoryID = $item.attr("data-type2");
        if (button.CmsType == "miniprogram") {
            button.miniprogram = {};
            var mini = button.miniprogram;

            mini.extappid = $item.attr("data-mini-extappid");
            mini.isthird = (mini.extappid == -100);
            if (mini.extappid == -100) {
                //第三方小程序
                button.appid = $item.attr("data-mini-appid");
                button.pagepath = $item.attr("data-mini-pagepath");
                button.url = $item.attr("data-mini-url");
            }
            else {
                //本项目小程序
                button.appid = mini.extappid;
                mini.linktype = $item.attr("data-mini-linktype");
                if (mini.linktype == 1) {
                    mini.activitytype = $item.attr("data-mini-activitytype");
                }
                else if (mini.linktype == 2) {
                    mini.innerurl = $item.attr("data-mini-innerurl");
                }
            }
        }

        return button;
    }


    //对话框
    function dialogFn(title, isDel, isLevel1) {
        var btn = "delete-confirm-btn";
        if (!title) {
            title = "输入提示框"
        }

        isLevel1 = isLevel1 || 0;
        var btnTips = isLevel1 ? "一级菜单字数最多8个字（其中中文最多4个字）" : "二级菜单名称名字不多于8个汉字或16个字母";
        var content;
        if (isDel == true) {
            content = '<div class="page_msg large simple default ">'
                    + '<div class="inner group">'
                    + '  <span class="msg_icon_wrapper"><i class="icon_msg warn "></i></span>'
                    + ' <div class="msg_content ">'
                    + '<h4>删除确认</h4>'
                    + '<p>删除后该菜单下设置的消息将不会被保存</p>'
                    + '</div>'
                    + '</div>'
                    + '</div>';
        }
        else {
            content = '<form id="popupForm_" method="post" class="form" onsubmit="return false;" novalidate="novalidate">'
                   + '<div class="form-horizontal form-submit">'
                   + '<div class="row">'
                   + '<div class="col-md-12" style="margin-bottom: 5px;">' + btnTips + '</div>'
                   + '<div class="col-md-12">'
                   + '<input type="text" class="form-control" id="oneMenu_ipt" name="popInput" value="">'
                   + '<div class="help-block" style="color: #e15f63;margin-top: 5px;"></div>'
                   + '</div>'
                   + '</div>'
                   + '</div>'
                   + '<div class="js_verifycode"></div>'
                   + '</form>'
            btn = "popUp-confirm-btn";
        }
        var htmlStr = '<div class="modal fade dialog_wrp1" aria-hidden="true" tabindex="-1" data-islevel1="' + isLevel1 + '">'
                  + '<div class="modal-dialog">'
                  + '<div class="modal-content">'
                  + '<div class="modal-header">'
                  + '<b>'
                  + title
                  + '</b>'
                  + '<button type="button" class="close js-hide-pop" data-dismiss="modal" aria-hidden="true"></button>'
                  + '</div>'
                  + '<div class="modal-body">'
                  + '<div class="simple_dialog_content">'
                  + content
                  + '</div>'
                  + '</div>'
                  + '<div class="modal-footer">'
                  + '<button class="btn default popUp-cancle-btn" type="button">取消</button>'
                  + '<button class="btn blue '
                  + btn
                  + '" type="button">确认</button>'
                  + '</div>'
                  + '</div>'
                  + '</div>'
                  + '</div>';
        $(htmlStr).appendTo($("body"));
        $(".dialog_wrp1").modal('show');
    }

    //验证url
    function checkUrl(str) {
        function indexOfFn(str, arr) {
            var revalue;
            for (var i = 0; i < arr.length; i++) {
                if (str.indexOf(arr[i]) > -1) {
                    revalue = true;
                    break;
                } else {
                    revalue = false;
                }
            }
            return revalue
        }
        var arrStart = ["http://www.", "http://", "www."];
        var arrEnd = [".com", ".cn", ".gov.cn", ".org", ".wang", ".top", ".name", ".info", ".biz", ".cc", ".tv", ".me", ".co", ".so", ".tel", ".mobi", ".asia"];
        var revalue = indexOfFn(str, arrStart) && indexOfFn(str, arrEnd);
        return revalue
    }

    //验证长度
    function checkLength(str) {
        var count = 0;
        for (var i = 0; i < str.length; i++) {
            if (str.charCodeAt(i) > 255) {
                count += 2
            } else {
                count++
            }
        }
        return count;
    }

    //验证一级菜单长度
    function checkLength_L1(str) {
        var count = 0;
        var cnCount = 0;
        var enCount = 0;
        for (var i = 0; i < str.length; i++) {
            if (str.charCodeAt(i) > 255) {
                count += 2;
                cnCount++;
            } else {
                count++;
                enCount++;
            }
        }
        
        var res = (str.length <= 8 && cnCount <= 4 && enCount <= 8);
        return res;
    }


    //保存3x5菜单
    function menuSave(menuID, mallID) {
        var buttonList = getButtonList();

        if (buttonList) {
            for (var i in buttonList) {
                if (!checkLength_L1(buttonList[i].Name)) {
                    alert("一级菜单字数最多8个字（其中中文最多4个字）");
                    return false;
                }
            }
        }
        var url = "/weixin/DoMenuSave";
        $.ajax({
            type: "POST",
            dataType: 'json',
            data: { "menuID": menuID, "mallID": mallID, 'buttonList': JSON.stringify(buttonList) },
            url: url,
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                    if (res.success) {
                        if (confirm("是否发布到微信公众账号")) {
                            menuPub(res.data.ID, mallID);
                        } else {
                            window.location.href = "/Weixin/MenuList/?mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                        }
                    }
                });

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });

    }

    //发布到微信
    function menuPub(menuID, mallID) {
        var url = "/weixin/DoMenuPub";
        $.ajax({
            type: "POST",
            dataType: 'json',
            data: { "menuID": menuID },
            url: url,
            success: function (res) {
                App.showTips(res.success ? "发布成功,菜单将在48小时内生效,如立即查看效果请重新关注公众号！" : res.err, 1500, function () {
                    if (res.success) {
                        //window.location.reload();
                        window.location.href = "/Weixin/MenuList/?mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                    }
                    else {
                        window.location.href = "/Weixin/MenuEdit/?menuid=" + menuID + "&mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                    }
                });
            },
            error: function (res) {
                App.showTips('操作失败，请重试！', 1500, function () {
                    window.location.href = "/Weixin/MenuEdit/?menuid=" + menuID + "&mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                });
            }
        });
    }


    //预览
    function preview(menuID) {
        var buttonList = getButtonList();
        var url = "/weixin/MenuPreview?menuID=" + menuID + "&buttonList="; //+ escape(JSON.stringify(buttonList));
        return url;
    }


    //从当前按钮数据更新表单区域
    function updateActionAreaFromCurrentData() {
        //获取当前按钮数据
        var activityType = $(".current").attr("data-activitytype");//列表或系统功能
        var type1 = $(".current").attr("data-type1");//一级分类
        var type2 = $(".current").attr("data-type2");//二级分类
        var url = $(".current").attr("data-url");
        var refID = $(".current").attr("data-refid");//详情或图文
        var text = $(".current").attr("data-text");//文字
        var type = $(".current").attr("data-type");//事件类型
        var key = $(".current").attr("data-key");


        //显示某一响应方式
        $(".action-area").hide();
        var cmsType = $(".current").attr("data-cmsType");
        if (cmsType == undefined) {
            cmsType = "";
        }
        else {
            $(".action-area").hide();
            $("#" + cmsType + "Div").show();
        }

        $("#cmsTypeSelect").val(cmsType);

        switch (cmsType) {
            case "list"://列表
                if (activityType) {
                    $("#listType").val(activityType);
                }
                else {
                    $("#listType").val("");
                }
                //显示一级分类
                showListType1();

                if (type1) {
                    $("#listType1").val(type1);
                    //显示二级分类
                    showListType2($("#listType1").val());

                    if (type2) {
                        $("#listType2").val(type2);
                    }
                    else {
                        $("#listType2").val("");
                    }
                }
                else {
                    //隐藏二级分类
                    $("#listType2").val("");
                    $("#listType2").hide();
                }
                break;

            case "detail"://详情
                //清空
                $("#detailType").val("");
                $("#detailItem img").attr("src", "");
                $("#detailItem img").attr("srcvalue", "");

                if (refID) {
                    getActivityImg(refID);
                }
                break;

            case "url"://链接
                if (url) {
                    $("#urlText").val(url);
                }
                else {
                    $("#urlText").val("");
                }
                break;

            case "sysfunc"://系统功能
                if (activityType) {
                    $("#ActivityType_Link").val(activityType);
                }
                else {
                    $("#ActivityType_Link").val("");
                }
                break;

            case "text"://文本
                if (text) {
                    $("#textarea").val(text)
                }
                else {
                    $("#textarea").val("");
                }
                break;

            case "article"://图文
                //清空
                $("#detailType").val("");
                $("#detailItem img").attr("src", "");
                $("#detailItem img").attr("srcvalue", "");
                $("#articleItem").html("");
                if (refID) {
                    getArticle(refID);
                }
                break;

            case "image"://图文
                $("#imageItem").html("");
                if (refID) {
                    showImage($("#MallID").val(), refID);
                }
                break;

            case "custom"://事件
                if (type) {
                    $("#typeSelect").val(type);
                }
                else {
                    $("#typeSelect").val("");
                }
                break;

            case "miniprogram"://小程序
                EditMiniprogram.editOne();
                break;

            default:
                break;
        }

    }


    //响应方式变更，以表单区域更新左边按钮区域的数据
    var showCmsType = function () {
        //清空当前按钮数据
        $(".current").attr("data-activitytype", "");//列表分类、详情分类或系统功能
        $(".current").attr("data-type1", "");//一级分类
        $(".current").attr("data-type2", "");//二级分类
        $(".current").attr("data-url", "");
        $(".current").attr("data-refid", "");//详情或图文
        $(".current").attr("data-type", "");//事件类型

        //清空之前的选择
        $("#detailItem img").attr("src", "");
        $("#detailItem img").attr("srcvalue", "");
        $("#articleItem").empty();

        //显示某一响应方式
        $(".action-area").hide();
        var cmsType = $(".current").attr("data-cmsType");
        if (cmsType) {
            $("#" + cmsType + "Div").show();
        }
        else {
            return;
        }


        switch (cmsType) {
            case "list"://列表
                //清空
                $("#listType").val("");

                //显示一级分类
                showListType1();
                //根据一级分类显示二级分类（一般都是隐藏）
                showListType2($("#listType1").val());
                break;

            case "detail"://详情
                //清空
                $("#detailType").val("");
                $("#detailItem img").attr("src", "");
                $("#detailItem img").attr("srcvalue", "");
                break;

            case "url"://链接
                //清空
                $("#urlText").val("");
                break;

            case "miniprogram":
                EditMiniprogram.getin();
                break;

            case "sysfunc"://系统功能
                //清空
                $("#ActivityType_Link").val("");
                break;

            case "text"://文本
                //清空
                $("#textarea").val("")
                break;

            case "article"://图文
                //清空
                $("#articleItem").empty();
                break;

            case "image"://图文
                //清空
                $("#imageItem").empty();
                break;

            case "custom"://事件
                //清空
                $("#typeSelect").val("");
                break;

            default:
                break;
        }
    }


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
                LinkUrl: {
                    required: false
                }
                ,DisplayOrder:{
                    digits:true
                }
            },

            messages: {
                Name: {
                    required: "请输入菜单名称"
                },
                LinkUrl: {
                    required: "请输入链接地址"
                }
                ,DisplayOrder:{
                    digits:"显示顺序格式错误，请输入整数"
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

        /*------------------- BEGIN 菜单编辑 -------------------*/
        //主菜单添加按钮
        $("#addBt").bind("click", function () {
            if ($('#menuList .inner_menu').length >= 3) {
                alert("3X5菜单，一级菜单最多3个");
                return;
            }
            dialogFn(null,null,1);
            $(".dialog_wrp1").addClass("isMenuWrap");
            //$(".dialog-mask").show();
            $(".current").removeClass("current");
        });

        //一级菜单添加
        $(".jsAddBt").live("click", function () {
            if ($(this).parents("dl").find(".inner_menu_item.sub_button").length >= 5) {
                alert("3X5菜单，二级菜单最多5个");
                return;
            }
            dialogFn();
            $(".dialog_wrp1").addClass("isSubMenuWrap");
            //$(".dialog-mask").show();
            $(".current").removeClass("current");
            $(this).parents("dl").addClass("current");
        });

        //一级菜单删除
        $(".jsDelBt").live("click", function () {
            $(this).parents("dl").addClass("deleteItem");//标记要删除的item
            //$(".dialog-mask").show();
            dialogFn("温馨提示", true,1);
        });

        //一级菜单编辑
        $(".jsEditBt").live("click", function () {
            var txt = $(this).parents("dt").find(".inner_menu_link strong").text();
            //$(".dialog-mask").show();
            dialogFn(null, null, 1);
            $("#oneMenu_ipt").val(txt);
            $(".current").removeClass("current");
            $(this).parents(".root_button").addClass("current");
            //$(".dialog_wrp1").addClass("isEdit");
        });

        //二级菜单删除
        $(".jsSubDelBt").live("click", function () {
            $(this).parents("dd").addClass("deleteItem");//标记要删除的item
            //$(".dialog-mask").show();
            dialogFn("温馨提示", true);
        });

        //二级菜单编辑
        $(".jsSubEditBt").live("click", function () {
            var txt = $(this).parents("dd").find(".inner_menu_link strong").text();
            //$(".dialog-mask").show();
            dialogFn();
            $("#oneMenu_ipt").val(txt);
            $(".current").removeClass("current");
            $(this).parents(".sub_button").addClass("current");
            //$(".dialog_wrp1").addClass("isSubEdit");
        });

        //再次确认菜单是否删除
        $(".delete-confirm-btn").live("click", function () {
            //$(".dialog-mask").hide();
            $(".dialog_wrp1").remove();
            $(".modal-backdrop").remove();
            $(".deleteItem").remove();//删除标记要删除的item

            $("body").removeClass("modal-open");
        });

        //关闭的菜单灰掉
        $(".has-switch label").live("click", function () {
            if ($(this).siblings("[name=IsOn]").is(":checked")) {
                $(this).parents(".inner_menu_item ").find("a>strong").addClass("colorGrey");
            } else {
                $(this).parents(".inner_menu_item ").find("a>strong").removeClass("colorGrey");
            }
        });


        //拖拽排序
        $("#orderBt").bind("click", function () {
            $("#addBt").css("display", "none");
            $("#orderBt").css("display", "none");
            $("#finishBt").css("display", "inline-block");
            $("#cancelBt").css("display", "inline-block");
            $(".make-switch").hide();
            //$(".menu_opr").addClass("block");
            $(".menu_opr>a:not(.sort_gray)").addClass("none");
            $(".menu_opr>a.sort_gray").css("display", "inline-block");


            $("#menuList").sortable({
                items: ".jsMenu",
                placeholder: "drag_placeholder",
                dropOnEmpty: 0
            });
            $("#menuList").sortable("enable");//启动整体拖拽

            $(".jsMenu").sortable({
                items: ".jslevel2",
                placeholder: "drag_placeholder",
                dropOnEmpty: 0
            });
            $(".jsMenu").sortable("enable");//启动二级菜单拖拽
        });

        //拖拽排序完成
        $("#finishBt").bind("click", function () {
            $("#finishBt").css("display", "none");
            $("#cancelBt").css("display", "none");
            $("#addBt").css("display", "inline-block");
            $("#orderBt").css("display", "inline-block");
            $(".make-switch").show();

            $(".menu_opr>a:not(.sort_gray)").removeClass("none");
            $(".menu_opr>a.sort_gray").hide();


            $("#menuList").sortable("disable");//禁用整体拖拽
            $(".jsMenu").sortable("disable");//禁用二级菜单拖拽
        });

        //拖拽排序取消
        $("#cancelBt").bind("click", function () {
            $("#finishBt").css("display", "none");
            $("#cancelBt").css("display", "none");
            $("#addBt").css("display", "inline-block");
            $("#orderBt").css("display", "inline-block");


            $(".menu_opr>a:not(.sort_gray)").removeClass("none");
            $(".menu_opr>a.sort_gray").hide();


            $("#menuList").sortable("disable");//禁用整体拖拽
            $(".jsMenu").sortable("disable");//禁用二级菜单拖拽
        });


        //点击菜单时设置动作
        $(".inner_menu_item>a").live("click", function () {
            if ($(this).parents("dt").siblings("dd").length == 0) {//判断是否已经添加了二级菜单
                if (false) {//此处判断是否已经关联发送消息
                    $("#editDiv").html("发送关联消息");
                } else {
                    $("#none,#url,#view,#edit").hide();
                    $("#index").show();
                    $("#changeBt").removeClass("isChangeBt");
                    $(".current").removeClass("current");
                    $(this).parents(".inner_menu_item").addClass("current");

                    $("#sendMsg").attr("href", '/Weixin/WeixinEditMsg/?mallID=' + $("#MallID").val());
                }
            } else {
                $(".inner_menu_item").removeClass("current");
                $("#index,#url,#view,#edit").hide();
                $("#none").show();
                $("#none .action_tips").html("已有子菜单，无法设置动作");
            }
            updateActionAreaFromCurrentData();

        });
        /*------------------- END 菜单编辑 -------------------*/


        /*------------------- BEGIN 弹出层 -------------------*/
        //弹出层取消
        $(".js-hide-pop,.popUp-cancle-btn").live("click", function () {
            //$(".dialog-mask").hide();
            $(".dialog_wrp1").remove();
            $(".modal-backdrop").remove();
            $(".deleteItem").removeClass("deleteItem");//取消删除操作，移除

            $("body").removeClass("modal-open");
            return false
        });

        //弹出层确定
        $(".popUp-confirm-btn").live("click", function () {
            var iptVal = $("#oneMenu_ipt").val();
            //$('#popupForm_ .menuError').remove();

            var isLevel1 = $(".dialog_wrp1").data("islevel1");
            var btnTips = isLevel1 ? "一级菜单字数最多8个字（其中中文最多4个字）" : "二级菜单名称名字不多于8个汉字或16个字母";

            if (isLevel1 && !checkLength_L1(iptVal) || !isLevel1 && checkLength(iptVal) > 16) {//验证名字不多于8个汉字或16个字母
                //var error = '<p class="frm_msg fail menuError"><span for="popInput" class="frm_msg_content">' + btnTips + '</span></p>';
                //$(error).insertAfter($(".frm_input_box"));
                $(".dialog_wrp1 .help-block").html(btnTips);
                return false;
            }
            if (iptVal.length == 0) {
                //var error = '<p class="frm_msg fail menuError"><span for="popInput" class="frm_msg_content">菜单名称名字不能为空</span></p>';
                //$(error).insertAfter($(".frm_input_box"));
                $(".dialog_wrp1 .help-block").html("菜单名称名字不能为空");
                return false;
            }

            var newBtn = null;

            if ($(".dialog_wrp1").hasClass("isSubMenuWrap")) {// 判断是否从从一级菜单添加按钮来

                var twoMenu_str = '<dd class="inner_menu_item jslevel2  sub_button current" >'
                                + '<i class="icon_dot">●</i>'
                                + '<a href="javascript:void(0);" class="inner_menu_link">'
                                  + '  <strong>'
                                  + iptVal
                                  + '</strong>'
                                + '</a>'
                                + '<span class="menu_opr">'
                                  + '  <a href="javascript:void(0);" class="icon14_common edit_gray jsSubEditBt">编辑</a>'
                                    + '<a href="javascript:void(0);" class="icon14_common del_gray jsSubDelBt">删除 </a>'
                                    + '<a href="javascript:void(0);" class="icon14_common sort_gray jsOrderBt" style="display:none">排序</a>'
                                   + '<input name="IsOn"  class=\"create-switch toggle\" type="checkbox" checked="">'
                                + '</span>'
                                + '</dd>';
                newBtn = $(twoMenu_str);
                newBtn.appendTo($("#menuList .current"));
                newBtn.find('.create-switch').wrap('<div class="switch" />').parent().bootstrapSwitch();
                //$('dd.current .switch').bootstrapSwitch('setState',true);

            } else if ($(".dialog_wrp1").hasClass("isMenuWrap")) {//判断是否是从主菜单添加按钮来
                var oneMenu_str = '<dl class="inner_menu jsMenu ui-sortable ui-sortable-disabled">'
                + '<dt class="inner_menu_item jslevel1 current root_button" >'
                + '<a href="javascript:void(0);" class="inner_menu_link"><strong>'
                + iptVal
                + '</strong></a>'
                + '<span class="menu_opr">'
                  + '  <a href="javascript:void(0);" class="icon14_common add_gray jsAddBt">添加</a>'
                    + '<a href="javascript:void(0);" class="icon14_common  edit_gray jsEditBt">编辑</a>'
                    + '<a href="javascript:void(0);" class="icon14_common del_gray jsDelBt">删除 </a>'
                    + '<a href="javascript:void(0);" class="icon14_common sort_gray jsOrderBt" style="display:none">排序</a>'
                    + '<input name="IsOn"  class=\"create-switch toggle\" type="checkbox" checked="">'
                + '</span>'
                + '</dt>'
                + '</dl>'
                //newBtn = $(oneMenu_str);
                //newBtn.appendTo($("#menuList"));
                $(oneMenu_str).appendTo($("#menuList"));
                $('dt.current .create-switch').wrap('<div class="switch" />').parent().bootstrapSwitch();
                //$('dt.current .switch').bootstrapSwitch('setState', true)
            }
            //$(".menuError").remove();
            //$(".dialog-mask").hide();
            $(".dialog_wrp1").remove();
            $("body").removeClass("modal-open");
            $(".modal-backdrop").remove();
            //newBtn.attr("data-name", iptVal).find("a>strong").text(iptVal);
            $(".inner_menu_item.current").attr("data-name", iptVal).find("a>strong").text(iptVal);
            var cur = $(".inner_menu_item.current>a");
            $(".current").removeClass("current")
            $(cur).trigger("click");
        });

        /*------------------- END 弹出层 -------------------*/


        /*------------------- BEGIN 保存 -------------------*/
        //保存
        $("#editSave").live("click", function () {
            var id = $("#ID").val();
            var mallID = $("#MallID").val();
            menuSave(id, mallID);
        });

        //预览
        $("#viewBt").live("click", function () {
            var id = $("#ID").val();
            $("#mobileDiv .title").html();
            $("#viewShow");
            $("#iframe").attr("src", preview(id));
            $(".dialog-mask").show();
            $(".mobile-body").show();
        });

        //退出预览
        $("#viewClose").live("click", function () {
            $(".dialog-mask").hide();
            $(".mobile-body").hide();
        });
        /*------------------- END 保存 -------------------*/


        /*------------------- BEGIN 动作设置 -------------------*/
        //按钮响应方式
        $("#cmsTypeSelect").live("change", function () {
            //响应方式数据
            $(".current").attr("data-cmsType", $(this).val());
            showCmsType();
        });

        /*动作--列表*/
        //列表类型
        $("#listType").change(function () {
            $(".current").attr("data-activitytype", $("#listType").val());
            showListType1();
        });
        //活动、优惠一级分类
        $("#listType1").change(function () {
            $(".current").attr("data-Type1", $(this).val());
            showListType2($("#listType1").val());
        });
        //活动、优惠二级分类
        $("#listType2").change(function () {
            $(".current").attr("data-Type2", $(this).val());
        });

        //动作--详情

        //动作--链接

        //动作--系统功能

        //动作--文本消息
        $("#textarea").live("keyup", function () {
            $(".current").attr("data-text", $(this).val());
        });

        //动作--图文素材
        $("#editArticleBtn").live("click", function () {
            $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + $("#MallID").val());
            $("#htmlModal").modal("show");
        });

        //动作--图片素材
        $("#editImageBtn").live("click", function () {
            var url = "/Weixin/WeixinMaterialModal/?mallID=" + $("#MallID").val() + "&type=image&groupID=4";
            $("#iframeImageModal").attr("src", url);
            $("#imageModal").modal("show");
        });

        //动作--事件
        $("#typeSelect").live("change", function () {
            $(".current").attr("data-type", $(this).val());
        })

        /*------------------- END 动作设置 -------------------*/


        LoadCategory(1);//获取活动一级二级分类数据
        LoadCategory(2);//获取优惠一级二级分类数据
        LoadTuanCategory();//获取团购分类数据

        //选择系统功能
        $("#ActivityType_Link").live("change", function () {
            $(".current").attr("data-activitytype", $(this).val());
        });

        $("#detailType").live("change", function () {
            $(".current").attr("data-activitytype", $(this).val());
            $(".current").attr("data-refid", "");
            $("#detailItem img").attr("src", "");
            $("#detailItem img").attr("srcvalue", "");
        });

        $("#showActivityModal").live("click", function () {
            var title = "";
            var detailType = $("#detailType").val();
            switch (detailType) {
                case "1":
                    title = "活动绑定";
                    break;
                case "2":
                    title = "优惠绑定";
                    break;
                case "3":
                    title = "团购绑定";
                    break;
                case "7":
                    title = "商户绑定";
                    break;
                case "29":
                    title = "餐饮商户绑定";
                    break;
                case "10":
                    title = "电影绑定";
                    break;
                default:
                    App.showTips('请选择详情分类！');
                    return;
                    break;
            }
            $("#activityModal .modal-title").text(title)

            $('#list').html('');
            $("#activityModal").modal("show");
            //$("#activityModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + $("#MallID").val());
        });


        //跳转网页链接地址保存
        $("#urlText").live("keyup", function () {
            var urlText = $("#urlText").val();
            if (true) {
                $("#none,#url,#edit").hide();
                $("#view").show();
                $("#viewDiv").html(urlText);
                $(".current").attr("data-url", urlText);
                $("#urlFail").hide();

            } else {
                $("#urlFail").show().html("请输入正确的URL");
            }
        });

        $("#keyText").live("keyup", function () {
            var keyText = $(this).val();
            $(".current").attr("data-key", keyText);
        });


        $("#btnSearch").click(function () {
            searchData();
        });
    }



    /*-------------------20160726-----------------*/
    //临时分类集合
    var CategoryList_ActL1 = {};//活动分类
    var CategoryList_ActL2 = {};//活动分类
    var CategoryList_PrmL1 = {};//优惠分类
    var CategoryList_PrmL2 = {};//优惠分类
    var CategoryList_Tuan = {};//团购分类

    //加载活动分类
    var LoadCategory = function (usedForType) {
        var PostData = {};
        PostData.mallID = $("#MallID").val();
        PostData.usedForType = usedForType;
        $.ajax({
            type: "POST",
            data: PostData,
            async: false,
            url: "/a/hui/Promotion/GetPromotionCategoryList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    //取得活动分类数据
                    if (usedForType == 1) {
                        CategoryList_ActL1 = res.dataL1;
                        CategoryList_ActL2 = res.dataL2;
                    }
                    else if (usedForType == 2) {
                        CategoryList_PrmL1 = res.dataL1;
                        CategoryList_PrmL2 = res.dataL2;
                    }
                } else {
                    App.showTips("获取分类列表失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取分类列表失败；" + res.responseText);
            }
        });
    };

    //加载团购分类
    var LoadTuanCategory = function () {
        var PostData = {};
        PostData.mallID = $("#MallID").val();
        $.ajax({
            type: "POST",
            data: PostData,
            async: false,
            url: "/Service/GetTuanCategoryList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    CategoryList_Tuan = res.data;
                    if (CategoryList_Tuan) {//处理ID问题
                        $(CategoryList_Tuan).each(function (index, item) {
                            item.ID = item.Id;
                        });
                    }
                } else {
                    App.showTips("获取分类列表失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取分类列表失败；" + res.responseText);
            }
        });
    };

    //一级分类；选中列表时显示
    var showListType1 = function () {
        $("#listType1").val("");
        $("#listType1").hide();

        var actType = $("#listType").val();//1活动，2优惠，3团购
        if (actType != 1 && actType != 2 && actType != 3) {//非活动非优惠 非团购
            return;
        }

        var list = actType == 1 ? CategoryList_ActL1 : CategoryList_PrmL1;
        var list = {};
        if (actType == 1)
            list = CategoryList_ActL1;
        else if (actType == 2)
            list = CategoryList_PrmL1;
        else if (actType == 3)
            list = CategoryList_Tuan;
        var html = "<option value=''>请选择</option>";
        $(list).each(function (index, item) {
            html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
        });
        $("#listType1").html(html);

        if (list.length > 0) {
            $("#listType1").show();
        }
    };

    //二级分类；选中列表，且选中具体一级分类显示
    var showListType2 = function (listType1) {
        $("#listType2").val("");
        $("#listType2").hide();
        if (!listType1) {
            return;
        }

        var actType = $("#listType").val();//1活动，2优惠
        if (actType != 1 && actType != 2) {//非活动非优惠
            return;
        }

        var i = 0;
        var list = actType == 1 ? CategoryList_ActL2 : CategoryList_PrmL2;
        var html = "<option value=''>请选择</option>";
        $(list).each(function (index, item) {
            if (item.ParentID == listType1) {
                i++;
                html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
            }
        });
        $("#listType2").html(html);
        if (i > 0) {
            $("#listType2").show();
        }
    };


    //搜索活动
    var searchData = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            type: $("#detailType").val(),
            keyword: $("#keyword").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/ActivityListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！' + res.responseText, 10000);
            }
        });
    }

    //选择活动
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        content = decodeURIComponent(content);
        content = content.replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ");
        content = decodeURI(content);

        $(".current").attr("data-refid", id);

        //显示图片
        var actImg = $('#detailItem img');
        actImg.attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        actImg.attr('srcvalue', pic);

        $('#activityModal').modal('hide');
    }

    //获取活动、优惠图片（查看初始化时用到）
    var getActivityImg = function (id) {
        var url = "/promotion/GetById";
        $.ajax({
            type: "POST",
            dataType: 'json',
            data: { "id": id },
            url: url,
            success: function (res) {
                if (res.success == true) {
                    var model = res.data;
                    if (model) {
                        var pic = model.Photo;

                        //显示图片
                        var actImg = $('#detailItem img');
                        actImg.attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
                        actImg.attr('srcvalue', pic);
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    return {
        init: function (menuButtonList) {

            handleEdit();
            window.getButtonList = getButtonList;
            window.choose = choose;

            EditMiniprogram.init();

            //$(".make-switch").bootstrapSwitch();
        },
        showListType1: showListType1,
        showListType2: showListType2,
        getActivityImg: getActivityImg,
    };

}();


/***小程序相关
* 级联交互：响应方式选中小程序>>选择本项目还是第三方小程序>>显示第三方UI还是显示本项目UI>>如果是本项目UI则由详情链接类型事件管理
*/
var EditMiniprogram = function () {

    //UI控件
    var $Elements = {
        extappid: $("#mini_extappid"),
        appid: $("#mini_appid"),
        pagepath: $("#mini_pagepath"),
        url: $("#mini_url"),

        linktype: $("#mini_linktype [name=mini_linktype]"),
        activitytype: $("#mini_activitytype"),
        innerurl: $("#mini_innerurl"),
    };

    //data名称
    var AttrNames = {
        isthird: "data-mini-isthird",
        extappid: "data-mini-extappid",
        appid: "data-mini-appid",
        pagepath: "data-mini-pagepath",
        url: "data-mini-url",

        linktype: "data-mini-linktype",
        activitytype: "data-mini-activitytype",
        innerurl: "data-mini-innerurl",
    };

    //获取数据
    var getCurrentData = function () {
        var data = {};
        data.isthird = $(".current").attr(AttrNames.isthird);
        data.extappid = $(".current").attr(AttrNames.extappid);
        data.appid = $(".current").attr(AttrNames.appid);
        data.pagepath = $(".current").attr(AttrNames.pagepath);
        data.url = $(".current").attr(AttrNames.url);

        data.linktype = $(".current").attr(AttrNames.linktype);
        data.activitytype = $(".current").attr(AttrNames.activitytype);
        data.innerurl = $(".current").attr(AttrNames.innerurl);
        return data;
    }

    //响应方式 进入小程序
    var getin = function () {
        $Elements.extappid.closest(".row").show();
        $Elements.extappid.trigger("change");
    }

    //响应方式 离开小程序
    var exit = function () {
    }

    var hideAll = function () {
        //$Elements.extappid.closest(".row").hide();

        //第三方
        $Elements.appid.closest(".row").hide();
        $Elements.pagepath.closest(".row").hide();
        $Elements.url.closest(".row").hide();

        //本项目
        $Elements.linktype.closest(".row").hide();
        $Elements.activitytype.closest(".row").hide();
        $Elements.innerurl.closest(".row").hide();
    }

    var editOne = function () {
        var data = getCurrentData();

        hideAll();
        var isThird = (data.isthird == "true")
        if (isThird) {
            showThirdMini();
        }
        else {
            $Elements.linktype.closest(".row").show();

            $Elements.activitytype.closest(".row").hide();
            $Elements.innerurl.closest(".row").hide();
            if (data.linktype == 1) {
                $Elements.activitytype.closest(".row").show();
            }
            else if (data.linktype == 2) {
                $Elements.innerurl.closest(".row").show();
            }
        }

        $Elements.extappid.val(data.extappid);
        $Elements.appid.val(data.appid);
        $Elements.pagepath.val(data.pagepath);
        $Elements.url.val(data.url);

        //$Elements.linktype.val(data.linktype);
        $.uniform.update($Elements.linktype.filter(":checked").attr("checked", false));
        $.uniform.update($Elements.linktype.filter("[value=" + data.linktype + "]").attr("checked", true));
        $Elements.activitytype.val(data.activitytype);
        $Elements.innerurl.val(data.innerurl);
    }


    //选中本项目一小程序进行配置
    var showMallMini = function () {
        $Elements.linktype.closest(".row").show();
        $.uniform.update($Elements.linktype.filter(":checked").attr("checked", false));
        $Elements.linktype.first().trigger("click");
        $.uniform.update($Elements.linktype.first().attr("checked", true));
    }

    //选中第三方小程序进行配置
    var showThirdMini = function () {
        $Elements.appid.closest(".row").show();
        $Elements.pagepath.closest(".row").show();
        $Elements.url.closest(".row").show();
    }

    var handleEvent = function () {

        //选择小程序 本项目或第三方
        $Elements.extappid.live("change", function () {
            var isThird = ($(this).val() == -100)
            $(".current").attr(AttrNames.isthird, isThird);
            $(".current").attr(AttrNames.extappid, $(this).val());
            if (isThird) {
                $Elements.appid.val("")
                $Elements.pagepath.val("")
                $Elements.url.val("")
            }
            hideAll();
            if (isThird) {
                showThirdMini();
            }
            else {
                showMallMini();
            }
        });

        //动作--小程序
        $Elements.appid.live("keyup", function () {
            $(".current").attr(AttrNames.appid, $(this).val());
        });
        $Elements.pagepath.live("keyup", function () {
            $(".current").attr(AttrNames.pagepath, $(this).val());
        });
        $Elements.url.live("keyup", function () {
            $(".current").attr(AttrNames.url, $(this).val());
        });

        //详情链接类型是系统功能还是自定义链接
        $Elements.linktype.live("click", function () {
            var val = $(this).val();
            $(".current").attr(AttrNames.linktype, val);

            $Elements.activitytype.closest(".row").hide();
            $Elements.innerurl.closest(".row").hide();
            if (val == 1) {
                $Elements.activitytype.closest(".row").show();
            }
            else if (val == 2) {
                $Elements.innerurl.closest(".row").show();
            }
        });
        $Elements.activitytype.live("change", function () {
            $(".current").attr(AttrNames.activitytype, $(this).val());
        });
        $Elements.innerurl.live("change", function () {
            $(".current").attr(AttrNames.innerurl, $(this).val());
        });
    }


    return {
        init: function () {
            handleEvent();
        },
        getin: getin,
        exit: exit,
        editOne: editOne,

    };
}();
