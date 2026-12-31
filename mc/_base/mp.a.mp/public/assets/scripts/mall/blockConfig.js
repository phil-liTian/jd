var Config = function () {

    var saveBlockConfig = function () {

        var rqData = "mallID=" + Tools.GetParam('mallID') + getBlockListData();
        var pageContent = $('#tblBlock');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/EditBlockList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m == 1 ? "保存成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var getBlockListData = function () {
        var blockListData = "";
        var dataArray = [];

        if ($("#tblBlock tbody tr").length > 0) {
            $("#tblBlock tbody tr").each(function (i) {
                var info = {};
                var objInputs = $(this).find("input");
                info.ID = objInputs.eq(0).val();
                info.Name = objInputs.eq(1).val();
                info.Description = objInputs.eq(2).val();
                //info.Tag = objInputs.eq(2).val();
                //var selector = $(this).find("select");
                //if (selector != null && selector.length > 0) {
                //    info.IsHavePark = selector[0].value;
                //}
                dataArray.push(info);
            });

            blockListData = "&blockdata=" + encodeURIComponent(JSON.stringify(dataArray));
        }
        return blockListData;
    }

    //添加街区
    var addBlock = function () {
        var str = '<tr>'
                + '<td data-name="ID"><input type="text" class="form-control input-xsmall" value="" name="blockID" autocomplete="off"></td>'
                + '<td data-name="Name" ><input type="text" class="form-control input-small" value="" name="blockName" autocomplete="off"></td>'
                + '<td data-name="Description"><input type="text" class="form-control input-large" value="" name="blockDescription" autocomplete="off"></td>'
                + '<td><a class="btn btn-danger" onclick="delBlock(this)"><i class="icon-minus icon-white"></i>删除街区</a></td></tr>';
        $("#tblBlock tbody").append(str);
    }

    //删除街区
    var delBlock = function (obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }


    var handle = function () {

        $("#btnSave").click(function () {
            saveBlockConfig();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();

            window.addBlock = addBlock;
            window.delBlock = delBlock;
        }

    };

}();