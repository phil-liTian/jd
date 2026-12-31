// 列表内容
var myScroll,
    pullDownEl = document.getElementById('pullDown');
pullDownOffset = pullDownEl.offsetHeight;
pullUpEl = document.getElementById('pullUp');
pullUpOffset = pullUpEl.offsetHeight;

var pageIndex = PageIndex, pageSize = pageSize;
var hasData = false;
var type = 1;

loaded();
getList(false, null);

function getList(isAppend, target, fn) {
    var postData = {
        pageIndex: pageIndex,
        pageSize: pageSize
    };

    $.ajax({
        type: "POST",
        data: postData,
        url: "/" + _mid + "/User/NoticeGetListV2",
        success: function (res) {
            var idx1 = res.indexOf('<i>');
            var idx2 = res.indexOf('</i>');
            var pageCount = res.substring(idx1 + 3, idx2);
            res = res.substring(idx2 + 4);
            // 下拉加载更多
            if (isAppend == true) {
                if (res.indexOf("暂无数据") > 0) {
                    hasData = false;
                    $('#pullUp').hide();
                } else {
                    $('#thelist').append(res);
                    hasData = true;
                    pageIndex += 1;
                    $('#pullUp').show();
                }
                // 刷新
            } else {
                $('#thelist').html(res);
                if (res.indexOf("暂无数据") > 0) {
                    hasData = false;
                    $('#pullUp').hide();
                    pageIndex = 1;
                    $('#thelist .nodata').show();
                } else {
                    hasData = true;
                    $('#pullUp').show();
                    pageIndex = 2;
                }

                // 单页 隐藏pullup
                if (pageCount == 1) {
                    $('#pullUp').hide();
                    hasData = false;
                }
            }

            // 头部删除按钮控制
            flagEdit = true;
            $('#editmeg').html("编辑");
            // 底部操作隐藏
            $("#operT").hide();
            initMess();

            if (fn) {
                fn();
                return false;
            }
            myScroll.refresh();
        },
        error: function (res) {
            $('#thelist').html("数据加载失败");
        }
    });
}

//向下滑动
function pullDownAction() {
    getList(false, null);
}

//向上滑动
function pullUpAction() {
    getList(true, null);
}


function loaded() {
    myScroll = new iScroll('wrapper', {
        useTransition: true,
        topOffset: pullDownOffset,
        onRefresh: function () {
            if (pullDownEl.className.match('loading')) {
                pullDownEl.className = '';
                pullDownEl.querySelector('.pullDownLabel').innerHTML = '向下拉动可以刷新';
            }
            if ($(pullUpEl).data('status') == 0) {
                $(pullUpEl).data('status', 1);
            }
        },
        onScrollMove: function () {
            if (this.y > 5 && !pullDownEl.className.match('flip')) {
                pullDownEl.className = 'flip';
                pullDownEl.querySelector('.pullDownLabel').innerHTML = '松开可以刷新';
                this.minScrollY = 0;
            } else if (this.y < 5 && pullDownEl.className.match('flip')) {
                pullDownEl.className = '';
                pullDownEl.querySelector('.pullDownLabel').innerHTML = '向下拉动可以刷新';
                this.minScrollY = -pullDownOffset;
            } else if (hasData && $(pullUpEl).data('status') == 1 && this.y < (this.maxScrollY + 35)) {
                $(pullUpEl).data('status', 0);
                // 下拉更多
                pullUpAction();
            }
        },
        onScrollEnd: function () {
            if (pullDownEl.className.match('flip')) {
                pullDownEl.className = 'loading';
                pullDownEl.querySelector('.pullDownLabel').innerHTML = '加载中';
                pageIndex = 1;
                // 刷新
                pullDownAction();
            }
            if (hasData && $(pullUpEl).data('status') == 1 && this.y < (this.maxScrollY + 35)) {
                $(pullUpEl).data('status', 0);
                // 下拉更多
                pullUpAction();
            }
        }
    });
    setTimeout(function () { document.getElementById('wrapper').style.left = '0'; }, 500);
}


function initMess() {

    //点击多选按钮切换
    $(".mulradiobox i").bind("click", function () {
        if ($(this).hasClass('icon-sinradio')) {
            $(this).removeClass('icon-sinradio').addClass('icon-multipleradio');
        }
        else {
            $(this).removeClass('icon-multipleradio').addClass('icon-sinradio');
        }
    })

    // 划动显示删除按钮
    $(".messlist li a").bind("swipeLeft", function (event) {
        var $this = $(this);
        $this.css({ 'left': '-65px' });
    }).bind("swipeRight", function (event) {
        var $this = $(this);
        $this.css({ 'left': '-10px' });
    })
}

// 阻止浏览器的默认事件
document.addEventListener('touchmove', function (event) {
    event.preventDefault();
}, true);


//点击编辑 --- 标记已读、删除
var flagEdit = true;
$('#editmeg').bind("click", function (e) {
    var click = 'ontouchend' in document ? 'tap' : 'click';
    if (flagEdit) {
        $(this).html('完成');
        flagEdit = false;
        $(".messlist li a").css({ "left": '30px' });
        // 底部操作显示
        $("#operT").show();
    }
    else {
        $(this).html('编辑');
        flagEdit = true;
        $(".messlist li a").css({ "left": '-10px' });
        // 底部操作隐藏
        $("#operT").hide();
    };
})
