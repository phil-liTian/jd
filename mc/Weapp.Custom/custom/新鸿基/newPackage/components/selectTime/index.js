import common from '../../../utils/common'
Component({
  behaviors: [],
  properties: {
    start: {
      type: String,
    },
    end: {
      type: String,
    },

  },
  data: {
    list: [],
  },
  observers: {
    start (value) {
      if(value) {
        this.setList()
      }
    },
  },
  methods: {
    selectHandler ({currentTarget: {dataset: {item}}}) {
      this.setData({
        active: item.startStr === this.data.active ? '' :item.startStr,
      })
      this.triggerEvent('select', {
        start: item.startStr,
        end: item.endStr,
      })
    },
    addZero (n) {
      return n < 10 ? `0${n}` : n
    },
    getTime (time ) {
      const timeObj = typeof time === 'string' ? new Date(time?.replace(/-/g, '/')): new Date()
      const mins = timeObj.getMinutes()
      const hours = timeObj.getHours()
      
      // 向上取整到最近的10分钟
      let minsRes = Math.ceil(mins / 10) * 10
      let hoursRes = hours

      // 如果分钟数变成60，需要进位到下一个小时
      if (minsRes === 60) {
        minsRes = 0
        hoursRes = (hours + 1) % 24
      }

      // // 根据type参数调整时间
      // if (type === 'start') {
      //   // 保持原有逻辑，但基于已经调整过的minsRes
      //   minsRes = minsRes < 30 ? 0 : 30
      // } else {
      //   // 结束时间，如果不是30或00，就取下一个30分或00分
      //   minsRes = minsRes <= 30 ? 30 : 0
      //   if (minsRes === 0) {
      //     hoursRes = (hoursRes + 1) % 24
      //   }
      // }

      minsRes = this.addZero(minsRes)
      hoursRes = this.addZero(hoursRes)

      return new Date(`${common.dateFormat(timeObj, 'yyyy/MM/dd ')}${hoursRes}:${minsRes}:00`)
    },
    setList () {
      let start = this.getTime(null, 'start').getTime()
      // let startOrigin = new Date(this.data.start?.replace(/-/g, '/')).getTime()
      // let start2 = this.getTime(this.data.start, 'start').getTime()
      let now = new Date()
      let twoHoursLater = new Date(start + 2 * 60 * 60 * 1000)
      let nextDay = new Date(now.getFullYear(), now.getMonth(), now.getDate() + 1)
      let end = Math.min(twoHoursLater.getTime(), nextDay.getTime())
      // let end2 = this.getTime(this.data.end, 'end').getTime()
      const dis = 20 * 60 * 1000
      const list = []

      while (end > start) {
        const endTemp = start + dis
        list.push({
          startStr: common.dateFormat(new Date(start), 'HH:mm'),
          endStr: common.dateFormat(new Date(endTemp), 'HH:mm'),
          // isDisabled: !(endTemp <= end2 && start >= start2 && start >= startOrigin),
        })
        start = endTemp
      }
      this.setData({
        list,
      })
    },
  },
})
