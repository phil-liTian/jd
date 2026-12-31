var Edit = function () {
    pageContent = $("#formMedal")
    var VoucherCouponObj = null;

    var periods = [];

    var Initial = function () {
        var form = pageContent
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MarketingSchedule: {
                    required: true,
                    minlength: 1
                },
                Period: {
                    required: true,
                    minlength: 1
                },
                MarketingProduct: {
                    required: true,
                    minlength: 1
                },
                //CouponName: {
                //    required: true,
                //    minlength: 1
                //},
                GroupOnName: {
                    CustomGroupOnNameCheck:true
                }

            },
            messages: {
                MarketingSchedule: {
                    required: "请选择档期方案"
                },
                Period: {
                    required: "请选择爆发期"
                },
                MarketingProduct: {
                    required: "请选择商户活动"
                },
                //CouponName: {
                //    required: "请关联券"
                //}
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

        jQuery.validator.addMethod("CustomGroupOnNameCheck", function (value, element) {
            return $("#IsGroupOn").is(':checked') || !value;
        }, "请选择团购活动");


        $(document).delegate("a[name='CouponTd']", "click", function (item) {
            if (confirm("是否确定删除该券?")) {
                $(this).closest("tr").remove();
                VoucherCouponObj = null;
            }
        });

        $('#btnSave').click(function () {
            if (form.validate().form()) {
                var param = form.serializeObject()
                console.log(param)
                if (!param.MarketingSchedule) {
                    App.showTips('请选择档期方案!');
                    return
                }
                if (!param.Period) {
                    App.showTips('请选择爆发期!');
                    return
                }
                if (!param.MarketingProduct) {
                    App.showTips('请选择商户活动!');
                    return
                }
                if ($("#IsGroupOn").is(':checked') && !param.GroupOnName) {
                    App.showTips('请选择团购活动!');
                    return
                }

                param.IsGroupOn = $("#IsGroupOn").is(':checked')
                if (param.IsGroupOn) {
                    var GroupOn = {
                        GroupOnName: $.trim($("#GroupOnName").data("name")),
                        GroupOnID: param.GroupOnName
                    }
                    param.GroupOn = GroupOn
                }
                else {
                    param.GroupOn = {}
                }

                param.ProductID = param.MarketingProduct
                param.ProductName = $.trim($("#MarketingProduct").data("name"))
                param.SchedulingID = param.MarketingSchedule
                param.Scheduling = $.trim($("#MarketingSchedule").data("name"))
                param.PrjMainID = $("#PrjMainID").val()
                param.PeriodList = periods;
                //if (VoucherCouponObj != null) {
                //    param.Coupon = {
                //        RuleID: VoucherCouponObj.ID,
                //        RuleNo: VoucherCouponObj.RuleNo,
                //        Name: VoucherCouponObj.Name,
                //        Verification: VoucherCouponObj.Verification,
                //        //ShopNameList: VoucherCouponObj.ShopNameList,
                //        //YXQ: VoucherCouponObj.YXQ,
                //        //Type: VoucherCouponObj.Type,
                //        //TypeName: VoucherCouponObj.TypeName,
                //    }
                //}
                // 券模板逻辑变更
                debugger
                var rows = $("#tbCouponList").find("tr");
                if (rows.length == 0) {
                    App.showTips('请选择关联券!');
                    return
                }
                var RuleIDList = []
                rows = Array.from(rows)
                rows.forEach(item => {
                    RuleIDList.push($(item).data("id"))
                })
                param.RuleIDList = RuleIDList

                App.blockUI(pageContent, false);
                console.log(param);
                $.ajax({
                    type: "Post",
                    xhrFields: { withCredentials: true },
                    url: "/XCWY/SaveRelatedCoupon",
                    data: param,
                    success: function (res) {
                        if (res.resultMsg == "") {
                            App.showTips('保存成功！', 1500, function () {
                                window.location.href = "/XCWY/RelatedCouponList?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
                            });
                            App.unblockUI(pageContent);
                        } else {
                            App.showTips(res.resultMsg)
                            App.unblockUI(pageContent);
                        }
                    },
                    error: function (res) {
                        App.showTips('保存数据失败!');
                        App.unblockUI(pageContent);
                    }
                });
            }
        });

        //if ($("#MarketingProduct").data("name"))
        //    $(".select2-chosen").text($("#MarketingProduct").data("name"))
    }

    function initAutoComplete(complete) {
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
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.data };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
                complete.initSelection(element, callback)
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    };
    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {

        //初始化产品
        initAutoComplete({
            input: $("#MarketingProduct"),
            url: "/XCWY/SearchMarketingProductByKey",
            data: function (params) {
                return {
                    "Name": params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    mainPrjID: $("#PrjMainID").val(),
                    period: $("#Period").val(),
                    schedulingID: $("#MarketingSchedule").val()
                };
            },
            formatResult: function (repo) {
                if (repo.id == "") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                return repo.name;
            },
            initSelection: function (element, callback) {
                var id = $(element).val();
                var name = $(element).data("name");
                var initData = { id, name }
                callback(initData)

            }
        });
        $("#MarketingProduct").on("change", function (e) {
            var added = e.added
            if (!added) {
                added = { id: "", name: "" };
            }
            if (added.id == "") {
                $("#MarketingProduct").val("");
                $("#MarketingProduct").data("name", "");
            } else {
                $("#MarketingProduct").val(added.id);
                $("#MarketingProduct").data("name", added.name);
            }
            pageContent.validate().element($("#MarketingProduct"))
        })
        //初始化档期
        initAutoComplete({
            input: $("#MarketingSchedule"),
            url: "/XCWY/SearchMarketingScheduleByKey",
            data: function (params) {
                return {
                    "Name": params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    mainPrjID: $("#PrjMainID").val()
                };
            },
            formatResult: function (repo) {
                if (repo.id == "") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                return repo.name;
            },
            initSelection: function (element, callback) {
                var id = $(element).val();
                var name = $(element).data("name");
                var initData = { id, name }
                if (!id) {
                    $("#MarketingProduct").prop("disabled", true);
                    $("#Period").prop("disabled", true);
                }
                callback(initData)
            }
        });
        $("#MarketingSchedule").on("change", function (e) {
            var added = e.added
            if (!added) {
                added = { id: "", name: "" };
            }
            var period = ""
            periods = [];
            if (added.id == "") {
                $("#MarketingSchedule").val("");
                $("#MarketingSchedule").data("name", "");
                $("#MarketingProduct").prop("disabled", true);
                $("#Period").prop("disabled", true);
            } else {
                $("#MarketingSchedule").val(added.id);
                $("#MarketingSchedule").data("name", added.name);
                
                // 
                if (added.periodList && added.periodList.length>0) {
                    added.periodList.forEach(function (v, i) {
                        period += `<option value="${v}">${v}</option>`
                    });
                    periods = added.periodList;
                    $("#MarketingProduct").prop("disabled", false);
                }
                $("#Period").prop("disabled", false);
            }
            $("#MarketingProduct").select2("data", { id: "", name: "" });
            $("#MarketingProduct").val("");
            $("#MarketingProduct").data("name", "");
            pageContent.validate().element($("#MarketingProduct"))
            pageContent.validate().element($("#MarketingSchedule"))

            $("#Period").html(period)
        })

        $("#Period").on("change", function (e) {
            $("#MarketingProduct").select2("data", { id: "", name: "" });
            $("#MarketingProduct").val("");
            $("#MarketingProduct").data("name", "");
            pageContent.validate().element($("#MarketingProduct"))
        })

        //初始化券名称
        initAutoComplete({
            input: $("#CouponName"),
            url: Menu.siteUrl_CardVoucherMP + "/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                params = params||""
                if (params.indexOf("KQ") != -1) {
                    return {
                        fieldName: "RuleNo",
                        fieldValue: params,
                        maxSelectSize: 10,
                        //ruleType:"1,2,3,4,5,6,7",
                        mallID: Tools.GetParam('mallID')
                    };
                }
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    //ruleType: "1,2,3,4,5,6,7",
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                console.log(repo)
                if (repo.id == -1) {
                    VoucherCouponObj = null;
                    $("#tbCouponList").html("")
                    $("#CouponName").val("")
                    return "";
                }
                else {
                    var sql = `<tr>
                        <td>`+ repo.id + `</td>
                        <td>`+ repo.ruleno + `</td>
                        <td>`+ repo.name + `</td>
                    </tr>`
                    console.log(sql)
                    VoucherCouponObj = { ID: repo.id, RuleNo: repo.ruleno, Name:repo.name}
                    $("#tbCouponList").html(sql)
                }
                $("#CouponName").val(repo.name)
                pageContent.validate().element($("#CouponName"))
                return repo.name;
            },
            initSelection: function (element, callback) {
                var id = $(element).val();
                var name = $(element).data("name");
                var ruleno = $(element).data("ruleno");
                var initData = { id, ruleno ,name }
                callback(initData)
            }
        });


        //初始化团购活动
        initAutoComplete({
            input: $("#GroupOnName"),
            url: "/XCWY/SearchGroupOnByKey",
            data: function (params) {
                params = params || ""
                console.log(params)
                return {
                    name: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                console.log(repo)
                $("#GroupOnName").val(repo.id)
                $("#GroupOnName").data("name", repo.name)
                pageContent.validate().element($("#GroupOnName"))
                return repo.name;
            },
            initSelection: function (element, callback) {
                var id = $(element).val();
                var name = $(element).data("name");
                var initData = { id, name }
                callback(initData)
            }
        });
    }

    var GetCouponView = function () {
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid +"&type=1,2,3,4,5,7&isOnlyValidData="+false,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowCoupon").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    var doAddCoupon  = function (coupon) {
        selectedCoupon = coupon || confirmOn();
        if (selectedCoupon == "") {
            App.showTips('请先选择投放的券!');
            //$('#divShowCoupon').modal('hide');
            return false;
        }
        // 判断选择券是否重复
        var rows = $("#tbCouponList").find("tr");
        if (rows.length > 0) {
            rows = Array.from(rows)
            var exist = rows.some(item => $(item).data("id") == selectedCoupon.ID);
            if (exist) {
                App.showTips('该券已存在,请勿重复投放!');
                return false;
            }
        }
        selectedCoupon.Verification = (selectedCoupon.Verification == 1 ? "无需核销" : (selectedCoupon.Verification == 2 ? "商场" : "商家"))
        var sql = `<tr data-id="` + selectedCoupon.ID +`">
                        <td>`+ selectedCoupon.ID+`</td>
                        <td>`+ selectedCoupon.RuleNo +`</td>
                        <td>`+ selectedCoupon.Name +`</td>
                        <td>`+ selectedCoupon.TypeName +`</td>
                        <td>`+ selectedCoupon.Verification +`</td>
                        <td><a name='CouponTd' class='btn btn-default green'>删除</a></td>
                    </tr>`
        VoucherCouponObj = selectedCoupon;
        $("#tbCouponList").append(sql)
        
        $('#divShowCoupon').modal('hide');
    }

    var SwitchTab = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        console.log(opid)
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }

    return {
        init: function () {
            initAutoCompleteForPage();
            Initial();
           
        },
        GetCouponView: GetCouponView,
        doAddCoupon: doAddCoupon,
        SwitchTab: SwitchTab
    };

}();