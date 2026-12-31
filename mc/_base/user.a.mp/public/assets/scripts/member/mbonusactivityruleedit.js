var MBonusActivityRuleEdit = function () {

    var form = $('#formInfo');

    //保存
    var saveInfo = function () {
        if ($("#table_2").find(".checked").find(".checkboxes").length == 0) {
            alert("请选择会员卡");
            return false;
        }
        if ($("#table_3").length > 0 && $("#table_3").is(":hidden") == false && $("#table_3").find(".checked").find(".checkboxes").length == 0) {
            alert("请选择业态");
            return false;
        }
        if ($("#divShop").length > 0 && $("#divShop").is(":hidden") == false && ShopIDList == "") {
            alert("请选择商户");
            return false;
        }


        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formJson = form.serializeObject();

            attachCardList(formJson);
            attachCategoryList(formJson);
            attachShopList(formJson);
            memberProperty(formJson);
            if (formJson.Weight=="") {
                formJson.Weight = 0;
            }

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: mpGlobalUtils.createRequestPath("/Member/SaveMBonusActivityRule?mallID=" + $("#mallID").val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    window.location.reload();
                                });
                            })
                        }
                        else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }


    //会员卡
    var attachCardList = function (formJson) {
        var str = "";
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            str += $(value).val() + ",";
        });
        str = str.substring(0, str.length - 1);
        $(formJson).attr('MemberCardConfigIDList', str.split(','));
    }

    var getSelCardString = function () {
        var str = "";
        $.each($("#table_2").find(".checkboxes"), function (i, value) {
            if ($(value).is(":checked")) {
                str += $(value).val() + ",";
            }
        });
        if (str.length > 0) {
            str = str.substring(0, str.length - 1);
            return str.split(',');
        }
        else {
            return [];
        }
    }

    //业态
    var attachCategoryList = function (formJson) {
        if ($("#table_3").length > 0 && $("#table_3").is(":hidden") == false) {
            var str = "";
            $.each($("#table_3").find(".checked").find(".checkboxes"), function (i, value) {
                str += $(value).val() + ",";
            });
            str = str.substring(0, str.length - 1);

            $(formJson).attr('MallCategoryIDList', str.split(','));
        }
    }

    var attachShopList = function (formJson) {
        if ($("#divShop").is(":hidden") == false) {
            var str = "";
            if (ShopIDList.lastIndexOf(',') > -1) {
                str = ShopIDList.substring(0, ShopIDList.length - 1);
            }
            if (str.length > 0) {
                $(formJson).attr('ShopIDList', str.split(','));
                //formData.ShopIDList = ShopIDList.split(',');
            }
            else {
                $(formJson).attr('ShopIDList', []);
                //formData.ShopIDList = [];
            }
        }
    }

    //会员属性
    var memberProperty = function (formJson) {
        var v = $("span[class=checked] input[name=ISBirthDay]").val();
        $(formJson).attr('ISBirthDay', v);
        if (v == "true") {
            //$("#div_birthday span").addClass("checked");
            var type = $("span[class=checked] input[name=BirthDayType]").val();
            $(formJson).attr('BirthDayType', type);
        }
    }
    $("#ISBirthDay").click(function () {
        var v = $("span[class=checked] input[name=ISBirthDay]").val();
        if (v == "true") {
            $("#div_birthday").removeClass("display-hide");
            var type = $("span[class=checked] input[name=BirthDayType]").val();
            if (type==undefined) {
                $("input[name=BirthDayType]:eq(0)").parent().addClass("checked");
            }

        } else {
            $("#div_birthday").addClass("display-hide");
        }
    })

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                RuleName:{
                    required: true,
                },
                RuleLevel: {
                    required: true,
                },
                StartTime: {
                    required: true,
                    compareTimeB: true
                },
                EndTime: {
                    required: true,
                    compareTimeE: true
                },
                Multiple: {
                    required: true,
                    digits: true,
                    min:1,
                    max:1000
                },
                Weight: {
                    digits: true,

                }
            },

            messages: {
                RuleName: {
                    required: "请填写规则名称",
                },
                RuleLevel: {
                    required: "请选择规则层级",
                },
                StartTime: {
                    required: "请选择开始时间",
                },
                EndTime: {
                    required: "请选择结束时间",
                },
                Multiple: {
                    required: "请输入积分倍率",
                    digits: "请输入不小于0的整数",
                    min: "请输入不小于0的整数",
                    max: "倍率不能大于1000"
                },
                Weight: {
                    digits: "请输入不小于0的整数",

                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            //unhighlight: function (element) { // revert the change done by hightlight
            //    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            //},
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
        jQuery.validator.addMethod("compareTimeB", function (value, element, params) {
            var endTime = $("#EndTime").val();
            return App.compareDateTime(endTime, value);
        }, "开始日期不能大于结束日期");
        jQuery.validator.addMethod("compareTimeE", function (value, element, params) {
            var startTime = $("#StartTime").val();
            return !App.compareDateTime(startTime, value);
        }, "结束日期不能小于开始日期");
        /*验证正整数或两位正小数*/
        jQuery.validator.addMethod("mydecimal2", function (value, element, param) {
            var reg = /^[1-9]\d*(|.\d{1,2})$|^0\.[1-9]\d$|^0\.0[1-9]$/;
            return this.optional(element) || reg.test(value);
        }, $.validator.format("请输入正整数或两位正小数"));



        $("#StartTime").change(function () {
            $("#StartTime").valid();
            $("#EndTime").valid();
        })
        $("#EndTime").change(function () {
            $("#StartTime").valid();
            $("#EndTime").valid();
        })


        $('#btnSave').click(function () {
            saveInfo();
        });
        $("#btnReset").click(function () {
            //$("#formInfo")[0].reset();
            window.location.reload();
        });

        $("input[name='EnjoyAlone']").click(function () {
            if($(this).val()=="true")
            {
                $("#divWeight").show();
            } else {
                $("#Weight").val(0);
                $("#divWeight").hide();
            }
        });

    }


    //变更规则层级
    $("#RuleLevel").change(function () {
        var val = $("#RuleLevel").val();
        //刷新会员卡
        loadCardList();

        if (val == "1") {//项目层
            $("#divCategory").hide();
            $("#divShop").hide();

        }
        else if (val == "2") {//业态层
            //根据会员卡类型刷新业态
            loadCategoryList();
        }
        else if (val == "3") {//商户层
            //根据会员卡类型刷新商户
            LoadShop(true, '');
        }
        else {
            $("#divCategory").hide();
            $("#divShop").hide();
        }
    });

    //动态加载会员卡
    var loadCardList = function (isFirst) {
        var PostData = {};
        PostData.id = $("#ID").val();
        PostData.mallID = Tools.GetParam("mallID");
        PostData.ruleLevel = $("#RuleLevel").val();
        $.ajax({
            type: "POST",
            data: PostData,
            url: mpGlobalUtils.createRequestPath("/Member/MBonusActivityRuleCardList"),
            success: function (res) {
                if (res != null && res != "") {
                    $("#divMember").html(res);
                    memberTable();

                    //连动业态/商户
                    loadCategoryList();
                    LoadShop(true, ShopList, isFirst);

                    //checkbox样式
                    //if (isFirst == true && $("#ID").val() > 0) {
                    //}

                    //会员卡事件
                    var table_2checks = $("#table_2").find('input[type="checkbox"]');
                    
                    //jQuery(table_2checks).each(function () {
                        table_2checks.change(function () {
                            //alert($(this).is(":checked"));
                            //判断是否全选
                            var tablechecks = $("#table_2 tbody").find('input[type="checkbox"]');
                            var all_checked = allchecked(tablechecks);
                            if (all_checked) {
                                console.log(1111);
                                $("#table_2 .group-checkable").attr("checked", true);
                                var clear = setTimeout(function () {
                                    $("#table_2 .group-checkable").parent().addClass('checked');
                                    clearTimeout(clear);
                                },100);
                            } else {
                                console.log(2222);
                                $("#table_2 .group-checkable").attr("checked", false);
                                var clear = setTimeout(function () {
                                    $("#table_2 .group-checkable").parent().removeClass('checked');
                                    clearTimeout(clear);
                                },100);
                                
                            }
                            loadCategoryList();
                            LoadShop(true, ShopList);
                        });
                    //});
                }
            },
            error: function (res) {
            }
        });

    }
    //判断是否全部选中
    var allchecked = function (o) {
        var all_checked = true;
        if (o.length == 0) {
            if (!$("#table_2 thead").find('input[type="checkbox"]').prop('checked')) {
                all_checked = false;
                return false;
            }
        }
        o.each(function () {
            //判断是否全选
            if (this.checked == false) {
                all_checked = false;
                return false;
            }
        });
        return all_checked;
    }

    //动态加载业态
    var loadCategoryList = function () {
        if ($("#RuleLevel").val() == 2) {
            $("#divCategory").show();
            $("#divShop").hide();

            var PostData = {};
            PostData.id = $("#ID").val();
            PostData.mallID = Tools.GetParam("mallID");
            PostData.selCardIDs = getSelCardString();
            $.ajax({
                type: "POST",
                data: PostData,
                url: mpGlobalUtils.createRequestPath("/Member/MBonusActivityRuleCategoryList"),
                success: function (res) {
                    if (res != null && res != "") {
                        $("#table_3_parent").html(res);
                        categoryTable();
                    }
                },
                error: function (res) {
                }
            });

        }
    }

    //已选择商户ID集合
    var ShopIDList = "";
    //商户集合
    var ShopList = {};
    //加载商户数据
    var LoadShop = function (isAsync, JoinShopList, isFirst) {
        if ($("#RuleLevel").val() != 3) {
            return false;
        }
        $("#divCategory").hide();
        $("#divShop").show();

        //判断是否已经加载过商户数据
        //if (jQuery.isEmptyObject(ShopList)) {
        var PostData = {};
        PostData.id = $("#ID").val();
        PostData.mallID = Tools.GetParam("mallID");
        PostData.selCardIDs = getSelCardString();
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,//同步
            url: mpGlobalUtils.createRequestPath("/Member/MBonusActivityRuleShopList/"),
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    //是否选中
                    var isCheck = false;
                    ShopList = res;
                    if (isFirst == true) {
                        ShopIDList = res.data3;
                    }
                    JoinShopList = eval('[' + ShopIDList + ']');
                    ShopIDList = "";
                    //循环组装数据
                    $(ShopList.data2).each(function (index, item) {
                        html += "<optgroup label='" + item.ID + "' text='" + item.Name + "'>";
                        $(ShopList.data).each(function (index2, item2) {
                            if (item2.MCT.ID == item.ID) {
                                //判断是否为修改时的初始化
                                if (jQuery.isEmptyObject(JoinShopList)) {
                                    html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                                } else {
                                    //判断当前商户是否为已经选择过的

                                    $(JoinShopList).each(function (index3, item3ID) {
                                        if (item3ID == item2.ID) {
                                            isCheck = true;
                                            ShopIDList += item3ID + ",";
                                        }
                                    });
                                    //$(JoinShopList).each(function (index3, item3) {
                                    //    if (item3.ID == item2.ID) {
                                    //        isCheck = true;
                                    //        ShopIDList += item3.ID + ",";
                                    //    }
                                    //});
                                    //判断当前商户是否需要设置为选中状态
                                    if (isCheck) {
                                        html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                        isCheck = false;
                                    } else {
                                        html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                                    }
                                }
                            }
                        });
                        html += "</optgroup>";
                    });
                    $("#dll_Shop").html(html);
                    //初始化商户选择控件
                    //$('#dll_Shop').empty();
                    $('#dll_Shop').multiSelect({
                        selectableOptgroup: true,
                        selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        afterInit: function (ms) {
                            var that = this,
                                $selectableSearch = that.$selectableUl.prev(),
                                $selectionSearch = that.$selectionUl.prev(),
                                selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                                selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                            that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                            .on('keydown', function (e) {
                                if (e.which === 40) {
                                    that.$selectableUl.focus();
                                    return false;
                                }
                            });

                            that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                            .on('keydown', function (e) {
                                if (e.which == 40) {
                                    that.$selectionUl.focus();
                                    return false;
                                }
                            });
                        },
                        afterSelect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，存入集合
                            ShopIDList += t + ",";
                            //ShopVerification();
                        },
                        afterDeselect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，移出集合
                            //ShopIDList = ShopIDList.replace(t + ",", "");原方法在批量移除时，如果次序不一致就会无法替换
                            $.each(t, function (i, value) {
                                ShopIDList = ShopIDList.replace(value + ",", "");
                            })
                            //ShopVerification();
                        }
                    });
                    //$('#dll_Shop').val(eval('['+ShopIDList+']'));
                    $('#dll_Shop').multiSelect("refresh");
                    //$('#dll_Shop').multiSelect("select");
                } else {
                    alert("获取商户数据失败");
                }
            },
            error: function (res) {
                alert("网络异常，获取商户数据失败");
            }
        });
        //}

    };

    $(".form_datetime").datetimepicker({
        autoclose: true,
        format: 'yyyy-mm-dd hh:ii',
        pickerPosition: 'bottom-left',
        todayBtn: true,
        //minuteStep: 1,
        language: 'cn'
    });

    $(".date-reset").click(function () {
        setTimeout(function () {
            $(".datepicker-dropdown").css("display", "none");
        }, 1);
        $(this).parent().parent().find("input").val("");
    });


    //会员table
    var memberTable = function () {
        var table = $('#table_2');
        table.find('.group-checkable').change(function () {
            var set = jQuery(this).attr("data-set");
            var checked = jQuery(this).is(":checked");
            jQuery(set).each(function () {
                if (checked) {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                } else {
                    $(this).attr("checked", false);
                    $(this).parent().removeClass('checked');
                }
            });
            jQuery.uniform.update(set);
        });
        table.find('.checker').click(function () {
            var span = $(this).find('span');
            if (span.hasClass('checked')) {
                span.removeClass('checked');
                $(this).find('.checkboxes').attr("checked", false);
            }
            else {
                $(this).find('.checkboxes').attr("checked", true);
                span.addClass('checked');
            }
        });

        handleUniform($('#table_2'));
    }

    //业态table
    var categoryTable = function () {
        var table = $('#table_3');
        table.find('.group-checkable').change(function () {
            var set = jQuery(this).attr("data-set");
            var checked = jQuery(this).is(":checked");
            jQuery(set).each(function () {
                if (checked) {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                } else {
                    $(this).attr("checked", false);
                    $(this).parent().removeClass('checked');
                }
            });
            jQuery.uniform.update(set);
        });
        table.find('.checker').click(function () {
            var span = $(this).find('span');
            if (span.hasClass('checked')) {
                span.removeClass('checked');
                $(this).find('.checkboxes').attr("checked", false);
            }
            else {
                $(this).find('.checkboxes').attr("checked", true);
                span.addClass('checked');
            }
        });

        handleUniform($('#table_3'));
    }

    // Handles custom checkboxes & radios using jQuery Uniform plugin
    var handleUniform = function (test) {
        if (!jQuery().uniform) {
            return;
        }
        test = $(test.find("input[type=checkbox]:not(.toggle), input[type=radio]:not(.toggle, .star)"));
        if (test.size() > 0) {
            test.each(function () {
                if ($(this).is(":checked") && $(this).parent().hasClass("checked") == false) {
                    $(this).parent().addClass('checked');
                    //$(this).show();
                    //$(this).uniform();
                }
            });
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();

            loadCardList(true);
        }
    };

}();
