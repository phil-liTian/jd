(function ($) {
    $.fn.serializeJson = function () {
        var serializeObj = {};
        $(this.serializeArray()).each(function () {
            serializeObj[this.name] = this.value;
        });
        return serializeObj;
    };
})(jQuery);

var methodinfo = {};
var $btn;
var config = function() {
    $(document).on('click', ".addmethod", function () {
        $btn = $(this);
        document.getElementById("formMethod").reset();
        $('#divShowMethod').modal('show');
    });

    $(document).on('click', '.editmethod', function () {
        $btn = $(this);
        methodinfo = $.parseJSON($btn.parent().find('input').val());
        $('#RelativeUrl').val(methodinfo.RelativeUrl);
        $('#Method').val(methodinfo.Method);
        $('#MethodType').val(methodinfo.MethodType);
        $('#InterfaceType').val(methodinfo.InterfaceType);
        $('#PostData').val(methodinfo.PostData);
        $('#ContentType').val(methodinfo.ContentType);
        $('#HttpEncoding').val(methodinfo.HttpEncoding);
        $('#Headers').val(methodinfo.Headers);
        $('#TimeOut').val(methodinfo.TimeOut);
        $('#FailRetry').val(methodinfo.FailRetry);
        $('#Description').val(methodinfo.Description);
        $('#divShowMethod').modal('show');
    });

    $(document).on('click', 'button[name="ChangeStatus"]', function () {
        methodinfo = $.parseJSON($(this).parent().find('input').val());
        if (methodinfo.Status == 1) {
            methodinfo.Status = 0;
            $(this).html('<i class="icon-trash"></i>启用');
        }
        else {
            methodinfo.Status = 1;
            $(this).html('<i class="icon-trash"></i>禁用');
        }
        $(this).parent().find('input').val(JSON.stringify(methodinfo))
    });

    //删除
    $(document).on('click', '.btndel', function () {
        var tr = $(this).parent().parent();
        tr.remove();
    });

    $(document).on('click', "#btnConfirm", function () {
        methodinfo.RelativeUrl = $('#RelativeUrl').val();
        methodinfo.Method = $('#Method').val();
        methodinfo.MethodType = $('#MethodType').val();
        methodinfo.InterfaceType = $('#InterfaceType').val();
        methodinfo.PostData = $('#PostData').val();
        methodinfo.ContentType = $('#ContentType').val();
        methodinfo.HttpEncoding = $('#HttpEncoding').val();
        methodinfo.Headers = $('#Headers').val();
        methodinfo.TimeOut = parseInt($('#TimeOut').val());
        methodinfo.FailRetry = $('#FailRetry').val();
        methodinfo.Description = $('#Description').val();

        $btnparent = $btn.parent();
        if ($btn.hasClass('addmethod')) {
            $('#defaultTr').remove();
            var tr = '<tr>';
            tr += '<td style="text-align: left" class="descriptiontd">' + methodinfo.Description + '</td>';
            tr += '<td style="text-align: left" class="methodtd">' + methodinfo.Method + '</td>';
            tr += '<td style="text-align: left" class="methodtypetd">' + (methodinfo.MethodType == 0 ? '停车' : '缴费') + '</td>';
            tr += '<td style="text-align: left" class="interfacetypetd">' + (methodinfo.InterfaceType == 0 ? 'HttpGet' : 'HttpPost') + '</td>';
            tr += '<td style="text-align: left" class="contenttypetd">' + methodinfo.ContentType + '</td>';
            tr += '<td style="text-align: left" class="httpencodingtd">' + methodinfo.HttpEncoding + '</td>';
            tr += '<td style="text-align: left" class="timeouttd">' + methodinfo.TimeOut + '</td>';
            tr += '<td style="text-align: left"><button type="button" class="editmethod btn default btn-xs purple"><i class="icon-edit"></i>编辑</button>';
            tr += '<button type="button" name="ChangeStatus" class="btn default btn-xs purple"><i class="icon-trash"></i>禁用</button>';
            tr += '<button type="button" class="btndel btn default btn-xs purple"><i class="icon-trash"></i>删除</button>';
            tr += "<input type='hidden' name='methodinfo' value='" + JSON.stringify(methodinfo) + "' />";
            tr += '</td></tr>';
            //console.log(tr)
            $('#methodListBody').append(tr);
        }
        else {
            $btnparent.siblings('.descriptiontd').text(methodinfo.Description);
            $btnparent.siblings('.methodtd').text(methodinfo.Method);
            $btnparent.siblings('.methodtypetd').text(methodinfo.MethodType == 0 ? '停车' : '缴费');
            $btnparent.siblings('.interfacetypetd').text(methodinfo.InterfaceType == 0 ? 'HttpGet' : 'HttpPost');
            $btnparent.siblings('.contenttypetd').text(methodinfo.ContentType);
            $btnparent.siblings('.httpencodingtd').text(methodinfo.HttpEncoding);
            $btnparent.siblings('.timeouttd').text(methodinfo.TimeOut);
            $btn.parent().find('input').val(JSON.stringify(methodinfo));
        }

        $('#divShowMethod').modal('hide');
    });

    $(document).on('click', '#btnSave', function () {
        //var interfaceConfig = $('#formParkFee').serializeJson();
        var interfaceConfig = {};
        interfaceConfig.ID = $('#ID').val();
        interfaceConfig.MallID = $('#mallID').val();
        interfaceConfig.PID = $('#PID').val();
        interfaceConfig.MappingMallID = $('#MappingMallID').val();
        interfaceConfig.AssemblyName = $('#AssemblyName').val();
        interfaceConfig.ParkFeeSupplier = $('#ParkFeeSupplier').val();
        interfaceConfig.FindCarSupplier = $('#FindCarSupplier').val();
        interfaceConfig.NotifyPerson = $('#NotifyPerson').val();
        interfaceConfig.PreConfig = $('#PreConfigForm').serializeJson();
        interfaceConfig.ProConfig = $('#ProConfigForm').serializeJson();
        interfaceConfig.FuseConfig = $('#FuseConfigForm').serializeJson();
        interfaceConfig.MethodConfigs = [];
        $('input[name="methodinfo"]').each(function () {
            interfaceConfig.MethodConfigs.push($.parseJSON($(this).val()));
        });
        //console.log(interfaceConfig);
        if ($.trim(interfaceConfig.AssemblyName) == "") {
            alert("请把配置填写完整再保存！");
            return;
        }
        $.ajax({
            type: "POST",
            data: {
                formData: encodeURIComponent(JSON.stringify(interfaceConfig))
            },
            url: mpGlobalUtils.createRequestPath("/Config/DoEdit?mallID=" + interfaceConfig.MallID),
            success: function (res) {
                if (res && res.m == 1) {
                    alert("保存成功");
                    window.location.reload();
                } else {
                    alert("保存失败,原因：" + res.e);
                }
            },
            error: function(res) {}
        });
    });

    $(document).on('click', '.clonemethod', function () {
        var mapMallID = $('#MappingMallID').val();
        if (mapMallID == '' || mapMallID == '0') {
            return;
        }

        if(confirm("你确认要克隆MallID为"+mapMallID+" 项目的接口配置吗？"))
        {
            $.ajax({
                type: "POST",
                data: {
                   mallID: $('#mallID').val(),
                   mapMallID: mapMallID, 
                   pid: $('#PID').val(), 
                   mapMallIDStr: mapMallID,
                },
                url: mpGlobalUtils.createRequestPath("/Config/DoClone?mallID=" + $('#mallID').val()),
                success: function (res) {
                    if (res && res.m == 1) {
                        alert("克隆成功");
                        window.location.reload();
                    } else {
                        alert("克隆失败,原因：" + res.e);
                    }
                },
                error: function(res) {
                }
            });
        }
    });

    //更新服务名称
    $(document).on('click', '.updateName', function () {
    
        if (confirm("你确认要更新缓存吗？")) {
            $.ajax({
                type: "POST",
                data: {},
                url: mpGlobalUtils.createRequestPath("/Config/UpdateAssemblyName?mallID=" + $('#mallID').val()),
                success: function (res) {
                    if (res && res.m == 1) {
                        alert("更新成功");
                        window.location.reload();
                    } else {
                        alert("更新失败,原因：" + res.e);
                    }
                },
                error: function(res) {
                }
            });
        }
    });
    return {
        //main function to initiate the module
        init: function () {
        },
    };
}();
