function formatEllipsis(str = "", limitLen = 24) {
    let len = 0,
        reg = /[\x00-\xff]/, //半角字符的正则匹配
        strs = str.split(""),
        inx = strs.findIndex(s => {
            len += reg.test(s) ? 1 : 2;
            if (len > limitLen) return true;
        });
    return inx === -1 ? str : str.substr(0, inx) + "...";
}
export { formatEllipsis }