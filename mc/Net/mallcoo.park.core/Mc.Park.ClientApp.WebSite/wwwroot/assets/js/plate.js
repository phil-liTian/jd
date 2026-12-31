function setCarParkPlateNo(plateNo, callback, className) {
    $.form.plate = plateNo;
    $.form.callback = callback;
    $.form.initial(className);
    $.form.checkFirst(plateNo);
}

$(".carPlate-history").on("click", "li", function () {
    var carNum = $(this).find('em').text();
    setCarParkPlateNo(carNum);
});

function setCarParkBtnClassName(className) {
    $.form.className = className || "active";
}

$.form = {
    className: "active",
    callback: undefined,
    plate: undefined,
    initial: function (className) {
        $.form.className = className || "active";
        var that = this;
        if (this.plate != null && this.plate != "") {
            $(".weui-flex__item").each(function (index, item) {
                $(this).text(that.plate.substr(index, 1));
                if (index == 7 && that.plate.substr(index, 1) != "") {
                    $(this).addClass('unlock').removeClass($.form.className);
                } else if (index == 7 && that.plate.substr(index, 1) == "") {
                    $(this).removeClass('unlock');
                }
            })
        }

        if ($.form.plate == null || ($.form.plate.length != 7 && $.form.plate.length != 8)) {
            $('#confirm').removeClass($.form.className);
        } else {
            $('#confirm').addClass($.form.className);
        }
        if (typeof $.form.callback === "function") {
            $.form.callback();
        }
    },
    checkFirst: function (dPlateNo) {
        console.log(dPlateNo)
        var arr = dPlateNo || ""
        var firstItem = arr.length > 0 ? arr[0] : ""
        if (firstItem == '粤') {
            $('.keyboard-button[value="O"]', $('#keyboard')).removeAttr("disabled")
        } else {
            $('.keyboard-button[value="O"]', $('#keyboard')).attr("disabled", "true")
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
        $('#main-page').removeClass('with-keyboard');
    }
});
var disabledKeys = ["I", "O"]
for (var j = 0; j < disabledKeys.length; j++) {
    $('.keyboard-button[value="' + disabledKeys[j] + '"]', $('#keyboard')).attr("disabled", "true")
}


$.each($('#plate-input').children(), function (i, e) {
    $(e).click(function (e) {
        $this = $(this);
        if (!(i == 0 || i == 1)) {
            var platenumTemp = "", firstPlatenum = "";;
            $this.parent().find(".weui-flex__item").each(function (index, obj) {
                if (index == 0) {
                    firstPlatenum = $(obj).html();
                }
                platenumTemp += $(obj).html();
            });
            if (platenumTemp.length <= 1) {
                if (firstPlatenum == "") {
                    $('#plate-input').children().eq(0).click();
                }
                else {
                    $('#plate-input').children().eq(platenumTemp.length).click();
                }
                return;
            }
        }
        $this.parent().children().removeClass($.form.className);
        $this.addClass($.form.className);
        $.Keyboard('#keyboard').switchTo(i == 0 ? 'province' : 'area', function (keyboard, keyset) {
        }).onKeyup(function (e) {
            // 首字母框中为粤字时，英文字母O处于激活，可输入状态。其他时O禁用
            if (i == 0) {
                if (e.label == '粤') {
                    $('.keyboard-button[value="O"]', $('#keyboard')).removeAttr("disabled")
                } else {
                    $('.keyboard-button[value="O"]', $('#keyboard')).attr("disabled", "true")
                }
            }
            $this.html(e.label);
            if (i == 6) {
                $this.removeClass($.form.className);
                $.Keyboard('#keyboard').close();
            } else if (i == 7) {
                $this.addClass('unlock').removeClass($.form.className);
                $.Keyboard('#keyboard').close();
            } else {
                $this.next('.weui-flex__item').trigger('click');
            }

            if ($('#plate-input').text().replace(/\s/g, '').length > 6) {
                var count = 0;
                for (var j = 0; j < $(".weui-flex__item").length - 1; j++) {
                    if ($(".weui-flex__item:eq(" + j + ")").html() == "") {
                        count++;
                    }
                }
                if (count == 0) {
                    $('#confirm').addClass($.form.className);
                    $.form.plate = $('#plate-input').text().replace(/\s/g, '');
                }
            } else {
                $('#confirm').removeClass($.form.className);
                $.form.plate = undefined;
            }
        }).onDelete(function () {
            if (i == 7) $this.removeClass('unlock');

            // 首字母框中为粤字时，英文字母O处于激活，可输入状态。其他时O禁用
            if (i == 0) {
                $('.keyboard-button[value="O"]', $('#keyboard')).attr("disabled", "true")
            }

            $this.html('');
            $this.prev('.weui-flex__item').trigger('click');

            if (i != 7) {
                $('#confirm').removeClass($.form.className);
                $.form.plate = undefined;
            } else if ($('#plate-input').text().replace(/\s/g, '').length > 6) {
                $('#confirm').addClass($.form.className);
                $.form.plate = $('#plate-input').text().replace(/\s/g, '');
            } else {
                $('#confirm').removeClass($.form.className);
                $.form.plate = undefined;
            }
        });
    })
});

//切换键盘
function switchKeyBoard(i) {
    $(".keyboard-wrapper div").show();
    $(".keyboard-wrapper div:nth-child(" + i + ")").hide();
}

