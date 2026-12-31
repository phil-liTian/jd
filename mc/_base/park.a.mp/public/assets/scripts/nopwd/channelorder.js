var Edit = function () {


    var form = $('#formEdit');

    // 新增、编辑
    var postData = function (type) {
        //if (form.validate().form()) {
        var pageContent = $('.form');
        var mallID = 0;
        var mallName = "";
        if (type == 0) {
            mallID = $("#mallId").val();
            if (mallID == "" || mallID == "0") {
                App.showTips('请选择项目!');
                return;
            }
            // mallName = $(".select2-chosen").text().split('|').length > 1 ? $(".select2-chosen").text().split('|')[1] : "";
            var name = $('#mallId').find('option:selected').text()
            mallName = name.split('|').length > 1 ? name.split('|')[1] : "";

        }
        var model = {},arr = [];
        var flag = true;
        var trList = $("#listOrder tbody tr");
        if (trList.length > 0) {
            // 获取数据
            for (var i = 0; i < trList.length; i++) {
                item = {};
                item.pos = i + 1;//排序
                item.Name = $.trim(trList.eq(i).find('[data-name="Name"]').text());//显示名称
                item.ID = $.trim(trList.eq(i).find('[data-name="ID"]').text());//显示
                arr.push(item);
            }
        }
  
        if (!flag) { return false; }

        App.blockUI(pageContent, false);
        model = {
            MallID: mallID,
            mallName: mallName,
            ID: $("#ID").val() || "",
            AuthOrders: arr,
            type: type
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(model),
            contentType: 'application/json',
            url: mpGlobalUtils.createRequestPath("/NoPwd/DoMallCooEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.e == 'success') {
                    App.showTips(res.e == 'success'? "保存成功！" : res.message, 1500, function () {
                        //window.location.reload();
                        if (res.e == 'success') {
                            location.href = mpGlobalUtils.createPageRoutePath("/NoPwd/Index" + location.search);
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
        //}
    }

    //开始进行排序操作区域
    //置顶
    var ShiftTop = function (obj) {
        //获取第一行序号
        var firstValue = $(obj).parents("tbody").find("tr").eq(0).find('[data-name="RankSort"]').html();
        $(obj).parents("tbody").find("tr").each(function () {//循环所有行
            //如果当前行号大于循环行号 循环行号加1
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) > parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) + 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(firstValue);
        $(obj).parents("tbody").prepend($(obj).parents("tr"));
    }

    //上移
    var ShiftUp = function (obj) {
        var prevValue = $(obj).parents("tr").prev().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();

        $(obj).parents("tr").find('[data-name="RankSort"]').html(prevValue);
        $(obj).parents("tr").prev().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").prev().before($(obj).parents("tr"));
    }

    //下移
    var ShiftDown = function (obj) {
        var nextValue = $(obj).parents("tr").next().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();
        $(obj).parents("tr").find('[data-name="RankSort"]').html(nextValue);
        $(obj).parents("tr").next().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").next().after($(obj).parents("tr"));
    }

    //置底
    var ShiftBotton = function (obj) {
        var lenCount = $("#tblAwards tbody tr").length;
        //获取第最后行序号
        var lastValue = $(obj).parents("tbody").find("tr").eq(lenCount - 1).find('[data-name="RankSort"]').html();
        //循环所有行并将序号减一处理
        $(obj).parents("tbody").find("tr").each(function () {
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) < parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) - 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(lastValue);
        //把最后一行的序号给置底行
        $(obj).parents("tbody").append($(obj).parents("tr"));
    }
    //结束进行排序操作区域

    var handle = function () {
        
        $('#btnSave').click(function () {
            var $this = $(this), type = $this.attr("data-type");
            postData(type);
        });


    }

    return {
        //main function to initiate the module
        init: function () {
            handle();

        },
        ShiftTop: ShiftTop,
        ShiftBotton: ShiftBotton,
        ShiftUp: ShiftUp,
        ShiftDown: ShiftDown,
    };

}();