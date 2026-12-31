// import { storeToRefs } from 'pinia'
import storeGlobal from '@/stores/global'
import dayjs from 'dayjs'
// 全局方法
const commonJS = {
  // 尺寸转换
  getfilesize(size: number) {
    if (!size) return 0
    const num = 1024.0 //byte
    if (size < num) return size + ' B'
    if (size < Math.pow(num, 2)) return (size / num).toFixed(2) + ' KB' //kb
    if (size < Math.pow(num, 3)) return (size / Math.pow(num, 2)).toFixed(2) + ' M' //M
    if (size < Math.pow(num, 4)) return (size / Math.pow(num, 3)).toFixed(2) + ' G' //G
    return (size / Math.pow(num, 4)).toFixed(2) + ' T' //T
  },
  // 区分设备类型
  isMobile() {
    const mediaQuery = window.matchMedia('(max-width: 768px)')
    return mediaQuery.matches
  },

  // 校验权限
  _point(item?: string) {
    const globalStore = storeGlobal()
    const points = globalStore.$state.baseInfo?.authInfo?.points || []
    return points.includes(item)
  },

  // 时间格式过滤出标准可用日期
  splitTimes(times: any) {
    const [t1, t2] = times.split(' ')
    let y = '', m = '', d = '', h = '', mm = '', s = ''
    if(t2) {
      const [y1, y2, y3] = t1.split('-')
      if(y3) {
        y = y1.length === 4 ? y1 : `${y1}`
        m = y2
        d = y3
      }else if(y2) {
        if(y1.length === 4) {
          y = y1
          m = y2
          d = ''
        }else {
          y = ''
          m = y1
          d = y2
        }
      }else if(y1) {
        y = ''
        m = ''
        d = y1
      }else {
        y = ''
        m = ''
        d = ''
      }
      const [h1, h2, h3] = t2.split(':')
      if(h3) {
        h = h1
        mm = h2
        s = h3
      }else if(h2) {
        h = h1
        mm = h2
        s = ''
      }else if(h1) {
        h = h1
        mm = ''
        s = ''
      }else {
        h = ''
        mm = ''
        s = ''
      }
    }else if(t1.split('-').length > 1) {
      const [y1, y2, y3] = t1.split('-')
      if(y3) {
        y = y1.length === 4 ? y1 : `${y1}`
        m = y2
        d = y3
      }else if(y2) {
        if(y1.length === 4) {
          y = y1
          m = y2
          d = ''
        }else {
          y = ''
          m = y1
          d = y2
        }
      }else if(y1) {
        y = ''
        m = ''
        d = y1
      }else {
        y = ''
        m = ''
        d = ''
      }
      h = ''
      mm = ''
      s = ''
    }else if(t1.split(':').length > 1) {
      const [h1, h2, h3] = t1.split(':')
      if(h3) {
        h = h1
        mm = h2
        s = h3
      }else if(h2) {
        h = h1
        mm = h2
        s = ''
      }else if(h1) {
        h = h1
        mm = ''
        s = ''
      }else {
        h = ''
        mm = ''
        s = ''
      }
      y = ''
      m = ''
      d = ''
    }
    return {
      y, m, d, h, mm, s
    }
  },
  getLastDay() {
    const d = new Date().getTime()
    const ld = d - 60*60*24*1000
    return [dayjs(ld).format('YYYY-MM-DD'), dayjs(ld).format('YYYY-MM-DD')]
  },
  getToday() {
    const d = new Date()
    return [dayjs(d).format('YYYY-MM-DD'), dayjs(d).format('YYYY-MM-DD')]
  },
  getLastweek() {
    const today = new Date()
    const dayOfWeek = today.getDay()
    let startDate
    if (dayOfWeek === 0) {
      startDate = new Date(today - ((today.getDay() + 6) % 7) * 24 * 60 * 60 * 1000)
    } else {
      startDate = new Date(today - (dayOfWeek - 1) * 24 * 60 * 60 * 1000)
    }
    startDate.setDate(startDate.getDate() - 7)
    const endDate = new Date(startDate)
    endDate.setDate(endDate.getDate() + 6)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getWeek() {
    const today = new Date()
    const dayOfWeek = today.getDay()
    let startDate
    if (dayOfWeek === 0) {
      startDate = new Date(today - ((today.getDay() + 6) % 7) * 24 * 60 * 60 * 1000)
    } else {
      startDate = new Date(today - (dayOfWeek - 1) * 24 * 60 * 60 * 1000)
    }
    const endDate = new Date(startDate)
    endDate.setDate(endDate.getDate() + 6)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getLastmonth() {
    const today = new Date()
    let month = today.getMonth()
    month = month === 1 ? 12 : month - 1
  
    let startDate
    if (month === 0) {
      startDate = new Date(today.getFullYear(), 11, 1)
    } else {
      startDate = new Date(today.getFullYear(), month, 1)
    }
  
    const endDate = new Date(startDate)
    endDate.setMonth(endDate.getMonth() + 1)
    endDate.setDate(0)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getMonth() {
    const today = new Date()
    const month = today.getMonth()
  
    let startDate = new Date(today.getFullYear(), month, 1)
  
    let endDate = new Date(today.getFullYear(), month + 1, 0)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getLastyear() {
    const today = new Date()
    const year = today.getFullYear() - 1
  
    let startDate = new Date(year, 0, 1)
    let endDate = new Date(year, 11, 31)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getYear() {
    const today = new Date()
    const year = today.getFullYear()
  
    let startDate = new Date(year, 0, 1)
    let endDate = new Date(year, 11, 31)
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(endDate).format('YYYY-MM-DD')]
  },
  getTonow() {
    const today = new Date()
    return ['2020-01-01', dayjs(today).format('YYYY-MM-DD')]
  },
  getLast(dnum: number, snum: string) {
    const today = new Date()
    let startDate
    switch (snum) {
      case 'd':
        startDate = new Date(today.getTime() - dnum*24*60*60*1000)
        break;
      case 'w':
        startDate = new Date(today.getTime() - dnum*7*24*60*60*1000)
        break;
      case 'm':
        startDate = new Date(today.getTime() - dnum*30*24*60*60*1000)
        break;
      case 'y':
        startDate = new Date(today.getTime() - dnum*365*24*60*60*1000)
        break;
      default:
        break;
    }
    return [dayjs(startDate).format('YYYY-MM-DD'), dayjs(today).format('YYYY-MM-DD')]
  },
  getDefaultElectronicBillRule() {
    return '<h2 style="line-height: 1;"><span style="color: rgb(0, 0, 0); background-color: rgb(255, 255, 255); font-size: 16px;">订单截图上传积分指南</span></h2><p style="line-height: 1.5;"><span style="color: rgb(140, 140, 140); font-size: 13px;">针对无法提供实体消费票据的餐饮商户，用户可将手机内在该店消费产生的订单支付页面进行截图上传(</span><span style="color: rgb(38, 38, 38); font-size: 13px;"><strong>截图需尽量包括商户名、消费金额、消费时间</strong></span><span style="color: rgb(140, 140, 140); font-size: 13px;">)。人工审核通过后，用户将获取对应消费积分。</span></p><p style="line-height: 1.5;"><span style="color: rgb(140, 140, 140); font-size: 13px;">温馨提示：您在截图时，需尽量包含如下红框内的容，将截图完整清晰并上传，便于人工识别审核。</span></p><p style="text-align: center;"> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<img src="https://i1.mallcoo.cn/sp_mall/8e2cg755-7ae7-4bba-93cf-87fac4ca6992.png" alt="" data-href="8e/2c/g7/55-7ae7-4bba-93cf-87fac4ca6992.png" style="width: 220.55px;height: 271.28px;"> </p><p style="text-align: center;"><br></p>'
  }
}

export default commonJS
