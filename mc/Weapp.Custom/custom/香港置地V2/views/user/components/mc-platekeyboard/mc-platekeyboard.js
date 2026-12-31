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
        if (newVal == undefined) { return }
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
    isIphoneX: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        this.setData({
          _isIphoneX: newVal,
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
      }, {
        'label': 'I',
        'val': 'I',
      }, {
        'label': 'O',
        'val': 'O',
      }, {
        'label': 'P',
        'val': 'P',
      }, {
        'label': 'A',
        'val': 'A',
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
    _isIphoneX: false,
    hasDelay: true,
  },
  lifetimes: {
    attached () {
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
    created () {
    },
    ready (){
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove (e) {

    },

    _defaultProviceSet (val){
      this.setData({
        firstPlateNo: val,
      })
    },
    _firstHandle (isFirst) {
      let arr = this.properties.dfPlate.split(''), arrLength = arr.length, isShowLC = (arrLength == 8) ? false : true
      for (let i = arrLength; i < 8; i++) {
        arr[i] = ''
      }
      // let firstPlateNo = this.data.firstPlateNo;
      // if (isFirst) {
      //   firstPlateNo = this.properties.dfPlate;
      // }
      this.setData({
        //firstPlateNo: firstPlateNo,
        plateArr: arr,
        isShowLC: isShowLC,
      })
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
      })
      //多个车牌时候防止键盘输入不对应
      this.triggerEvent('tapkeybord')
      this.showKB()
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
      // 效果更改 let isShowKBP = (arr.join("").length >= 7 ? false : true); 
      let isShowKBP = (itemIndex < 6), isShowLC = (arr[7] == '')
      itemIndex = (itemIndex >= 6 ? -1 : itemIndex + 1)
      this.setData({
        plateArr: arr,
        itemIndex: itemIndex,
        keyBoardTypeP: (itemIndex > 0 ? 1 : 0),
        //isShowKBP: isShowKBP,
        isShowLC: isShowLC,
      })
      if (!isShowKBP){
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
      this._tapEvent(arr)
      // let arr = this.data.plateArr.slice(0), itemIndex = this.data.itemIndex, isShowLC = itemIndex == 7 || this.data.isShowLC;
      // arr[itemIndex] = "";
      // this.setData({
      //   plateArr: arr,
      //   isShowLC: isShowLC
      // });

      // this._tapEvent(arr);
    },
    deleteItem () {
      let itemIndex = this.data.itemIndex, arr = this.data.plateArr.slice(0)
      arr[itemIndex] = ''
      let isShowLC = (arr[7] != '') ? false : true
      this.setData({
        plateArr: arr,
        itemIndex: (itemIndex == 0 ? 0 : itemIndex - 1),
        keyBoardTypeP: (itemIndex > 0 ? 1 : 0),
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
        isDisabled: arr.slice(0, arr.length - 1).filter((i)=>{ return i == '' }).length > 0,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('tapEvent', myEventDetail, myEventOption)
    }
    , tapIn (e) {
      if (e.target.dataset.itemdis - 0 > 0) {
        return
      }
      this.setData({
        hoverShow: e.target.dataset.text,
      })
    }, tapOut (e) {
      this.setData({
        hoverShow: '',
      })
      this.tapItem(e)
    },
  },
})