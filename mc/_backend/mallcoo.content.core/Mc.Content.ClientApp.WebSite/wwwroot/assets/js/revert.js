$(function () {
    var toName = "";
    $('#comment-reply').click(function (e) {
        $("textarea").eq(1).val("");
        $('.feedback').show();
        $('#comment-send').show();
        $('.wrap').addClass('padb85');
        $('#discuss').focus().attr({ "placeholder": "给个回复吧" });
    });

    $('body').on('click', '.per-infor', function () {
        $("textarea").eq(1).val("");
        var that = $(this);
        toName = that.find('span:first-child').text();
        text = "回复" + toName;
        $('.feedback').show();
        $('#comment-send1').show();
        $('.wrap').addClass('padb85');
        $('#discuss').focus().attr({ "placeholder": text });
    });


    $("#comment-send, #comment-send1").on("click", function () {
        var html = "";
        toName = toName.substring(0, toName.length - 1);
        var data = { mid: $mid, aid: util.getQueryString("aid"), pl: [], tn: toName, c: $("textarea").eq(1).val(), pid: util.getQueryString("id") }
        addComment(data, function () {
            html += '<p class="per-infor"><span class="name">' + nickName + '：</span>';
            if (toName != "") {
                html += '<em class="reply">回复</em><span class="name">' + toName + '：</span>';
            }
            html += data.c + "</p>";
            $(".per-comment-flex").append(html);
            toName = "";
            $('.feedback').hide();
        });
    });
})