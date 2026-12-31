var Edit = function () {
    var form = $('#giftPackageForm')

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            console.log('formData', formData);
            

            if (formData.GiftPackageType == 1) {
                if (formData.GetCondition == undefined) {
                    $("#divValidateMsg").html("请选择领取条件");
                    $("#divValidateTips").modal('show');
                    return false;
                }
            } else {
                formData.GetCondition = 0;
            }

            if (formData.IsOpenPackage == "on") {
                formData.IsOpenPackage = true;
                //验证是否选择了优惠
                if ($("#PID").val() == 0) {
                    $("#divValidateMsg").html("请添加一条礼品设置");
                    $("#divValidateTips").modal('show');
                    return false;
                }

            } else {
                formData.IsOpenPackage = false;
            }

            //设置有效期时间
            formData.StartDate = formData.StartDate + " " + inputmaskHMS(formData.StartDate_HH);
            formData.EndDate = formData.EndDate + " " + inputmaskHMS(formData.EndDate_HH);

            var postData = {
                formData: JSON.stringify(formData)
            };

            var pageContent = $('form');
            App.blockUI(pageContent, false);
            var mallID = $("#MallID").val();

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/mp/User/DoGiftPackageEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });

                        } else {
                            App.showTips(res.e, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //搜索活动
    var searchData = function (pageIndex) {

        var pageContent = $('#Promotionlist');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            keyword: $("#keyword").val(),
            jsFunc: "Edit.searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/User/PromotionListView",
            success: function (res) {
                App.unblockUI(pageContent);

                // 判断返回数据格式，支持JSON和HTML两种格式
                if (typeof res === 'object' && res.m === 1 && res.d && res.d.promotionList) {
                    // JSON格式数据，使用Nunjucks模板渲染
                    var template = $('#PromotionListTemplate').html();
                    var strHtml = nunjucks.renderString(template, res.d);
                    console.log('strHtml', strHtml);
                    
                    $('#Promotionlist').html(strHtml);
                    
                    // 初始化分页控件
                    $("#pageContainer").mcPager({
                        pageIndex: res.d.pageIndex,
                        pageSize: res.d.pageSize,
                        className: "pagination",
                        totalPageCount: res.d.total,
                        ajaxProviderFormat: "Edit.searchData({0})"
                    });
                } else if (typeof res === 'string') {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $('#Promotionlist').html(res);
                } else {
                    $('#Promotionlist').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    //绑定modal hide触发事件
    $("#divConfirm").on('hide.bs.modal', function () {
        $('#promotiomModal').modal('show');
    });

    //移除添加的优惠
    var delContent = function (elem) {
        if (confirm("确定要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='5' style='text-align: center;'>暂无数据</td></tr>");
            }

            $("#PID").val(0);
        }
    }

    //获取优惠数据到礼包
    var getPromotionData = function () {
        var checkedData = $("#Promotionlist tbody tr td input[type='radio'][name='radioItem']:checked");
        
        if (checkedData.length < 1) {
            //alert("请勾选要操作的数据");
            $("#divMsg").html("请勾选要操作的数据");
            $('#divConfirm').modal('show');

        } else {

            //获取优惠数据
            var pId = $(checkedData).attr("data-ID");
            var pName = $(checkedData).attr("data-Name");
            var pStartTime = $(checkedData).attr("data-StartTime");
            var pEndTime = $(checkedData).attr("data-EndTime");
            var pStatus = $(checkedData).attr("data-Status");
            var pStatusValue = $(checkedData).attr("data-StatusValue");
            var pMemberLimit = $(checkedData).attr("data-MemberLimit");
            pMemberLimit = $.parseJSON(pMemberLimit);
            //重新赋值关联优惠ID
            $("#PID").val(pId);
            //拼接tr html
            var trHtml = "<tr>";
            trHtml += "<td><input data-name='ID' type='hidden' value='" + pId + "' /><span>" + pName + "</span></td>";
            trHtml += "<td><span>" + pStartTime + "</span><br/><span>" + pEndTime + "</span></td>";
            
            if (pStatus == 0) {
                trHtml += "<td><span class='label label-sm label-warning'>" + pStatusValue + "</span></td>";
            } else if (pStatus > 0) {
                trHtml += "<td><span class='label label-sm label-success'>" + pStatusValue + "</span></td>";
            } else {
                trHtml += "<td><span class='label label-sm label-danger'>" + pStatusValue + "</span></td>";
            }

            if (pMemberLimit != null && pMemberLimit != "" && pMemberLimit.IsGetLimit) {
                 if (pMemberLimit.LimitType == 1) {
                     trHtml += "<td>" + pMemberLimit.MallCardTypeName.substring(0, pMemberLimit.MallCardTypeName.length-1) + "</td>";
                }
            } else {
                trHtml += "<td>--</td>";
            }

            trHtml += "<td><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";
            $("#tblContent tbody tr").remove();
            $("#tblContent tbody").append(trHtml);
        }
    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {

                StartDate: {
                    required: true,
                    compareTimeS: true
                    //compareCurrentTimeS: true
                },
                EndDate: {
                    required: true,
                    compareTimeE: true
                    //compareCurrentTimeE: true
                },
                GetDays: {
                    digits: true,
                    min: 1,
                }
            },

            messages: {

                StartDate: {
                    required: "请选择开始时间",
                },
                EndDate: {
                    required: "请选择结束时间",
                },
                GetDays: {
                    digits: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                }

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group

            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            //出错信息显示区域
            //errorPlacement: function (error, element) {
            //    error.insertAfter(element.closest('.input-inline'));
            //},

            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        //拓展验证方法
        jQuery.validator.addMethod("compareTimeS", function (value, element, params) {
            var startTime = value + " " + $("#StartDate_HH").val();
            var endTime = $("#EndDate").val() + " " + $("#EndDate_HH").val();
            endTime = $.trim(endTime);
            if (endTime != "" && endTime != null) {
                return App.compareDateTime(endTime, startTime);
            } else {
                return true;
            }
        }, "开始日期不能大于结束日期");

        jQuery.validator.addMethod("compareTimeE", function (value, element, params) {
            var startTime = $("#StartDate").val() + " " + $("#StartDate_HH").val();
            startTime = $.trim(startTime);
            var endTime = value + " " + $("#EndDate_HH").val();
            if (startTime != "" && startTime != null) {
                return App.compareDateTime(endTime, startTime);
            } else {
                return true;
            }
        }, "结束日期不能小于开始日期");

        //jQuery.validator.addMethod("compareCurrentTimeS", function (value, element, params) {
        //    var startTime = value + " " + $("#StartDate_HH").val();
        //    if ($.trim(startTime) == "" || startTime == undefined || startTime == null) {
        //        return true;
        //    }
        //    var startDate = new Date(startTime);
        //    var currentDate = new Date();
        //    if (startDate >= currentDate) {
        //        return true;
        //    } else {
        //        return false;
        //    }
        //}, "开始时间必须晚于等于当前时间");
        //jQuery.validator.addMethod("compareCurrentTimeE", function (value, element, params) {
        //    var endTime = value + " " + $("#EndDate_HH").val();
        //    if ($.trim(endTime) == "" || endTime == undefined || endTime == null) {
        //        return true;
        //    }
        //    var endDate = new Date(endTime);
        //    var currentDate = new Date();
        //    if (endDate > currentDate) {
        //        return true;
        //    } else {
        //        return false;
        //    }
        //}, "结束时间必须晚于当前时间");

        ///*验证正整数或两位正小数*/
        //jQuery.validator.addMethod("mydecimal2", function (value, element, param) {
        //    var reg = /^[1-9]\d*(|.\d{1,2})$|^0\.[1-9]\d$|^0\.0[1-9]$/;
        //    return this.optional(element) || reg.test(value);
        //}, $.validator.format("请输入正整数或两位正小数"));

        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $("#StartDate").change(function () {
            if ($(this).valid()) {
                $("#EndDate").valid();
            }
        })

        $("#StartDate_HH").change(function () {
            if ($("#StartDate").valid()) { 
                $("#EndDate").valid();
            }
        });

        $("#StartDate_HH").blur(function () {
            if ($("#StartDate").valid()) {
                $("#EndDate").valid();
            }
        });

        $("#EndDate").change(function () {
            if($(this).valid()){
                $("#StartDate").valid();
            }
        })

        $("#EndDate_HH").change(function () {
            if ($("#StartDate").valid()) {
                $("#EndDate").valid();
            }
        });

        $("#EndDate_HH").blur(function () {
            if ($("#StartDate").valid()) {
                $("#EndDate").valid();
            }
        });

        $("#btnPost").click(function () {
            getPromotionData();
        });

        $("#btnSearch").click(function () {
            searchData();
        });

        $("#btnSelect").click(function () {
            $("#promotiomModal").modal('show');
            searchData();
        });

        $('#btnSave').click(function () {
            postData();
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        //$(".make-switch").bootstrapSwitch();

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().parent().find("input").val("");
        });

    }



    return {
        //main function to initiate the module
        init: function () {

            handleBasicInfo();
        },
        delContent: delContent,
        searchData: searchData
    };
}();