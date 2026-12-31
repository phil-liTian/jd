var subGroupEditClick = function(selectID,projectConfigID) {
    var userTagStr = "";
    if ($("#MemberTagIDList_" + selectID).val() !== undefined) {
        //userTagStr = $('#form2').serializeObject().MemberTagIDList;
        userTagStr = $("#MemberTagIDList_" + selectID).val();
    }

    //$("#bt1").attr("disabled",ture);
    $.ajax({
        type: "POST",
        data: {
            ID: selectID,
            Name: $("#subGroupName_" + selectID).val(),
            MallIDList: eval("[" + userTagStr + "]"),
            ProjectConfigID: projectConfigID
        },
        dataType: 'json',
        beforeSend: function(ref) {
            $("#subGroupEdit_" + selectID).attr("disabled", true);
        },
        complete: function(ref) {
            $("#subGroupEdit_" + selectID).attr("disabled", false);
        },
        url: "/ProjectConfig/InsertUpdateMallSubGroupAsync",
        success: function(res) {
            if (res !== null && res !== "") {
                if (res.success) {
                    App.showTips(res.err,
                        2000,
                        function() {
                            window.location.reload();
                        });
                } else {
                    App.showTips(res.err,
                        2000,
                        function() {

                        });
                }
            }
        },
        error: function(res) {
            App.unblockUI(pageContent);
            App.showTips("保存失败，请重试!");
        }
    });
};

var subGroupDeleteClick = function(subGroupID, pid) {
    if (confirm("确认要删除该条数据？")) {
        $.ajax({
            type: "POST",
            data: {
                subGroupID: subGroupID,
                projectConfigID: pid
            },
            beforeSend: function (ref) {
                $("#subGroupDelete_" + subGroupID).attr("disabled", true);
            },
            complete: function (ref) {
                $("#subGroupDelete_" + subGroupID).attr("disabled", false);
            },
            url: "/ProjectConfig/SubGroupDelete",
            success: function(res) {
                if (res !== null && res !== "") {
                    if (res.success) {
                        App.showTips(res.err,
                            2000,
                            function() {
                                window.location.reload();
                            });
                    } else {
                        App.showTips(res.err,
                            2000,
                            function() {

                            });
                    }
                }
            },
            error: function(res) {
                App.showTips("保存失败，请重试!");
            }
        });
    }
};


var Edit = function () {
    var form = $('#form');

    //保存
    var saveSettings = function() {
        //if (form.validate().form()) {


        $.ajax({
            type: "POST",
            data: {
                projectConfigID: $("#ID").val(),
                name: $("#Name").val()
            },
            url: "/ProjectConfig/UpdateProjectConfigMallGroupNameAsync",
            success: function(res) {
                if (res !== null && res !== "") {
                    if (res.success) {
                        App.showTips(res.err,
                            2000,
                            function() {
                                window.location.reload();
                            });
                    } else {
                        App.showTips(res.err,
                            2000,
                            function() {

                            });
                    }
                }
            },
            error: function(res) {
                App.showTips("保存失败，请重试!");
            }
        });
        // }
    };


    //处理表单
    var handleForm = function() {
        /*var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 30
                }
            },

            messages: {
                Name: {
                    required: "请填写集团项目名称",
                    maxlength: "长度不超过30个字符"
                }
            },

            invalidHandler: function(event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function(element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function(element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function(label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function(form) {
                success.show();
                error.hide();
            }
        });
        */
        //$(".make-switch").bootstrapSwitch();

        $('#btnSave').click(function() {
            saveSettings();
        });
        $("#AddMallSubGroup").click(function () {
            $("#subGroupName_New").val();
            $("#divShowRank").modal("show");
        });
        $("#closeAddSubGroup").click(function () {
            
            $("#divShowRank").modal("hide");
        });
       
        

    };
    var subGroupHandlForm = function() {

      
        
    };
    
    return {
        init: function() {
            handleForm();
            subGroupHandlForm();
            //subGroupEdit();
        }
    };
}();

