var List = function () {

    var handleList = function () {
        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    language: 'cn'
        //});

        $('#demo3').daterangepicker({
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

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }


    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallId: $("#MallID").val(),


            StartTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[0] + " 00:00:00",     
            EndTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[1] + " 23:59:59", 

            //StartTime: ($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
           // EndTime: ($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            auditStatus: $("#AuditStatus").val(),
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
            type: "POST",
            data: postData,
            url: "/Promotion/PromotionSignListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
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
        var tr = $("#divList").find('tbody tr');
        if (tr.length == 1 && tr.find('td').html() == "暂无数据") {
            alert("没有可以导出的数据");
            return;
        }
        var postData = {
            MallId: $("#MallID").val(),
            StartTime: ($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
            EndTime: ($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            auditStatus: $("#AuditStatus").val(),
            IsConsumed: $("#IsConsumed").val(),
            promotionID: $("#promotionID").val(),
            IsAudit: $("#IsAudit").val(),
            sf: sortField,
            sd: sortDirection,
            //jsFunc: "List.getList",
            //pageIndex: (pageIndex == null) ? 1 : pageIndex,
            //pageSize: App.PageSize
        };

        var rqData = "MallID=" + postData.MallId;
        if (postData.StartTime != '') { rqData += "&startTime=" + postData.StartTime; }
        if (postData.EndTime != '') { rqData += "&endTime=" + postData.EndTime; }
        if (postData.auditStatus != '') { rqData += "&auditStatus=" + postData.auditStatus; }
        if (postData.IsConsumed != '') { rqData += "&IsConsumed=" + postData.IsConsumed; }
        if (postData.promotionID != '') { rqData += "&promotionID=" + postData.promotionID; }
        if (postData.IsAudit != '') { rqData += "&IsAudit=" + postData.IsAudit; }
        if (postData.sf != '') { rqData += "&sf=" + postData.sf; }
        if (postData.sd != '') { rqData += "&sd=" + postData.sd; }
        location.href = "/Promotion/ExportPromotionSign?" + rqData;
    }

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
                url: "/Promotion/ChangeEnabledStatus_MAR",
                success: function (res) {
                    App.showTips(res.success ? "操作成功！" : res.err);
                    getList();
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    }

    var changeDisabledStatus = function (ids) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind("click").bind("click", (function () {
            $('#divEnabled').modal('hide');
            var rqData = {
                mallid: $("#MallID").val(),
                ids: ids
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Promotion/ChangeDisabledStatus_MAR",
                success: function (res) {
                    App.showTips(res.success ? "操作成功！" : res.err);
                    getList();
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
            $("#divEnabled").modal("show");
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
    var showPhotos = function (photos, tips) {
        tips = decodeURIComponent(tips);
        
        if (photos == "") {
            var myObject = JSON.stringify({ "": "sp_mall/82/de/37/a0-db14-4c23-aca9-58900758c2e7.jpg" });
            photos = myObject;
        }
        var jsonPhotos = JSON.parse(photos);
        var photosHtml = "";

        for (var k in jsonPhotos) {
            if (jsonPhotos[k] == "")
                jsonPhotos[k] = "sp_mall/82/de/37/a0-db14-4c23-aca9-58900758c2e7.jpg";
            var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(jsonPhotos[k], 500, 1);
            src = src.substr(0, 66) + src.substr(78);
            photosHtml += "<div class=\"swiper-slide\"><div class=\"picbox\"><div class=\"pic\"><img src=\"" + src + "\" alt=\"default\"></div><div class=\"name\">" + k + "</div></div></div>";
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
        //var myObject = JSON.stringify({"":"sp_mall/82/de/37/a0-db14-4c23-aca9-58900758c2e7.jpg"}); 
        //if (photos == "{}") {
        //    photos = myObject;
        //}
        //var jsonPhotos = JSON.parse(photos);
        //$('#divPhotosSwiper').modal("show");
        //var photosHtml = "";
       
        //for (var k in jsonPhotos) {
        //    if (jsonPhotos[k] == "")
        //        jsonPhotos[k] = "sp_mall/82/de/37/a0-db14-4c23-aca9-58900758c2e7.jpg";
        //    var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(jsonPhotos[k], 500, 1);
        //    src = src.substr(0, 66) + src.substr(78);
        //    photosHtml += "<div class=\"swiper-slide\"><div class=\"picbox\"><div class=\"pic\"><img src=\"" + src + "\" alt=\"default\"></div><div class=\"name\">" + k + "</div></div></div>";
        //}
        //$(".swiper-container .swiper-wrapper").html(photosHtml);
        ////swiper 轮播
        //$('#divPhotosSwiper').on('shown.bs.modal', function () {
        //    // 执行一些动作...
        //    var mySwiper = new Swiper('.swiper-container', {
        //        // 如果需要分页器
        //        //pagination: '.swiper-pagination',
        //        // 如果需要前进后退按钮
        //        nextButton: '.swiper-button-next',
        //        prevButton: '.swiper-button-prev',
        //        // 如果需要滚动条
        //        scrollbar: '.swiper-scrollbar',
        //    });
        //})
        //$(".word").html(tips);
    }

    return {
        //main function to initiate the module
        init: function () {
            handleList();
            getList();
            window.changeDisabledStatus = changeDisabledStatus;
            window.changeEnabledStatus = changeEnabledStatus;
            window.initCheckBoxAction = initCheckBoxAction;
            window.checkAll = checkAll;
            window.changeStatusByBatch = changeStatusByBatch;
        },
        getList: getList,
        toggleSort: toggleSort, //页面表头click事件调用
        Export: Export,
        showPhotos: showPhotos,
    };
}();