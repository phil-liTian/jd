//列表区域高度
var contH = $(window).height() - 80;

// 列表内容
var myScroll, myH, pullDownEl = document.getElementById('pullDown');
pullDownOffset = pullDownEl.offsetHeight;
pullUpEl = document.getElementById('pullUp');
pullUpOffset = pullUpEl.offsetHeight;

var name = null, hasData = true;

function getList(isAppend, fn, postData, callback) {
    $.ajax({
        type: "POST",
        data: postData,
        url: url,
        success: function (res) {
            var pageCount = res.count % postData.ps == 0 ? res.count / postData.ps : parseInt(res.count / postData.ps) + 1;
            //往上拉加载更多
            if (isAppend == true) {
                listview(res.d, true);
                //if (pageCount == postData.pi) {
                //    hasData = false;
                //    $('#pullUp').hide();
                //}
                if (!(res.d.length > 0)) {
                    hasData = false;
                    $('#pullUp').hide();
                }
                getPI(++postData.pi);
            } else {//向下拉刷新
                listview(res.d)
                //当 当前总页数大于1时，初始化pi为2
                if (pageCount <= 1) {
                    hasData = false;
                    getPI(1);
                    $('#thelist .nodata').show();
                    $('#pullUp').hide();
                }
                else {
                    $('#pullUp').show();
                    hasData = true;
                    getPI(2);
                }
            }
            if (typeof callback == 'function') {
                callback();
            }
            $("img.lazy").lazyload({
                container: $('#wrapper')
            });
            //初次加载list实例化控件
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
            $('#wrapper').trigger('scroll');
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
            } else if (hasData && $(pullUpEl).data('status') == 1 && this.y < this.maxScrollY + 35) {
                $(pullUpEl).data('status', 0);
                // 下拉更多
                pullUpAction();
            }
        },
        onScrollEnd: function () {
            $('#wrapper').trigger('scroll');
            if (pullDownEl.className.match('flip')) {
                pullDownEl.className = 'loading';
                pullDownEl.querySelector('.pullDownLabel').innerHTML = '加载中';
                pageIndex = 1;
                // 刷新
                pullDownAction();
            }
            if (hasData && $(pullUpEl).data('status') == 1 && this.y < this.maxScrollY + 35) {
                $(pullUpEl).data('status', 0);
                // 下拉更多
                pullUpAction();
            }
        }
    });
    setTimeout(function () { document.getElementById('wrapper').style.left = '0'; }, 800);
}
document.addEventListener('ontouchmove', function (e) { e.preventDefault(); }, false);