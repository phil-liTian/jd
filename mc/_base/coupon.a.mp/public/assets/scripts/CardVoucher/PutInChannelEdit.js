var PicEdit = function () {
    var form = $('#formInfo');

    var save = function () {

        var formJson = postData();

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: "picformInfo=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/api/coupon/CardVoucher/PostPutInChannelEdit",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#modal_tip_body').html(res.code == 1 ? "保存成功！" : res.message);
                    $('#modal_tip').modal('show');
                    
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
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

    //获取要保存的数据
    var postData = function () {
        var formJson = $('#formInfo').serializeObject();

        //项目ID处理
        if (formJson.MallIDList != null && formJson.MallIDList != "") {
            var mallIDList = formJson.MallIDList.split(",");
            formJson.MallIDList = [];
            for (var i = 0; i < mallIDList.length; i++) {
                if (Tools.isPositiveNum(mallIDList[i])) {
                    formJson.MallIDList.push(mallIDList[i]);
                }
            }
        }

        return formJson;
    }

    var handleForm = function () {


        $('#btnSave').click(function () {
            save();
        });



        isAdd = false;
    }

    return {
        init: function () {
            handleForm();
        }
    };
}();