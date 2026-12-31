export function bitableChangePage(target, page) {
    target.pageData = bitablePaginationFunc(target.data, page, target.pageSize);
    target.pageIndex = page;
}

export function bitableSortFunc(type, asc) {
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

export function bitablePaginationFunc(data, pageIndex, pageSize) {
    var _result = [];
    var startIndex = (pageIndex - 1) * pageSize;
    for (var i = 0; i < pageSize; i++) {
        if (data[i + startIndex] != undefined) {
            _result.push(data[i + startIndex]);
        }
    }
    return _result;
}

export function bitableSortChange(table, event) {
    table.data.sort(bitableSortFunc(event.prop, event.order == "ascending"));
    bitableChangePage(table, 1);
}