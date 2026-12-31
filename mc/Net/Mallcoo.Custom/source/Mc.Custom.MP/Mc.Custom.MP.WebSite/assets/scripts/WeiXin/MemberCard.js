var page = function () {
    var autoSelect = function (id) {
        setTimeout(function () {
            var $activateurl = $(id);
            $activateurl.select();
            $activateurl.focus();
        }, 1000);
    }

    var saveEdit = function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        var formData = new FormData(document.getElementById("formInfo"));
        var mallid = $("#txt_mallID").val();
        $.ajax({
            url: "/WeiXin/UpdateMemberCard?mallID=" + mallid,
            method: "POST",
            data: formData,
            contentType: false,
            processData: false,
            cache: false,
            success: function (data) {
                App.unblockUI(pageContent);
                if (data.errcode == 0) {
                    App.showTips("保存成功", 5000, function () {
                        window.location.href = "/WeiXin/MemberCardList?mallID=" + mallid;
                    });
                } else {
                    App.showTips(data);
                }
            },
            error: function (jqXHR) {
                App.unblockUI(pageContent);
                App.showTips(JSON.stringify(jqXHR));
            }
        });
    }

    var upload = function (from, to1, to2, to3, id, name) {
        var pageContent = $('.page-content');
        $from = $("#" + from);
        $to1 = $("#" + to1);
        $to2 = $("#" + to2);
        $to3 = $("#" + to3);
        var formData = new FormData();
        if ($from[0].files.length == 1) {
            App.blockUI(pageContent, false);
            formData.append("file", $from[0].files[0]);
            $.ajax({
                url: "/WeiXin/UploadImg?mallID=" + $("#txt_mallID").val(),
                method: "POST",
                data: formData,
                contentType: false,
                processData: false,
                cache: false,
                success: function (data) {
                    App.unblockUI(pageContent);
                    if (data.url != undefined) {
                        $to1.val(data.url);
                        $to2.attr('src', '/weixin/getimg?src=' + data.url);
                        if (to3 !== undefined) {
                            $to3.val(id + "##" + name + "##" + data.url);
                        }
                    } else {
                        App.showTips(data);
                    }
                },
                error: function (jqXHR) {
                    App.unblockUI(pageContent);
                    App.showTips(JSON.stringify(jqXHR));
                }
            });
        }
    }
    return {
        autoSelect: autoSelect,
        saveEdit: saveEdit,
        upload: upload
    }
}();