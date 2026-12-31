import pinyin from 'pinyin'
let commonJS = {
  // 中文转拼音
  toPinyin(value: string) {
    const parsed = pinyin(value, {
      style: pinyin.STYLE_NORMAL,
    })
    const py = parsed.toString().replace(/\,/g, '').toLowerCase()
    return py
  },
  // 关键字搜索 中文转拼音
  matchSoftly: (source: string, candidate: string) => {
    if (source.toLowerCase().includes(candidate.toLowerCase())) return true
    const parsed = pinyin(source, {
      style: pinyin.STYLE_NORMAL,
    })
    const py = parsed.toString().toLowerCase()
    return py.includes(candidate.toLowerCase())
  },
  // 获取数组某一个对象的索引 obj:{key:value}
  getArrIndex(arr: any, obj: any) {
    let index: number = 0
    let key = Object.keys(obj)[0]
    arr.every((value: any, i: number) => {
      if (value[key] === obj[key]) {
        index = i
        return false
      }
      return true
    })
    return index
  },
  // 是否移动端
  _isMobile() {
    let flag = navigator.userAgent.match(
      /(phone|iPhone|ios|iPad|Android|Mobile|BlackBerry|IEMobile|MQQBrowser|JUC|Fennec|wOSBrowser|BrowserNG|WebOS|Symbian|Windows Phone)/i
    );
    return flag;
  },
}

export default commonJS
