var List = function () {


    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallID : $("#mallID").val(),
            type : $("#selOpeType").val(),
            tableName: $("#txt_tablename").val(),
            operatingName: $("#txt_operatingName").val(),
            operatingTimeBegin: $("#txt_TimeBegin").val(),
            operatingTimeEnd: $("#txt_TimeEnd").val(),
            jsFunc: "List.searchList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/OpeLog/ListView",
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
    };


    var ShowTextView = function (id) {

        $("#"+id).closest('tr').addClass("success");
        $($("#"+id).closest('tr').siblings()).removeClass("success");
   
        $.ajax({
            type: "POST",
            url: "/OpeLog/GetData",
            data: "id="+id+"",
            dataType: "json",
            success: function (response) {
                var myJson = response.Rows;
                $('#jsonData').text(JSON.stringify(eval('(' + myJson + ')'), undefined, 2));
                $("#divData").show();
            }
        });
       
    }
    

    //初始化
    var handleForm = function () {
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $("#btnSearch").click(function () {
            searchList();
        });
       
        searchList();
    };

  
    return {
        init: function () {
            handleForm();           
        },        
        searchList: searchList,
        ShowTextView: ShowTextView
  
    }
}();