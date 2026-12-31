var AppAccountEdit = function () {

    var save = function () {
        var postData = {};
        postData.appAccount = {};
        postData.isEdit = $("input[name='ID']").val() > 0;
        if (!postData.isEdit) {
            postData.appAccount.ID = parseInt($("input[name='AccountID']").val());
        }
        else {
            postData.appAccount.ID = parseInt($("input[name='ID']").val());
        }
        postData.appAccount.Name = $("input[name='Name']").val();
        postData.appAccount.AppSecret = $("textarea[name='AppSecret']").val();
        postData.appAccount.PayNotifyHost = $("input[name='PayNotifyHost']").val();
        postData.appAccount.PayNotifyUri = $("input[name='PayNotifyUri']").val();
        postData.appAccount.RefundNotifyHost = $("input[name='RefundNotifyHost']").val();
        postData.appAccount.RefundNotifyUri = $("input[name='RefundNotifyUri']").val();
        postData.appAccount.ExceptionNotifyHost = $("input[name='ExceptionNotifyHost']").val();
        postData.appAccount.ExceptionNotifyUri = $("input[name='ExceptionNotifyUri']").val();
        postData.appAccount.OrderDetailUrl = $("input[name='OrderDetailUrl']").val();
        postData.appAccount.IsPrePublish = $("#is_pre").is(":checked");
        postData.appAccount.NotifyExceptionPay = $("#NotifyExceptionPay").is(":checked");
        postData.appAccount.PayCenterRoolbackFund = $("#PayCenterRoolbackFund").is(":checked");
        postData.appAccount.IdPre = $("input[name='IdPre']").val();

        postData.appAccount.MallIds = [];
        var appAccountTypeVal = $('input:radio[name ="appAccountType"]:checked').val();
        postData.appAccount.Type = appAccountTypeVal;
  
        if (appAccountTypeVal == '2') {
            var mallIdList = [];
            $("select[name='MallIds'] option:selected").each(function () {
                var mid = $(this).val();
                if ($.inArray(mid, mallIdList) < 0) {
                    mallIdList.push(mid);
                }
            })
            postData.appAccount.MallIds = mallIdList;
        }
        
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/AppAccount/PostAppAccountEdit"),
            contentType: "application/json",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.m == 1) {
                    $('#modal_tip_body').html("保存成功！");
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.href = mpGlobalUtils.createPageRoutePath('/AppAccount/List');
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




    var appAccountTypeSelectChange = function () {
        $("#mallSelect").hide();
        var selectVal = $('input:radio[name ="appAccountType"]:checked').val();
        if (selectVal == '2') {
            $("#mallSelect").show();
        }
    }

    var handleForm = function () {

        $('#btnSave').click(function () {
            if ($('#formInfo').validate().form()) {
                save();
            }
          
        });

        $('input:radio[name ="appAccountType"]').change(function () {
            appAccountTypeSelectChange();
        });



        isAdd = false;
    }

    return {
        init: function () {
            handleForm();
            appAccountTypeSelectChange();
        }
    };
}();