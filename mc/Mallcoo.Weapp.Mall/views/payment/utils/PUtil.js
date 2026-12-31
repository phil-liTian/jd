;

var PUtil = {


  // <!-- icon-1 代 icon-2 折 icon-3 兑 icon-4 惠 icon-5 停 icon-7 入  -->
  getPayStateStr: function (state) {
    switch (state) {
      case 1:
      case 2:
        return "待支付";
      case 3:
        return "支付完成";
      case 4:
        return "交易关闭";
      default:
        return "";
    }
  },
  //控制订单号长度
  processOrderNo: function (orderno) {
    if (orderno.length <= 28)
      return orderno;
    orderno = orderno.substring(0, 12) + '....' + orderno.substring(orderno.length - 12, orderno.length);
    return orderno;
  }
  ,
  formatCon: function (str) {
    str = str.replace(/\r\n/g, "")
    str = str.replace(/\n/g, "");
    str = str.replace(/\s/g, "");
    return str;
  },
  formatVCode: function (str) {
    return str.replace(/\s/g, '').replace(/(.{4})/g, "$1 ");
  },
  toNullTrim: function (v) {
    return v == null ? "" : v;
  }
};

module.exports = PUtil;