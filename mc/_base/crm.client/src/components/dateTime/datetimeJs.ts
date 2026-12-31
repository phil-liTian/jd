import dayjs from 'dayjs'
import staticdata from './staticdata'

const enumTypes = {
  year: '年',
  month: '月',
  week: '周',
  day: '日'
  // hour: '小时',
  // minute: '分钟'
}
const datetimeJs = {
  getShowTime({ activeDateType, item }) {
    // 相对时间
    if (activeDateType == 2) {
      let testarr = []
      item.forEach((it) => {
        if (Array.isArray(it)) {
          it.forEach((x) => {
            const text = getText(x)
            testarr.push(text)
          })
        } else {
          const text = getText(it)
          testarr.push(text)
        }
      })
      return testarr.join('~')
    }
  }
}

const getText = (x) => {
  let text = ''
  if (['hour', 'minute'].includes(x.unit)) {
    text = x.unitValue > 0 ? `${x.unitValue}${enumTypes[x.unit]}后` : `${-x.unitValue}${enumTypes[x.unit]}前`
  } else if (x.value || x.value === 0 || x.specifyTime) {
    text = x.unitValue > 0 ? `${x.unitValue}${enumTypes[x.unit]}后的` : `${-x.unitValue}${enumTypes[x.unit]}前的`
    if (x.unit == 'year' && (x.value || x.value === 0)) {
      const splitarr = x.value.split('~')
      const findMonth = staticdata['monthDicts'].find((c) => c.value == splitarr[0])
      const findDay = staticdata['dayDicts'].find((c) => c.value == splitarr[1])
      text += `${findMonth.label}${findDay.label}`
    } else if (x.value || x.value === 0) {
      const findItem = staticdata['dayDicts'].find((c) => c.value == x.value)
      text += `${findItem.label} `
    }
    if (x.specifyTime) {
      text += `${x.specifyTime}`
    }
  } else {
    if (x.unit == 'day') {
      if ([-1, 0, 1].includes(x.unitValue)) {
        text = x.unitValue == 1 ? '明天' : x.unitValue == -1 ? '昨天' : x.unitValue === 0 ? '今天' : ''
      } else {
        text = x.unitValue > 0 ? `未来${x.unitValue}天` : `过去${Math.abs(x.unitValue)}天`
      }
    } else if (x.unit == 'week') {
      if ([-1, 0, 1].includes(x.unitValue)) {
        text = x.unitValue == 1 ? '下周' : x.unitValue == -1 ? '上周' : x.unitValue === 0 ? '本周' : ''
      } else {
        text = x.unitValue > 0 ? `未来${x.unitValue}周` : `过去${Math.abs(x.unitValue)}周`
      }
    } else if (x.unit == 'month') {
      if ([-1, 0, 1].includes(x.unitValue)) {
        text = x.unitValue == 1 ? '下月' : x.unitValue == -1 ? '上月' : x.unitValue === 0 ? '本月' : ''
      } else {
        text = x.unitValue > 0 ? `未来${x.unitValue}月` : `过去${Math.abs(x.unitValue)}月`
      }
    } else if (x.unit == 'year') {
      if ([-1, 0, 1].includes(x.unitValue)) {
        text = x.unitValue == 1 ? '下年' : x.unitValue == -1 ? '去年' : x.unitValue === 0 ? '本年' : ''
      } else {
        text = x.unitValue > 0 ? `未来${x.unitValue}年` : `过去${Math.abs(x.unitValue)}年`
      }
    }
  }
  return text
}

export default datetimeJs
//X年前/后的同日 00:00:00
