export function tableChangePage(target, page) {
    target.pageData = tablePaginationFunc(target.data, page, target.pageSize);
    target.pageIndex = page;
}

export function tableSortFunc(type, asc) {
    if (asc === undefined) {
        asc = true;
    }
    if (asc) {
        return function (a, b) {
            return a[type] < b[type] ? -1 : 1;
        }
    }
    else {
        return function (a, b) {
            return a[type] > b[type] ? -1 : 1;
        }
    }
}

export function tablePaginationFunc(data, pageIndex, pageSize) {
    var _result = [];
    var startIndex = (pageIndex - 1) * pageSize;
    for (var i = 0; i < pageSize; i++) {
        if (data[i + startIndex] != undefined) {
            _result.push(data[i + startIndex]);
        }
    }
    return _result;
}

export function tableSortChange(table, event) {
    table.data.sort(tableSortFunc(event.prop, event.order == "ascending"));
    tableChangePage(table, 1);
}