//手机号码脱敏，支持国际号码，国际号码请用-分割
const mobileDimmed = function(mobile, noNeedAreaCode) {
  const areaSplitChar = "-"; //默认的国际区号分割字符
  const defaultAreaCode = "+86"; //默认的国际区号
  const displayCount = 3; //显示的宽度
  const starChar = "*";

  //脱敏规则，使用区号不隐藏，号码段前面三位和后面三位不隐藏，其他的都不用*表示
  if (!mobile || (typeof mobile) != "string") {
    return "";
  }
  var isAreaMobile = mobile.indexOf(areaSplitChar) > 0;
  var prefix = isAreaMobile ? "+" + mobile.split(areaSplitChar)[0] : defaultAreaCode;
  //设置需要模糊处理的手机号码
  var dimmedMobile = mobile;
  if (isAreaMobile) {
    dimmedMobile = mobile.substring(mobile.indexOf(areaSplitChar) + 1);
  }
  if (dimmedMobile.length > displayCount * 2) {
    var repeatStarCount = dimmedMobile.length - displayCount * 2; //重复star的数量
    dimmedMobile = dimmedMobile.substring(0, displayCount) + starChar.repeat(repeatStarCount) + dimmedMobile.substring(dimmedMobile.length - displayCount );
  }

  if (noNeedAreaCode) {
    return dimmedMobile;
  }
  return prefix + " " + dimmedMobile;
}

module.exports = {
  mobileDimmed

};