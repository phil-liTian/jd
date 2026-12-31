// components/PlateKeyBoard/PlateKeyBoard.js
Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['my-class'],
  options: {
    styleIsolation: 'apply-shared',
  },
  properties: {
    canup: {
      type: Boolean,
      value: true,
    },
    dfPlate: {
      type: String,
      value: '',
      observer: function(newVal) {
        if (newVal == undefined || newVal == '') {
          return
        }
        this._firstHandle()
      },
    },
    defaultProvince: {
      type: String,
      value: '',
      observer: function(newVal) {
        if (newVal == undefined) {
          return
        }
        this._defaultProviceSet(newVal)
      },
    },
    isIphoneX: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this.setData({
          _isIphoneX: newVal,
        })
        this.iphoneX_reset()
      },
    },
    isAutoShow: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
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
      province: [
        {
          label: '\u4eac',
          val: '\u4eac',
        },
        {
          label: '\u6caa',
          val: '\u6caa',
        },
        {
          label: '\u7ca4',
          val: '\u7ca4',
        },
        {
          label: '\u6d25',
          val: '\u6d25',
        },
        {
          label: '\u5180',
          val: '\u5180',
        },
        {
          label: '\u664b',
          val: '\u664b',
        },
        {
          label: '\u8499',
          val: '\u8499',
        },
        {
          label: '\u8fbd',
          val: '\u8fbd',
        },
        {
          label: '\u5409',
          val: '\u5409',
        },
        {
          label: '\u9ed1',
          val: '\u9ed1',
        },
        {
          label: '\u82cf',
          val: '\u82cf',
        },
        {
          label: '\u6d59',
          val: '\u6d59',
        },
        {
          label: '\u7696',
          val: '\u7696',
        },
        {
          label: '\u95fd',
          val: '\u95fd',
        },
        {
          label: '\u8d63',
          val: '\u8d63',
        },
        {
          label: '\u9c81',
          val: '\u9c81',
        },
        {
          label: '\u8c6b',
          val: '\u8c6b',
        },
        {
          label: '\u9102',
          val: '\u9102',
        },
        {
          label: '\u6e58',
          val: '\u6e58',
        },
        {
          label: '\u6842',
          val: '\u6842',
        },
        {
          label: '\u743c',
          val: '\u743c',
        },
        {
          label: '\u6e1d',
          val: '\u6e1d',
        },
        {
          label: '\u5ddd',
          val: '\u5ddd',
        },
        {
          label: '\u8d35',
          val: '\u8d35',
        },
        {
          label: '\u4e91',
          val: '\u4e91',
        },
        {
          label: '\u85cf',
          val: '\u85cf',
        },
        {
          label: '\u9655',
          val: '\u9655',
        },
        {
          label: '\u7518',
          val: '\u7518',
        },
        {
          label: '\u9752',
          val: '\u9752',
        },
        {
          label: '\u5b81',
          val: '\u5b81',
        },
        {
          type: 'switch1',
        },
        {
          label: '\u65b0',
          val: '\u65b0',
        },
        {
          label: '\u4f7f',
          val: '\u4f7f',
        },
        {
          label: '\u9886',
          val: '\u9886',
        },
        {
          label: '\u8b66',
          val: '\u8b66',
        },
        {
          label: '\u5b66',
          val: '\u5b66',
        },
        {
          label: '\u6e2f',
          val: '\u6e2f',
        },
        {
          label: '\u6fb3',
          val: '\u6fb3',
        },
        {
          type: 'delete',
        },
      ],
      area: [
        {
          label: '1',
          val: '1',
        },
        {
          label: '2',
          val: '2',
        },
        {
          label: '3',
          val: '3',
        },
        {
          label: '4',
          val: '4',
        },
        {
          label: '5',
          val: '5',
        },
        {
          label: '6',
          val: '6',
        },
        {
          label: '7',
          val: '7',
        },
        {
          label: '8',
          val: '8',
        },
        {
          label: '9',
          val: '9',
        },
        {
          label: '0',
          val: '0',
        },
        {
          label: 'Q',
          val: 'Q',
        },
        {
          label: 'W',
          val: 'W',
        },
        {
          label: 'E',
          val: 'E',
        },
        {
          label: 'R',
          val: 'R',
        },
        {
          label: 'T',
          val: 'T',
        },
        {
          label: 'Y',
          val: 'Y',
        },
        {
          label: 'U',
          val: 'U',
        },
        {
          label: 'I',
          val: 'I',
        },
        {
          label: 'O',
          val: 'O',
          disbtn: true,
        },
        {
          label: 'P',
          val: 'P',
        },
        {
          label: 'A',
          val: 'A',
        },
        {
          label: 'S',
          val: 'S',
        },
        {
          label: 'D',
          val: 'D',
        },
        {
          label: 'F',
          val: 'F',
        },
        {
          label: 'G',
          val: 'G',
        },
        {
          label: 'H',
          val: 'H',
        },
        {
          label: 'J',
          val: 'J',
        },
        {
          label: 'K',
          val: 'K',
        },
        {
          label: 'L',
          val: 'L',
        },
        {
          type: 'switch2',
        },
        {
          label: 'Z',
          val: 'Z',
        },
        {
          label: 'X',
          val: 'X',
        },
        {
          label: 'C',
          val: 'C',
        },
        {
          label: 'V',
          val: 'V',
        },
        {
          label: 'B',
          val: 'B',
        },
        {
          label: 'N',
          val: 'N',
        },
        {
          label: 'M',
          val: 'M',
        },
        {
          type: 'delete',
        },
      ],
    },
    animationData: {},
    kbAnimationData: {},
    screenHeight: 0,
    screenWidth: 0,
    startY: 0,
    kbMoveFuc_M: 'linear',
    kbMoveFuc: 'ease',
    kbMoveTime: 250,
    kbMoveHeight: 258,
    kbBottom: -516,
    _isIphoneX: false,
    _isAdjust: false,
    _isAutoShow: false, //弹框是否自动弹起
    specialTxt: '粤',
  },
  lifetimes: {
    attached() {
      // 默认值操作
      //this._firstHandle();
      //获取屏幕宽高
      // var _this = this;
      // wx.getSystemInfo({
      //   success: function (res) {
      //     _this.setData({
      //       screenHeight: res.windowHeight,
      //       screenWidth: res.windowWidth,
      //     });
      //   }
      // });
    },
    created() {},
    ready() {},
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove(e) {},
    iphoneX_reset() {
      const curHandle = this
      let khMoveHeight = this.data.kbMoveHeight + (this.data._isIphoneX ? 34 : 0),
        kbBottom = this.data.kbBottom + (this.data._isIphoneX ? -84 : 0)
      this.setData({
        kbMoveHeight: khMoveHeight,
        kbBottom: kbBottom,
      })
      curHandle.data._isAdjust = true //等有X手机调试
    },
    _defaultProviceSet(val) {
      this.setData({
        firstPlateNo: val,
      })
    },
    _showKeyBordEvent() {
      //直接触发，逻辑留给调用方处理
      const myEventDetail = {} // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('showEvent', myEventDetail, myEventOption)
    },
    _hideKeyBordEvent() {
      //直接触发，逻辑留给调用方处理
      const myEventDetail = {} // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('hideEvent', myEventDetail, myEventOption)
    },
    _firstHandle(isFirst) {
      console.log('dfPlate', this.properties.dfPlate)
      console.log('plateArr', this.data.plateArr)
      let self = this
      let arr = this.properties.dfPlate.split(''),
        arrLength = arr.length,
        isShowLC = arrLength == 8 ? false : true
      for (let i = arrLength; i < 8; i++) {
        arr[i] = ''
      }
      // let firstPlateNo = this.data.firstPlateNo;
      // if (isFirst) {
      //   firstPlateNo = this.properties.dfPlate;
      // }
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
            ['keyset.area[' + OIndex + '].disbtn']: arr[0] != self.data.specialTxt,
          })
        } else {
          this.setData({
            //firstPlateNo: firstPlateNo,
            plateArr: arr,
            isShowLC: isShowLC,
          })
        }
      } else {
        this.setData({
          //firstPlateNo: firstPlateNo,
          plateArr: arr,
          isShowLC: isShowLC,
        })
      }
      //添加首次键盘自动弹起逻辑
      if (this.data._isAutoShow) {
        if (arrLength < 7) {
          this.setData(
            {
              itemIndex: arrLength,
              isShowKBP: true,
              keyBoardTypeP: arrLength > 0 ? 1 : 0,
            },
            function() {
              self._showKeyBordEvent()
            },
          )
          this.firstMove()
          //setTimeout(() => { this.showKB();}, 400);
        }
      }
      if (arrLength >= 7) {
        this.hidePanel_N()
      }
      this._tapEvent(arr)
    },
    firstMove() {
      const curHandle = this
      curHandle.data.interval = setInterval(() => {
        wx.createSelectorQuery()
          .in(this)
          .select('#keyboard')
          .boundingClientRect(rect => {
            console.log('rect', rect)
            if (rect != null) {
              clearInterval(curHandle.data.interval)
              curHandle.data.kbMoveHeight = rect.height
              curHandle.data.kbBottom = -(2 * rect.height)
              if (this.data._isIphoneX) {
                curHandle.data.kbMoveHeight += 34
                curHandle.data.kbBottom += -84
              }
              curHandle.moveKB()
              curHandle.data._isAdjust = true
            }
          })
          .exec()
      }, 300)
    },
    moveKB() {
      const curHandle = this
      // 打开键盘
      const animationKB = wx.createAnimation({
        duration: curHandle.data.kbMoveTime,
        timingFunction: curHandle.data.kbMoveFuc,
      })
      curHandle.animation = animationKB
      animationKB.translateY(-curHandle.data.kbMoveHeight).step()
      curHandle.setData({
        kbAnimationData: animationKB.export(),
      })
    },
    showKB() {
      const curHandle = this
      if (curHandle.data._isAdjust) {
        curHandle.moveKB()
      } else {
        wx.createSelectorQuery()
          .in(this)
          .select('#keyboard')
          .boundingClientRect(rect => {
            console.log('rect', rect)
            if (rect != null) {
              curHandle.data.kbMoveHeight = rect.height
              curHandle.data.kbBottom = -(2 * rect.height)
            }
            if (this.data._isIphoneX) {
              curHandle.data.kbMoveHeight += 34
              curHandle.data.kbBottom += -84
            }
            curHandle.moveKB()
            curHandle.data._isAdjust = true
          })
          .exec()
      }
    },
    hideKB() {
      // 关闭键盘
      const animationKB = wx.createAnimation({
        duration: this.data.kbMoveTime,
        timingFunction: this.data.kbMoveFuc,
      })
      this.animation = animationKB
      animationKB.translateY(0).step()
      this.setData({
        kbAnimationData: animationKB.export(),
      })
    },
    flexItemTap(e) {
      let self = this
      let itemIndex = e.currentTarget.dataset.index - 0
      // 修正点击框高亮
      if (!(itemIndex == 0 || itemIndex == 1)) {
        let arrStr = this.data.plateArr.join('')
        if (arrStr.length <= 1) {
          itemIndex = arrStr.length
        }
      }
      this.setData(
        {
          itemIndex: itemIndex,
          isShowKBP: true,
          keyBoardTypeP: itemIndex > 0 ? 1 : 0,
        },
        function() {
          self._showKeyBordEvent()
        },
      )

      if (this.data.canup) {
        this.showKB()
      }
    },
    switchKB(e) {
      this.setData({
        keyBoardTypeP: e.target.dataset.kbtype - 0,
      })
    },
    tapItem(e) {
      if (e.target.dataset.itemdis - 0 > 0) {
        return
      }
      let arr = this.data.plateArr.slice(0),
        itemIndex = this.data.itemIndex
      if (!(itemIndex > -1 && itemIndex < 8)) {
        this._tapEvent(arr)
        return
      }
      arr[itemIndex] = e.target.dataset.text
      // 效果更改 let isShowKBP = (arr.join("").length >= 7 ? false : true);
      let isShowKBP = itemIndex < 6,
        isShowLC = arr[7] == ''
      itemIndex = itemIndex >= 6 ? -1 : itemIndex + 1
      let OIndex = -1,
        OIsTrue = false
      // 如果点击的是省份
      if (itemIndex == 1) {
        for (let j = 0; j < this.data.keyset.area.length; j++) {
          if (this.data.keyset.area[j].label == 'O') {
            OIndex = j
            break
          }
        }
        OIsTrue = !(arr[0] == this.data.specialTxt)
        // 处理选择‘粤’，进行已选内容处理
        // if (OIsTrue) {
        //   for (let j = 0; j < arr.length; j++) {
        //     if(arr[j] == 'O') {
        //       arr[j] = ''
        //     }
        //   }
        // }
        // isShowLC = (arr[7] == '')
        this.setData({
          plateArr: arr,
          itemIndex: itemIndex,
          keyBoardTypeP: itemIndex > 0 ? 1 : 0,
          //isShowKBP: isShowKBP,
          isShowLC: isShowLC,
          ['keyset.area[' + OIndex + '].disbtn']: OIsTrue,
        })
      } else {
        this.setData({
          plateArr: arr,
          itemIndex: itemIndex,
          keyBoardTypeP: itemIndex > 0 ? 1 : 0,
          //isShowKBP: isShowKBP,
          isShowLC: isShowLC,
        })
      }

      if (!isShowKBP) {
        this.hidePanel_N()
      }
      this._tapEvent(arr)
    },
    hidePanel_S(e) {
      if (e.touches.length != 1) {
        return
      }
      this.setData({
        //记录触摸起始位置的X坐标
        startY: e.touches[0].clientY,
      })
    },
    hidePanel_D(e) {
      if (e.changedTouches.length != 1) {
        return
      }
      var endY = e.changedTouches[0].clientY
      var last = endY - this.data.startY < this.data.kbMoveHeight / 2 ? this.data.kbMoveHeight : 0
      const animationKB = wx.createAnimation({
        duration: this.data.kbMoveTime,
        timingFunction: this.data.kbMoveFuc_M,
      })
      this.animation = animationKB
      let Ynum = -last
      animationKB.translateY(Ynum).step()
      if (Ynum == 0) {
        this.setData({
          kbAnimationData: animationKB.export(),
          itemIndex: -1,
        })
        this._hideKeyBordEvent()
      } else {
        this.setData({
          kbAnimationData: animationKB.export(),
        })
      }
    },
    hidePanel(e) {
      if (e.touches.length != 1) {
        return
      }
      var clientY = e.touches[0].clientY
      var last = clientY - this.data.startY
      if (last < 10) {
        last = 0
        return
      }
      if (last > this.data.kbMoveHeight) {
        last = this.data.kbMoveHeight
      }
      // 关闭键盘
      const animationKB = wx.createAnimation({
        duration: this.data.kbMoveTime,
        timingFunction: this.data.kbMoveFuc,
      })
      this.animation = animationKB
      let Ynum = -this.data.kbMoveHeight + last
      animationKB.translateY(Ynum).step()
      this.setData({
        kbAnimationData: animationKB.export(),
      })

      // this.setData({
      //   itemIndex: -1,
      //   isShowKBP: false
      // });
      // this.hideKB();
    },
    hidePanel_N(e) {
      // 关闭键盘
      const animationKB = wx.createAnimation({
        duration: this.data.kbMoveTime,
        timingFunction: this.data.kbMoveFuc,
      })
      this.animation = animationKB
      animationKB.translateY('100%').step()
      this.setData({
        kbAnimationData: animationKB.export(),
        itemIndex: -1,
      })
      this._hideKeyBordEvent()
      // this.setData({
      //   itemIndex: -1,
      //   isShowKBP: false
      // });
      // this.hideKB();
    },
    clearFI() {
      let arr = this.data.defaultProvince.split(''),
        arrLength = arr.length,
        isShowLC = !(arrLength == 8),
        itemIndex = arrLength >= 7 ? -1 : arrLength,
        isShowKBP = !(arrLength >= 7),
        keyBoardTypeP = itemIndex > 0 ? 1 : 0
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
      // let arr = this.data.plateArr.slice(0), itemIndex = this.data.itemIndex, isShowLC = itemIndex == 7 || this.data.isShowLC;
      // arr[itemIndex] = "";
      // this.setData({
      //   plateArr: arr,
      //   isShowLC: isShowLC
      // });

      // this._tapEvent(arr);
    },
    deleteItem() {
      let itemIndex = this.data.itemIndex,
        arr = this.data.plateArr.slice(0)
      arr[itemIndex] = ''
      let isShowLC = !(arr[7] != '')
      let keyBoardTypeP = itemIndex > 1 ? 1 : 0
      this.setData({
        plateArr: arr,
        itemIndex: itemIndex == 0 ? 0 : itemIndex - 1,
        keyBoardTypeP: keyBoardTypeP,
        isShowLC: isShowLC,
      })
      this._tapEvent(arr)
    },
    getPlate() {
      return this.data.plateArr.join('')
    },
    _tapEvent(arr) {
      this.properties.dfPlate = arr.join('')
      //直接触发，逻辑留给调用方处理
      const myEventDetail = {
        plateNo: arr.join(''),
        isDisabled:
          arr.slice(0, arr.length - 1).filter(i => {
            return i == ''
          }).length > 0,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('tapEvent', myEventDetail, myEventOption)
    },
    tapIn(e) {
      if (e.target.dataset.itemdis - 0 > 0) {
        return
      }
      this.setData({
        hoverShow: e.target.dataset.text,
      })
    },
    tapOut(e) {
      this.setData({
        hoverShow: '',
      })
      this.tapItem(e)
    },
  },
})
