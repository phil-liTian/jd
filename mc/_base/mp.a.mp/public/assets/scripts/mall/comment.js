var Comment = function () {

    var form = $('#formComment');

    //回复弹出
    var showComment = function (id, replyContent) {
        $("#ID").val(id);
        $("#ReplyContent").val(replyContent);

        $("#divShowComment").modal('show');
        $("#btnPost").click(function () {
            postComment();
        });
    }

    //回复对话框弹出
    var showDialogList = function (rid, uid) {

        var postData = {
            mallId: $("#hidMallID").val(),
            type: $("#CommentType").val(),
            rid: rid,
            uid: uid
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Mall/DialogListView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divDialogList').html(res);
                } else {
                    $('#divDialogList').html("暂无数据");
                }

            },
            error: function (res) {
            }
        });
    }

    //获取评论分页列表
    var getCommentList = function (pageIndex, isReply,status) {
        pageIndex = pageIndex || 1;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        if (isReply == null || isReply == "" || isReply == "undefined") {
            isReply = $("#IsReply").val();
        } else {
            $("select[name='IsReply']").val(isReply);
        }

        if (status == null || status == "" || status == "undefined") {
            status = $("#Status").val();
        } else {
            $("select[name='Status']").val(status);
        }

        var postData = {
            mallId:$("#hidMallID").val(),
            type: $("#CommentType").val(),
            rid: $("#MallShop").val(),
            jsFunc: "Comment.getCommentList",
            //status: $(".btn-ck").val(),
            status: $("#Status").val(),
            beginTime: $("#BeginTime").val(),
            endTime: $("#EndTime").val(),
            shopUser: $("#shopUsers").val(),
            isReply: isReply,
            pageIndex:pageIndex,
            pageSize: 10//$(".btn-numck").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Mall/CommentListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#CommentListTemplate').html();
                        res.d.data.forEach(item => {
                            item.formattedUserAvatar = formatImgUrl(item.UserAvatar);
                            // 接口返回逗号分隔的 Photo，转换为模板使用的缩略图和预览图。
                            if (!Array.isArray(item.PhotoList) || item.PhotoList.length === 0) {
                                item.PhotoList = (item.Photo || '').split(',')
                                    .map(photo => photo.trim())
                                    .filter(photo => photo.length > 0)
                                    .map(photo => ({
                                        thumbSrc: formatImgUrl(photo, 300, 300, 2),
                                        bigSrc: formatImgUrl(photo, 600, 1, 3)
                                    }));
                            }
                        });
                        var strHtml = nunjucks.renderString(template, {...res.d, defaultAvatarSrc: App.FullDefaultSrc});
                        $('#divList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "Comment.getCommentList({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                    handleFancybox();
                    // 处理权限控制
                    $('[data-permission-cell]').each(function() {
                        var $element = $(this);
                        var permission = $element.data('permission');
                        if (permission) {
                            checkPermission([permission], $element[0]);
                        }
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();

                $("#btnBatchReply").click(function () {

                    doBatchReplyComment();
                });

                $("#btnBatchDel").click(function () {
                    doBatchDeleteComment();
                });

                $("#btnBatchShows").click(function () {
                    doBatchResumedShowsComment();
                });

            },
            error: function (res) {
                $('#divList').html("暂无数据");
            }
        });
    }

    //新增、编辑
    var postComment = function () {
        if (form.validate().form()) {

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(form.serializeObject())),
                url: "/api/mp/Mall/CommentReply",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips(res.m === 1 ? "回复成功！" : res.e);
                            
                            getCommentList();
                            $("#divShowComment").modal('hide');
                        }
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //批量回复评论
    var BatchReplyComment = function () {
        var checkedList = $("table#commentDataList tbody tr td input[type='checkbox'][name='item']:checked");
        var dataIdString = "";
        for (var i = 0; i < checkedList.length; i++) {
            if (i != 0) {
                dataIdString += ";";
            }
            dataIdString += $(checkedList[i]).val();
        }
        if (form.validate().form()) {
            var pageContent = $('.portlet');
            App.blockUI(pageContent, false);

            var rqData = {
                id: dataIdString,
                replyContent: $("#ReplyContent").val()
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/Mall/BatchReplyComment",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html(res.success ? "回复成功！" : res.err);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        
                    }, 2000);
                    
                    getCommentList();
                    $("#divShowComment").modal('hide');
                    
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('回复失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
    }

    //批量回复评论
    var doBatchReplyComment = function () {
        if (checkboxIsChecked()) {
            $("#ReplyContent").val("");
            $("#divShowComment").modal('show');
            $("#btnPost").click(function () {
                BatchReplyComment();
            });
        }
    }

    //批量删除评论
    var doBatchDeleteComment = function () {
        if (checkboxIsChecked()) {
            $('#divConfirm').modal('show');
            $("#btnConfirm").click(function () {
                batchDelOrResumedShowsHandle('BatchDeleteComment', '取消显示');
            });
        }
    }

    //批量显示评论
    var doBatchResumedShowsComment = function () {
        if (checkboxIsChecked()) {
            $('#divResumedShowsComment').modal('show');
            $('#btnResumedShowsComment').click(function () {
                batchDelOrResumedShowsHandle('BatchResumedShowsComment', '显示');
            });
        }
    }


    //验证是否勾选数据并取值
    var checkboxIsChecked = function () {
        var checkedList= $("table#commentDataList tbody tr td input[type='checkbox'][name='item']:checked");
        if (checkedList.length == 0)
        {
            $("#divNoDataTip").modal('show');
            return false;
        }
        return true;
    }

    //批量删除或显示操作
    var batchDelOrResumedShowsHandle = function (action, tip) {
        checkboxIsChecked();
        var checkedList = $("table#commentDataList tbody tr td input[type='checkbox'][name='item']:checked");
        var dataIdString = "";
        for (var i = 0; i < checkedList.length; i++) {
            if (i != 0) {
                dataIdString += ";";
            }
            dataIdString += $(checkedList[i]).val();
        }
        
        if (dataIdString) {
            var pageContent = $('.portlet');
            App.blockUI(pageContent, false);

            var rqData = {
                id: dataIdString
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/Mall/" + action,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html(res.success ? tip+"成功！" : res.err);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                    
                    getCommentList();

                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html(tip+'失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
    }

    //全部、显示、删除 Tab切换
    var btnChecked = function (btnck,btnnockOne,btnnockTwo) {
        if ($(btnck).className == "btn-ck") return;
        $(btnck).removeClass("btn-nock").addClass("btn-ck");
        $(btnnockOne).removeClass("btn-ck").addClass("btn-nock");
        $(btnnockTwo).removeClass("btn-ck").addClass("btn-nock");
        getCommentList();
    }

    //分页数 Tab切换
    var btnPagingNumberChecked = function (btnck, btnnockOne, btnnockTwo, btnnockThree){
        if ($(btnck).className == "btn-numck") return;
        $(btnck).removeClass("btn-numnock").addClass("btn-numck");
        $(btnnockOne).removeClass("btn-numck").addClass("btn-numnock");
        $(btnnockTwo).removeClass("btn-numck").addClass("btn-numnock");
        $(btnnockThree).removeClass("btn-numck").addClass("btn-numnock");
        getCommentList();
    }

    //checkbox全选
    var checkAll = function (obj) {
        $("table#commentDataList tbody tr td input[type='checkbox'][name='item']").prop('checked', $(obj).prop('checked'));

        $("table#commentDataList tbody tr td input[type='checkbox'][name='item']").click(function () {
            initCheckBoxAction(this);
        });
    }

    var initCheckBoxAction = function (checkbox) {
        var tbody = $(checkbox).parent().parent().parent();
        var size = $(tbody).find("tr td input[type='checkbox'][name='item']").size();
        var checkedSize = $(tbody).find("tr td input[type='checkbox'][name='item']:checked").size();
        var checkboxAll = $(tbody).parent().find("thead tr th input[type='checkbox'][name='all']");
        if (size == checkedSize) {
            $(checkboxAll).prop("checked", true);
        }
        else {
            $(checkboxAll).prop("checked", false);
        }
    }

    //显示
    var resumedShowsComment = function (id) {
        $('#divResumedShowsComment').modal('show');
        $('#btnResumedShowsComment').click(function () {
            doResumedShowsComment(id);
        });
    }

    //执行显示操作
    var doResumedShowsComment = function (id) {
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/ResumedShowsComment",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(res.m == 1 ? "显示成功！" : res.err);
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
                
                getCommentList();

            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('取消失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        $("#btnConfirm").unbind("click");
    }

    //删除
    var deleteComment = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {
            doDeleteComment(id);
        });

    }

    //执行删除操作
    var doDeleteComment = function (id) {
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/DeleteComment",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(res.m === 1 ? "取消成功！" : res.err);
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
                
                getCommentList();

            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('取消失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        $("#btnConfirm").unbind("click");
    }

    //绑定商户
    var initShop = function (value) {
        var optionStr = "";
        $("#MallShop").html("");
        $("#s2id_MallShop").find('.select2-chosen').text("请选择");
        $("#MallShop").html("<option value='0'>Loading...</option>");
        var postData = {
            MallId: $("#hidMallID").val()
        };

        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/Service/GetShopListByMall",
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value='0'>请选择</option>";
                    $.each(res.d.ShopList, function (i, item) {
                        if (value) {
                            if (value == item.ID) {
                                optionStr += "<option selected value='" + item.ID + "'>" + item.Name + "</option>";
                                $("#s2id_MallShop").find('.select2-chosen').text(item.Name);
                            } else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        } else { optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>"; }
                    });
                    $("#MallShop").html(optionStr);

                }
            },
            error: function (res) {
            }
        });

    }

    // Handles Image Preview using jQuery Fancybox plugin
    var handleFancybox = function () {
        if (!jQuery.fancybox) {
            return;
        }

        if (jQuery(".fancybox-button").size() > 0) {
            jQuery(".fancybox-button").fancybox({
                groupAttr: 'data-rel',
                prevEffect: 'none',
                nextEffect: 'none',
                closeBtn: true,
                helpers: {
                    title: {
                        type: 'inside'
                    }
                }
            });
        }
    }

    var handleCommentEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#CommentTime').daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        }
//, function(start, end, label) {
    //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
//}
);

        $('#CommentTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            $("#BeginTime").val(picker.startDate.format('YYYY-MM-DD'));
            $("#EndTime").val(picker.endDate.format('YYYY-MM-DD'))

        });

        $('#CommentTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $("#BeginTime").val('');
            $("#EndTime").val('');
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ReplyContent: {
                    required: true
                }
            },

            messages: {
                ReplyContent: {
                    required: "请输入评论内容"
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

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#btnSearch").click(function () {
            getCommentList();
        });

    }

    return {
        //main function to initiate the module
        init: function () {
            getCommentList(1, Tools.GetParam("IsReply"), Tools.GetParam("Status"));
            handleCommentEdit();
            handleFancybox();
            initShop();
            $("#btnBatchReply").click(function () {
                 doBatchReplyComment();
            });

        },
        getCommentList: getCommentList,
        showComment: showComment,
        showDialogList: showDialogList,
        deleteComment: deleteComment,
        resumedShowsComment: resumedShowsComment,
        checkAll: checkAll,
        initCheckBoxAction: initCheckBoxAction,
        btnChecked: btnChecked,
        btnPagingNumberChecked: btnPagingNumberChecked,
        BatchReplyComment: BatchReplyComment,
        checkboxIsChecked: checkboxIsChecked,
        batchDelOrResumedShowsHandle:batchDelOrResumedShowsHandle
    };

}();
