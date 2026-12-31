;
///1、需引用Zebra_Dialog.js 和 Zebra_Dialog.css
///2、需引用global.js (invokeAPI)
///
//列表区域高度
var contH = $(window).height() - 80;
var loading = false; //加载状态
var hasData = true;

function getList(isAppend, postData, callback) {
    invokeAPI(url, postData, {
        successCallback: function (res) {
			$('#loadon').hide();
            //loading_submit.close();
            var resData = res.d;
            //往上拉加载更多
            if (isAppend == true) {
                listview(resData, isAppend);
                if (pageCount <= 1) {
                    hasData = false;
                    if (pageIndex == 1) {
                        $('#loadon').text('');
                    }
                } else {
                    if (pageIndex == pageCount) {
                        hasData = false;
                        $('#loadon').text('以上为全部');
                    } else {
                        hasData = true;
                        $('#loadon').html('<span>加载更多></span>');
                    }
                    pageIndex += 1;
                }
                //刷新
            } else {//向下拉刷新
                listview(resData, isAppend);
                if (pageCount <= 1) {
                    hasData = false;
                    pageIndex = 1;
                    $('#loadon').text('');
                } else {
                    if (pageIndex == pageCount) {
                        hasData = false;
                        $('#loadon').text('以上为全部');
                    } else {
                        hasData = true;
                        $('#loadon').html('<span>加载更多></span>');
                    }
                    pageIndex = 2;
                }
            }
            if (typeof callback == 'function') {
                callback();
            }
            // 加载结束
            loading = false;
        },
        errorCallback: function () {
            $('#thelist').html("数据加载失败");
        },
		showLoadingFun:function(){
			$('#loadon').show();
		}
    })
}

// 继续加载
window.addEventListener('scroll',loadonnew,false);
function loadonnew(){
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if(h2>= h1-h-400 && !loading){
        getData(++step);
    }
}
