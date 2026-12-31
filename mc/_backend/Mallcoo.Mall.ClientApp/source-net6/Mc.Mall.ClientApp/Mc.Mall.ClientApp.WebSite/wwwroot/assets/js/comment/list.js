//;
//var pageIndex = 1, pageSize = 10;
//var hasData = true;
//var pageCount = 1;

//var postData = {
//    MallID: $mid,
//    CommentType: 1,
//    RID: _rid,
//    pageIndex: pageIndex,
//    pageSize: pageSize
//};

//var url = "Comment/GetList";

//getList(false, postData);


;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
getData(pageIndex);

// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        getData();
    }
}
window.addEventListener('scroll', loadonnew, false);

// 填充数据
function getData() {
    if (over) {
        return false;
    }
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid,
        CommentType: 1,
        RID: _rid,
        pageIndex: pageIndex,
        pageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "Comment/GetList", postData, {
        successCallback: function (res) {
            var str = '';
            var result = res.d.List;
            if (pageIndex != 1) {
                // 最后一页
                if (result != null && result.length < pageSize) {
                    over = true;
                    $('#loadmsg').html('以上为全部');
                    if (result.length == 0) {
                        return;
                    }
                }
                else {
                    $('#loadmsg').html('<span>正在加载中...</span>');
                }
            }
            pageIndex += 1;
            if (result != null && result.length > 0) {
                for (var i = 0; i < result.length; i++) {

                    var imgAvatar = user_global.getAvatar(result[i].UserAvatar, 100, 100);
                    var strAvatar = '';
                    if (!util.isNullOrEmpty(imgAvatar)) {
                        strAvatar = '<span class="comm-per-Pic" style="background-image:url(' + imgAvatar + ')"></span>';
                    }
                    else {
                        strAvatar = '<span class="comm-per-Pic pic-default"></span>';
                    }

                    str += '<div class="comment_box"><div class="headPortrait">' + strAvatar +
                        '</div><div class="comment_content"><div class="inner clearfixed">' +
                        '<span class="userName">' + result[i].UserName + '</span><span class="comment_time">' +
                        '<i class="Sicon-time"></i>' + util.dateSlotFromat(result[i].CommentTime) + '</span></div>' +
                        '<p class="comment_info font14">' + result[i].Content + '</p>';
                    var strImg = result[i].Photo;
                    if (!util.isNullOrEmpty(strImg)) {
                        str += '<p class="uploadImg clearfixed">';
                        arrImg = strImg.split(',');
                        for (var j = 0; j < arrImg.length - 1; j++) {
                            str += '<span><img src="' + util.formatImgUrl(arrImg[j], 160, 160, 1) + '" data-img="' + util.formatImgUrl(arrImg[j], 750, 750) + '" alt=""></span>';
                        }
                        str += '</p>';
                    }
                    if (result[i].IsReply) {
                        str += '<div class="comment_reply_list"><h5>回复:</h5><p class="font14">' + result[i].ReplyContent + '</p></div>';
                    }
                    str += '</div></div>';
                }
            }
            else {
                str += "<div class=\"nodata\">暂无数据</div>";
            }
            $('#thelist').append(str);
            function showPic(elm, type) {
                type = type == undefined ? true : type;
                $(elm).on('click', '[data-img]', function () {
                    $('body').css('overflow', 'hidden');
                    var img = type ? $(this).closest(elm).find('[data-img]') : $(this);
                    var idx = img.index(this);
                    var html = '<div class="swiper-container mcPicShow" style="position:fixed;left:0;top:0;z-index:999;height:100%;width:100%;background:#000;"><div class="swiper-wrapper">';

                    img.each(function () {
                        html += '<div class="swiper-slide"><div class="swiper-zoom-container"><img data-src="' + this.getAttribute('data-img') + '" class="swiper-lazy"><div class="swiper-lazy-preloader"></div></div></div>';
                    })
                    if (type && img.length > 1) { html += '</div><div class="swiper-pagination swiper-pagination-white" style="text-align:center !important;"></div></div>'; }
                    $('body').append(html);
                    // 初始化
                    var swiper = new Swiper('.mcPicShow', {
                        zoom: true,
                        lazyLoading: true,
                        pagination: '.swiper-pagination',
                        initialSlide: idx   // 初始化高亮索引
                    });
                });
                $(document).on('click', '.mcPicShow', function () {
                    $('body').css('overflow', 'auto');
                    $('.mcPicShow').remove();
                });
            }
           if(!res.d.IsComment){
               $("#btnComment").attr("style","display:none;");
            }else{
               $("#btnComment").attr("style","display:block;");
            }

            showPic('.uploadImg');
            // 加载结束
            loading = false;
        },
        showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
        hideLoadingFun: function () { $('#loadmsg').html(''); }
    })
}

$(document).tapDelegate("#btnComment", function () {
    if (util.isNullOrEmpty(global.getToken())) {
        ui_ctrl.mcDialog("请先登录", "确定", function () {
            app.gotoPage($LoginUrl);
        }, "取消");
    }
    else {
        window.location = $SiteDomain + _mid + '/Comment/add?rid=' + util.getQueryString('rid');
    }
});
