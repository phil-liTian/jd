var DataControl = function () {
    var initData = function (id, dataList) {

        if (!dataList || !dataList.length) return

        this.dataList = dataList
        this.id = id

        this.initCheckList = function () {
            var DOM = ''
            var _this = this
            this.dataList.forEach(function (f, i) {
                var liDOM = ''
                if (f.ChildList && f.ChildList.length) {
                    f.ChildList.forEach(function (f1, i1) {
                        liDOM += '<li><label><input onclick="DataControl.selectHandle(' + i1 + ',' + i + ',' + _this.id + ')" name="check-g-' + i + '-' + i1 + '" type="checkbox" data-value="' + f1.Code + '" ' + (f1.Checked || f.Checked ? "checked" : "") + '><span>' + f1.Name + '</span></label></li>'
                    })
                }
                var itemDOM =
                    '<div class="check-title">' +
                    '<label><input type="checkbox" name="' + _this.id + '-check-a-' + i + '" onclick="DataControl.selectAll(' + i + ', ' + _this.id + ', this)" data-value="' + f.Code + '" ' + (f.Checked ? "checked" : "") + '><span>' + f.Name + '</span></label>' +
                    '</div>' +
                    '<div class="check-ul" id="' + _this.id + '-check-a-' + i + '">' +
                    '<ul>' +
                    liDOM +
                    '</ul>' +
                    '</div>';
                DOM += itemDOM
            })
            $('#' + id).append(DOM)
        }

        this.initCheckList()

    }

    var selectAll = function (i, id, e) {
        var value = e.checked
        $('#' + id.id + ' #' + id.id + '-check-a-' + i).find("input[type=checkbox]").each(function (i1, f) {
            f.checked = value
        })
    }

    var selectHandle = function (i1, i, id) {
        var flag = true
        $('#' + id.id + ' #' + id.id + '-check-a-' + i).find("input[type=checkbox]").each(function (i1, f) {
            if (!f.checked) flag = false
        })
        if (!flag) {
            $('#' + id.id).find("input[name=" + id.id + '-check-a-' + i + "]").each(function (i1, f) {
                f.checked = false
            })
        }
        return false
    }

    var getSelectValues = function (id) {
        var values = []
        $('#' + id).find("input[type=checkbox]").each(function (i1, f) {
            if (f.checked) {
                values.push(parseInt(f.dataset.value))
            }
        })
        return values;
    }

    function dataPermission() {
        var data = null;;
        if ($("#IsDataControl").is(":checked")) {
            if (!data) {
                data = {};
            }
            data.IsDataControl = true;
            data.DataControlList = getSelectValues('clist');
            data.IsControlQuery = $("#IsControlQuery").is(":checked");
            data.IsControlExport = $("#IsControlExport").is(":checked");
            data.DataControlByMonth = $("#DataControlByMonth").val();
            if (!data.DataControlByMonth || data.DataControlByMonth.trim() === '') {
                alert("数据控制时间必填")
                return false;
            }
        }
        if ($("#IsSensitiveFieldControl").is(":checked")) {
            if (!data) {
                data = {};
            }
            data.IsSensitiveFieldControl = true;
            data.SensitiveFieldList = [];
            var selectFields = $('.fieldBox li[class="checked"]');
            $.each(selectFields, function (i, v) {
                data.SensitiveFieldList.push($(v).attr('value'));
            });
            data.IsSensitiveFieldQuery = $("#IsSensitiveFieldQuery").is(":checked");
            data.IsSensitiveFieldExport = $("#IsSensitiveFieldExport").is(":checked");
        }
        return data;
    }
    document.onmousedown = function () {
        $("#DataControlByMonth").removeClass('validataTip');
    }

    return {
        Init: initData,
        selectAll: selectAll,
        selectHandle: selectHandle,
        dataPermission: dataPermission
    }
}();