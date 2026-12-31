// 礼品兑换期只读接口日期，不受活动倒计时开关或剩余时长影响。
function formatExchangePeriod (gift) {
  const formatDate = value => {
    const match = /^(\d{4})[-/](\d{1,2})[-/](\d{1,2})(?:[ T]|$)/.exec(String(value || ''))
    return match ? `${match[1]}年${Number(match[2])}月${Number(match[3])}日` : ''
  }
  const start = formatDate(gift && gift.ExchangeStartTime)
  const end = formatDate(gift && gift.ExchangeEndTime)
  return start && end ? `${start} - ${end}` : ''
}

module.exports = { formatExchangePeriod }
