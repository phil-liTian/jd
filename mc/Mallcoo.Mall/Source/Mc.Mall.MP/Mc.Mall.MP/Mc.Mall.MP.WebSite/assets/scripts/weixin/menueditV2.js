var Edit = function () {
    var form = $('#formWeixinMenu');
    //debugger
    var isUpdateSysRes = true;//是否刷新当前项的系统功能数据，由于点击左侧菜单>触发编辑区域>赋值编辑区域又触发事件回写菜单的data，因此设置此值用于点击菜单时不回写此菜单data

    //获取菜单列表
    function getButtonList() {
        var buttonList = [];
        var menuList = $("#menuList dl");
        for (var i = 0; i < menuList.length; i++) {
            var rootBtn = {};
            rootBtn.MenuStatus = $(".root_button").eq(i).find("[name=IsOn]").is(':checked') ? 1 : 0;
            rootBtn.Name = $(".root_button").eq(i).attr("data-name");
            rootBtn.Type = $(".root_button").eq(i).attr("data-type");
            rootBtn.Url = $(".root_button").eq(i).attr("data-url");
            rootBtn.CmsType = $(".root_button").eq(i).attr("data-cmsType");
            rootBtn.Key = $(".root_button").eq(i).attr("data-key");
            rootBtn.RefID = $(".root_button").eq(i).attr("data-refid");
            if (rootBtn.RefID == "") {
                rootBtn.RefID = 0;
            }
            rootBtn.Text = $(".root_button").eq(i).attr("data-text");
            rootBtn.ActivityType = $(".root_button").eq(i).attr("data-activitytype");
            rootBtn.CategoryID = $(".root_button").eq(i).attr("data-type1");
            rootBtn.SubCategoryID = $(".root_button").eq(i).attr("data-type2");
            rootBtn.sub_button = [];
            for (var j = 0; j < menuList.eq(i).find("dd").length; j++) {
                var subBtn = {};
                subBtn.MenuStatus = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).find("[name=IsOn]").is(':checked') ? 1 : 0;
                subBtn.Name = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-name");
                subBtn.Type = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-type");
                subBtn.Url = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-url");
                subBtn.Key = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-key");
                subBtn.CmsType = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-cmsType");
                subBtn.RefID = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-refid");
                if (subBtn.RefID == "") {
                    subBtn.RefID = 0;
                }
                subBtn.Text = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-text");
                subBtn.ActivityType = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-activitytype");
                subBtn.CategoryID = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-type1");
                subBtn.SubCategoryID = $(".root_button").eq(i).parents("dl").find(".sub_button").eq(j).attr("data-type2");
                rootBtn.sub_button.push(subBtn);
            }
            buttonList.push(rootBtn);
        }
        return buttonList;
    }


    //对话框
    function dialogFn(title, isDel) {
        var btn = "delete-confirm-btn";
        if (!title) {
            title = "输入提示框"
        }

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
            //content = '<form id="popupForm_" method="post" class="form" onsubmit="return false;" novalidate="novalidate">'
            //       + '         <div class="frm_control_group">'
            //       + '         <label class="frm_label">菜单名称名字不多于8个汉字或16个字母</label>'
            //       + '           <span class="frm_input_box">'
            //       + '               <input type="text" class="frm_input" id="oneMenu_ipt" name="popInput" value="">'
            //       + '               <input style="display:none">'
            //       + '           </span>'
            //       + '        </div>'
            //       + '       <div class="js_verifycode"></div>'
            //       + '</form>'
            //btn = "popUp-confirm-btn";
            content = '<form id="popupForm_" method="post" class="form" onsubmit="return false;" novalidate="novalidate">'
                  + '<div class="form-horizontal form-submit">'
                  + '<div class="row">'
                  + '<div class="col-md-12" style="margin-bottom: 5px;">菜单名称名字不多于8个汉字或16个字母</div>'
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
        //var htmlStr = '<div class="dialog_wrp simple label_block" style="width: 726px; margin-left: -363px; margin-top: -190.5px;">'
        //        + '<div class="dialog">'
        //        + '<div class="dialog_hd">'
        //        + '<h3>'
        //        + title
        //        + '</h3>'
        //        + '<a href="javascript:;" class="icon16_opr closed pop_closed">关闭</a>'
        //        + '</div>'
        //        + '<div class="dialog_bd">'
        //        + '<div class="simple_dialog_content">'
        //        + content
        //        + '</div>'
        //        + '</div>'
        //        + '<div class="dialog_ft">'
        //        + '<span class="btn btn_default btn_input js_btn_p"><button type="button" class="js_btn popUp-cancle-btn" data-index="1">取消</button></span>'
        //        + ' <span class="btn green btn_input js_btn_p"><button type="button" class="js_btn '
        //        + btn
        //        + '" data-index="0">确认</button></span>'
        //        + '</div>'
        //        + '</div>'
        //        + '</div>';
        var htmlStr = '<div class="modal fade dialog_wrp1" aria-hidden="true" tabindex="-1">'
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


    //保存3x5菜单
    function menuSave(menuID, mallID) {
        var buttonList = getButtonList();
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
                            //window.location.href = "/Weixin/MenuEdit/?menuid=" + res.data.ID + "&mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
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
            case "sysfunc"://系统功能
                if (activityType) {
                    $("#ActivityType_Link").val(activityType);
                }
                else {
                    $("#ActivityType_Link").val("");
                }
                break;

            case "text"://文本
                //清空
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

                if (refID) {
                    getArticle(refID);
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
            dialogFn();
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
            dialogFn("温馨提示", true);
        });

        //一级菜单编辑
        $(".jsEditBt").live("click", function () {
            var txt = $(this).parents("dt").find(".inner_menu_link strong").text();
            //$(".dialog-mask").show();
            dialogFn();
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
            //debugger
            isUpdateSysRes = false;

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

            $("#sysfuncDiv .sysfunction").setCommonSysfunction(0, $(".current").data("sysfunction"));
            //debugger
            isUpdateSysRes = true;
        });
        /*------------------- END 菜单编辑 -------------------*/


        /*------------------- BEGIN 弹出层 -------------------*/
        //弹出层取消
        $(".js-hide-pop,.popUp-cancle-btn").live("click", function () {
            //$(".dialog-mask").hide();
            $(".dialog_wrp1").remove();
            $(".modal-backdrop").remove();
            $(".deleteItem").removeClass("deleteItem");//取消删除操作，移除
            return false
        });

        //弹出层确定
        $(".popUp-confirm-btn").live("click", function () {
            var iptVal = $("#oneMenu_ipt").val();
            //$('#popupForm_ .menuError').remove();
            if (checkLength(iptVal) > 16) {//验证名字不多于8个汉字或16个字母
                //var error = '<p class="frm_msg fail menuError" style="display: block;"><span for="popInput" class="frm_msg_content" style="display: inline;">菜单名称名字不多于8个汉字或16个字母</span></p>';
                //$(error).insertAfter($(".frm_input_box"));
                $(".dialog_wrp1 .help-block").html("菜单名称名字不多于8个汉字或16个字母");
                return false;
            }
            if (iptVal.length == 0) {
                //var error = '<p class="frm_msg fail menuError" style="display: block;"><span for="popInput" class="frm_msg_content" style="display: inline;">菜单名称名字不能为空</span></p>';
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


        //动作--文本消息
        $("#textarea").live("keyup", function () {
            $(".current").attr("data-text", $(this).val());
        });

        //动作--图文素材
        $("#editArticleBtn").live("click", function () {
            $("#htmlModal").modal("show");
            $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + $("#MallID").val());
        });

        //动作--事件
        $("#typeSelect").live("change", function () {
            $(".current").attr("data-type", $(this).val());
        })

        /*------------------- END 动作设置 -------------------*/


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

        //初始化系统功能组件
        $("#sysfuncDiv .sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: $("#MallID").val(),
            isEdit: $("#ID").val()>0,
            resList: [],
            resIDList: [],
            onChange: function () {
                //debugger
                if (isUpdateSysRes) {
                    $(".current").data("sysfunction", $('.sysfunction').getSysfunctionResult());
                }
            }
        });
    }



    return {
        init: function (menuButtonList) {

            handleEdit();
            window.getButtonList = getButtonList;
            window.choose = choose;

            //$(".make-switch").bootstrapSwitch();
        },
    };





}();