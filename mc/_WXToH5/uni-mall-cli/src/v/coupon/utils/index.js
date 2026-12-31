// import siteCommon from '@/libs/utils/config/site.js'
import common from '@/libs/utils/common'
// import store from '@/store'

const CUtil = {
  // apiDomain: `${store.getters.domain}a/coupon/API`,
  // apicatDomain: `${store.getters.domain}a/catcoupon/API`,
  // echossApi: `${store.getters.domain}api/echoss`,
  // 券相关页面基础路径
  // mDomain: `${store.getters.domain}a/coupon`,
  // 停车场券核销列表页面基础路径
  // park_mDomain_list: `${store.getters.domain}a/park/`,
  // 首页基础路径
  // home_mDomain: `${store.getters.domain}a/home`,
  // 绑定手机号页面基础路径
  // bindmobile_url: `${store.getters.domain}a/user/`,
  // 数据来源，暂时为微信
  // _type: 3,
  // 电子印章相关配置信息
  // echoss_type: 'SPM', // SPM,DPS
  // echoss_service: 'COUPON',
  // echoss_type_N: '101',
  // echoss_service_N: '1001',
  // echoss_price: '0',
  // openid: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
  //券ID名称
  couponIDName: 'couponID',
  //待删除的券ID
  DeleteCouponID: 0,
  // <!-- ptag-2 代 ptag-3 折 ptag-1 兑 ptag-5 惠 ptag-6 停 ptag-7 入  -->
  // <!-- ptag-11 微信券 ptag-12 云闪付券  -->
  // 1：代金；2：折扣;3:兑换;4:优惠；5：停车；
  GetCouponTypeIcon(couponType, PlatformType) {
    const platformType = PlatformType || 1

    if (platformType == 1) {
      switch (couponType) {
        case 1:
          return 'ptag-2'

        case 2:
          return 'ptag-3'

        case 3:
          return 'ptag-1'

        case 4:
          return 'ptag-5'

        case 5:
          return 'ptag-6'

        case 7:
          return 'ptag-4'

        default:
      }
    } else if (platformType == 3) {
      return 'ptag-11'
    } else if (platformType == 6) {
      return 'ptag-12'
    }
  },
  //获取券类型简称
  GetCouponTypeName: function (couponType) {
    switch (couponType) {
      case 1:
        return '代金券'

      case 2:
        return '折扣券'

      case 3:
        return '兑换券'

      case 4:
        return '优惠券'

      case 5:
        return '停车券'

      case 7:
        return '入场券'

      default:
    }
  },
  //获取券类型简称
  GetCouponResult: function (couponType) {
    switch (couponType) {
      case 2:
        return '已发完'

      case 3:
        return '领取成功'

      case 4:
        return '重复领取'

      case 5:
        return '已被领完'

      case 6:
        return '已过期'

      case 7:
        return '仅限会员领取'

      case 8:
        return '会员卡级不符'

      default:
        return ''
    }
  },
  formatCon: function (str) {
    str = str.replace(/\r\n/g, '')
    str = str.replace(/\n/g, '')
    str = str.replace(/\s/g, '')
    return str
  },
  formatVCode: function (str) {
    return str.replace(/\s/g, '').replace(/(.{4})/g, '$1 ')
  },
  toNullTrim: function (v) {
    return v == null ? '' : v
  },
  inArray: function (array, obj) {
    for (let i = 0; i < array.length; i++) {
      if (array[i] == obj) {
        //如果要求数据类型也一致，这里可使用恒等号===
        return true
      }
    }

    return false
  },
  GetWeek: function (str) {
    let tmpnewchar = ''

    switch (str + '') {
      case '0':
        tmpnewchar = '零'
        break

      case '1':
        tmpnewchar = '一'
        break

      case '2':
        tmpnewchar = '二'
        break

      case '3':
        tmpnewchar = '三'
        break

      case '4':
        tmpnewchar = '四'
        break

      case '5':
        tmpnewchar = '五'
        break

      case '6':
        tmpnewchar = '六'
        break

      case '7':
        tmpnewchar = '七'
        break

      case '8':
        tmpnewchar = '八'
        break

      case '9':
        tmpnewchar = '九'
        break
      default:
    }

    return tmpnewchar
  },
  GetWeekNum: function (str) {
    let tmpnewchar = -1

    switch (str + '') {
      case '零':
        tmpnewchar = 0
        break

      case '一':
        tmpnewchar = 1
        break

      case '二':
        tmpnewchar = 2
        break

      case '三':
        tmpnewchar = 3
        break

      case '四':
        tmpnewchar = 4
        break

      case '五':
        tmpnewchar = 5
        break

      case '六':
        tmpnewchar = 6
        break

      case '七':
        tmpnewchar = 7
        break

      case '八':
        tmpnewchar = 8
        break

      case '九':
        tmpnewchar = 9
        break

      default:
    }

    return tmpnewchar
  },
  GetLogo(item, defImg) {
    const w = 72
    const h = w
    const LogoList = []

    item.JoinShopList = item.JoinShopList || []

    if (item.Type !== 5) {
      if (item.Verification == 2 || (item.Verification == 3 && (item.JoinShopList === undefined || item.JoinShopList == null || item.JoinShopList.length > 1))) {
        const imgUrl = item.MallLogo || defImg
        LogoList[0] = {
          url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
          isDefaultPics: true,
        }
      } else {
        const imgUrl = (item.JoinShopList.length > 0 && item.JoinShopList[0].Logo) || defImg
        LogoList[0] = {
          url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
          isDefaultPics: true,
        }
      }
    } else {
      LogoList[0] = {
        url: defImg,
        isDefaultPics: true,
      }
    }

    return LogoList
  },
  GetRightDesc: function (item) {
    let text = ''
    let unit = ''

    if (item.Type === 1 || item.Type === 2 || item.Type === 5) {
      switch (item.Type) {
        case 1:
          text = item.ReduceMoney
          unit = '元'
          break

        case 2:
          text = item.DiscountAmount
          unit = '折'
          break

        case 5:
          if (item.InsteadMoney > 0) {
            unit = '元'
            text = item.InsteadMoney
          } else if (item.InsteadTime > 0) {
            text = item.InsteadTime % 30 === 0 ? (item.InsteadTime % 60 === 0 ? (item.InsteadTime / 60.0).toFixed(0) : (item.InsteadTime / 60.0).toFixed(1)) : item.InsteadTime
            unit = item.InsteadTime % 30 === 0 ? '小时' : '分钟'
          }
          break

        default:
      }
    }

    return {
      isSupportMulti: item.Verification == 3 && item.JoinShopList !== undefined && item.JoinShopList !== null && item.JoinShopList.length > 1,
      isShowRight: !common.isNullOrEmpty(text),
      text: text,
      unit: unit,
    }
  },
  GetRemarkList: function (item) {
    const maxC = 10
    const list = []

    for (let i = 1; i <= maxC; i++) {
      const AttrString = `Remark${i}`
      const model = item[AttrString]

      if (model !== undefined && model != null) {
        list.push({
          DescName: model.DescName,
          DescValue: model.DescValue || '',
          IsShowOnPage: model.IsShowOnPage || false,
        })
      }
    }

    return list
  },

  GetWeekInfo(num) {
    let str = ''

    switch (num) {
      case 1:
        str = '周一'
        break

      case 2:
        str = '周二'
        break

      case 3:
        str = '周三'
        break

      case 4:
        str = '周四'
        break

      case 5:
        str = '周五'
        break

      case 6:
        str = '周六'
        break

      case 7:
        str = '周日'
        break

      default:
        str = '周一'
    }

    return str
  },

  GetTime(str) {
    const _str = str || ''

    if (_str === '' || _str.split(':').length < 2) {
      return _str
    }

    return `${_str.split(':')[0]}:${_str.split(':')[1]}`
  },

  /**
   * 判断指定日期时间是否在某个时间段内
   * @param {string} dateString 日期时间字符串，如 '2019-04-30 15:38:27'
   * @param {string} startTime 开始时间，如 '15:38:26'
   * @param {string} endTime 结束时间，如 '15:38:28'
   * @returns {boolean} isTimeInRange('2019-04-30 15:38:27', '15:38:26', '15:38:28') // true
   */
  isTimeInRange: function (dateString, startTime, endTime) {
    const date = new Date(dateString)
    const dateStart = new Date(date)
    const dateEnd = new Date(date)

    const [startHours, startMinutes, startSeconds] = startTime.split(':').map(Number)
    const [endHours, endMinutes, endSeconds] = endTime.split(':').map(Number)

    dateStart.setHours(startHours, startMinutes, startSeconds)
    dateEnd.setHours(endHours, endMinutes, endSeconds)

    return date >= dateStart && date <= dateEnd
  },

  GetUseTimeObj: function (PartTimeList, DPTList) {
    const _partTimeList = PartTimeList || []

    const _dPTList = DPTList || []

    const res = []

    if (_dPTList.length === 0) {
      let tempW = ''

      if (_partTimeList.length) {
        _partTimeList.forEach((item, index) => {
          tempW += `${this.GetWeekInfo(item)}${index === _partTimeList.length - 1 ? '' : ' '}`
        })

        res.push({
          weekText: tempW,
          timeText: [],
        })
      }

      return res
    }

    const resTemp = []
    PartTimeList.forEach((item, index) => {
      const tempW = `${this.GetWeekInfo(item)}`
      let _str = ''

      if (DPTList.length > 0) {
        const tempTimeArr = DPTList.filter((d) => d.Week === item)
        _str = ''

        for (let i = 0, len = tempTimeArr.length; i < len; i++) {
          _str += `${this.GetTime(tempTimeArr[i].TimeBegin)}-${this.GetTime(tempTimeArr[i].TimeEnd)}${i === len - 1 ? '' : '$'}`
        }

        resTemp.push({
          weekText: tempW,
          timeText: _str,
        })
      }
    })
    const hasWeekCal = []

    for (let i = 0, len = resTemp.length; i < len; i++) {
      if (hasWeekCal.indexOf(resTemp[i].timeText) > -1) {
        continue
      }

      const temp = resTemp.filter((item) => (item.timeText = resTemp[i].timeText))
      let timeTemp = ''
      let _strT = ''

      for (let j = 0, len1 = temp.length; j < len1; j++) {
        if (timeTemp === '') {
          timeTemp = temp[j].timeText
        }

        _strT += `${temp[j].weekText}${j === len1 - 1 ? '' : ' '}`
      }

      hasWeekCal.push(resTemp[i].timeText)
      res.push({
        weekText: _strT,
        timeText: timeTemp.split('$'),
      })
    }

    return res
  },
}
module.exports = CUtil
