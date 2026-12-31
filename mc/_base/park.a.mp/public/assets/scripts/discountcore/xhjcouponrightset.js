var Edit = function () {
    var folder = "mc";
    var isSave = true;

    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                console.log("flag=false");
                return flag;
            }
        });
        return flag;
    }

    var form = $('#form');

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('#form');

            // 表单数据
            var formData = form.serializeObject();
            //规则配置
            var postData = {}
            postData.MallID = formData.MallID;
            postData.ParkID = formData.ParkID;
            postData.ID = formData.ID;
            postData.MemberRights = {};

            //智选
            postData.CouponIsIntellegent = formData.CouponIsIntellegent == 'on'
            postData.CouponCanExceed = formData.CouponIsIntellegent ? formData.CouponCanExceed == 'on' : false


            //券规则配置
            postData.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
            postData.CouponLimitType = formData.CouponLimitType;
            postData.CouponUseNumber = 0;
            postData.CouponUseNumberEveryTime = 0;
            if (formData.CouponLimitType == 1) {//每日最多使用
                if (!checkRate(formData.CouponUseNumber)) {
                    triggerTip("CouponUseNumber");
                    App.unblockUI(pageContent);
                    return;
                }
                postData.CouponUseNumber = formData.CouponUseNumber;
            } else if (formData.CouponLimitType == 2) {//每次最多
                if (!checkRate(formData.CouponUseNumberEveryTime)) {
                    triggerTip("CouponUseNumberEveryTime");
                    App.unblockUI(pageContent);
                    return;
                }
                postData.CouponUseNumberEveryTime = formData.CouponUseNumberEveryTime;
            }
            // 可用卡等级
            var CardLimitList = [];
            $("input[name='CardLimitList']:checked").each(function () {
                var CardLimitItem = {};
                $this = $(this);
                var cardId = $this.attr('data-cardId');
                var cardName = $this.attr('data-cardName');
                CardLimitItem.CardTypeID = cardId;
                CardLimitItem.MemberLevel = cardName;
                CardLimitList.push(CardLimitItem);
            });
            postData.CardLimitList = CardLimitList;

            // 绑定频率
            postData.LimitType = formData.LimitType;
            // 使用次数
            postData.LimitMemberType = formData.LimitMemberType;
            postData.LimitMemberCount = 0;
            if (postData.LimitMemberType == 1) {
                postData.LimitMemberCount = formData.LimitMemberCount;
            }

            //券码限制
            postData.IsCouponRuleLimit = formData.IsCouponRuleLimit == 'on'
            if (postData.IsCouponRuleLimit) {
                postData.CouponRuleList = []
                var checked = true;
                $.each($('#item' + ' tbody tr'), function (j, value) {
                    var v = $.trim($(value).find("td:eq(0) input").val());
                    if (v != "") {
                        if ($.inArray(v, postData.CouponRuleList) >= 0) {
                            App.showTips(v + " 有重复", 5000);
                            checked = false;
                            return false;
                        }
                        postData.CouponRuleList.push(v);
                    }
                });
                if (!checked) { return false; }
            } else {
                postData.CouponRuleList = []
            }

            var postDataT = { formData: JSON.stringify(postData) };
            console.log(postDataT);
            //return true;

            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postDataT,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/XHJParkCouponSetSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.e == 'success') {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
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

    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    //初始化数据
    var handleEdit = function () {

        //保存数据
        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
            console.log('save');
            postData();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AmountOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    // UseNumberCheck: true,
                    validAmount: true,
                },
                TimeOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    validTime: true,
                },
            },
            messages: {
                AmountOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    // UseNumberCheck: "请输入大于0的整数",
                    validAmount: "请输入大于0的数字",
                },
                TimeOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    validTime: "请输入大于0的整数",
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

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

        //停车券智选按钮事件
        $("#CouponIsIntellegent-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#CouponCanExceed-wrap").show();
            } else {
                $("#CouponCanExceed-wrap").hide();
            }
        });

        //券码限制按钮事件
        $("#IsCouponRuleLimit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#item").removeClass("display_none");
            } else {
                $("#item").addClass("display_none");
            }
        });

        $("#btnSubmit").click(function () {
            if (isSave) {
                if ($("#file_excel").data("uploadifive").queue.count === 0)
                    return App.showTips("请选择文件"),
                        !1;
                $("#btnSubmit").removeClass("btn-primary").addClass("btn-lg").addClass("active").html("加载中...");
                $("#divError").hide();
                $("#divError span").eq(1).html("");
                isSave = false;
                $('#file_excel').data('uploadifive').settings.formData = {
                    "MallID": $("#mallID").val(),
                    "ParkID": $("#parkID").val(),
                    "dataType": 2
                }; //动态更改formData的值
                console.log("动态更改formData的值")
                console.log($('#file_excel').data('uploadifive').settings.formData)
                $("#file_excel").uploadifive("upload")
            } else {
                return App.showTips("请选择文件!")
            }
            return !0
        })

        $("#btnBlankList").click(function () {
            var MallID = $("#mallID").val();
            var ParkID = $("#parkID").val();
            var dataType = 2;
            var linkAddress = "/DiscountCore/XHJBlankRecord?MallID=" + MallID + "&ParkID=" + ParkID + "&dataType=" + dataType + "&groupID=6";
            window.open(linkAddress, "_blank");
        });
    }

    var InitUploadifyH5 = function () {
        $("#file_excel").uploadifive({
            'auto': false,
            'multi': false,
            'buttonText': "导入手机号",
            'fileType': [
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "application/vnd.ms-excel"
            ], // "*.xlsx;*.xls;*.csv;",
            'width': 90,
            'height': 34,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            //'uploadScript': "/DiscountCore/UploadExcelMobile?MallID=" + mallId + "&ParkID" + parkId + "&dataType=0",
            'uploadScript': "/DiscountCore/UploadExcelMobile",
            //'uploadLimit': 1,    //上传文件数
            'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
            'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
            'onSelect': function (file) {
                $('#divError').hide();
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                if ($('#file_excel').data('uploadifive').queue.errors > 0) {
                    $('#file_excel').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                    $("#file_picture_queueID").html('');
                }

            },
            'onUpload': function (file) {

                if (file === 0) {
                    App.showTips("请选择文件！");
                    isSave = true;
                    $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                    return false;
                }
            },
            'onProgress': function () {
                //$("#msg").show().text("文件上传中...");
                //var pageContent = $("#formInfo");
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                    App.showTips("上传的文件格式有误");
                } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                    App.showTips("只能上传一个文件");
                }
            },
            'onUploadComplete': function (file, data, response) {
                if (data !== null) {
                    data = JSON.parse(data);
                    if (data.IsSuccess) {
                        $('#divError').show();
                        $("#divError span").eq(1).html("成功【" + data.err + "】");
                    }
                    else {
                        $('#divError').show();
                        $("#divError span").eq(1).html("失败【" + data.err + "】");
                    }
                }
                isSave = true;
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
            }
        });
        var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
        $("#uploadifive-file_excel").attr("style", $("#uploadifive-file_excel").attr("style") + uploadstyle);
    }

    //添加项
    var addField = function () {
        var newRowID = $('#item' + '.table tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldAmount_newRowID = "FieldAmount_" + newRowID;
        var FieldValueNumber_newRowID = "FieldValueNumber_" + newRowID;


        var thtml = '<tr>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldAmount_newRowID + '" type="text" placeholder="券模板编号" class="form-control" value="" entity_id="" autocomplete="off"></div></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#item' + ' tbody').append(thtml);

    };

    //删除
    var delItem = function (item) {
        //if (confirm("确认要删除该条数据？")) {
        //var formid = $(item).parents("form").attr("id");
        $(item).parent("td").parent("tr").remove();
        //SetArrow(formid);
        //SetSort(formid);
        //}
    }

    return {
        init: function () {
            handleEdit();
            window.addField = addField;
            window.delItem = delItem;
        },
        InitUploadifyH5: InitUploadifyH5
    };
}();
