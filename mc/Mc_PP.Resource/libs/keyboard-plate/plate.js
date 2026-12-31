function setCarParkPlateNo(plateNo) {
    $.form.plate = plateNo;
    $.form.initial();
}

$.form = {
    plate: undefined,
    initial: function () {
        var that = this;
        if (this.plate != null && this.plate != "") {
            $(".weui-flex__item").each(function (index, item) {
                $(this).text(that.plate.substr(index, 1));
                if (index == 7 && that.plate.substr(index, 1) != "") {
                    $(this).addClass('unlock').removeClass('active');
                }
            })
        }

        if ($.form.plate == null || ($.form.plate.length != 7 && $.form.plate.length != 8)) {
            $('#confirm').removeClass('active');
        } else {
            $('#confirm').addClass('active');
        }
    }
};
$.form.initial();

$('.keyboard').keyboard({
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
            "label": "\u6842",
            "val": "\u6842"
        }, {
            "type": "newline"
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
            "label": "\u7518",
            "val": "\u7518"
        }, {
            "label": "\u9752",
            "val": "\u9752"
        }, {
            "label": "\u5b81",
            "val": "\u5b81"
        }, {
            "type": "newline"
        }, {
            "type": "switch1",
        }, {
            "label": "\u65b0",
            "val": "\u65b0"
        }, {
            "label": "\u4f7f",
            "val": "\u4f7f"
        }, {
            "type": "delete"
        }, {
            "label": "\u9886",
            "val": "\u9886"
        }, {
            "label": "\u8b66",
            "val": "\u8b66"
        }, {
            "label": "\u5b66",
            "val": "\u5b66"
        }, {
            "label": "\u6e2f",
            "val": "\u6e2f"
        }, {
            "label": "\u6fb3",
            "val": "\u6fb3"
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
            "label": "Q",
            "val": "Q"
        }, {
            "label": "W",
            "val": "W"
        }, {
            "label": "E",
            "val": "E"
        }, {
            "label": "R",
            "val": "R"
        }, {
            "label": "T",
            "val": "T"
        }, {
            "label": "Y",
            "val": "Y"
        }, {
            "label": "U",
            "val": "U"
        }, {
            "label": "I",
            "val": "I"
        }, {
            "label": "O",
            "val": "O"
        }, {
            "label": "P",
            "val": "P"
        }, {
            'type': 'newline'
        }, {
            "label": "A",
            "val": "A"
        }, {
            "label": "S",
            "val": "S"
        }, {
            "label": "D",
            "val": "D"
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
            "label": "L",
            "val": "L"
        }, {
            'type': 'newline'
        }, {
            'type': 'switch2',
        }, {
            "label": "Z",
            "val": "Z"
        }, {
            "label": "X",
            "val": "X"
        }, {
            "label": "C",
            "val": "C"
        }, {
            "label": "V",
            "val": "V"
        }, {
            "label": "B",
            "val": "B"
        }, {
            "label": "N",
            "val": "N"
        }, {
            "label": "M",
            "val": "M"
        }, {
            "type": "delete"
        }]
    },
    show: function () {
    },
    hide: function () {
        $('.main-page').removeClass('with-keyboard');
    }
});

var hgt = $("body").height();
for (idx = 0; idx < $('.plate-input').length; idx++) {
    $.each($('.plate-input').eq(idx).children(), function (i, e) {
        $(e).click(function (e) {
            $this = $(this);
            $this.parent().children().removeClass('active');
            $this.addClass('active');
            $.Keyboard('.keyboard').switchTo(i == 0 ? 'province' : 'area', function (keyboard, keyset) {
            }).onKeyup(function (e) {
                $this.html(e.label);
                if (i == 6) {
                    $this.removeClass('active');
                    $.Keyboard('.keyboard').close();
                    $("body").height(hgt);
                } else if (i == 7) {
                    $this.addClass('unlock').removeClass('active');
                    $.Keyboard('.keyboard').close();
                    $("body").height(hgt);
                } else {
                    $this.next('.weui-flex__item').triggerHandler('click');
                }
                if ($('.plate-input').text().replace(/\s/g, '').length > 6) {
                    var count = 0;
                    for (var j = 0; j < $(".weui-flex__item").length - 1; j++) {
                        if ($(".weui-flex__item:eq(" + j + ")").html() == "") {
                            count++;
                        }
                    }
                    if (count == 0) {
                        $('#confirm').addClass('active');
                        $.form.plate = $('.plate-input').text().replace(/\s/g, '');
                    }
                } else {
                    $('#confirm').removeClass('active');
                    $.form.plate = undefined;
                }
            }).onDelete(function () {
                if (i == 7) $this.removeClass('unlock');

                $this.html('');
                $this.prev('.weui-flex__item').triggerHandler('click');

                if (i != 7) {
                    $('#confirm').removeClass('active');
                    $.form.plate = undefined;
                } else if ($('.plate-input').text().replace(/\s/g, '').length > 6) {
                    $('#confirm').addClass('active');
                    $.form.plate = $('.plate-input').text().replace(/\s/g, '');
                } else {
                    $('#confirm').removeClass('active');
                    $.form.plate = undefined;
                }
            });
        })
    });
}

//切换键盘
function switchKeyBoard(i) {
    $(".keyboard-wrapper div").show();
    $(".keyboard-wrapper div:nth-child(" + i + ")").hide();
}


/*****   键盘弹出计算高度 start*****/
//键盘弹框滚动

$(".com_parking .weui-flex__item").click(function () {
    var oft = $(this).offset().top;  //当前元素距离内容顶部的高度
    var kht = $(".keyboard").height();         //键盘高度
    var pht = hgt - oft - 54;                  //当前元素距离底部的高度
    var newheight = hgt + kht;                 //body高度加上键盘高度
    if (pht >= kht) {
        window.scrollTo(0, oft - 50);
    } else {
        $("body").height(newheight);
        window.scrollTo(0, newheight);
    }
})
//关闭键盘
$(".keyboard-toolbar-item").click(function () {
    $("body").height(hgt);
})

/*****   键盘弹出计算高度 end*****/