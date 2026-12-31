var List = function () {

    var listPageIdnex = 1;

    let currentImageIndex = 0;

    var huiDomain = "/api/hui";

    // 模拟图片数据
    var imagesArr = [
       /* "https://picsum.photos/600/400?random=1",
        "https://picsum.photos/600/400?random=2",
        "https://picsum.photos/600/400?random=3",
        "https://picsum.photos/600/400?random=4"*/
    ];
    var handleList = function () {

        loadDateRange($("#txtSignTime"));
        loadDateTimeRange($("#txtSessionTime"));

        $('.prev-btn').click(function () {
            currentImageIndex = (currentImageIndex - 1 + imagesArr.length) % imagesArr.length;

            updateImageDisplay(currentImageIndex);
        });
        $('.next-btn').click(function () {
            currentImageIndex = (currentImageIndex + 1) % imagesArr.length;
            updateImageDisplay(currentImageIndex);
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    var loadDateRange = function (obj) {

        $(obj).daterangepicker({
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
        );

        $(obj).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    var loadDateTimeRange = function (obj) {

        $(obj).daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": false,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm"
            },
            "startDate": new Date(),// '2018-02-20 00:00:00',
            "endDate": new Date()//"2017-02-21 00:00:00"
        });
        $(obj).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm'));
        });
        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }


    //获取分页列表
    var getList = function (pageIndex, auditStatus) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        if (auditStatus == null || auditStatus == "" || auditStatus == "undefined") {
            auditStatus = $("#AuditStatus").val();
        } else {
            $("select[name='AuditStatus']").val(auditStatus);
        }
        listPageIdnex = (pageIndex == null) ? 1 : pageIndex;
        
        var postData = {
            MallId: $("#MallID").val(),
            StartTime:$("#txtSignTime").val() == '' ? "" : ($("#txtSignTime").val().split('~')[0] + " 00:00:00"),
            EndTime: $("#txtSignTime").val() == '' ? "" : ($("#txtSignTime").val().split('~')[1] + " 23:59:59"),
            SessionStartTime:$("#txtSessionTime").val() == '' ? "" : ($("#txtSessionTime").val().split('~')[0] + ":00"),
            SessionEndTime: $("#txtSessionTime").val() == '' ? "" : ($("#txtSessionTime").val().split('~')[1] + ":59"),
            auditStatus: auditStatus,
            IsConsumed: $("#IsConsumed").val(),
            promotionID: $("#promotionID").val(),
            IsAudit: $("#IsAudit").val(),
            sf: sortField,
            sd: sortDirection,
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "GET",
            data: postData,
            url: huiDomain+"/Activity/SignListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                // 使用新的渲染函数处理响应数据
                // const template = $('#act-info-template').html()
                
                // const result = nunjucks.renderString(template, { promotion: res.d.Promotion });
                // $('#act-info').html(result)
                
                // 获取 isAudit 和 hasCustomFields 参数
                var isAudit = $("#IsAudit").val() === 'true' || $("#IsAudit").val() === 'True' || $("#IsAudit").val() === '1';
                var hasCustomFields = false;
                
                // 从响应中获取 hasCustomFields
                if (res && res.d && res.d.Promotion && res.d.Promotion.PSingleFieldList) {
                    hasCustomFields = res.d.Promotion.PSingleFieldList.length > 0;
                }
                
                if (window.renderSignListTable) {
                    window.renderSignListTable(res, 1, { isAudit: isAudit, hasCustomFields: hasCustomFields });
                } else {
                    // 兼容旧格式，直接显示HTML
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
                fixedTableColumn();

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("asc") > 0) {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        } else {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        }
        sortField = name;

        getList();
    }

    //导出
    var Export = function () {
        var pageContent = $("#divList");
        var tr = $("#divList").find('tbody tr');
        if (tr.length == 1 && tr.find('td').html() == "暂无数据") {
            alert("没有可以导出的数据");
            return;
        }
        App.blockUI(pageContent, false);
        var postData = {
            MallId: $("#MallID").val(),
            StartTime: $("#txtSignTime").val() == "" ? "" : $("#txtSignTime").val().split('~')[0] + " 00:00:00",
            EndTime: $("#txtSignTime").val() == "" ? "" : $("#txtSignTime").val().split('~')[1] + " 23:59:59",
            SessionStartTime: $("#txtSessionTime").val() == "" ? "" : $("#txtSessionTime").val().split('~')[0] + ":00",
            SessionEndTime: $("#txtSessionTime").val() == "" ? "" : $("#txtSessionTime").val().split('~')[1] + ":59",
            auditStatus: $("#AuditStatus").val(),
            IsConsumed: $("#IsConsumed").val(),
            promotionID: $("#promotionID").val(),
            IsAudit: $("#IsAudit").val(),
            sf: sortField,
            sd: sortDirection,
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: huiDomain+"/Activity/ExportSign",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    showTipsMess(res.mess);
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.mess);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
        //var rqData = "MallID=" + postData.MallId;
        //if (postData.StartTime != '') { rqData += "&startTime=" + postData.StartTime; }
        //if (postData.EndTime != '') { rqData += "&endTime=" + postData.EndTime; }
        //if (postData.auditStatus != '') { rqData += "&auditStatus=" + postData.auditStatus; }
        //if (postData.IsConsumed != '') { rqData += "&IsConsumed=" + postData.IsConsumed; }
        //if (postData.promotionID != '') { rqData += "&promotionID=" + postData.promotionID; }
        //if (postData.IsAudit != '') { rqData += "&IsAudit=" + postData.IsAudit; }
        //if (postData.sf != '') { rqData += "&sf=" + postData.sf; }
        //if (postData.sd != '') { rqData += "&sd=" + postData.sd; }
        //location.href = "/Activity/ExportSign?" + rqData;
    };
    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };

    //执行启用操作
    var changeEnabledStatus = function (ids) {
        $('#divEnabled').modal('show');

        $("#btnEnabled").unbind("click").bind("click", (function () {
            $('#divEnabled').modal('hide');
            var rqData = {
                ids: ids
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: huiDomain +"/Activity/ChangeEnabledStatus_MAR",
                success: function (res) {
                    App.showTips(res.m === 1 ? "操作成功！" : res.e);
                    getList(listPageIdnex);
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    }

    var changeDisabledStatus = function (ids) {
        $("#txtRefundRemarks").val("");
        $('#divDisabled').modal('show');

        $("#btnDisabled").unbind("click").bind("click", (function () {
            $('#divEnabled').modal('hide');
            var rqData = {
                mallid: $("#MallID").val(),
                ids: ids,
                remark: encodeURIComponent(window.filterXSSVal($("#txtRefundRemarks").val()))
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: huiDomain +"/Activity/ChangeDisabledStatus_MAR",
                success: function (res) {
                    App.showTips(res.m === 1 ? "操作成功！" : res.e);
                    getList(listPageIdnex);
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                    getList();
                }
            });
        }));
    }

    //checkbox全选
    var checkAll = function (obj) {
        $("table#addmembertable tbody tr td input[type='checkbox'][name='item']").prop('checked', $(obj).prop('checked'));

        $("table#addmembertable tbody tr td input[type='checkbox'][name='item']").click(function () {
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

    //验证是否勾选数据并取值
    var checkboxIsChecked = function () {
        var checkedList = $("table#addmembertable tbody tr td input[type='checkbox'][name='item']:checked");
        if (checkedList.length == 0) {
            $("#divNoDataTip").modal('show');
            return false;
        }
        return true;
    }

    var changeStatusByBatch = function (op) {
        if (checkboxIsChecked()) {

            var checkedList = $("table#addmembertable tbody tr td input[type='checkbox'][name='item']:checked");
            var dataIdString = "";
            for (var i = 0; i < checkedList.length; i++) {
                if (i != 0) {
                    dataIdString += ",";
                }
                dataIdString += $(checkedList[i]).val();
            }
            if (dataIdString) {
                $("#selID").val(dataIdString);
            }
            if (op == 1) {//通过
                changeEnabledStatus($("#selID").val());
            } else if (op == 0) {//不通过
                changeDisabledStatus($("#selID").val());
            }
        }

    }

    //显示图片类 图片
    var showPhotos = function (photos, tips, signID, isShow) {
        $("#hidTipSignID").val(0);
        $("#divPhotosSwiperTips").hide();
        if (Number(isShow) == 1) {
            $("#divPhotosSwiperTips").show();
            $("#hidTipSignID").val(signID);
            // 通过
            $("#btnTipsPass").unbind("click").bind("click", (function () {
                $("#divEnabled").modal('show');
                $("#btnEnabled").unbind("click").bind("click", (function () {
                    $("#btnTipsPass").attr("disabled", true);
                    $("#btnTipsRefund").attr("disabled", true);
                    var rqData = {
                        ids: signID
                    };
                    $.ajax({
                        type: "POST",
                        data: rqData,
                        url: huiDomain +"/Activity/ChangeEnabledStatus_MAR",
                        success: function (res) {
                            App.showTips(res.m == 1 ? "操作成功！" : res.e);
                            $('#divPhotosSwiper').modal("hide");
                            $("#divEnabled").modal('hide');
                            getList(listPageIdnex);
                            $("#btnTipsPass").attr("disabled", false);
                            $("#btnTipsRefund").attr("disabled", false);
                        },
                        error: function (res) {
                            App.showTips('操作失败，请重试!');
                            $("#btnTipsPass").attr("disabled", false);
                            $("#btnTipsRefund").attr("disabled", false);
                            $("#divEnabled").modal('hide');
                        }
                    });
                }));

            }));
            //驳回
            $("#btnTipsRefund").unbind("click").bind("click", (function () {
                $("#txtRefundRemarks").val("");
                $("#divDisabled").modal('show');
                $("#btnDisabled").unbind("click").bind("click", (function () {
                    $("#btnTipsRefund").attr("disabled", true);
                    $("#btnTipsPass").attr("disabled", true);
                    var rqData = {
                        mallid: $("#MallID").val(),
                        ids: signID,
                        remark: encodeURIComponent(window.filterXSSVal($("#txtRefundRemarks").val()))
                    };
                    $.ajax({
                        type: "POST",
                        data: rqData,
                        url: huiDomain +"/Activity/ChangeDisabledStatus_MAR",
                        success: function (res) {
                            App.showTips(res.m === 1 ? "操作成功！" : res.e);
                            $('#divPhotosSwiper').modal("hide");
                            $("#divDisabled").modal('hide');
                            getList(listPageIdnex);
                            $("#btnTipsRefund").attr("disabled", false);
                            $("#btnTipsPass").attr("disabled", false);
                        },
                        error: function (res) {
                            App.showTips('操作失败，请重试!');
                            getList();
                            $("#btnTipsRefund").attr("disabled", false);
                            $("#btnTipsPass").attr("disabled", false);
                            $("#divDisabled").modal('hide');
                        }
                    });
                }));
                
            }));
        }
        $("#sinnerImg").html("");
        tips = decodeURIComponent(tips);

        if (photos == "") {
            var myObject = JSON.stringify({ "": "sp_mall/82/de/37/a0-db14-4c23-aca9-58900758c2e7.jpg" });
            photos = myObject;
        }
        var jsonPhotos = JSON.parse(photos);
        var photosHtml = "";

        for (var k in jsonPhotos) {
            if (jsonPhotos[k] == "")
                jsonPhotos[k] = "sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7.jpg";
            var appNewImg = App.getNewImage(jsonPhotos[k], 500, 1);
            var newImg = appNewImg.substr(0, 36) + appNewImg.substr(48);
            var src = App.ImgBaseURL + App.img_folder + "/" + newImg;
            photosHtml += "<div class=\"swiper-slide\"><div class=\"picbox\"><div class=\"pic\" onclick='List.showPic(this)'><img src=\"" + src + "\" style=\"cursor: pointer;\" alt=\"default\"></div><div class=\"name\">" + k + "</div></div></div>";
        }
        $(".swiper-container .swiper-wrapper").html(photosHtml);
        //swiper 轮播
        $('#divPhotosSwiper').on('shown.bs.modal', function () {
            // 执行一些动作...
            var mySwiper = new Swiper('.swiper-container', {
                // 如果需要分页器
                //pagination: '.swiper-pagination',
                // 如果需要前进后退按钮
                nextButton: '.swiper-button-next',
                prevButton: '.swiper-button-prev',
                // 如果需要滚动条
                scrollbar: '.swiper-scrollbar',
            });
        })

        $(".word").html(tips);
        $('#divPhotosSwiper').modal("show");
    };
    var showPic = function (obj) {
        $("#sinnerImg").html("");
        if ($(obj).find("img") != null && $(obj).find("img").length > 0) {
            var srcStr = $(obj).find("img")[0].src;
            if (srcStr != "" && srcStr.indexOf("sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7.jpg")== -1) {
                //var imgUrl = '<img src="' + srcStr +'" onclick="List.hidPic()" alt="default" style="position: fixed;top: 20%;width: 300px;z-index: 99999;cursor: pointer;">';
                //$("#sinnerImg").html(imgUrl);
                window.open(srcStr);
            }
        }
    }
    var hidPic = function () {
        //$("#sinnerImg").html("");
    }

    var getPhotos = function (photos, videos) {

        $(".left-panel").show();
        $(".right-panel").show();
        $("#btnImgDiv").show();
        $("#btnVedioDiv").show();
        imagesArr = [];
        if (photos == "" && videos == "") {
            //隐藏左侧
            $(".left-panel").hide()
            return;
        }
        if (photos == "") {
            //隐藏图片页签
            $("#btnImgDiv").hide();
        } else {
            var jsonPhotos = JSON.parse(photos);
            for (var k in jsonPhotos) {
                if (jsonPhotos[k] == "")
                    jsonPhotos[k] = "sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7.jpg";
                var appNewImg = App.getNewImage(jsonPhotos[k], 500, 1);
                var newImg = appNewImg.substr(0, 36) + appNewImg.substr(48);
                var src = App.ImgBaseURL + App.img_folder + "/" + newImg;
                imagesArr.push(src);
            }
        }
        if (videos == "") {
            //隐藏视频页签
            $("#sourceVedio").attr('src', "");
            $("#btnVedioDiv").hide();
        } else {
            //.attr('src', imagesArr[index])
            $("#sourceVedio").attr('src', videos);
        }

    };
    var showSignTips = function (tips) {
        if (tips != "") {
            
            $(".right-panel").show();
            var jsonRemark = tips;
            var divString = '';
            for (var k in jsonRemark) {
                var jsonModel = jsonRemark[k];
                divString += '<div class="data-label">' + jsonModel.id + '</div><div class="data-value">' + jsonModel.name + '</div>';
            }
            $("#signDetailDiv").html(divString);
        } else {
            $(".right-panel").hide();
        }
    };
    var showSignModel = function (photos, videos, tips, signID, isShow) {
        getPhotos(photos, videos);
        showSignTips(tips);
        showPhotosV2(signID, isShow);
        // 重置到第一张图片
        updateImageDisplay(0);
        // Tab 切换
        $('.tab').each(function () {
            $(this).on('click', function () {
                // 移除所有active类
                $('.tab').removeClass('active');
                $('.tab-pane').removeClass('active');

                // 添加active类到当前tab
                $(this).addClass('active');
                const tabId = $(this).data('tab');
                $(`#${tabId}`).addClass('active');
            });
        });

        // 放大功能
        const enlargedContent = $('.enlarged-content');
        $('.media-item').each(function () {
            $(this).on('click', function () {
                if (this.tagName === 'IMG') {
                    $(enlargedContent)
                        .attr('src', this.src)
                        .attr('alt', this.alt);
                } else if (this.tagName === 'VIDEO') {
                    $(enlargedContent)
                        .attr('src', $(this).find('source').attr('src'))
                        .attr('alt', "放大视频");
                }

                $('.enlarged-view').css('display', 'flex');

                // 如果是视频，添加controls
                if (this.tagName === 'VIDEO') {
                    $(enlargedContent).prop('controls', true);
                } else {
                    $(enlargedContent).prop('controls', false);
                }
            });
        });
        $('.close-enlarged').click(function () {
            $('.enlarged-view').hide();
            // 两种暂停视频的方式都可以
            $(enlargedContent).filter('video').trigger('pause');
            // 或者
            // enlargedContent.pause();
        });
    }
    var updateImageDisplay = function (index) {
        $('.image-viewer img').attr('src', imagesArr[index]);
        $('#imgPicDiv .media-item').attr('data-index', index);
    }

    var showPhotosV2 = function (signID, isShow) {
        $("#hidSignTipSignID").val(0);
        $("#divSignPhotosSwiperTips").hide();
        if (Number(isShow) == 1) {
            $("#divSignPhotosSwiperTips").show();
            $("#hidSignTipSignID").val(signID);
            // 通过
            $("#btnSignTipsPass").unbind("click").bind("click", (function () {
                $("#divEnabled").modal('show');
                $("#btnEnabled").unbind("click").bind("click", (function () {
                    $("#btnSignTipsPass").attr("disabled", true);
                    $("#btnSignTipsRefund").attr("disabled", true);
                    var rqData = {
                        ids: signID
                    };
                    $.ajax({
                        type: "POST",
                        data: rqData,
                        url: huiDomain +"/Activity/ChangeEnabledStatus_MAR",
                        success: function (res) {
                            App.showTips(res.m === 1 ? "操作成功！" : res.e);
                            $('#divShowSignRecordModal').modal("hide");
                            $("#divEnabled").modal('hide');
                            getList(listPageIdnex);
                            $("#btnSignTipsPass").attr("disabled", false);
                            $("#btnSignTipsRefund").attr("disabled", false);
                        },
                        error: function (res) {
                            App.showTips('操作失败，请重试!');
                            $("#btnSignTipsPass").attr("disabled", false);
                            $("#btnSignTipsRefund").attr("disabled", false);
                            $("#divEnabled").modal('hide');
                        }
                    });
                }));

            }));
            //驳回
            $("#btnSignTipsRefund").unbind("click").bind("click", (function () {
                $("#txtRefundRemarks").val("");
                $("#divDisabled").modal('show');
                $("#btnDisabled").unbind("click").bind("click", (function () {
                    $("#btnSignTipsRefund").attr("disabled", true);
                    $("#btnSignTipsPass").attr("disabled", true);
                    var rqData = {
                        mallid: $("#MallID").val(),
                        ids: signID,
                        remark: encodeURIComponent(window.filterXSSVal($("#txtRefundRemarks").val()))
                    };
                    $.ajax({
                        type: "POST",
                        data: rqData,
                        url: huiDomain +"/Activity/ChangeDisabledStatus_MAR",
                        success: function (res) {
                            App.showTips(res.m === 1 ? "操作成功！" : res.e);
                            $('#divShowSignRecordModal').modal("hide");
                            $("#divDisabled").modal('hide');
                            getList(listPageIdnex);
                            $("#btnSignTipsRefund").attr("disabled", false);
                            $("#btnSignTipsPass").attr("disabled", false);
                        },
                        error: function (res) {
                            App.showTips('操作失败，请重试!');
                            getList();
                            $("#btnSignTipsRefund").attr("disabled", false);
                            $("#btnSignTipsPass").attr("disabled", false);
                            $("#divDisabled").modal('hide');
                        }
                    });
                }));

            }));
        }
        $('#divShowSignRecordModal').modal("show");
    };


    return {
        //main function to initiate the module
        init: function () {
            handleList(); console.log("signList1:");
            getList(1, Tools.GetParam("AuditStatus"));
            window.changeDisabledStatus = changeDisabledStatus;
            window.changeEnabledStatus = changeEnabledStatus;
            window.initCheckBoxAction = initCheckBoxAction;
            window.checkAll = checkAll;
            window.changeStatusByBatch = changeStatusByBatch;
            window.showPhotos = showPhotos;
            window.showSignModel = showSignModel;
        },
        getList: getList,
        toggleSort: toggleSort, //页面表头click事件调用
        Export: Export,
        showPic: showPic,
        hidPic: hidPic,
        showSignModel: showSignModel,
        imagesArr: imagesArr
    };
}();