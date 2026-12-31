var CardEditor = function () {

    var form = $('#formMallCardEdit');

    //已选择字段集合
    var FieldIDList = "";
    //字段集合
    var FieldList = {};
    //加载开卡字段数据
    var LoadField = function (settinglist, requiredlsit) {
        var html = "";
        var checkhtml = "";
        FieldList = settinglist;
        //是否选中
        var isCheck = false;
        //循环组装数据
        $(FieldList).each(function (index, item) {
            //判断是否为修改时的初始化
            if (jQuery.isEmptyObject(requiredlsit)) {
                html += "<option value='" + item.Name + "'>" + item.Desc + "</option>";
            } else {
                //判断当前商户是否为已经选择过的
                $(requiredlsit).each(function (index2, item2) {
                    if (item2.Name == item.Name) {
                        isCheck = true;
                        FieldIDList += item2.Name + ",";
                        //判断是否选中
                        if (item2.IsMust == "True") {
                            checkhtml += "<li id=\"" + item2.Name + "li\" sort=\"" + item2.Sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + item2.Name + "check\" data=\"" + item2.Name + "\" type=\"checkbox\" checked=\"checked\"/></li>";
                        } else {
                            checkhtml += "<li id=\"" + item2.Name + "li\" sort=\"" + item2.Sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + item2.Name + "check\" data=\"" + item2.Name + "\" type=\"checkbox\" /></li>";
                        }

                    }
                });
                //判断当前商户是否需要设置为选中状态
                if (isCheck) {
                    html += "<option value='" + item.Name + "' selected>" + item.Desc + "</option>";
                    isCheck = false;
                } else {
                    html += "<option value='" + item.Name + "'>" + item.Desc + "</option>";
                }
            }
        });

        $("#dll_Shop").html(html);
        //初始化商户选择控件
        $('#dll_Shop').multiSelect({
            selectableOptgroup: true,
            afterInit: function (ms) {
                var that = this,
                    $selectableSearch = that.$selectableUl.prev(),
                    $selectionSearch = that.$selectionUl.prev(),
                    selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                    selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                .on('keydown', function (e) {
                    if (e.which === 40) {
                        that.$selectableUl.focus();
                        return false;
                    }
                });

                that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                .on('keydown', function (e) {
                    if (e.which == 40) {
                        that.$selectionUl.focus();
                        return false;
                    }
                });
                $("#ms-dll_Shop").css("float", "left");
                $("#divopencard").append("<div id=\"checkdiv\" class=\"ms-selection\"><ul id=\"checkul\" class=\"ms-list\"></ul></div>");
                $("#checkdiv").css("border", "1px solid #ccc").css("width", "410px").css("height", "200px");
                $("#checkul").append(checkhtml);
            },
            afterSelect: function (t) {
                this.qs1.cache();
                this.qs2.cache();
                //取得商户ID，存入集合
                FieldIDList += t + ",";
                GetSort(t);
                $("#checkul").append("<li id=\"" + t + "li\" sort=\"" + sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + t + "check\" data=\"" + t + "\" type=\"checkbox\" /></li>");
                LiSort();
            },
            afterDeselect: function (t) {
                this.qs1.cache();
                this.qs2.cache();
                //取得商户ID，移出集合
                FieldIDList = FieldIDList.replace(t + ",", "");
                var li = "#" + t + "li";
                $(li).remove();
                LiSort();
            }
        });


    };
    //获取排序的序号
    var sort;
    function GetSort(t) {
        $(FieldList).each(function (index, item) {
            if (item.Name == t) {
                sort = item.Sort;
                return false;
            }
        })
    }

    //重新排序
    function LiSort() {
        var arr = [];
        $("#checkul").children().each(function () {
            arr.push($(this));
        });
        arr.sort(function (a, b) {
            var sa = $(a).attr("Sort");
            var sb = $(b).attr("Sort");
            return parseInt(sa) - parseInt(sb);
        });
        $("#checkul").children().remove();
        for (var i = 0; i < arr.length; i++) {
            $("#checkul").append(arr[i]);
        }
    }

    return {
        //main function to initiate the module
        init: function (settinglist, requiredlsit) {
            LoadField(settinglist, requiredlsit);
        }
    };

}();