var mallChannel= function() {
    var init= function() {
        $('#mallSelect').change(function() {
            //todo 调用后台，获取支付方式
            var mall = $(this).val();
            //var ary = mall.split(',');
            //var mallId = ary[0];
            //var mallName = ary[1];
            //$("#mallId").val(mallId);
            //$("#mallName").val(mallName);
            $.ajax({
                type: 'post',
                url: '/MallPayChannel/ReNameChannels',
                data: { mallid: mall },
                success: function(res) {
                    if (res.Code == 1) {
                        $("#channelSelect").html('');
                        var html = '';
                        for (var i = 0; i < res.Data.length; i++) {
                            html += '<option value="' + res.Data[i].EnumValue + '">[' + res.Data[i].EnumValue + ']|' + res.Data[i].DetailName + '</option>';
                        }
                        $("#channelSelect").html(html);
                    }
                }
            });
        });
        $("input[name=Description]").each(function (i) {
            var len = 15 - $(this).val().length;
            if (len < 0)
                len = 0;
            $(this).next().children('span').text(len);
        });
        $(document).delegate("input[name=Description]", 'keyup', function () {
            debugger;
            var len = 15 - $(this).val().length;
            if (len < 0)
                len = 0;
            $(this).next().children('span').text(len);
        });
        //$(document).delegate('#channelSelect', 'change', function() {
        //    var channel = $(this).val();
        //    var ary = channel.split(',');
        //    var channelVal = ary[0];
        //    var channelName = ary[1];
        //    $("#channel").val(channelVal);
        //    $("#channelName").val(channelName);
        //});
    }
    return {
        init: function() {
            init();
        }
    }
}()