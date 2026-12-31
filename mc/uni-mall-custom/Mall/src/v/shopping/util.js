function handleShowPrice(price, bonus) {
  price = parseFloat(price).toFixed(2)
  bonus = parseFloat(bonus).toFixed(2)
  if (price > 0) {
    if (bonus > 0) {
      return `${price}元+${bonus}${this.$store.getters.ext.jifen}`
    } else {
      return `${price}元`
    }
  } else {
    if (bonus > 0) {
      return `${bonus}${this.$store.getters.ext.jifen}`
    } else {
      return `${price}元`
    }
  }
}
function handleCoutdownTimes(nowtime, endtime) {
  const leftTime = parseInt((endtime - nowtime) / 1000)
  const ms = Math.floor(((endtime - nowtime) % 1000) / 100)
  let s = Math.floor(leftTime % 60)
  let m = Math.floor((leftTime / 60) % 60)
  let h = Math.floor((leftTime / 60 / 60) % 24)
  const d = Math.floor(leftTime / 60 / 60 / 24)
  if (h < 10) {
    h = '0' + h
  }
  if (s < 10) {
    s = '0' + s
  }
  if (m < 10) {
    m = '0' + m
  }
  return { day: d, hour: h, min: m, sec: s, ms }
}

export default {
  handleShowPrice,
  handleCoutdownTimes,
}
