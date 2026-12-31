var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mgroupID=" + $('#mgroupID').val();
        rqData += "&exportexceltype=" + $('#exportexceltype').val();
        rqData += "&exportintimestart=" + $('#exportintimestart').val();
        rqData += "&exportintimeend=" + $('#exportintimeend').val();
        rqData += "&exportexcelstatus=" + $('#exportexcelstatus').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Export/ExportExcelGroupListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }


    //处理表单
    var handleForm = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    //下载文件
    var downloadFile = function (id) {
        /*        var httpRequest = new XMLHttpRequest();//第一步：建立所需的对象
                httpRequest.open('GET', downloadUrl, true);//第二步：打开连接  将请求参数写在url中  ps:"./Ptest.php?name=test&nameone=testone"
                httpRequest.send();//第三步：发送请求  将请求参数写在URL中
                *//**
         * 获取数据后的处理程序
         *//*
       httpRequest.onreadystatechange = function () {
           if (httpRequest.readyState == 4 && httpRequest.status == 200) {
           } else {
               App.showTips('下载失败，请重试!');
           }
       };*/
        window.open("/Export/DownLoadFile?id=" + id);
    }


    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.downloadFile = downloadFile;
        }
    };
}();