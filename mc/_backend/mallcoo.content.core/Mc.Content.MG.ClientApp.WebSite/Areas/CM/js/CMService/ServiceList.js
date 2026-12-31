var type = false;
var loading = false; //加载状态
var pageIndex = 1;
var ServiceList = {
    getList: function (type, isAppend = false, click = false) {
        if (!!Tools.GetParam("type") && Tools.GetParam("type") == 1 && !click) {//点击的时候不进来
            type = true;
            $("#true").addClass("cur");
            $("#false").removeClass("cur");
        }
        if (!isAppend) {//切换时先清除后面再加载，防止没数据时展示切换前数据
            $('#ServiceList').html("");
        }
        var Data = {
            mallID: Tools.GetParam("mallID"),
            isComplete: type,
            pageIndex: pageIndex,
            pageSize:10
        };
        loading = true;
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetServiceList",
            success: function (res) {
                if (res.m == 1) {
                    var html = serviceListTemp(res.result);
                    if (isAppend) {
                        $('#ServiceList').append(html);

                    } else {
                        $('#ServiceList').html(html);
                    }
                    if (res.result.length > 0 && res.result.length < 10) {
                        var allData = "<p style='margin-top:10px; text-align:center'>以上为全部</p>"
                        $('#ServiceList').append(allData);
                    } else if (res.result.length == 0 && pageIndex == 1) {
                        var noData = "<p style='margin-top:20px; text-align:center'>暂无数据</p>"
                        $('#ServiceList').append(noData);
                    }
                    loading = false;
                    pageIndex += 1;
                }
                
            },
            error: function (res) {

            }
        });

    },
    

}
// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        ServiceList.getList(type,true);
    }
}
window.addEventListener('scroll', loadonnew, false);


$(function () {
    ServiceList.getList(false);
    $(".dis_box a").click(function () {
        pageIndex = 1;
        $(this).addClass("cur").siblings().removeClass("cur");
        type = $(this).attr("id");
        ServiceList.getList(type,false,true);
    })
    
})
