Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
    },
    visible: {
      type: Boolean,
      value: false,
    },
  },
  
  data: {
    // 日期时间数据
    dateTimeArray: [[], [], []], // 日期、小时和分钟选项数组
    dateTimeIndex: [0, 0, 0], // 当前选择的索引
    selectedDate: '',
    selectedHour: '',
    selectedMinute: '',
    selectedDateTime: '',
    currentHour: 0,
    currentMinute: 0,
  },
  
  lifetimes: {
    attached () {
      this.initDateTimePicker()
    },
  },
  
  methods: {
    // 初始化日期时间选择器
    initDateTimePicker () {
      // 获取当前日期和时间
      const now = new Date()
      const currentHour = now.getHours()
      const currentMinute = now.getMinutes()
      
      // 保存当前时间，用于后续比较
      this.setData({
        currentHour,
        currentMinute,
      })
      
      // 创建日期选项（今天和明天）
      const dateList = [
        '今天',
        '明天',
      ]
      
      // 创建小时和分钟选项
      const hourList = []
      // 分钟选项将根据选择的小时动态生成
      
      const todayHourList = []
      const tomorrowHourList = []
      
      // 为今天创建小时选项（只包含当前时间之后的选项）
      for (let hour = 0; hour < 24; hour++) {
        // 如果当前分钟 >= 30，则不包含当前小时，因为当前小时没有可用的分钟选项
        if (hour > currentHour || (hour === currentHour && currentMinute < 30)) {
          todayHourList.push(hour.toString().padStart(2, '0'))
        }
      }
      
      // 为明天创建完整的小时选项
      for (let hour = 0; hour < 24; hour++) {
        tomorrowHourList.push(hour.toString().padStart(2, '0'))
      }
      
      // 默认选择今天的第一个可用小时和分钟
      let initialDateIndex = 0
      let initialHourIndex = 0
      let initialMinuteIndex = 0
      
      // 如果今天没有可用小时，则默认选择明天
      if (todayHourList.length === 0) {
        initialDateIndex = 1
        hourList.push(...tomorrowHourList)
      } else {
        hourList.push(...todayHourList)
        
        // 如果当前时间的分钟超过30，则默认选择00分
        // 注意：由于我们已经在生成小时选项时排除了当前分钟>=30的当前小时
        // 所以这里选择的小时已经是下一个小时了
        if (currentMinute > 30) {
          initialMinuteIndex = 0
        } else {
          // 否则，根据当前分钟选择合适的分钟索引
          initialMinuteIndex = currentMinute <= 0 ? 0 : 1
        }
      }
      
      const selectedDate = dateList[initialDateIndex]
      const selectedHour = hourList[initialHourIndex]
      
      // 根据选择的日期和小时生成分钟选项
      this.generateMinuteOptions(initialDateIndex, selectedHour)
      
      // 获取生成的分钟列表
      const generatedMinuteList = this.data.dateTimeArray[2] || ['00', '30']
      const selectedMinute = generatedMinuteList[initialMinuteIndex]
      
      this.setData({
        dateTimeArray: [dateList, hourList, generatedMinuteList],
        dateTimeIndex: [initialDateIndex, initialHourIndex, initialMinuteIndex],
        selectedDate,
        selectedHour,
        selectedMinute,
        selectedDateTime: `${selectedDate} ${selectedHour}:${selectedMinute}`,
      })
    },
    
    // 生成分钟选项
    generateMinuteOptions (dateIndex, selectedHour) {
      const { currentHour  } = this.data
      
      // 只使用00和30两个分钟选项
      let minuteList = ['00', '30']
      
      // 如果是今天且选择的小时等于当前小时，则只显示大于当前分钟的选项
      if (dateIndex === 0 && parseInt(selectedHour) === currentHour) {
        // minuteList = minuteList.filter(minute => parseInt(minute) > currentMinute)
        
        // 如果没有可用的分钟选项，返回空数组
        if (minuteList.length === 0) {
          return []
        }
      }
      
      const dateTimeArray = [...this.data.dateTimeArray]
      dateTimeArray[2] = minuteList
      
      this.setData({
        dateTimeArray,
      })
      
      return minuteList
    },
    
    // 更新时间选项
    updateTimeOptions (dateIndex) {
      // 重新获取当前时间，确保使用最新的时间
      const now = new Date()
      const currentHour = now.getHours()
      const currentMinute = now.getMinutes()
      
      // 更新保存的当前时间
      this.setData({
        currentHour,
        currentMinute,
      })
      
      let hourList = []
      if (dateIndex === 0) { // 今天
        // 只包含当前时间之后的选项
        for (let hour = 0; hour < 24; hour++) {
          // 如果当前分钟 >= 30，则不包含当前小时，因为当前小时没有可用的分钟选项
          if (hour > currentHour || (hour === currentHour && currentMinute < 30)) {
            hourList.push(hour.toString().padStart(2, '0'))
          }
        }
   
        // 如果今天没有可用小时，则切换到明天
        if (hourList.length === 0) {
          this.setData({
            dateTimeIndex: [1, 0, 0],
          })
          this.updateTimeOptions(1)
          return
        }
      } else { // 明天
        // 包含所有小时选项
        for (let hour = 0; hour < 24; hour++) {
          hourList.push(hour.toString().padStart(2, '0'))
        }
      }
      
      const dateTimeArray = [...this.data.dateTimeArray]
      dateTimeArray[1] = hourList
      
      // 更新选中的日期和小时
      const selectedDate = this.data.dateTimeArray[0][dateIndex]
      const selectedHour = hourList[0]
      
      // 根据选择的日期和小时生成分钟选项
      const minuteList = this.generateMinuteOptions(dateIndex, selectedHour)
      
      // 如果没有可用的分钟选项，可能需要选择下一个小时
      if (minuteList.length === 0 && hourList.length > 1) {
        const nextHour = hourList[1]
        const nextMinuteList = this.generateMinuteOptions(dateIndex, nextHour)
        
        this.setData({
          dateTimeArray,
          dateTimeIndex: [dateIndex, 1, 0],
          selectedDate,
          selectedHour: nextHour,
          selectedMinute: nextMinuteList[0],
          selectedDateTime: `${selectedDate} ${nextHour}:${nextMinuteList[0]}`,
        })
        return
      }
      
      const selectedMinute = minuteList[0]
      
      this.setData({
        dateTimeArray,
        dateTimeIndex: [dateIndex, 0, 0],
        selectedDate,
        selectedHour,
        selectedMinute,
        selectedDateTime: `${selectedDate} ${selectedHour}:${selectedMinute}`,
      })
    },
    
    // 日期选择变化处理
    bindDateChange (e) {
      const dateIndex = e.detail.value[0]  // 获取数组的第一个元素
      this.updateTimeOptions(dateIndex)
    },
    
    // 小时选择变化处理
    bindHourChange (e) {

      const hourIndex = e.detail.value[0]  // 获取数组的第一个元素
      const dateIndex = this.data.dateTimeIndex[0]
      const selectedHour = this.data.dateTimeArray[1][hourIndex]
      const selectedDate = this.data.selectedDate
      
      // 根据选择的日期和小时生成分钟选项
      const minuteList = this.generateMinuteOptions(dateIndex, selectedHour)
  
      // 如果没有可用的分钟选项（这种情况不应该发生，因为UI已经限制了）
      if (minuteList.length === 0) {
        return
      }
      
      const selectedMinute = minuteList[0]
      
      this.setData({
        dateTimeIndex: [dateIndex, hourIndex, 0],
        selectedHour,
        selectedMinute,
        selectedDateTime: `${selectedDate} ${selectedHour}:${selectedMinute}`,
      })
    },
    
    // 分钟选择变化处理
    bindMinuteChange (e) {
      const minuteIndex = e.detail.value[0]  // 获取数组的第一个元素
      const selectedMinute = this.data.dateTimeArray[2][minuteIndex]
      const selectedDate = this.data.selectedDate
      const selectedHour = this.data.selectedHour
      
      this.setData({
        dateTimeIndex: [this.data.dateTimeIndex[0], this.data.dateTimeIndex[1], minuteIndex],
        selectedMinute,
        selectedDateTime: `${selectedDate} ${selectedHour}:${selectedMinute}`,
      })
    },
    
    // 重置选择
    onReset () {
      this.initDateTimePicker()
    },
    
    // 确认选择
    onConfirm () {
      const { selectedDateTime, selectedDate, selectedHour, selectedMinute } = this.data
      
      // 计算时间戳
      const now = new Date()
      const today = new Date(now.getFullYear(), now.getMonth(), now.getDate())
      
      // 根据选择的日期（今天/明天）设置日期
      const dateOffset = selectedDate === '今天' ? 0 : 1
      const targetDate = new Date(today)
      targetDate.setDate(today.getDate() + dateOffset)
      
      // 设置小时和分钟
      targetDate.setHours(parseInt(selectedHour), parseInt(selectedMinute), 0, 0)
      
      // 获取时间戳（毫秒）
      const timestamp = targetDate.getTime()
      
      // 触发事件，同时返回选择的日期时间字符串和时间戳
      this.triggerEvent('confirm', {
        selectedDateTime,
        timestamp,
      })
      this.triggerEvent('close')
    },
  },
})