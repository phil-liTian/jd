function setCarParkPlateNo(plateNo) {
    $.form.plate = plateNo;
    $.form.initial();
}

var carplacelistv2 = {
    init: function (res) {
        setCarParkPlateNo(res.d.DefaultPlateNo);
        //pid
        var parkid = util.getQueryString('pid');
        verify(parkid);

        //确认
        $("#confirm").click(function () {
            if ($(this).hasClass('disabled')) return;
            var plate = $.trim($.form.plate);
            if (plate == "") {
                return;
            }
            ui_ctrl.showLoading("预约中...");
            bookcar(parkid, plate);
        })
    }
}

//预约车位
var bookcar = function (parkid, plate) {
    var postData = {
        pid: parkid,
        plateNo: plate
    }

    $.ajax({
        type: "POST",
        data: postData,
        url: CreateWholeUrl("/Park/BookCar"),
        //url: "BookCar",
        success: function (res) {
            ui_ctrl.hideLoading();
            if (!res.success) {
                if (res.message == "此车牌尚有生效预定") {
                    ui_ctrl.mcDialog(res.message, "确定", function () {
                        app.gotoPage(CreateWholeUrl("/Park/BookCarPlaceV2?plateNo=" + plate + "&spaceno=" + res.spaceno + "&time=" + res.time + "&pid=" + parkid));
                    });
                }
                else if (res.message == "可供预定车位已满，请稍后再预订，谢谢！") {
                    ui_ctrl.mcDialog(res.message, "确定");
                }
                else {
                    app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + res.message));
                }
            }
            else {
                app.gotoPage(CreateWholeUrl("/Park/BookCarPlaceV2?plateNo=" + plate + "&spaceno=" + res.spaceno + "&time=" + res.time + "&pid=" + parkid));
            }
        },
        error: function (err) {
            ui_ctrl.hideLoading();
        }
    });
}

//用户身份验证
var verify = function (parkid) {
    if (!$IsLogin || uid == 0) {
        ui_ctrl.mcDialog("尚未登录，请先登录", "确定", function () {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    app.gotoPage($LoginUrl);
                }
            }
            else {
                app.gotoPage($LoginUrl);
            }
        });
        return false;
    }

    $.ajax({
        type: "POST",
        data: { MallID: $mid, UID: uid },
        url: $SiteDomain_API + "Park/GetMemberGrade",
        success: function (res) {
            if (res == null || res.d == null || res.d.MemberGrade != "钻石卡") {
                ui_ctrl.mcDialog("很抱歉，预约车位功能仅对钻石会员开放", "确定", function () {
                    app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
                });
            }
        },
        error: function (err) {
        }
    });
}

$.form = {
    plate: undefined,
    initial: function () {
        var that = this;
        if (this.plate != null && this.plate != "") {
            $(".weui-flex__item").each(function (index, item) {
                $(this).text(that.plate.substr(index, 1));
                if (index == 7 && that.plate.substr(index, 1) != "") {
                    $(this).addClass('unlock').addClass('disabled');
                }
            })
        }

        if ($.form.plate == null || ($.form.plate.length != 7 && $.form.plate.length != 8)) {
            $('#confirm').addClass('disabled');
        } else {
            $('#confirm').removeClass('disabled');
        }
    }
};

$.form.initial();

$('#keyboard').keyboard({
    keyset: {
        'province': [{
            "label": "\u4eac",
            "val": "\u4eac"
        }, {
            "label": "\u6caa",
            "val": "\u6caa"
        }, {
            "label": "\u7ca4",
            "val": "\u7ca4"
        }, {
            "label": "\u6d25",
            "val": "\u6d25"
        }, {
            "label": "\u5180",
            "val": "\u5180"
        }, {
            "label": "\u664b",
            "val": "\u664b"
        }, {
            "label": "\u8499",
            "val": "\u8499"
        }, {
            "label": "\u8fbd",
            "val": "\u8fbd"
        }, {
            "label": "\u5409",
            "val": "\u5409"
        }, {
            "label": "\u9ed1",
            "val": "\u9ed1"
        }, {
            "type": "newline"
        }, {
            "label": "\u82cf",
            "val": "\u82cf"
        }, {
            "label": "\u6d59",
            "val": "\u6d59"
        }, {
            "label": "\u7696",
            "val": "\u7696"
        }, {
            "label": "\u95fd",
            "val": "\u95fd"
        }, {
            "label": "\u8d63",
            "val": "\u8d63"
        }, {
            "label": "\u9c81",
            "val": "\u9c81"
        }, {
            "label": "\u8c6b",
            "val": "\u8c6b"
        }, {
            "label": "\u9102",
            "val": "\u9102"
        }, {
            "label": "\u6e58",
            "val": "\u6e58"
        }, {
            "type": "newline"
        }, {
            "label": "\u6842",
            "val": "\u6842"
        }, {
            "label": "\u743c",
            "val": "\u743c"
        }, {
            "label": "\u6e1d",
            "val": "\u6e1d"
        }, {
            "label": "\u5ddd",
            "val": "\u5ddd"
        }, {
            "label": "\u8d35",
            "val": "\u8d35"
        }, {
            "label": "\u4e91",
            "val": "\u4e91"
        }, {
            "label": "\u85cf",
            "val": "\u85cf"
        }, {
            "label": "\u9655",
            "val": "\u9655"
        }, {
            "type": "newline"
        }, {
            "label": "\u7518",
            "val": "\u7518"
        }, {
            "label": "\u9752",
            "val": "\u9752"
        }, {
            "label": "\u5b81",
            "val": "\u5b81"
        }, {
            "label": "\u65b0",
            "val": "\u65b0"
        }, {
            "label": "\u4f7f",
            "val": "\u4f7f"
        }, {
            "type": "delete"
        }],
        'area': [{
            "label": "1",
            "val": "1"
        }, {
            "label": "2",
            "val": "2"
        }, {
            "label": "3",
            "val": "3"
        }, {
            "label": "4",
            "val": "4"
        }, {
            "label": "5",
            "val": "5"
        }, {
            "label": "6",
            "val": "6"
        }, {
            "label": "7",
            "val": "7"
        }, {
            "label": "8",
            "val": "8"
        }, {
            "label": "9",
            "val": "9"
        }, {
            "label": "0",
            "val": "0"
        }, {
            'type': 'newline'
        }, {
            "label": "A",
            "val": "A"
        }, {
            "label": "B",
            "val": "B"
        }, {
            "label": "C",
            "val": "C"
        }, {
            "label": "D",
            "val": "D"
        }, {
            "label": "E",
            "val": "E"
        }, {
            "label": "F",
            "val": "F"
        }, {
            "label": "G",
            "val": "G"
        }, {
            "label": "H",
            "val": "H"
        }, {
            "label": "J",
            "val": "J"
        }, {
            "label": "K",
            "val": "K"
        }, {
            'type': 'newline'
        }, {
            "label": "L",
            "val": "L"
        }, {
            "label": "M",
            "val": "M"
        }, {
            "label": "N",
            "val": "N"
        }, {
            "label": "P",
            "val": "P"
        }, {
            "label": "Q",
            "val": "Q"
        }, {
            "label": "R",
            "val": "R"
        }, {
            "label": "S",
            "val": "S"
        }, {
            "label": "T",
            "val": "T"
        }, {
            "label": "U",
            "val": "U"
        }, {
            "label": "V",
            "val": "V"
        }, {
            'type': 'newline'
        }, {
            "label": "W",
            "val": "W"
        }, {
            "label": "X",
            "val": "X"
        }, {
            "label": "Y",
            "val": "Y"
        }, {
            "label": "Z",
            "val": "Z"
        }, {
            "label": "\u6e2f",
            "val": "\u6e2f"
        }, {
            "label": "\u6fb3",
            "val": "\u6fb3"
        }, {
            "label": "\u5b66",
            "val": "\u5b66"
        }, {
            "label": "\u9886",
            "val": "\u9886"
        }, {
            "type": "placeholder"
        }, {
            "type": "delete"
        }]
    },
    show: function () {
    },
    hide: function () {
        $('#main-page').removeClass('with-keyboard');
    }
});

$.each($('#plate-input').children(), function (i, e) {
    $(e).click(function (e) {
        $this = $(this);
        $this.parent().children().removeClass('active');
        $this.addClass('active');
        $.Keyboard('#keyboard').switchTo(i == 0 ? 'province' : 'area', function (keyboard, keyset) {
            if (i == 1) {
                if ($('#plate-input').text().replace(/\s/g, '').startsWith(
                        '\u4f7f')) {
                    keyboard.disableKeys(keyset, ['\u6e2f', '\u6fb3',
                        '\u5b66', '\u9886'
                    ]);
                } else {
                    keyboard.disableKeys(keyset, [1, 2, 3, 4, 5, 6, 7,
                        8, 9, 0, '\u6e2f', '\u6fb3', '\u5b66',
                        '\u9886'
                    ]);
                }
            } else if (i != 6 && i != 7) {
                keyboard.disableKeys(keyset, ['\u6e2f', '\u6fb3',
                    '\u5b66', '\u9886'
                ]);
            } else {
                keyboard.disableKeys(keyset, []);
            }
        }).onKeyup(function (e) {
            $this.html(e.label);
            if (i == 6) {
                $this.removeClass('active');
                $.Keyboard('#keyboard').close();
            } else if (i == 7) {
                $this.addClass('unlock').removeClass('active');
                $.Keyboard('#keyboard').close();
            } else {
                //var itemindex = $this.index();
                $this.next('.weui-flex__item').trigger('click');
                //if (itemindex == $this.index())
                //    $this.next('.weui-flex__item').trigger('click');
            }

            if ($('#plate-input').text().replace(/\s/g, '').length > 6) {
                $('#confirm').removeClass('disabled');
                $.form.plate = $('#plate-input').text().replace(/\s/g,
                    '');
            } else {
                $('#confirm').addClass('disabled');
                $.form.plate = undefined;
            }
        }).onDelete(function () {
            if (i == 7) $this.removeClass('unlock');

            $this.html('');

            //var itemindex = $this.index();
            $this.prev('.weui-flex__item').trigger('click');
            //if (itemindex == $this.index())
            //    $this.prev('.weui-flex__item').trigger('click');

            if (i != 7) {
                $('#confirm').addClass('disabled');
                $.form.plate = undefined;
            } else if ($('#plate-input').text().replace(/\s/g, '').length > 6) {
                $('#confirm').removeClass('disabled');
                $.form.plate = $('#plate-input').text().replace(/\s/g, '');
            } else {
                $('#confirm').addClass('disabled');
                $.form.plate = undefined;
            }
        });
    })
});
