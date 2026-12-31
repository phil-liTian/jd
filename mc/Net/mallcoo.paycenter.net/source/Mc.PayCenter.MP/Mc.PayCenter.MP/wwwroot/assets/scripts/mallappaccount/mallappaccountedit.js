var MallAppAccountEdit = function () {
    var save = function () {
        var postData = {};
        postData.MallAppAccount = {};
        postData.MallAppAccount.PayAccount = {};
        postData.MallAppAccount.PayAccount.AliOpenPay = {};
        postData.MallAppAccount.PayAccount.Alipay = {};
        postData.MallAppAccount.PayAccount.MpPay = {};
        postData.MallAppAccount.PayAccount.OpenPay = {};
        postData.isEdit = $("input[name='ID']").val().length > 0;
        postData.MallAppAccount.ID = $("input[name='ID']").val();
        if (!postData.isEdit) {
            postData.MallAppAccount.MallId = Number($("#MallID").val().split("'")[0]);
            postData.MallAppAccount.Name = $("#MallID").val().split("'")[1];
        } else {
            postData.MallAppAccount.MallId = $("#MallID").val();
        }
      
        postData.MallAppAccount.AppId = $("#Appid").val();
        postData.MallAppAccount.Enabled = $("#cb_Enable").is(":checked");
        postData.MallAppAccount.CustomPayAccount = $("input[name='CustomPayAccount']:checked").val() == 1;
        postData.MallAppAccount.PayAccount.Alipay.AppId = $("input[name='zfb_Appid']").val();
        postData.MallAppAccount.PayAccount.Alipay.SellerId = $("input[name='zfb_SellerId']").val();
        postData.MallAppAccount.PayAccount.Alipay.PublicKey = $("textarea[name='zfb_PublicKey']").val();
        postData.MallAppAccount.PayAccount.Alipay.PrivateKey = $("textarea[name='zfb_PrivateKey']").val();
        postData.MallAppAccount.PayAccount.AliOpenPay.AppId = $("input[name='zfbopen_Appid']").val();
        postData.MallAppAccount.PayAccount.AliOpenPay.SellerId = $("input[name='zfbopen_SellerId']").val();
        postData.MallAppAccount.PayAccount.AliOpenPay.PublicKey = $("textarea[name='zfbopen_PublicKey']").val();
        postData.MallAppAccount.PayAccount.AliOpenPay.PrivateKey = $("textarea[name='zfbopen_PrivateKey']").val();
        postData.MallAppAccount.PayAccount.MpPay.AppId = $("input[name='wx_Appid']").val();
        postData.MallAppAccount.PayAccount.MpPay.AppSecret = $("textarea[name='wx_AppSecret']").val();
        postData.MallAppAccount.PayAccount.MpPay.MchId = $("input[name='wx_MchId']").val();
        postData.MallAppAccount.PayAccount.MpPay.PayKey = $("textarea[name='wx_PayKey']").val();
        postData.MallAppAccount.PayAccount.MpPay.ParentAppId = $("input[name='wx_pr_Appid']").val();
        postData.MallAppAccount.PayAccount.MpPay.ParentMchId = $("input[name='wx_pr_MchId']").val();
        postData.MallAppAccount.PayAccount.MpPay.ParentPayKey = $("textarea[name='wx_pr_PayKey']").val();
        postData.MallAppAccount.PayAccount.MpPay.IsSubAccount = $("#subAccount").val() == 1;
        postData.MpPay_Certificate = $("textarea[name='wx_Certificate']").val();
        postData.MallAppAccount.PayAccount.MpPay.CertificatePwd = $("textarea[name='wx_CertificatePwd']").val();
        postData.MallAppAccount.PayAccount.OpenPay.AppId = $("input[name='wxopen_Appid']").val();
        postData.MallAppAccount.PayAccount.OpenPay.AppSecret = $("textarea[name='wxopen_AppSecret']").val();
        postData.MallAppAccount.PayAccount.OpenPay.MchId = $("input[name='wxopen_MchId']").val();
        postData.MallAppAccount.PayAccount.OpenPay.PayKey = $("textarea[name='wxopen_PayKey']").val();
        postData.OpenPay_Certificate = $("textarea[name='wxopen_Certificate']").val();
        postData.MallAppAccount.PayAccount.OpenPay.CertificatePwd = $("textarea[name='wxopen_CertificatePwd']").val();

        postData.allowAppAlipay = $("#allowAppAlipay").is(":checked");
        postData.allowWapAlipay = $("#allowWapAlipay").is(":checked");
        postData.allowAppWeixin = $("#allowAppWeixin").is(":checked");
        postData.allowWapWeixin = $("#allowWapWeixin").is(":checked");
        
        console.log(postData.MallAccount);
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallAppAccount/PostMallAppAccountEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $('#modal_tip_body').html("保存成功！");
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.href = '/MallAppAccount/List';
                    }, 2000);
                }
                else {
                    $('#modal_tip_body').html(res.Message);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('保存失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
        return false;
    }

    var ClearSelMall = function () {
        $("#txt_MallId").val("");
        $("#s2id_txt_MallId").find(".select2-chosen").text("");
        $("#MallID").val("");
        $("#MallName").val("");
    }

    var handleForm = function () {
        $('#btnSave').click(function () {
            if ($('#formInfo').validate().form()) {
                save();
            }

        });

        $('#btnClearMall').click(function () {
            ClearSelMall();
        });
        $("#subAccount").change(function () {
            var value = $(this).val();
            if (value == 1) {
                $("#parentInfo").show();
            } else {
                $("#parentInfo").hide();
            }
        });
        $("input[name='CustomPayAccount']").click(function (e) {
            if ($("input[name='CustomPayAccount']:checked").val() == '0') {
                $("#div_UserAccount").hide();
                
            } else {
                $("#div_UserAccount").show();
                
            }
        });

        //初始化文件上传控件
        $("#file_wx").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 25,
            "queueID": "file_certificates_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/Service/Import",
            "buttonText": "上传证书文件",
            "fileTypeDesc": "certificates",
            "fileTypeExts": "*.cer;*.p12",
            "onSelect": function (file) {
            },

            "onUploadSuccess": function (file, data, response) {
                var data = $.parseJSON(data);
                $("#wx_KeyFileName").html(data.FileName);
                $("textarea[name='wx_Certificate']").val(data.KeyContent);
            },
        });

        //初始化文件上传控件
        $("#file_wxopen").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 25,
            "queueID": "file_certificates_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/Service/Import",
            "buttonText": "上传证书文件",
            "fileTypeDesc": "certificates",
            "fileTypeExts": "*.cer;*.p12",
            "onSelect": function (file) {
            },

            "onUploadSuccess": function (file, data, response) {
                var data = $.parseJSON(data);
                $("#wxopen_KeyFileName").html(data.FileName);
                $("textarea[name='wxopen_Certificate']").val(data.KeyContent);
            },
        });

        $('#btnClearMall').click(function () {
            ClearSelMall();
        });

        $("#txt_MallId").select2({
            placeholder: "请输入商场名称",
            //multiple: true,
            minimumInputLength: 1,
            ajax: {
                type: "POST",
                url: "/Service/GetMallList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        name: term, // search term
                        limit: 10,
                        city: ""
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.malls
                    };
                }
            },
            initSelection: function (element, callback) {
                //var data = [];
                //var vals = element.val().split(",");
                //var texts = $('#mallName').val().split(",");

                //if (vals != null) {
                //    $.each(vals, function (i, v) {
                //        data.push({ ID: v, FullName: texts[i] });
                //    });
                //}

                var vals = element.val();
                var texts = $('#mallName').val();

                callback({ ID: vals, FullName: texts });
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (mall) {
                //var folder = "mc";
                var markup = "<table class='movie-result'><tr>";

                if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined) {
                    if (mall.Logo.substr(0, 2) == "mc") {
                        markup += "<td valign='top'><img src='//i1.mallcoo.cn/mc/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                    } else {
                        markup += "<td valign='top'><img src='//i1.mallcoo.cn/sp_mall/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                    }
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (mall) {
                $("#MallID").val(mall.ID);
                $("#MallName").val(mall.Name);
                return mall.FullName;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
        var value = $("#subAccount").val();
        if (value == 1) {
            $("#parentInfo").show();
        } else {
            $("#parentInfo").hide();
        }
        $('.radio').css("padding-top", 0);
        isAdd = false;
    }

    return {
        init: function () {
            handleForm();
            if ($("input[name='CustomPayAccount']:checked").val() == '0') {
                $("#div_UserAccount").hide();

            } else {
                $("#div_UserAccount").show();

            }
            $("#MallID").change(function () {
                $(this).valid();
            });
            $("#Appid").change(function () {
                $(this).valid();
            });
        }
    };
}();