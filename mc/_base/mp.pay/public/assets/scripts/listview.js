/*
 *统一设置表格样式 
 */
var listview = function () {
    //将表格置为左对齐
    var tableFormat = function() {
        $('th').css('text-align', 'left');
        $('td').css('text-align', 'left');
    };
    //将所有添加了 abbr类的单元格置为缩略信息模式
    //设置td 的data-len属性，标记需要显示的长度，默认为20
    var abbrReplace = function () {
        $('.abbr').each(function () {
            var text = $(this).html();
            var len = $(this).data('len');
            if (len == undefined)
                len = 20;
            var html = '';
            if (text.length > len) {
                html = '<abbr title="' + text + '">' + text.substring(0, len) + '....</abbr>';
                $(this).html(html);
            }
        });
    };
    var init = function () {
        abbrReplace();
        tableFormat();
    }
    return {
        init:init
    }
}();

