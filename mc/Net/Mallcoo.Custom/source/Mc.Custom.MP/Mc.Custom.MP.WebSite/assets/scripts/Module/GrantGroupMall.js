var Grant = function () {
    var form = $('#formInfo');

    var error = $('.alert-danger', form);
    var success = $('.alert-success', form);

    form.validate({
        errorElement: 'span', //default input error message container
        errorClass: 'help-block', // default input error message class
        focusInvalid: true, // do not focus the last invalid input
        ignore: "",
        rules: {
            MallID: {
                required: true,
            },
            MIDList: {
                required: true
            },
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

    var handleGrant = function (Groups) {
        let SearchGuid = undefined;
        $("#SearchgroupId").select2({
            placeholder: "请选择集团",
            tags: function () {
                let temp = [];
                Groups.GroupList.forEach(item => {
                    temp.push({ id: item.GroupID, text: "【" + item.GroupID + "】" + item.GroupName })
                });
                return temp;
            },
            maximumSelectionSize: 1,
            formatSelection: function (shop) {
                return shop.text;
            },
            formatSelectionTooBig: function (e) {
                return "最多只能选择" + e + " 项";
            }
        });

        $("#SearchgroupId").on("change", function (e) {
            SearchGuid = e.val;
            $("#div1").html("");
            let temp = [];
            if (SearchGuid && SearchGuid.length === 1) {
                Groups.GroupList.filter(function (item) { return item.GroupID == SearchGuid[0] }).forEach(item => {
                    item.GroupMallList.forEach(x => {
                        temp.push({ id: x.MallID, text: "【" + x.MallID + "】" + x.MallName });
                    });
                });
                let input_html = '';
                temp.forEach((mall, index) => {
                    input_html = '<div class="item"><label><input name="mall" type="checkbox" data-mallname="' + mall.text + '" value="' + mall.id + '"/>' + mall.text + '</label></div>';
                    $("#div1").append(input_html);
                });
                $("#mallCheckBox").show();
            }
            else {
                $("#SearchmallId").select2("val", "");
                $("#allCheck").prop("checkted", false).parent().removeClass("checked");
                $("#mallCheckBox").hide();
            }
        });

        $("#allCheck").on("click", function (e) {
            if (this.checked) {
                let checks = $("#mallCheckBox input");
                for (var i = 0; i < checks.length; i++) {
                    checks[i].checked = true;
                }
            }
            else {
                $("#mallCheckBox input").each(function () {
                    this.checked = false;
                });
            }
        });



        var selectMallID = $("#selectMallID").val();
        if (selectMallID > 0) {
            $('#MallID').val([selectMallID]).trigger('change');
            selectMall();
        }

        $("#MIDList").on("change", function (e) {
            //alert(JSON.stringify(e));
            // 增加
            if (typeof (e.added) != 'undefined') {
                console.log("add:")
                console.log(e.added)
                var html = new EJS({ text: $("#funcs").html().replace(/&lt;/g, "<").replace(/&gt;/g, ">") }).render({ funcs: [{ ID: e.added.id, Name: e.added.text, KeepUrlOriginalCase: false }] });
                $("#funcsList").append(html);
            }
            // 减少
            if (typeof (e.removed) != 'undefined') {
                console.log("remove:")
                console.log(e.removed)
                $("div[data-id='" + e.removed.id + "']").closest(".row").remove();
            }
        })

        $("#btnSave").on("click", function () {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            //formData.MallName = $("#MallID").find("option:selected").data("name");
            var funcs = [];
            var mallList = []
            $("#mallCheckBox input:checkbox[name='mall']:checked").each(function (index, item) {
                mallList.push({ mallId: $(this).val(), mallName: $(this).data("mallname").replace(/【.*】/, "") });
            });
            formData.mallList = mallList;
            $("#funcsList .row").each(function (index, item) {
                var func = {};
                func.ID = $(item).find(".panel-heading").data("id");
                // 收集本模块"保持URL原始大小写"勾选状态
                func.KeepUrlOriginalCase = $(item).find(".js-keep-url-case").is(":checked");
                func.FuncList = [];
                $(item).find(".panel-body .checkbox-list .checkbox-inline").each(function (nindex, nitem) {
                    var code = $(nitem).data("code");
                    var name = $.trim($(nitem).find("span").text() || "");
                func.FuncList.push({ Name: name, Code: code });
                });
                funcs.push(func);
            });

            formData.Funcs = funcs;
            $.ajax({
                type: "POST",
                data: formData,
                url: "/Home/SaveGroupMallModule",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1000, function () {
                            location.href = "/Home/GrantList";
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        });
    };
    var allCheck = function (e) {
        if (e.checked) {
            let checks = $("#mallCheckBox input");
            for (var i = 0; i < checks.length; i++) {
                checks[i].checked = true;
            }
        }
        else {
            $("#mallCheckBox input").each(function () {
                this.checked = false;
            });
        }
    };
    var selectMall = function () {
        $.ajax({
            type: "POST",
            data: { MallID: $("#MallID").val() },
            url: "/Home/GetMallModules",
            success: function (res) {
                if (res.d != null && res.d.length > 0) {
                    $('#MIDList').val(res.d).trigger('change');
                }
                else {
                    $('#MIDList').val([]).trigger('change');
                }
                if (res.funcs != null && res.funcs.length > 0) {
                    // 按模块独立的 KeepUrlOriginalCase 字段渲染勾选状态
                    res.funcs.forEach(function (f) {
                        f.KeepUrlOriginalCase = f && f.KeepUrlOriginalCase === true;
                    });

                    var html = new EJS({ text: $("#funcs").html().replace(/&lt;/g, "<").replace(/&gt;/g, ">") }).render({ funcs: res.funcs });
                    $("#funcsList").html(html);
                }
            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });

    }

    var selectTarget;
    var AddFunc = function (target) {
        selectTarget = $(target).closest(".row").find(".checkbox-list");
        $("#Name").val("");
        $("#Name").data("type", "add")
        $("#Code").val("");
        $("#funcModal").modal("show")
    }

    var UpdateFunc = function () {
        if ($("#Name").data("type") == "update") {
            var name = $(selectTarget).find("span").text($("#Name").val());
            var code = $(selectTarget).data("code", $("#Code").val());
            $("#funcModal").modal("hide")
            return;
        }
        var appendHtml = "<label class='checkbox-inline' data-code='" + $("#Code").val() + "'>";
        appendHtml += "<span>" + $("#Name").val() + "</span>";
        appendHtml += "<a href='javascript:;' onclick='Grant.AddUpdateFunc(this)' class='blue btn-xs btn'><i class='icon-pencil'></i>编辑</a>";
        appendHtml += "<a href='javascript:;' onclick='Grant.RemoveFunc(this)' class='black btn-xs btn default'><i class='icon-trash'></i>删除 </a>";
        appendHtml += "</label>";
        selectTarget.append(appendHtml);
        $("#funcModal").modal("hide")
    }

    var RemoveFunc = function (target) {
        $(target).closest(".checkbox-inline").remove();
    }

    var AddUpdateFunc = function (target) {
        var currentTag = selectTarget = $(target).closest(".checkbox-inline");
        var name = $(currentTag).find("span").text();
        var code = $(currentTag).data("code");
        $("#Name").data("type", "update").val(name);
        $("#Code").val(code);
        $("#funcModal").modal("show")
    }

    return {
        init: function (Groups) {
            handleGrant(Groups);
        },
        selectMall: selectMall,
        allCheck: allCheck,
        AddFunc: AddFunc,
        AddUpdateFunc: AddUpdateFunc,
        UpdateFunc: UpdateFunc,
        RemoveFunc: RemoveFunc
    };

}();