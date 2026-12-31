
var user_global = {
    getAvatar: function ($docName, avatar) {
        var bg_mg = '';
        if (!util.isNullOrEmpty(avatar)) {
            if (avatar.indexOf('http://') == 0) {
                bg_mg = avatar.replace("http:", "");
                $('#' + $docName).attr('style', 'background-image:url(' + bg_mg + ')');
                return;
            } else {
                if (avatar.indexOf('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png') > -1) {
                    $('#' + $docName).addClass('pic-default');
                    return;
                }
                bg_mg = "background-image:url(" + util.formatImgUrl(avatar, 100, 100) + ")!important";
                $('#' + $docName).attr('style', bg_mg);
                return;
            }
        } else {
            bg_mg = util.formatImgUrl('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png');
            $('#' + $docName).addClass('pic-default');
            $('#' + $docName).attr('style', bg_mg);
        }
    },
}