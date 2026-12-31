var Edit = function () {
    var form = $('#formInfo');
        
    //编辑修改
    var modifyOperation = function () {
        var formJson = form.serializeObject();
        console.log(formJson);
        var Products = [];
        $("input[type='checkbox'][name='Products']").each(function () {
            if ($(this).is(":checked")) {
                Products.push($(this).val());
            }
        });
        formJson.Products = Products;
        formJson.ID = $("#ID").val();
        formJson.AreaName = $("#AreaID").val() == "" ? "" : $("#AreaID  option:selected").text().trim();
        formJson.CityAreaID = $("#AreaID").val() != 3 ? "" : $("#CityAreaID").val();
        formJson.CityAreaName = $("#AreaID").val() != 3 ? "" : ($("#CityAreaID").val() == "" ? "" : $("#CityAreaID option:selected").text());
        formJson.ProjectTypeName = $("input[name='ProjectTypeID']:checked").data("name");
        formJson.ProjectLevelName = $("input[name='ProjectLevelID']:checked").data("name");

        var postData = {
            param: formJson
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Operation/ModifyOperation",
            success: function (res) {
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        setTimeout(function () {
                            JumpUrl("/Operation/List");
                        });
                    })
                } else {
                    App.showTips("保存失败");
                }

            },
            error: function (res) {
                App.showTips("保存失败，" + res.responseText);
            }
        });
      
    };

    function LossTypeShowHide() {
        if ($("#LossTypeID").val() == "0") {
            $("#LossType").show();
        } else {
            $("#LossType").hide();
            $("#LossType").val("");
        }
    }

    /* 初始加载 */
    var handForm = function () {
        /* 日期选择控件初始化 */
        $(".txt_data").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });
        $('#btnSave').click(function () {
            modifyOperation();
        });

        $('#AreaID').change(function () {
            if ($("#AreaID").val() == "3") {
                $("#cityArea").show();
            } else {
                $("#cityArea").hide();
            }

        });
        $('#LossTypeID').change(function () {
            LossTypeShowHide();
        });

        $("#txt_Product").select2();
        $("#Senior_Product").select2();
    };

    return {
        init: function () {
            handForm();
            LossTypeShowHide();
        },
        modifyOperation: modifyOperation,

    }
}();