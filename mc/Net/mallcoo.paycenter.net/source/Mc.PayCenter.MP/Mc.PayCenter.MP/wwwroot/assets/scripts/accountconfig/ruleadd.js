var ruleAdd = function () {
    var serilizeForm = function () {
        if ($("#ruleName").val() == "") {
            alert("必须输入规则名称");
            return null;
        }
        if ($("#appId").val() == "") {
            alert("必须选择应用");
            return null;
        }
        var paramers = $("div[name=Paramers]");
        var data = {};
        var param = new Array();
        for (var i = 0; i < paramers.length; i++) {
            var name = $(paramers[i]).children().children().children("div.col-md-5").children('input[name=ParamName]').val();
            var id = $(paramers[i]).children().children().children("div.col-md-5").children('input[name=ParamId]').val();
            if (name != '' && id != '') {
                var p = {};
                p.Name = name;
                p.ID = id;
                param.push(p);
            }
        }
        if (param.length === 0) {
            alert("最少添加一个参数");
            return null;
        }
        data.Name = $("#ruleName").val();
        data.App = $("#appId").val();
        data.Id = $("#ID").val();
        data.Paramers = param;
        return data;
    };

    var initform = function () {
        $(document).delegate("a[title=add]", "click", function () {
            var div = $("div[name=Paramers]").first();
            var nDiv = div.clone();
            $("#btn").append(nDiv);
            $("div[name=Paramers]").last().children().children().children('label').html('');
            $("div[name=Paramers]").last().children().children().children().children('a[title=add]').hide();
            $("div[name=Paramers]").last().children().children().children().children('a[title=del]').show();
            $("div[name=Paramers]").last().children().children().children().children('input').val('');
        });
        $(document).delegate("a[title=del]", "click", function () {
            $(this).parent().parent().parent().parent().remove();
        });
        $("#btnSave").click(function () {
            var pdata = serilizeForm();
            if (pdata == null)
                return;
            $.ajax({
                url: 'Add',
                data: pdata,
                type: 'post',
                success: function(res) {
                    if (res != null && res.Code == 1) {
                        $('#modal_tip_body').html("保存成功！");
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.href = '/RouteRule/List';
                        }, 2000);
                    }
                    else {
                        $('#modal_tip_body').html(res.Message);
                        $('#modal_tip').modal('show');
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html('保存失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        });
    }

    return {
        init: function () {
            initform();
        }
    };
}()