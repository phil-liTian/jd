var List = function () {
    //搜索数据
    var searchData = function (pageIndex) {
        var startTime = $("#StartTime").val();
        var endTime = $("#EndTime").val();
        if (null == startTime || "" == startTime || null == endTime || "" == endTime) {
            alert("记录时间必选");
            return;
        }
        pageIndex = pageIndex || 1;
        var rqData = {
            mallId: $("#mallId").val() == "" ? 0 : $("#mallId").val(),
            userId: $("#userId").val() == "" ? 0 : $("#userId").val(),
            userName: $("#userName").val(),
            logType: $("#logType").val(),
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsfunc: "searchData"
        };
        var pageSearch = $("#listWrap");
        App.blockUI(pageSearch, false);
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Account/LoginLogListView",
            success: function (res) {
                App.unblockUI(pageSearch);
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //固定表格右侧
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageSearch);
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    var loadTime = function (d, options) {
        if (options == null || options == undefined) {
            $(d).daterangepicker({
                "timePicker": true,
                "singleDatePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date()// "2017-02-01 12:34:56",
            });

            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        }
        else {
            $(d).daterangepicker({
                "ranges": {
                    '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                    '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                    '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                    '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                    '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                    '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
                },
                "timePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "direction": "ltr timeBtnRight",
                    "customRangeLabel": "自定义",
                    "separator": "~",
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date(),// '2018-02-20 00:00:00',
                "endDate": new Date()//"2017-02-21 00:00:00"
            });
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                $(options.startTime).val('');
                $(options.endTime).val('');
            });
        }
    }

    //删除选择的商场
    var ClearSelMall = function () {
        $("#mallId").val("");
        $("#mallName").val("");
        $("#s2id_mallId").find(".select2-chosen").text("");
    }
    var initAutoComplete = function (complete) {
        complete.input.select2({
            ajax: {
                url: complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { 
                    return { results: data.data };
                },
                cache: true
            },
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", 
            escapeMarkup: function (m) { return m; }, 
        });
    };

    var handleForm = function () {

        loadTime($("#txt_ActivityTime"), { startTime: $("#StartTime"), endTime: $("#EndTime") });  //活动时间控件初始化

        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });

        $('#btnClearMall').click(function () {
            ClearSelMall();
        });

        $('#btnSearch').click(function () {
            searchData();
        });
        //初始化商场
        if ($("#hidIsInnerUser").val()) {
            $("#mallId").select2({
                placeholder: "请选择商场",
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetMallList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            name: term, 
                            limit: 10,
                            city: ""
                        };
                    },
                    results: function (data, page) { 
                        return {
                            results: data.malls
                        };
                    }
                },
                initSelection: function (element, callback) {
                    var vals = element.val();
                    var texts = $('#mallName').val();

                    callback({ ID: vals, FullName: texts });
                },
                id: function (obj) {
                    return obj.ID;
                },
                formatResult: function (mall) {
                    var markup = "<table class='movie-result'><tr>";

                    if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined) {

                        if (mall.Logo.substr(0, 2) == "mc") {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        }
                    } else {
                        markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                    }

                    markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                    markup += "</td></tr></table>"
                    return markup;
                },
                formatSelection: function (mall) {
                    return mall.FullName;
                }, 
                dropdownCssClass: "bigdrop",
                escapeMarkup: function (m) {
                    return m;
                } 
            });
        }
        searchData();
    }

    return {
        init: function () {
            handleForm();

            window.searchData = searchData;
        }
    };
}();