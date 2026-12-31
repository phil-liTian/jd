var UserMallQAList = function () {
    var form = $("#formMallQA");

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            uid: $("#uid").val(),
            jsFunc: "UserMallQAList.searchData",
            pageIndex: pageIndex,
            phone: $("#userPhon").val(),
            pageSize: $(".btn-numck").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Mall/UserMallQAListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        // 获取已缓存的标签列表（来自 GetLabAll 接口）
                        var labList = window.UserMallQALabList || [];
                        res.d.data.map(function (item) {
                            // 根据 LableID 拼接 LableNames，参考 cshtml 视图的处理逻辑
                            if (item.LableID && item.LableID.length > 0) {
                                var list1 = [];
                                for (var i = 0; i < item.LableID.length; i++) {
                                    for (var j = 0; j < labList.length; j++) {
                                        if (labList[j].ID == item.LableID[i]) {
                                            list1.push(labList[j].LableName);
                                            break;
                                        }
                                    }
                                }

                                var strLab = '';
                                var distinctList = list1.filter(function (v, idx, arr) {
                                    return arr.indexOf(v) === idx;
                                });
                                strLab = distinctList.join(';');
                                if (strLab.length > 6) {
                                    item.LableNames = strLab.substring(0, strLab.length - 6);
                                } else {
                                    item.LableNames = strLab;
                                }
                            } else {
                                item.LableNames = '';
                            }

                            // 将 mallQA 序列化为 JSON 字符串供 showMallQA 使用
                            item.mallQAObj = encodeURIComponent(JSON.stringify(item));
                        });

                        var template = $('#UserMallQAListViewTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#divList').html(strHtml);

                        // 处理权限控制
                        $('[data-permission-cell]').each(function () {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "UserMallQAList.searchData({0})"
                        });

                        handleFancybox();
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                        handleFancybox();
                    }
                } else {
                    $('#divList').html('<div class="tableinner fixed_table">暂无数据</div>');
                }

            },
            error: function (res) {

                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    //删除
    var deleteMallQA = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").one("click", function () {
            doDeleteMallQA(id);
        });

    }

    //执行删除操作
    var doDeleteMallQA = function (id) {
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/DeleteMallQA",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(res.m === 1 ? "删除成功！" : res.err);
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);

                searchData();

            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('删除失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    }

    //显示
    var resumedShowsMallQA = function (id) {
        $('#divResumedShowsMallQA').modal('show');
        $('#btnResumedShowsMallQA').one("click", function () {
            doResumedShowsMallQA(id);
        });
    }

    //执行显示操作
    var doResumedShowsMallQA = function (id) {
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/ResumedShowsMallQA",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(res.m === 1 ? "显示成功！" : res.err);
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);

                searchData();

            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('删除失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    }

    //回复弹出
    var showMallQA = function (obj) {
        $("#divUserQAContent").show();
        var mallQa = eval('(' + decodeURIComponent(obj) + ')');
        $("#ID").val(mallQa.ID);
        $("#ReContent").val(mallQa.ReContent);
        if (mallQa.UserPhoto != null && mallQa.UserPhoto != "" && mallQa.UserPhoto != undefined) {
            var src = mallQa.UserPhoto.indexOf("http://") > -1 ? mallQa.UserPhoto : App.ImgBaseURL + (mallQa.UserPhoto.substring(0, mallQa.UserPhoto.indexOf('/')) + "/") + App.getNewImageByType(mallQa.UserPhoto, 300, 300, 2);
            if (src != null && src != "") {
                $("#imgPhoto").attr("src", src);
            }
        }
        $("#spUserNickName").html(mallQa.UserNickName);
        $("#spUserMobile").html(mallQa.UserMobile);
        $("#spUserCardNo").html(mallQa.UserCardNo);
        $("#divUserContent").html(mallQa.Content);
        var date = new Date(mallQa.CreateTime);
        $("#pCreateTime").html(date.Format("yyyy-MM-dd hh:mm:ss"));

        if (mallQa.PhotoList != null && mallQa.PhotoList.length > 0) {
            var photoStr = "";
            $.each(mallQa.PhotoList, function (i, obj) {
                if (obj.Url != null && obj.Url != "") {
                    var src = App.ImgBaseURL + (obj.Url.substring(0, obj.Url.indexOf('/')) + "/") + App.getNewImageByType(obj.Url, 300, 300, 2);
                    var tipsSrc = App.ImgBaseURL + (obj.Url.substring(0, obj.Url.indexOf('/')) + "/") + App.getNewImageByType(obj.Url, 600, 1, 3);
                    if (src != null && src != "") {
                        photoStr += "<a class='fancybox-button' data-rel='fancybox-button' title='图片' href='" + tipsSrc + "'><div class='zoom' style='width:40px;height:40px;margin-right:20px;float:left;'><img src='" + src + "' class='image' style='width:40px;' alt='图片' /><div class='zoom-icon'></div></div></a>";
                    }
                }
            });

            $("#divUserPhotoList").html(photoStr);
        }

        for (var i = 0; i < 3; i++) {
            $("#upload_BgImg" + (i + 1)).attr("src", "");
            $("#upload_BgUrl" + (i + 1)).val("");
            $("#upload_BgImg" + (i + 1)).parents(".upload-pic-item").find(".pic-display-area").hide();
            $("#upload_BgImg" + (i + 1)).parents(".upload-pic-item").find(".upload-area").show();
        }

        if (mallQa.RePhotoList != null && mallQa.RePhotoList.length > 0) {
            $.each(mallQa.RePhotoList, function (i, obj) {
                if (obj.Url != null && obj.Url != "") {
                    var src = App.ImgBaseURL + (obj.Url.substring(0, obj.Url.indexOf('/')) + "/") + App.getNewImageByType(obj.Url);
                    var photoIndex = i + 1;
                    if (src != null && src != "") {
                        $("#upload_BgImg" + photoIndex).attr("src", src);
                        $("#upload_BgUrl" + photoIndex).val(obj.Url);
                        $("#upload_BgImg" + photoIndex).parents(".upload-pic-item").find(".pic-display-area").show();
                        $("#upload_BgImg" + photoIndex).parents(".upload-pic-item").find(".upload-area").hide();
                    }
                }
            });
        }

        $("#ReContent").closest('.form-group').removeClass('has-error');
        $("#ReContent").closest('.form-group').find('.help-block').text("");

        //$("input[type='checkbox'][name='ckbFastReply']").attr("checked", false);
        //$("input[type='checkbox'][name='ckbFastReply']").parent("span").removeClass("checked");

        $("#divShowMallQA").modal('show');
        $("#btnPost").unbind().bind("click", function () {
            postMallQA();
        });
    }

    //新增、编辑
    var postMallQA = function () {
        if (form.validate().form()) {
            var pageContent = $("#divReply");
            App.blockUI(pageContent, false);
            var reData = form.serializeObject();
            reData.RePhotoList = [];
            for (var i = 0; i < 3; i++) {
                var value = $("#upload_BgUrl" + (i + 1)).val();
                if (value != "" && value != undefined) {
                    reData.RePhotoList.push({ Url: value });
                }
            }

            $.ajax({
                type: "POST",
                data: "postData=" + JSON.stringify(reData),
                url: "/api/mp/Mall/AddMallQAAnswer",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "" && res.m === 1) {
                        App.showTips(res.m === 1 ? "回复成功！" : res.err);

                        searchData();
                        $("#divShowMallQA").modal('hide');
                    } else {
                        App.showTips(res.err);
                        searchData();
                        $("#divShowMallQA").modal('hide');
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //全部、显示、删除 Tab切换
    var btnChecked = function (btnck, btnnockOne, btnnockTwo) {
        if ($(btnck).className == "btn-ck") return;
        $(btnck).removeClass("btn-nock").addClass("btn-ck");
        $(btnnockOne).removeClass("btn-ck").addClass("btn-nock");
        $(btnnockTwo).removeClass("btn-ck").addClass("btn-nock");
        searchData();
    }

    //分页数 Tab切换
    var btnPagingNumberChecked = function (btnck, btnnockOne, btnnockTwo, btnnockThree) {
        if ($(btnck).className == "btn-numck") return;
        $(btnck).removeClass("btn-numnock").addClass("btn-numck");
        $(btnnockOne).removeClass("btn-numck").addClass("btn-numnock");
        $(btnnockTwo).removeClass("btn-numck").addClass("btn-numnock");
        $(btnnockThree).removeClass("btn-numck").addClass("btn-numnock");
        searchData();
    }

    //checkbox全选
    var checkAll = function (obj) {
        $("table#mallQADataList tbody tr td input[type='checkbox'][name='item']").prop('checked', $(obj).prop('checked'));

        $("table#mallQADataList tbody tr td input[type='checkbox'][name='item']").click(function () {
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

    //批量回复反馈
    var BatchReplyMallQA = function () {
        var checkedList = $("table#mallQADataList tbody tr td input[type='checkbox'][name='item']:checked");
        var dataIdString = "";
        for (var i = 0; i < checkedList.length; i++) {
            if (i != 0) {
                dataIdString += ";";
            }
            dataIdString += $(checkedList[i]).val();
        }
        var rePhotoList = [];
        for (var i = 0; i < 3; i++) {
            var value = $("#upload_BgUrl" + (i + 1)).val();
            if (value != "" && value != undefined) {
                rePhotoList.push({ Url: value });
            }
        }

        if (form.validate().form()) {
            var pageContent = $("#divReply");
            App.blockUI(pageContent, false);

            var rqData = {
                id: dataIdString,
                ReContent: $("#ReContent").val(),
                rePhotoList: JSON.stringify(rePhotoList)
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/Mall/BatchReplyMallQA",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html(res.m === 1 ? "回复成功！" : res.err);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');

                    }, 2000);

                    searchData();
                    $("#divShowMallQA").modal('hide');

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

    //批量回复反馈
    var doBatchReplyMallQA = function () {
        if (checkboxIsChecked()) {
            $("#divUserQAContent").hide();
            $("#ReContent").val("");
            $("#ReContent").closest('.form-group').removeClass('has-error');
            $("#ReContent").closest('.form-group').find('.help-block').text("");

            for (var i = 0; i < 3; i++) {
                $("#upload_BgImg" + (i + 1)).attr("src", "");
                $("#upload_BgUrl" + (i + 1)).val("");
                $("#upload_BgImg" + (i + 1)).parents(".upload-pic-item").find(".pic-display-area").hide();
                $("#upload_BgImg" + (i + 1)).parents(".upload-pic-item").find(".upload-area").show();
            }

            //$("input[type='checkbox'][name='ckbFastReply']").attr("checked", false);
            //$("input[type='checkbox'][name='ckbFastReply']").parent("span").removeClass("checked");

            $("#divShowMallQA").modal('show');
            $("#btnPost").unbind().bind("click", function () {
                BatchReplyMallQA();
            });
        }
    }

    //批量删除反馈
    var doBatchDeleteMallQA = function () {
        if (checkboxIsChecked()) {
            $('#divConfirm').modal('show');
            $("#btnConfirm").one("click", function () {
                batchDelOrResumedShowsHandle('BatchDeleteMallQA', '删除');
            });
        }
    }

    //批量显示反馈
    var doBatchResumedShowsMallQA = function () {
        if (checkboxIsChecked()) {
            $('#divResumedShowsMallQA').modal('show');
            $('#btnResumedShowsMallQA').one("click", function () {
                batchDelOrResumedShowsHandle('BatchResumedShowsMallQA', '显示');
            });
        }
    }

    //验证是否勾选数据并取值
    var checkboxIsChecked = function () {
        var checkedList = $("table#mallQADataList tbody tr td input[type='checkbox'][name='item']:checked");
        if (checkedList.length == 0) {
            $("#divNoDataTip").modal('show');
            return false;
        }
        return true;
    }

    //批量删除或显示操作
    var batchDelOrResumedShowsHandle = function (action, tip) {
        checkboxIsChecked();
        var checkedList = $("table#mallQADataList tbody tr td input[type='checkbox'][name='item']:checked");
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
                    $('#modal_tip_body').html(res.m === 1 ? tip + "成功！" : res.err);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);

                    searchData();

                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html(tip + '失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
    }

    //意见反馈自定义uploadifive上传控件（新增fileSize参数）
    var uploadifiveCustom = function (fileID, btnText, btnW, btnH, queueID, folder, fileType, fileSize, onComplete) {

        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                //App.uploadify(fileID, "http://i0.mallcoo.cn/images/uploadfile.png", 90, 20, folder, fileType, onComplete);
                App.uploadify(fileID, App.ImgBaseURL + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 90, 20, folder, fileType, onComplete);
            } else {
                alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");
            }
        } else {

            var _uploadify = $('#' + fileID).uploadifive({
                'auto': true,
                'multi': false,
                'buttonText': btnText,
                'buttonClass': 'button-size',//自定义样式
                'width': btnW,
                'height': btnH,
                'queueID': queueID,
                'removeCompleted': true,
                'formData': { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': App.UploadBaseURL,
                'fileSizeLimit': fileSize * 1024,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码3：' + arguments[3].info);
                    } else if (arguments[1] != null) {
                        window.alert('请上传图片大小小于' + fileSize + 'M的图片');
                    }
                },
                'onUploadComplete': function (file, data) {
                    onComplete(null, null, file, data);
                }
            });
        }
    }

    var handleUploadify = function () {

        App.uploadifive("PhotosUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var imgPath = resJSON.filePath;
                    createContImg(App.img_folder + "/" + imgPath);

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //意见反馈图片初始化
        for (var i = 1; i <= 3; i++) {
            (function (arg) {
                uploadifiveCustom("upload_BgFeedBack" + arg, "上传", 56, 25, "div_QueueForUploadify_BgPhoto" + arg, App.img_folder, App.UpLoadType.File, 4, function () {
                    if (arguments[3] != null && arguments[2] != null) {
                        var resJSON = eval('(' + arguments[3] + ')');
                        if (resJSON.err == '') {
                            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                            var imgSrc;
                            App.imgLoad(upUrl, function () {
                                imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath).replace("_50x50_1", "");
                                $("#upload_BgImg" + arg).attr("src", imgSrc);
                                $("#upload_BgUrl" + arg).val(App.img_folder + "/" + resJSON.filePath);
                                $("#upload_BgImg" + arg).parents(".upload-pic-item").find(".pic-display-area").show();
                                $("#upload_BgImg" + arg).parents(".upload-pic-item").find(".upload-area").hide();
                            });
                        }
                        else {
                            window.alert(resJSON.err);
                        }
                    }
                });
            })(i)
        }

        //删除意见反馈图片
        $('.del-pic-btn').click(function () {
            $(this).parents(".upload-pic-item").find('img').attr("src", "");
            $(this).parents(".upload-pic-item").find(".hide-url").val('');
            $(this).parents(".upload-pic-item").find(".pic-display-area").hide();
            $(this).parents(".upload-pic-item").find(".upload-area").show();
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

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ReContent: {
                    required: true
                }
            },

            messages: {
                ReContent: {
                    required: "请输入回复内容"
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
            searchData();
        });

        $("#btnSave").click(function () {
            saveAnswer();
        });

        //$("input[type='checkbox'][name='ckbFastReply']").bind("click", function () {
        //    if ($(this).attr("checked")) {
        //        var value = $("#ReContent").val() + "" + $(this).val();
        //        $("#ReContent").val(value);
        //    } else {
        //        var value = $("#ReContent").val().replace($(this).val(), "");
        //        $("#ReContent").val(value);
        //    }
        //    $("#ReContent").blur();
        //});

        $("tr[name='selFastReply']").bind("click", function () {
            //$(this).unbind("click");
            var value = $("#ReContent").val() + "" + $(this).attr("data-Content");
            $("#ReContent").val(value);

            $("#ReContent").blur();
        });


        $("#btnBatchReply").click(function () {

            doBatchReplyMallQA();
        });

        $("#btnBatchDel").click(function () {
            doBatchDeleteMallQA();
        });

        $("#btnBatchShows").click(function () {
            doBatchResumedShowsMallQA();
        });


        $("#btnLabs").click(function () {
            showLabelleds();
        })



    }

    /****************************/

    var createLab2 = function (d, opt) {
        if (opt != null) {
            if (opt.sid <= 0 || opt.sid == undefined) {
                $('#Labelled').modal('hide');
                $("#showMsg").modal('show').find(".msgBody").html("获取参数有误");
                return false;
            }
            $.ajax({
                type: "GET",
                data: { sid: opt.sid },
                url: "/api/mp/Mall/GetLableModel",
                success: function (res) {
                    if (res.m === 1) {
                        for (var i = 0; i < d.length; i++) {
                            CreateLabChk(d[i].LableName, d[i].ID, "Labelledlist", res.d.data);
                        }
                    } else {
                        $('#Labelled').modal('hide');
                        $("#v_lablist").html("获取数据时出错");
                    }

                },
                error: function (res) {
                    $('#modal_tip_body').html(tip + '失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        } else {
            for (var i = 0; i < d.length; i++) {
                CreateLabChk(d[i].LableName, d[i].ID, "Labelledlist", null);
            }
        }
    }

    var CreateLab = function (txt, id, obj) {
        var labLi = $("<li sid='" + id + "'></li>").appendTo("#" + obj + " ul");
        var labTxt = $("<div>" + txt + "</div>").appendTo(labLi);
        var labA = $("<span  class='select2-search-choice-close' tabindex='-1'></span>").appendTo(labLi);
        AddlabRemovEvent(labA);
    }
    var CreateLabChk = function (txt, id, obj, sid) {
        var labLi = $("<li></li>").appendTo("#" + obj + " ul");
        var chks = "";
        if (sid != null) {
            for (var i = 0; i < sid.length; i++) {
                if (sid[i] == id) {
                    chks = "checked='checked'";
                    break;
                }
            }
        }
        $("<input type='checkbox' " + chks + "  name='chk' value='" + id + "' /> ").appendTo(labLi);
        $("<span>" + txt + "</span>").appendTo(labLi);
    }
    var getLab = function (oprtion, opt) {
        var pageContent = $('.portlet');
        // App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { MallID: $('#mallID').val() },
            url: "/api/mp/Mall/GetLabAll",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m === 1) {
                    window.UserMallQALabList = res.d.Data
                    if ( oprtion ) {
                        oprtion(res.d.Data, opt);
                    }
                }
                else {
                    $("#labVerification").text.html(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(tip + '失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

    }

    //打标签窗口
    var showLabelled = function (id) {
        $("#Labelled").modal("show").find("#labTile").text("打标签");
        $("#Labelled").find(".l_msg").text("注:勾选后会覆盖此条意见反馈之前的标签。");
        $("#Labelled").find(".title2").text("请勾选标签:");
        $("#Labelled ul li").remove();
        getLab(createLab2, { sid: id });
        $("#btnLabPost").unbind("click").click(function () {
            var d = $("#Labelled ul li :checked");
            var sid = [];
            for (var i = 0; i < d.length; i++) {
                sid.push($(d[i]).val());
            }
            $.ajax({
                type: "POST",
                data: { MallId: $('#mallID').val(), contentId: id, Ids: sid },
                url: "/api/mp/Mall/Labelled",
                success: function (res) {
                    if (res.m == 1) {
                        $("#Labelled").modal("hide");
                        $('#modal_tip_body').html("操作成功");
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                        searchData();
                        $("#divShowMallQA").modal('hide');
                    }
                    else {
                        $('#modal_tip_body').html(res.e);
                        $('#modal_tip').modal('show');
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html(tip + '失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });


        })
    }
    var showLabelleds = function () {
        if (!checkboxIsChecked()) {
            return false;
        }
        var checkedList = $("#mallQADataList tbody tr td input[type='checkbox'][name='item']:checked");

        $("#Labelled").modal("show").find("#labTile").text("批量打标签");
        $("#Labelled").find(".l_msg").text("注:勾选后相关意见反馈会新增对应标签,已打的标签不受影响。");
        $("#Labelled").find(".title2").text("请勾选要添加的标签:");

        $("#Labelled ul li").remove();

        var arrId = [];
        for (var i = 0; i < checkedList.length; i++) {
            arrId.push($(checkedList[i]).val());
        }
        //if (arrId.length == 1) {  //批量如果只勾选一个
        //    getLab(createLab2, { sid: arrId[0] });
        //} else {
        getLab(createLab2, null);

        // }

        $("#btnLabPost").unbind("click").click(function () {

            var d = $("#Labelled ul li :checked");
            var checkedList2 = $("#mallQADataList  tr td input[type='checkbox'][name='item']:checked");
            var sid = [];
            for (var i = 0; i < d.length; i++) {
                sid.push($(d[i]).val());
            }

            var cid = [];
            for (var i = 0; i < checkedList2.length; i++) {
                cid.push($(checkedList2[i]).val());
            }
            var url = "/api/mp/Mall/Labelleds";
            var da = { MallId: $('#mallID').val(), contentId: cid, Ids: sid };
            //if (cid.length == 1) {
            //    da = { MallId: $('#mallID').val(), contentId: cid[0], Ids: sid };
            //    url = "/Mall/Labelled";
            //}

            $.ajax({
                type: "POST",
                data: da,
                url: url,
                success: function (res) {
                    if (res.m == 1) {
                        $("#Labelled").modal("hide");
                        $('#modal_tip_body').html("操作成功");
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                        searchData();
                        $("#divShowMallQA").modal('hide');
                    }
                    else {
                        $('#modal_tip_body').html(res.err);
                        $('#modal_tip').modal('show');
                    }
                },
                error: function (res) {

                    $('#modal_tip_body').html(tip + '失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });

        })
    }


    /****************************/


    return {
        init: function () {
            getLab()
            setTimeout(() => {
                searchData(1);
            }, 100);
            handleForm();
            handleUploadify();
            handleFancybox() // handle fancy box

        },
        searchData: searchData,
        checkAll: checkAll,
        initCheckBoxAction: initCheckBoxAction,
        btnChecked: btnChecked,
        btnPagingNumberChecked: btnPagingNumberChecked,
        BatchReplyMallQA: BatchReplyMallQA,
        checkboxIsChecked: checkboxIsChecked,
        batchDelOrResumedShowsHandle: batchDelOrResumedShowsHandle,
        showMallQA: showMallQA,
        deleteMallQA: deleteMallQA,
        resumedShowsMallQA: resumedShowsMallQA,
        showLabelled: showLabelled,
    }
}();