var OPLogList = function () {
    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            type: $("#ddl_Type").val() == "" ? 0 : $("#ddl_Type").val(),
            tablename: $("#ddl_TableName").val() == "" ? 0 : $("#ddl_TableName").val(),
            jsFunc: "OPLogList.searchList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OPLog/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var diffUsingJS = function(viewType) {
        "use strict";
        var byId = function (id) { return document.getElementById(id); },
            base = difflib.stringAsLines(byId("baseText").value),
            newtxt = difflib.stringAsLines(byId("newText").value),
            sm = new difflib.SequenceMatcher(base, newtxt),
            opcodes = sm.get_opcodes(),
            diffoutputdiv = byId("diffoutput");
            diffoutputdiv.innerHTML = "";

       
       

        diffoutputdiv.appendChild(diffview.buildView({
            baseTextLines: base,
            newTextLines: newtxt,
            opcodes: opcodes,
            baseTextName: "修改前",
            newTextName: "修改后",
            viewType: viewType
        }));
    }

    var ShowTextView = function (id) {
       
        $("#" + id).closest('tr').addClass("success");
        $($("#" + id).closest('tr').siblings()).removeClass("success");

        $.ajax({
            type: "POST",
            url: "/OPLog/GetData",
            data: "id=" + id + "",
            dataType: "json",
            success: function (response) {
                $('#baseText').val(response.sbefore);
                $('#newText').val(response.safter);
                diffUsingJS(0);
                $("#divData").show();
            }
        });
       
    }

    var handleForm = function () {
        searchList();
    }

    return {
        init: function () {
            handleForm();
        },
        searchList: searchList,
        ShowTextView: ShowTextView,
        diffUsingJS: diffUsingJS


    }
}();