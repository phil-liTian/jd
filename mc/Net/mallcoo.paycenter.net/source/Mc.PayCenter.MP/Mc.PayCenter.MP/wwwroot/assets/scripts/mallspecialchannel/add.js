var mallSpecialAdd = function () {
    /**
     * 验证表单
     *  
     */
    var validateForm = function () {
        if ($("#mallId").val() == "0") {
            alert("请选择商场");
            return false;
        }
        return true;
    }
    /**
     * 序列化表单，生成提交数据
     * @returns {} 
     */
    var serilizeForm = function () {
        var model = {};
        var mall = $("#mallId").val().split('\'');
        model.ID = mall[0];
        model.MallName = mall[1];
        model.Createtime = $("#CreateTime").val();
        model.SpecialChannels = [];
        var channels = $("input[name=AllowChannels]:checked");
        for (var i = 0; i < channels.length; i++) {
            model.SpecialChannels.push($(channels[i]).val());
        }
        return model;
    }

    var save = function () {
        if (!validateForm()) {
            return;
        }
        var postData = serilizeForm();
        debugger;
        $.ajax({
            url: '/MallSpecialChannel/Add',
            data: postData,
            type: 'post',
            success: function (res) {
                if (res != null && res.Code == 1) {
                    $('#modal_tip_body').html("保存成功！");
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.href = '/MallSpecialChannel/List';
                    }, 2000);
                }
                else {
                    $('#modal_tip_body').html(res.Message);
                    $('#modal_tip').modal('show');
                }
            }
        });
    }
    var handForm = function () {
        $("#btnSave").click(function () {
            save();
        });
    }
    return {
        init: handForm
    }
}()