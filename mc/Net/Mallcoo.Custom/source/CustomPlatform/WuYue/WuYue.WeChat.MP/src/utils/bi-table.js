export function bitableChangePage(target, page) {
    target.pageData = bitablePaginationFunc(target.data, page, target.pageSize);
    target.pageIndex = page;
}

export function bitableSortFunc(type, desc, type2, desc2) {
    if (desc === undefined) {
        desc = true;
    }
    if (desc2 === undefined) {
        desc2 = true;
    }
    if (desc) {
        return function (a, b) {
            if (a[type] === b[type]) {
                if (desc2) {
                    return a[type2] > b[type2] ? -1 : 1;
                } else {
                    return a[type2] < b[type2] ? -1 : 1;
                }
            } else {
                return a[type] > b[type] ? -1 : 1;
            }
        }
    }
    else {
        return function (a, b) {
            if (a[type] === b[type]) {
                if (desc2) {
                    return a[type2] < b[type2] ? -1 : 1;
                } else {
                    return a[type2] > b[type2] ? -1 : 1;
                }
            } else {
                return a[type] < b[type] ? -1 : 1;
            }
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
    table.data.sort(bitableSortFunc(event.prop, event.order == "descending"));
    bitableChangePage(table, 1);
}