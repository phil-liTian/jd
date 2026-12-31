//优惠活动的分享
function PAShare(data) {
    //分享
    if (util.isNullOrEmpty(data.ShareTitle)) {
        data.ShareTitle = data.Name;
    }
    if (util.isNullOrEmpty(data.ShareContent)) {
        data.ShareContent = data.SubTitle;
    }
    if (util.isNullOrEmpty(data.SharePhoto)) {
        data.SharePhoto = data.Photo;
    }
    $mcShare.Title = data.ShareTitle;
    $mcShare.Content = data.ShareContent;
    $mcShare.Image = util.formatFullImgUrl(data.SharePhoto, 200, 200, 3);
    //去掉_type，不然有可能会导致页面打开有问题
    var regUrl = new RegExp("(\\?|\\&)_type=\\d{1}", "gi");
    var pathName = window.location.pathname;
    $mcShare.URL = window.location.href.replace(regUrl, "").replace(pathName + "&", pathName + "?");
    if ($IsFromMp) {
        mcWeiXinShare.wxShareMsg();
    }
    initHeaderRightAppShareHeader();
    mcShareObj.init($mcShare || {});//底部分享栏组件化
}
