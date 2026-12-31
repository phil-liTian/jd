var Page = function () {
    var form = $('#formInfo');

    var handleBasicInfo = function () {

        $('#btnSave').click(function () {
            saveInfo();
        });

        $('body').on('click', '#table_2 input[type="checkbox"]', function (e) {
            var isAll = $(this).data("set");
            if ($(this).is(":checked")) {
                if (isAll == "allcardcheckboxes") {
                    $("#table_2 .group-checkable").attr("checked", true);
                    $("#table_2 .group-checkable").parent().addClass('checked');
                    $('#table_2 tbody input[type="checkbox"]').each(function (idx, inner) {
                        console.log(inner)
                        $(inner).attr("checked", true);
                        $(inner).parent().addClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select").removeAttr("disabled");
                    });
                }
                else {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                    $(this).closest("tr").find("input[type='text'],select").removeAttr("disabled");
                }
            }
            else {
                if (isAll == "allcardcheckboxes") {
                    $("#table_2 .group-checkable").attr("checked", false);
                    $("#table_2 .group-checkable").parent().removeClass('checked');
                    $('#table_2 tbody input[type="checkbox"]').each(function (idx, inner) {
                        $(inner).attr("checked", false);
                        $(inner).parent().removeClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select").attr("disabled", true);
                    });
                }
                else {
                    $(this).attr("checked", false);
                    $(this).closest("tr").find("input[type='text'],select").attr("disabled", true);
                    $(this).parent().removeClass('checked');
                }
            }

            // 全部选中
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

        });
    }

    var saveInfo = function () {
        // 判断金额是否合法
        var isValid = true;
        var msg  =""
        var RightsPolicys = []
        $("#table_2 tbody tr").each(function (idx, item) {
            var ckx = $(item).find(".checkboxes")
            var isSelected = ckx.prop('checked');
            console.log($(item).find("input[type='radio'][name^='RightsType']:checked").val())
            if (isSelected) {
                var sel_ck = $(item).find("input[type='radio'][name^='RightsType']:checked").val();
                var amount = ""
                // 校验 金额与积分
                var reg = /^[1-9]\d*$/;
                if (sel_ck == 2)// 时长
                {
                    amount = $(item).find("input[name^='RightsVal2']").val()
                    if (!amount) {
                        isValid = false;
                        msg = "免费停车时长需为大于0的正整数"
                        return false;
                    }
                    if (!reg.test(amount)) {
                        isValid = false;
                        msg = "免费停车时长需为大于0的正整数"
                        return false;
                    }
                }
                else {
                    amount = $(item).find("input[name^='RightsVal1']").val()
                    if (!amount) {
                        isValid = false;
                        msg = "现金补贴需大于等于0，只包含两位小数"
                        return false;
                    }
                    if (!App.isPrice(amount)) {
                        isValid = false;
                        msg = "现金补贴需大于等于0，只包含两位小数"
                        return false;
                    }
                    amount = parseInt(parseFloat(amount) * 100);
                }
                
                RightsPolicys.push({
                    MallcardType: { ID: $(ckx).val(),Name: $.trim($(item).find("td[name='cname']").text()) },
                    RightsType: sel_ck,
                    RightsVal: amount
                })
            }
        })
        
        if (!isValid) {
            App.showTips(msg);
            return false;
        }

        var pageContent = $("#pageContent");
        App.blockUI(pageContent, false);

        var formJson = { ID: $("#ID").val(), RightsPolicys: RightsPolicys }
        console.log(formJson)
        
        $.ajax({
                type: "POST",
                data: "formData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/Taikoo/SaveRights?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                location.reload();
                            })
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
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


    return {
        init: function () {
            handleBasicInfo();
        }
    };

}();
