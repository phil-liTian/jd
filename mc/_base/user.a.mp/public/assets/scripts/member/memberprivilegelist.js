var MemberPrivilege = function () {
    var form = $('#formInfo');
    var formRewardPlan = $('#formRewardPlan');
    
    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            mpiListData(formData);

            var postData = {
                postData: JSON.stringify(formData),
                detailList: JSON.stringify(detailListData())
            };

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Member/DoEditMemberPrivilege?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.Message, 1500, function () {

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

    var editelem;
    //新增、编辑权益
    var addContent = function (elem) {
        if (elem==undefined) {//新增
            $("#hxTitle").html("新增权益");
            clearText();
        } else {
            $("#hxTitle").html("编辑权益");
            var editTr = $(elem).parent("td").parent("tr");
            editelem = editTr;
            $("#rowID").val("1");//表示编辑
            $("#MainTitle").val(editTr.children("td:eq(0)").text());
            $("#SubTitle").val(editTr.children("td:eq(1)").text());
            $("#Detail").val(editTr.children("td:last").text());

        }
        $('#divShowContent').show();
        $('#divShowContent').addClass("in");
        $("#divShowContent button[data-dismiss='modal']").click(function () {
            $('#divShowContent').hide();
            $('#divShowContent').removeClass("in");
        });

        //给权益详情 添加规则
        $("#Detail").rules("remove");
        $("#Detail").rules("add", { required: ($("#PrivilegeTemplate").val() == 1 ? true : false), messages: { required: "请输入权益详情" } });

        rqData = "mallID=" + $('#MallID').val();
        var pageContent = $('#divShowContent').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/CardListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#cardlist').html(res);
                    memberTable();
                    //$("#table_2 tbody").find("tr").each(function () {
                    //    $(this).find("input[name='Display']").rules("remove");
                    //    $(this).find("input[name='Display']").rules("add", { maxlength: 5, messages: { maxlength: "5个汉字以内" } });
                    //});

                    if (elem != undefined) {//编辑模式时填充会员卡
                        var editTr = $(elem).parent("td").parent("tr");
                        //var data = [];
                        //$(editTr).children().each(function () {
                        //    if (typeof($(this).attr("mcid"))!="undefined" && $(this).attr("mcid") != 0) {//说明选中的会员卡
                        //        data.push({
                        //            mcid: $(this).attr("mcid"),
                        //            mcontent: $(this).attr("mcontent")
                        //        });
                        //    }
                        //});
                        var data = cardListData(editTr);
                        $("#table_2 tbody").find("tr").each(function () {
                            for (var i = 0; i < data.length; i++) {
                                if ($(this).find(".checkboxes").val() == data[i].MemberCardConfigID) {
                                    $(this).find(".checker span").addClass("checked");
                                    //$(this).find("input[name='Display']").val(data[i].Display);
                                }
                            }
                            
                        });

                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    //保存权益
    var doAddContent = function (midlist) {
        if (formRewardPlan.validate().form()) {
            var formJson = formRewardPlan.serializeObject();
            attachCardList(formJson);
            var objcardlist = eval('(' + midlist + ')');

            var html = '<td>' + formJson.MainTitle + '</td><td>' + formJson.SubTitle + '</td>';
            var fjc = formJson.CardTypePrivilegeList;
            $.each(objcardlist, function (i, value) {
                var temphtml = '<td mcid="0" mcontent="">无</td>';
                for (var j = 0; j < fjc.length; j++) {
                    if (fjc[j].MemberCardConfigID == value) {
                        temphtml = '<td mcid="' + value + '" mcontent="' + fjc[j].Display + '">有</td>';
                        break;
                    } 
                }
                html += temphtml;
            });
            html += '<td><a class="btn btn-xs green" onclick="MemberPrivilege.addContent(this)"><i class="icon-edit icon-white"></i>编辑</a><a class="btn btn-xs default black" onclick="MemberPrivilege.delContent(this)"><i class="icon-trash"></i>删除</a></td>';
            //html += '<td class="display-hide">' + formJson.Detail + '</td>';
            html += '<td class="display-hide"></td>';
            if ($("#rowID").val() == 0) {//新增
                $("#trEmptyData").remove();
                html = '<tr>' + html + '</tr>';
                $("#tblContent tbody").append(html);
                $("#tblContent tbody").children("tr:last").children("td:last").text(formJson.Detail);

            } else {//编辑
                $(editelem).html(html);
                $(editelem).children("td:last").text(formJson.Detail);
            }

            $('#divShowContent').hide();
            $('#divShowContent').removeClass("in");
      
        }
    }

    //会员卡
    var attachCardList = function (formJson) {
        var data = [];
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            var id = $(value).val();
            var m = $(value).parents("tr").children("td:eq(2)").find("input").val();
            //data.push({ MemberCardConfigID: id,Display: m });
            data.push({ MemberCardConfigID: id});
        });
        $(formJson).attr('CardTypePrivilegeList', data);
    }
    //权益列表 数据
    var mpiListData = function (formData) {
        var data = [];
        if ($("#tblContent tbody").find("tr").attr("id") != "imgdefault") {
            $.each($("#tblContent tbody").find("tr"), function (i, value) {
                data.push({
                    MainTitle: $(value).find("td:eq(0)").html(),
                    SubTitle: $(value).find("td:eq(1)").html(),
                    CardTypePrivilegeList: cardListData(value),
                    //Detail: $(value).find("td:last").html(),单独提交
                });
            });
        }
        $(formData).attr('MemberPrivilegeItemList', data);
    }
    //权益详情列表 数据
    var detailListData = function () {
        var data = [];
        if ($("#tblContent tbody").find("tr").attr("id") != "imgdefault") {
            $.each($("#tblContent tbody").find("tr"), function (i, value) {
                data.push({
                    Detail: $(value).find("td:last").text()
                });
            });
        }
        return data;
    }


    //会员卡List 数据
    var cardListData = function (eleTr) {
        var data = [];
        $(eleTr).children().each(function () {
            if (typeof ($(this).attr("mcid")) != "undefined" && $(this).attr("mcid") != 0) {//说明选中的会员卡
                data.push({
                    MemberCardConfigID: $(this).attr("mcid"),
                    //Display: $(this).attr("mcontent")
                });
            }
        });
        return data;
    }

    //清除弹出文本框内容
    var clearText = function () {
        $("#rowID").val("0");
        $("#MainTitle").val("");
        $("#SubTitle").val("");
        $("#Detail").val("");
    }

    //删除
    var delContent = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();

            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='6' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }

    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                PrivilegeTemplate: {
                    required: true
                },
                GradeRecordRule: {
                    required: true,
                },
            },

            messages: {
                PrivilegeTemplate: {
                    required: "请选择模板"
                },
                GradeRecordRule: {
                    required: "请填写升级规则",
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

        formRewardPlan.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MainTitle: {
                    required: true,
                    maxlength:10
                },
                SubTitle: {
                    //required: true,
                    maxlength: 10
                },
                Detail: {
                    required: true
                }
            },

            messages: {
                MainTitle: {
                    required: "请输入权益名称",
                    maxlength:"10个汉字以内"
                },
                SubTitle: {
                    //required: "请输上副标题",
                    maxlength: "10个汉字以内"
                },
                Detail: {
                    required: "请输入权益详情",
                }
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

        $("#editTemplateBtn").click(function () {
            $("#htmlModal").modal('show');
        });

        $('#btnSave').click(function () {
            postData();
        });
    }

    //初始化会员table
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
        init: function () {
            handleEdit();
        },
        addContent:addContent,
        delContent: delContent,
        doAddContent: doAddContent,
    };

}();