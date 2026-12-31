const signFigures = (num, rank) => {
    rank = rank || 10;
    if (!num) return (0);
    var sign = num / Math.abs(num);
    var number = num * sign;
    var temp = rank - 1 - Math.floor(Math.log10(number));
    var ans = 0.0;
    if (temp > 0) {
        ans = parseFloat(number.toFixed(temp));
    } else if (temp < 0) {
        ans = Math.round(number / Math.pow(10, temp)) * temp;
    } else {
        ans = Math.round(number);
    }
    return (ans * sign);
};

const priceToYuan = (price) => {
    return parseFloat(price / 100.0).toFixed(2)
}

const formatDuring = (ms) => {
    let d = parseInt(ms / (1000 * 60 * 60 * 24))
    let h = parseInt((ms % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60))
    let m = parseInt((ms % (1000 * 60 * 60)) / (1000 * 60))
    let s = (ms % (1000 * 60)) / 1000
    return (d ? d + '天' : '') +
        (h ? (h < 10 ? '0' + h : h) + '时' : '') +
        (m ? (m < 10 ? '0' + m : m) + '分' : '') +
        (s ? (s < 10 ? '0' + s : s) : '00') + '秒'
}


module.exports = {
    signFigures,
    priceToYuan,
    formatDuring,
}