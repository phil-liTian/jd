;
//列表区域高度
var contH = $(window).height() - 80;
var loading = false; //加载状态
var hasData = true;

function getList(isAppend, fn, postData, callback) {
    var loading_submit = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });

    invokeAPI(url, postData, {
        method: "post",
        successCallback: function (res) {
            loading_submit.close();
            var resData = res.d;
            //往上拉加载更多
            if (isAppend == true) {
                listview(resData, true);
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
                        $('#loadon').html('<span>加载中</span>');
                    }
                    pageIndex += 1;
                }
                //刷新
            } else {//向下拉刷新
                listview(resData, true);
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
                        $('#loadon').html('<span>加载中</span>');
                    }
                    pageIndex = 2;
                }
            }
            if (typeof callback == 'function') {
                callback();
            }
            if (fn) {
                fn();
                display(".shadowlayer");
                return false;
            }
            // 加载结束
            loading = false;
        },
        errorCallback: function () {
            $('#thelist').html("数据加载失败");
        }
    })
}

// 继续加载
window.addEventListener('scroll', loadonnew, false);
function loadonnew(e) {
    var h = document.documentElement.clientHeight;
    var h1 = parseInt($('#thelistWrap').height());;
    var h2 = document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        getData();
    }
}
