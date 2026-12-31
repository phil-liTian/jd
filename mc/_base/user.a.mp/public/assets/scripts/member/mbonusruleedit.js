var MBonusRuleEdit = function () {

    var form = $('#formInfo');
    var formcard = $("#formCard");

    //保存
    var saveInfo = function () {
        if ($("#table_2").find(".checked").find(".checkboxes").length == 0) {
            alert("请选择会员卡");
            return false;
        }
        if ($("#table_3").length>0 && $("#table_3").is(":hidden") == false && $("#table_3").find(".checked").find(".checkboxes").length == 0) {
            alert("请选择业态");
            return false;
        }
        if ($("#divShop").length>0 && $("#divShop").is(":hidden") == false && ShopIDList == "") {
            alert("请选择商户");
            return false;
        }

        ValMulit();
        if (form.validate().form() && formcard.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);
            
            var formJson = form.serializeObject();
            var btime = formJson.EffectiveTime + " " + formJson.EffectiveTime_HH;
            delete formJson.EffectiveTime_HH;
            formJson.EffectiveTime = btime;

            attachRuleItem(formJson);
            attachCardList(formJson);
            attachCategoryList(formJson);
            attachShopList(formJson);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: mpGlobalUtils.createRequestPath("/Member/SaveMBonusRule?mallID=" + $("#mallID").val()),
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

    //规则明细
    var attachRuleItem = function (formJson) {
        var trs = $('#tableRuleItems tr');
            
        var RuleItemList = {};
        if (formJson.IsSimpleRuleMode == "True") {//简易模式
            var sRuleItemSTR = '[{"BeginTotalAmount":0,"EndTotalAmount":99999999,"Unit":' + $("#SUnit").val() + ',"Bonus":' + $("#SBonus").val() + '}]';
            RuleItemList = eval(sRuleItemSTR);
            $(formJson).attr('RuleItemList', RuleItemList);
        }
        else if (trs.length > 0) {//高级模式
            var BeginTotalAmount = 0;
            var EndTotalAmount;
            var Unit;
            var Bonus;
            var RuleItemListSTR = '[';
            $.each(trs, function (i, value) {
                if (i == 0) {
                    return true;
                }
                EndTotalAmount = $(value).find("[xid='EndTotalAmount']").val();
                Unit = $(value).find("[xid='Unit']").val();
                Bonus = $(value).find("[xid='Bonus']").val();

                if (trs.length == 2) {//只有一行时，只有大于
                    if (EndTotalAmount != "") {
                        BeginTotalAmount = EndTotalAmount;
                        RuleItemListSTR += '{"BeginTotalAmount":' + BeginTotalAmount + ',"EndTotalAmount":99999999,"Unit":' + Unit + ',"Bonus":' + Bonus + '},';
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips("保存失败，存在未填写金额的行，请重试!");
                    }
                }
                else {

                    if (EndTotalAmount != "") {
                        RuleItemListSTR += '{"BeginTotalAmount":' + BeginTotalAmount + ',"EndTotalAmount":' + EndTotalAmount + ',"Unit":' + Unit + ',"Bonus":' + Bonus + '},';
                        BeginTotalAmount = EndTotalAmount;
                    }
                    else if (i == trs.length - 1) {//最后一行
                        RuleItemListSTR += '{"BeginTotalAmount":' + BeginTotalAmount + ',"EndTotalAmount":99999999,"Unit":' + Unit + ',"Bonus":' + Bonus + '},';
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips("保存失败，存在未填写金额的行，请重试!");
                        return;
                    }
                }
            });
            RuleItemListSTR = RuleItemListSTR.substring(0, RuleItemListSTR.length - 1) + ']';
            RuleItemList = eval(RuleItemListSTR);
            $(formJson).attr('RuleItemList', RuleItemList);
        }
    }

    //会员卡
    var attachCardList = function (formJson) {
        var data = [];
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            var id = $(value).val();
            var m = $(value).parents("tr").children("td:eq(2)").find("input").val();
            data.push({ MemberCardConfigID: id, Multiple: m });

        });

        $(formJson).attr('MemberCardMBonusRuleList', data);
    }
    function ValMulit() {
        $.each($("#table_2").find(".checkboxes"), function (i, value) {
            var obj = $(value).parents("tr").children("td:eq(2)").find("input");
            obj.rules("remove");
        });
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            var obj = $(value).parents("tr").children("td:eq(2)").find("input");

            obj.rules("add", { required: true, min: 1, max: 1000, number: true, mydecimal2: true, messages: { required: "请填写积分倍率", min: "请输入不小于1的数", max: "倍率不能大于1000", number: "请输入不小于1的数", mydecimal2: "请输入正整数或两位小数" } });

        });
    }

    var getSelCardString = function()
    {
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
        if ($("#table_3").length>0 && $("#table_3").is(":hidden") == false) {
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

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                RuleLevel: {
                    required: true,
                },
                EffectiveTime_HH: {
                    required: true,
                },
                ComputingMode: {
                    required: true,
                },
                RuleName: {
                    required:true
                }
            },

            messages: {
                RuleLevel: {
                    required: "请选择规则层级",
                },
                EffectiveTime_HH: {
                    required: "请选择生效日期",
                },
                ComputingMode: {
                    required: "请选择计算方式",
                },
                RuleName: {
                    required: "请填写规则名称"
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

        $('#btnSave').click(function () {
            saveInfo();
        });

        $("#btnReset").click(function () {
            //$("#formInfo")[0].reset();
            window.location.reload();
        })

        //首次验证
        var isSimpleMode = false;
        if ($("#IsSimpleRuleMode").val() == "True") {
            isSimpleMode = true;
        }
        setRuleByMode(isSimpleMode);

        ////会员卡事件
        //var table_2checks = $("#table_2").find('input[type="checkbox"]');
        //jQuery(table_2checks).each(function () {
        //    $(this).change(function () {
        //        //alert($(this).is(":checked"));
        //        loadCategoryList();
        //        LoadShop(true,ShopList);
        //    });
        //});

    }

    var handleCardInfo = function () {
        var error = $('.alert-danger', formcard);
        var success = $('.alert-success', formcard);

        formcard.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
            },

            messages: {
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
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });


    }

    function addRules_EndTotalAmount(obj) {
        if ($(obj).parents("tr").attr("id") == 'lastTR' && $("#EndTotalAmount").is(":hidden") == true) {//最后一行且控件隐藏时不处理
            return;
        }
        obj.rules("remove");
        obj.rules("add", { required: true, number: true, digits: true, min: 1, messages: { required: "请填写单笔消费金额", number: "请填写数值", digits: "请输入正整数", min: "请输入正整数" } });
    }
    function addRules_Unit(obj) {
        obj.rules("remove");
        obj.rules("add", { required: true, number: true, digits: true, min: 1, messages: { required: "请填写消费金额", number: "请填写数值", digits: "请输入正整数", min: "请输入正整数" } });
    }
    function addRules_Bonus(obj) {
        obj.rules("remove");
        obj.rules("add", { required: true, number: true, digits: true, messages: { required: "请填写积分", number: "请填写数值", digits: "请输入正整数" } });
    }

    /*验证正整数或两位正小数*/
    jQuery.validator.addMethod("mydecimal2", function (value, element, param) {
        var reg = /^[1-9]\d*(|.\d{1,2})$|^0\.[1-9]\d$|^0\.0[1-9]$/;
        return this.optional(element) || reg.test(value);
    }, $.validator.format("请输入正整数或两位正小数"));


    //增加项
    var addRuleItem = function () {

        var lastval = "0";
        if ($("#tableRuleItems tr").length >= 3) {//至少两数据行(表头也是一行)
            var rowno = $("#tableRuleItems tr").length-2;
            lastval = $($("#tableRuleItems tr")[rowno]).find("[xid=EndTotalAmount]").val();
            if (lastval == "") {
                alert("请先填写上一行的金额");
                return;
            }
        }

        //在最后一行前面增加新行
        var newRowID = $("#tableRuleItems tr").length - 1;
        var newID_EndTotalAmount = "EndTotalAmount_" + newRowID;
        var newID_Unit = "Unit_" + newRowID;
        var newID_Bonus = "Bonus_" + newRowID;
        var newTRHTML = '<tr id="'+newRowID+'"><td class="tac"><label class="control-label" id="BeginTotalAmount">' + lastval + '</label> ~ '
            + '<input id="'+newID_EndTotalAmount+'" name="'+newID_EndTotalAmount+'" xid="EndTotalAmount" type="text" onChange="onChange_EndTotalAmount(this)" placeholder="" class="form-control input-inline input-small" maxlength="30" value=""></td>'
            + '<td class="tac"><input id="' + newID_Unit + '" name="' + newID_Unit + '" xid="Unit" type="text" placeholder="" class="form-control" maxlength="30" value=""></td>'
            + '<td class="tac"><input id="' + newID_Bonus + '" name="' + newID_Bonus + '" xid="Bonus" type="text" placeholder="" class="form-control" maxlength="30" value=""></td>'
            + '<td><a href="#" class="btn btn-xs btn-danger" onclick="delItem(this)"><i class="fa fa-minus"></i> 删除</a></td></tr>';
        $("#lastTR").before(newTRHTML);

        $("#lastTR #BeginTotalAmount").text("");
        $("#lastTR #EndTotalAmount").val("");
        $("#lastTR #EndTotalAmount").hide();
        $("#lastTR #EndTotalAmount").rules("remove");

        //增加验证
        var newTR = $("#tableRuleItems").find("#" + newRowID);
        addRules_EndTotalAmount(newTR.find("[xid=EndTotalAmount]"));
        addRules_Unit(newTR.find("[xid=Unit]"));
        addRules_Bonus(newTR.find("[xid=Bonus]"));
    }

    //删除项
    function delItem(obj) {
        if (confirm("确认要删除该条数据？")) {

            //只剩下最后一数据行时
            if ($("#tableRuleItems tr").length == 3) {
                $("#lastTR").find("#EndTotalAmount").show();
                addRules_EndTotalAmount($("#lastTR").find("#EndTotalAmount"));
                $(obj).parents("tr").next("tr").find("#BeginTotalAmount").text("");
            }
            else
            {
                //取上一行值右区间更新到下一行左区间
                var prevVal = "0";
                var prev = $(obj).parents("tr").prev("tr").find("[xid=EndTotalAmount]");
                if (prev.length)
                {
                    prevVal = prev.val();
                }
                $(obj).parents("tr").next("tr").find("#BeginTotalAmount").text(prevVal);
            }

            $(obj).parents("tr").remove();
        }
    }

    //单笔消费金额变更
    var onChange_EndTotalAmount = function (obj) {
        //验证输入是否合法

        //验证金额是否大于上一行且小于下一行（下一行是最后一行时则不需判断小于下一行）；只有一行时不需要验证此项
        var cur = $(obj).parents("tr").find("[xid=EndTotalAmount]");
        if ($(cur).valid() == false) {
            return fal;
        }
        var curVal = parseInt(cur.val());
        if ($("#tableRuleItems tr").length > 3) {
            var prev = $(obj).parents("tr").prev("tr").find("[xid=EndTotalAmount]");
            var next = $(obj).parents("tr").next("tr").find("[xid=EndTotalAmount]");

            var prevVal = 0;
            var nextVal = parseInt(next.val());
            if (prev.length) {
                prevVal = parseInt(prev.val());
            }

            if (curVal <= prevVal) {
                alert("单笔消费金额需要大于上一行，且小于下一行！");
                cur.val("");
                return;
            }

            //下一行不是最后一行时
            if (next.parents("tr").attr("id")!="lastTR" && curVal >= nextVal) {
                alert("单笔消费金额需要大于上一行，且小于下一行！");
                cur.val("");
                return;
            }
        }


        //更新下一行左区间金额
        if ($(obj).parents("tr").next("tr").find("#BeginTotalAmount").length) {
            $(obj).parents("tr").next("tr").find("#BeginTotalAmount").text(curVal);
        }

    }

    //模式切换
    var exchangeMode = function () {

        var btn  = "#RuleItems .exchangebtn";
        var con = "#RuleItems .mode_easy,#RuleItems .mode_high";

        $(btn).each(function () {
            $(this).click(function (){
                $(con).toggle();

                if ($("#IsSimpleRuleMode").val() == "True") {//简易切换到高级
                    $("#IsSimpleRuleMode").val("False");
                    setRuleByMode(false);//切换验证规则
                }
                else {//高级切换到简易
                    $("#IsSimpleRuleMode").val("True");
                    setRuleByMode(true);//切换验证规则
                }
            })
        });
    }

    //根据是否简易模式，切换验证规则
    var setRuleByMode = function (isSimpleMode) {
        if (isSimpleMode) {
            //1）简易模式：去掉each高级rule，增加本身rule；
            $.each($('#tableRuleItems tr'), function (i, value) {
                if (i == 0) {
                    return true;
                }
                $($(value).find("[xid='EndTotalAmount']")).rules("remove");
                $($(value).find("[xid='Unit']")).rules("remove");
                $($(value).find("[xid='Bonus']")).rules("remove");
            });

            addRules_Unit($("#SUnit"));
            addRules_Bonus($("#SBonus"));
        }
        else {
            //2）高级模式：去掉简单rule，each增加本身rule；
            $("#SUnit").rules("remove");
            $("#SBonus").rules("remove");

            $.each($('#tableRuleItems tr'), function (i, value) {
                if (i == 0) {
                    return true;
                }
                addRules_EndTotalAmount($(value).find("[xid='EndTotalAmount']"));
                addRules_Unit($(value).find("[xid='Unit']"));
                addRules_Bonus($(value).find("[xid='Bonus']"));
            });
        }
    }
    //变更规则层级
    $("#RuleLevel").change(function () {
        var val = $("#RuleLevel").val();
        //刷新会员卡
        loadCardList();

        if (val == "1")
        {//项目层
            $("#divCategory").hide();
            $("#divShop").hide();

        }
        else if(val == "2")
        {//业态层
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
            url: mpGlobalUtils.createRequestPath("/Member/MBonusRuleCardList"),
            success: function (res) {
                if (res != null && res != "") {
                    $("#formCard").html(res);
                    memberTable();
                    ValMulit();
                    //连动业态/商户
                    loadCategoryList();
                    LoadShop(true, ShopList, isFirst);

                    //checkbox样式
                    //if (isFirst == true && $("#ID").val() > 0) {
                    //}

                    //会员卡事件
                    var table_2checks = $("#table_2").find('input[type="checkbox"]');
                    jQuery(table_2checks).each(function () {
                        $(this).change(function () {
                            //alert($(this).is(":checked"));
                            //判断是否全选
                            var tablechecks = $("#table_2 tbody").find('input[type="checkbox"]');
                            var all_checked = allchecked(tablechecks);
                            if (all_checked) {
                                $("#table_2 .group-checkable").attr("checked", true);
                                var clear = setTimeout(function () {
                                    $("#table_2 .group-checkable").parent().addClass('checked');
                                    clearTimeout(clear);
                                }, 100);
                            } else {
                                $("#table_2 .group-checkable").attr("checked", false);
                                var clear = setTimeout(function () {
                                    $("#table_2 .group-checkable").parent().removeClass('checked');
                                    clearTimeout(clear);
                                }, 100);
                            }

                            loadCategoryList();
                            LoadShop(true, ShopList);
                        });
                    });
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
                url: mpGlobalUtils.createRequestPath("/Member/MBonusRuleCategoryList"),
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
                url: mpGlobalUtils.createRequestPath("/Member/MBonusRuleShopList/"),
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
                                $.each(t,function (i,value) {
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

    $(".form_datetime").datepicker({
        autoclose: true,
        format: 'yyyy-mm-dd',
        pickerPosition: 'bottom-left',
        todayBtn: true,
        //minuteStep: 1,
        language: 'cn'
    });
    Inputmask("hh:mm:ss").mask($("#EffectiveTime_HH"));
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
            exchangeMode();
            //memberTable();

            loadCardList(true);
            handleCardInfo();
            window.addRuleItem = addRuleItem;
            window.delItem = delItem;
            window.onChange_EndTotalAmount = onChange_EndTotalAmount;
        }
    };

}();
