var Edit = function () {


    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                return flag;
            }
        });
        return flag;
    }

    $("input[name='OrderLimitType']").change(function () {
        $(this).parents(".radio-list").find(".help-block").html("");
    })


    // 新增、编辑
    var postData = function () {
        var form = $('#formParkFee');
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //券规则配置
            formData.OrderLimitType = $("input[name='OrderLimitType']:checked").val();

            //var mallID = $("#mallID").val();
            //var ParkID = $("#ParkID").val();

            //var arr = [];
            //$(".wrap_item").each(function () {
            //    var $this = $(this), name = $this.find(".item_tit").text().replace("：", ""), $items = $this.find(".item_ope_line");
            //    $items.each(function (index, item) {
            //        var $that = $(this), indexValue = index + 1, socre = $that.find("[data-name='score']").val()*100, price = $that.find("[data-name='price']").val() * 100;
            //        arr.push({
            //            indexValue: indexValue,
            //            MemberLevel: name,
            //            socre: socre,
            //            price: price,
            //            mallID: mallID,
            //            ParkID: ParkID
            //        });
            //    });
            //});

            //var postData = {
            //    list: arr,
            //    mallID: mallID,
            //    ParkID: ParkID
            //};
            var postData = { formData: JSON.stringify(formData) };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/DoDYCAmount"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            //window.location.reload();
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var refreshDom = function ($obj) {
        var $items = $obj.find(".item_ope_line"), name = $obj.closest(".wrap_item").find(".item_tit").html();
        $items.each(function (index, item) {
            var $this = $(this), $em = $this.find("em"), $ipnut = $this.find("input"), indexValue = index + 1;
            $em.html(indexValue);
            $ipnut.eq(0).attr("name", "name_bouns_" + name + indexValue);
            $ipnut.eq(1).attr("name", "name_price_" + name + indexValue);
        });
    }

    function closewin() {
        if (navigator.userAgent.indexOf("Firefox") != -1 || navigator.userAgent.indexOf("Chrome") != -1) {
            window.location.href = "about:blank";
            window.close();
        } else {
            window.opener = null;
            window.open("", "_self");
            window.close();
        }

    }

    var changeLimitType = function () {
        $(this).closest("span").hasClass("Ch")
    }

    //初始化数据
    var handleEdit = function () {
        var form = $('#formParkFee');
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                socre: {
                    required: true,
                    //digits: true,
                    min: 0,
                    number: true,
                    NumberCheck: true,
                },
                price: {
                    required: true,
                    //digits: true,
                    min: 0,
                    number: true,
                    NumberCheck: true,
                },
                OrderUseNumber: {
                    //digits: true,
                    min: 0,
                    number: true,
                    UseNumberCheck: true,
                },
            },
            messages: {
                socre: {
                    required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    number: "请输入大于0的数字",
                    NumberCheck: "最多保留2位小数",
                },
                price: {
                    required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    number: "请输入大于0的数字",
                    NumberCheck: "最多保留2位小数",
                },
                OrderUseNumber: {
                    //digits: "请输入大于0的整数",
                    min: "请输入大于0的数字",
                    number: "请输入大于0的数字",
                    UseNumberCheck: "最多保留2位小数",
                },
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

        jQuery.validator.addMethod("UseNumberCheck", function (value, element) {
            //if ($("input[name='OrderLimitType']:checked").val() == 1 && ($("#OrderUseNumber").val() == "" || $("#OrderUseNumber").val() == "0"))
            //    return false;
            var reg = /^(([0-9]+\.[0-9]{1,2})|([1-9]+[0-9]*))$/;//请输入大于0的数字
            if ($("input[name='OrderLimitType']:checked").val() == 1 && value > 0 && !reg.test(value))
                return false;
            return true;
        }, "请输入大于0的数字");

        jQuery.validator.addMethod("NumberCheck", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]{1,2})|([1-9]+[0-9]*))$/;//请输入大于0的数字
            if (value > 0 && !reg.test(value))
                return false;
            return true;
        }, "最多保留2位小数");
        //$(".wrap_item").on("blur", "input", function () {
        //    if ($(this).val() == '') $(this).val(0);
        //});

        $(document).on("click", ".item_ope_btn", function () {
            var $this = $(this), $item = $this.closest(".item_ope").find(".item_ope_line_wrap"), indexValue = $item.find(".item_ope_line").length + 1
                , name = $this.closest(".wrap_item").find(".item_tit").text().replace("：", "");
            var content = doT.template($("#template").text());
            var dataInter = { "index": indexValue, "name_bouns": "name_bouns_" + name + "_" + indexValue, "name_price": "name_price_" + name + "_" + indexValue };
            $item.append(content(dataInter));
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".item_ope_line"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap");
            $item.remove();
            refreshDom($wrap);
        });

        $('#btnClear').click(function () {
            closewin();
        });
        $('#btnSave').click(function () {
            if (!verify()) {
                return;
            }
            postData();
        });

    }

    return {
        init: function () {
            handleEdit();

        }
    };
}();