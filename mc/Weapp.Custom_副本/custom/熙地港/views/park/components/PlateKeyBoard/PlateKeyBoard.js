// components/PlateKeyBoard/PlateKeyBoard.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    dfPlate: {
      type: String,
      value: '',
      observer: function (newVal) {
        if (newVal == undefined || newVal == '') { return }
        this._firstHandle()
      },
    },
    defaultProvince: {
      type: String,
      value: '',
      observer: function (newVal) {
        if (newVal == undefined) { return }
        this._defaultProviceSet(newVal)
      },
    },
    isAutoShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _isAutoShow: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isFirstHanle: true,
    firstPlateNo: '',
    plateArr: ['', '', '', '', '', '', '', ''],
    itemIndex: -1,
    isShowLC: true,
    isShowKBP: false,
    keyBoardTypeP: 0,
    hoverShow: '',
    keyset: {
      'province': [{
        'label': '\u4eac',
        'val': '\u4eac',
      }, {
        'label': '\u6caa',
        'val': '\u6caa',
      }, {
        'label': '\u7ca4',
        'val': '\u7ca4',
      }, {
        'label': '\u6d25',
        'val': '\u6d25',
      }, {
        'label': '\u5180',
        'val': '\u5180',
      }, {
        'label': '\u664b',
        'val': '\u664b',
      }, {
        'label': '\u8499',
        'val': '\u8499',
      }, {
        'label': '\u8fbd',
        'val': '\u8fbd',
      }, {
        'label': '\u5409',
        'val': '\u5409',
      }, {
        'label': '\u9ed1',
        'val': '\u9ed1',
      }, {
        'label': '\u82cf',
        'val': '\u82cf',
      }, {
        'label': '\u6d59',
        'val': '\u6d59',
      }, {
        'label': '\u7696',
        'val': '\u7696',
      }, {
        'label': '\u95fd',
        'val': '\u95fd',
      }, {
        'label': '\u8d63',
        'val': '\u8d63',
      }, {
        'label': '\u9c81',
        'val': '\u9c81',
      }, {
        'label': '\u8c6b',
        'val': '\u8c6b',
      }, {
        'label': '\u9102',
        'val': '\u9102',
      }, {
        'label': '\u6e58',
        'val': '\u6e58',
      }, {
        'label': '\u6842',
        'val': '\u6842',
      }, {
        'label': '\u743c',
        'val': '\u743c',
      }, {
        'label': '\u6e1d',
        'val': '\u6e1d',
      }, {
        'label': '\u5ddd',
        'val': '\u5ddd',
      }, {
        'label': '\u8d35',
        'val': '\u8d35',
      }, {
        'label': '\u4e91',
        'val': '\u4e91',
      }, {
        'label': '\u85cf',
        'val': '\u85cf',
      }, {
        'label': '\u9655',
        'val': '\u9655',
      }, {
        'label': '\u7518',
        'val': '\u7518',
      }, {
        'label': '\u9752',
        'val': '\u9752',
      }, {
        'label': '\u5b81',
        'val': '\u5b81',
      }, {
        'type': 'switch1',
      }, {
        'label': '\u65b0',
        'val': '\u65b0',
      }, {
        'label': '\u4f7f',
        'val': '\u4f7f',
      }, {
        'label': '\u9886',
        'val': '\u9886',
      }, {
        'label': '\u8b66',
        'val': '\u8b66',
      }, {
        'label': '\u5b66',
        'val': '\u5b66',
      }, {
        'label': '\u6e2f',
        'val': '\u6e2f',
      }, {
        'label': '\u6fb3',
        'val': '\u6fb3',
      }, {
        'type': 'delete',
      }],
      'area': [{
        'label': '1',
        'val': '1',
      }, {
        'label': '2',
        'val': '2',
      }, {
        'label': '3',
        'val': '3',
      }, {
        'label': '4',
        'val': '4',
      }, {
        'label': '5',
        'val': '5',
      }, {
        'label': '6',
        'val': '6',
      }, {
        'label': '7',
        'val': '7',
      }, {
        'label': '8',
        'val': '8',
      }, {
        'label': '9',
        'val': '9',
      }, {
        'label': '0',
        'val': '0',
      }, {
        'label': 'Q',
        'val': 'Q',
      }, {
        'label': 'W',
        'val': 'W',
      }, {
        'label': 'E',
        'val': 'E',
      }, {
        'label': 'R',
        'val': 'R',
      }, {
        'label': 'T',
        'val': 'T',
      }, {
        'label': 'Y',
        'val': 'Y',
      }, {
        'label': 'U',
        'val': 'U',
        activeClass: getApp().globalData.mallId === 13134 ? 'item-active' : '',
      }, {
        'label': 'I',
        'val': 'I',
      }, {
        'label': 'O',
        'val': 'O',
        'disbtn': true,
      }, {
        'label': 'P',
        'val': 'P',
      }, {
        'label': 'A',
        'val': 'A',
        activeClass: 'item-active',
      }, {
        'label': 'S',
        'val': 'S',
      }, {
        'label': 'D',
        'val': 'D',
      }, {
        'label': 'F',
        'val': 'F',
      }, {
        'label': 'G',
        'val': 'G',
      }, {
        'label': 'H',
        'val': 'H',
      }, {
        'label': 'J',
        'val': 'J',
      }, {
        'label': 'K',
        'val': 'K',
      }, {
        'label': 'L',
        'val': 'L',
      }, {
        'type': 'switch2',
      }, {
        'label': 'Z',
        'val': 'Z',
      }, {
        'label': 'X',
        'val': 'X',
      }, {
        'label': 'C',
        'val': 'C',
      }, {
        'label': 'V',
        'val': 'V',
        activeClass: getApp().globalData.mallId === 13135 ? 'item-active' : '',
      }, {
        'label': 'B',
        'val': 'B',
      }, {
        'label': 'N',
        'val': 'N',
      }, {
        'label': 'M',
        'val': 'M',
      }, {
        'type': 'delete',
      }],
    },
    animationData: {},
    kbAnimationData: {},
    screenHeight: 0,
    screenWidth: 0,
    startY: 0,
    kbMoveFuc_M: 'linear',
    kbMoveFuc: 'ease',
    kbMoveTime: 250,
    kbMoveHeight: 0,
    _isAdjust: false,
    _isAutoShow: false, //弹框是否自动弹起
    specialTxt: ['粤','京','云','闽','青','琼'],
    hasDelay: true,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove (e) { },
    _defaultProviceSet (val) {
      this.setData({
        firstPlateNo: val,
      })
    },
    async _showKeyBordEvent () {
      //直接触发，逻辑留给调用方处理
      const { bottom, keyboardHeight } = await this.getDomInfo()
      const myEventDetail = {
        bottom,
        keyboardHeight,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('showEvent', myEventDetail, myEventOption)
    },
    _hideKeyBordEvent () {
      //直接触发，逻辑留给调用方处理
      const myEventDetail = {
        bottom: 0,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('hideEvent', myEventDetail, myEventOption)
    },
    _firstHandle () {
      console.log('dfPlate', this.properties.dfPlate)
      console.log('plateArr', this.data.plateArr)
      let arr = this.properties.dfPlate.split(''), arrLength = arr.length, isShowLC = (arrLength == 8) ? false : true
      for (let i = arrLength; i < 8; i++) {
        arr[i] = ''
      }
      if (arr.length > 0) {
        let OIndex = -1
        for (let j = 0; j < this.data.keyset.area.length; j++) {
          if (this.data.keyset.area[j].label == 'O') {
            OIndex = j
            break
          }
        }
        if (OIndex != -1) {
          this.setData({
            plateArr: arr,
            isShowLC: isShowLC,
            [`keyset.area[${OIndex}].disbtn`]: !this.data.specialTxt.includes(arr[0]),
          })
        } else {
          this.setData({
            plateArr: arr,
            isShowLC: isShowLC,
          })
        }
      } else {
        this.setData({
          plateArr: arr,
          isShowLC: isShowLC,
        })
      }
      //添加首次键盘自动弹起逻辑
      if (this.data._isAutoShow) {
        if (arrLength < 7) {
          this.setData({
            itemIndex: arrLength,
            isShowKBP: true,
            keyBoardTypeP: (arrLength > 0 ? 1 : 0),
          }, () => {
            this._showKeyBordEvent()
            this.showKB()
          })
        }
      }
      if (arrLength >= 7) {
        this.hidePanel_N()
      }
      this._tapEvent(arr)
    },

    startAnimation (translateY, easeFunc = this.data.kbMoveFuc) {
      const animationKB = wx.createAnimation({
        duration: this.data.hasDelay ? this.data.kbMoveTime : 0,
        timingFunction: easeFunc,
      })
      this.animation = animationKB
      animationKB.translateY(translateY).step()
      this.setData({
        kbAnimationData: animationKB.export(),
      })
    },
    showKB () {
      wx.createSelectorQuery().in(this).select('#keyboard').boundingClientRect((rect) => {
        if (rect != null) {
          this.data.kbMoveHeight = rect.height
          this.startAnimation(0)
        }
      }).exec()
    },
    hideKB () {
      this.startAnimation('100%')
      this._hideKeyBordEvent()
    },
    flexItemTap (e) {
      let itemIndex = e.currentTarget.dataset.index - 0
      // 修正点击框高亮
      if (!(itemIndex == 0 || itemIndex == 1)) {
        let arrStr = this.data.plateArr.join('')
        if (arrStr.length <= 1) {
          itemIndex = arrStr.length
        }
      }
      this.setData({
        itemIndex: itemIndex,
        isShowKBP: true,
        keyBoardTypeP: (itemIndex > 0 ? 1 : 0),
      }, () => {
        this._showKeyBordEvent()
        this.showKB()
      })

    },
    switchKB (e) {
      this.setData({
        keyBoardTypeP: (e.target.dataset.kbtype - 0),
      })
    },
    tapItem (e) {
      if (e.target.dataset.itemdis - 0 > 0) {
        return
      }
      let arr = this.data.plateArr.slice(0), itemIndex = this.data.itemIndex
      if (!(itemIndex > -1 && itemIndex < 8)) {
        this._tapEvent(arr)
        return
      }
      arr[itemIndex] = e.target.dataset.text
      let isShowKBP = (itemIndex < 7), isShowLC = (arr[7] == '')
      itemIndex = (itemIndex >= 7 ? -1 : itemIndex + 1)
      let OIndex = -1, OIsTrue = false
      // 如果点击的是省份
      if (itemIndex == 1) {
        for (let j = 0; j < this.data.keyset.area.length; j++) {
          if (this.data.keyset.area[j].label == 'O') {
            OIndex = j
            break
          }
        }
        OIsTrue = !this.data.specialTxt.includes(arr[0])
        this.setData({
          plateArr: arr,
          itemIndex: itemIndex,
          keyBoardTypeP: (itemIndex > 0 ? 1 : 0),
          isShowLC: isShowLC,
          [`keyset.area[${OIndex}].disbtn`]: OIsTrue,
        })

      } else {
        this.setData({
          plateArr: arr,
          itemIndex: itemIndex,
          keyBoardTypeP: (itemIndex > 0 ? 1 : 0),
          isShowLC: isShowLC,
        })
      }

      if (!isShowKBP) {
        this.hidePanel_N()
      }
      this._tapEvent(arr)
    },
    hidePanel_S (e) {
      this.setData({
        hasDelay: false,
      })

      if (e.changedTouches.length !== 1) return

      this.setData({
        startY: e.changedTouches[0].clientY,
      })
    },
    hidePanel_M (e) {
      if (e.changedTouches.length !== 1) return

      var clientY = e.changedTouches[0].clientY

      let last = clientY - this.data.startY
      if (last < 10) {
        last = 0
        return
      }
      if (last > this.data.kbMoveHeight) {
        last = this.data.kbMoveHeight
      }

      this.startAnimation(last)
    },
    hidePanel_E (e) {
      if (e.changedTouches.length !== 1) return

      const endY = e.changedTouches[0].clientY
      const last = endY - this.data.startY > this.data.kbMoveHeight / 2 ? this.data.kbMoveHeight : 0

      if (last === this.data.kbMoveHeight) {
        this.setData({
          itemIndex: -1,
        })
        this._hideKeyBordEvent()
      }
      this.setData({
        hasDelay: true,
      }, () => {
        setTimeout(() => {
          this.startAnimation(last, this.data.kbMoveFuc_M)
        }, 80)
      })
    },
    hidePanel_N (e) {
      this.setData({
        itemIndex: -1,
      })
      this.hideKB()
    },
    clearFI () {
      let arr = this.data.defaultProvince.split(''), arrLength = arr.length, isShowLC = !(arrLength == 8), itemIndex = (arrLength >= 7 ? -1 : arrLength), isShowKBP = !(arrLength >= 7), keyBoardTypeP = itemIndex > 0 ? 1 : 0
      for (let i = arrLength; i < 8; i++) {
        arr[i] = ''
      }
      this.setData({
        isShowKBP: isShowKBP,
        itemIndex: itemIndex,
        plateArr: arr,
        keyBoardTypeP: keyBoardTypeP,
        isShowLC: isShowLC,
      })
      if (isShowKBP) {
        this._showKeyBordEvent()
      } else {
        this._hideKeyBordEvent()
      }
      this._tapEvent(arr)
    },
    deleteItem () {
      let itemIndex = this.data.itemIndex, arr = this.data.plateArr.slice(0)
      arr[itemIndex] = ''
      let isShowLC = !(arr[7] != '')
      let keyBoardTypeP = (itemIndex > 1 ? 1 : 0)
      this.setData({
        plateArr: arr,
        itemIndex: (itemIndex == 0 ? 0 : itemIndex - 1),
        keyBoardTypeP: keyBoardTypeP,
        isShowLC: isShowLC,
      })
      this._tapEvent(arr)
    },
    getPlate () {
      return this.data.plateArr.join('')
    },
    _tapEvent (arr) {
      this.properties.dfPlate = arr.join('')
      //直接触发，逻辑留给调用方处理
      const myEventDetail = {
        plateNo: arr.join(''),
        isDisabled: arr.slice(0, arr.length - 1).filter((i) => { return i == '' }).length > 0,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('tapEvent', myEventDetail, myEventOption)
    },
    tapIn (e) {
      if (e.target.dataset.itemdis - 0 > 0) {
        return
      }
      this.setData({
        hoverShow: e.target.dataset.text,
      })
    },
    tapOut (e) {
      this.setData({
        hoverShow: '',
      })
      this.tapItem(e)
    }, 
    queryElementInfoSync (ele, _this = null) {
      return new Promise((resolve) => {
        const dom = _this ? wx.createSelectorQuery().in(_this) : wx.createSelectorQuery()
        dom
          .select(ele)
          .boundingClientRect((res) => {
            if (res != null) {
              resolve(res)
            } else {
              resolve(null)
            }
          })
          .exec()
      })
    },
    getDomInfo () {
      return new Promise(async (resolve) => {
        const res1 = await this.queryElementInfoSync('#keyboard', this)
        const res2 = await this.queryElementInfoSync('#plate-input', this)
        let bottom = 0
        let keyboardHeight = 0
        if (res1 != null && res2 != null) {
          keyboardHeight = res1.height
          const distance = getApp().globalData.windowHeight - (res2.top + res2.height)
          if (distance <= res1.height) {
            bottom = res1.height - distance + res2.height
          }
        }
        resolve({ bottom, keyboardHeight })
      })
    },
  },
})