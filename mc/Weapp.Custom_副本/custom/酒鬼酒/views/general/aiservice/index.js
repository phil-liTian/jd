// views/shopping/winegroup/mygroup/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mallId: getApp().globalData.mallId,
      popShow: false,
      iptHeight: 0,
      msg: '',
      rectHeightPadding: '',
      scrollTop: 0,
      outputLoading: false,
      iptValue: '',
      aiComeArr: [
        { text: '酒体、风格和特色价值', link: '' },
        { text: '快递、发货和发票', link: '' },
        { text: '优惠活动说明', link: '' },
        { text: '订单信息更改', link: '' },
        { text: '酒窖简介', link: '' },
      ],
      aiContentArr: [{ content: '', type: 'welcome' }],
      textmsg: '',
      testParam: JSON.stringify({
        code: 'none',
        mallId: getApp().globalData.mallId,
        from: 'miniApp',
      }),
      customerFields: {
        '06190f0274b24e65991ca64a759c1dfd': '游客', // 用户姓名
        d743402b950f4edd82f110f58f26c638: '', // 手机号码
        f0f61c501de34f0289cea65915efa1f2: '', // 会员卡级
        '3fcc647c847542feac968b0b8689b816': '', // 会员卡号
        abb26b12a8ac4536a694432ef877f004: '', // 酒币总数
        a403c1b79eed448f8383f378bdb82a67: '', // 用户属性
        '26601f53ef194712aff5db5ff3ffcdab': '', // 上级手机号
        '75365f5438104f4c92eae7d6deec7c0f': '', // 上级姓名
        '90b1919bb35449dcb50c7bfb8030a33f': '', // 上级昵称
        '9a24d1cec8394e1a98a7ff492fc8cc06': '', // 订单佣金
      },
      name: '游客',
      Avatar: getApp().globalData.defaultImgUrl,
      userTypeObj: ['', '注册用户', '分销员', '经销商', '平台用户'],
      sessionId: '',
      orderList: [],
      textInProgress: {
        text: '',
      }, // 未结束的对象
      regPhone: /^1[3-9]\d{9}$/,
      regExpress: /^[A-Za-z\d]{10,}$/,
      regNo: /^smo[A-Za-z\d]{20}$/,
      regAll: /^(1[3-9]\d{9}|[A-Za-z\d]{10,}|smo[A-Za-z\d]{20})$/,
      regBtn: /\{[^{}]+\}/g,
      qwId: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.init()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      wx.getSystemInfo({
        success: res => {
          this.platform = res.platform
        },
      })
      this.setPaddingHeigt()
      this.modal = this.selectComponent('#showImage')
    },
    setPaddingHeigt() {
      if (this.data.rectHeightPadding) return
      wx.createSelectorQuery()
        .select('#ipt_main_content')
        .boundingClientRect(rect => {
          this.setData({
            rectHeightPadding: rect.height,
            scrollTop: 0,
          })
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    getHeight(e) {
      console.log(e.detail.height)
      // this.setData({
      //   iptHeight: e.detail.height,
      // })
      if (this.platform !== 'ios') return
      if (this.rectHeight) {
        this.setData({
          iptHeight: this.rectHeight / 2,
        })
      } else {
        wx.createSelectorQuery()
          .select('#ipt')
          .boundingClientRect(rect => {
            this.rectHeight = rect.height
            this.setData({
              iptHeight: rect.height / 2,
            })
          })
          .exec()
      }
    },
    init() {
      Promise.all([this.getCode(), this.getUserInfo()])
        .then(() => {
          this.loginReady = true
        })
        .catch(() => {
          this.loginReady = true
        })
      this.getChatHistory()
      this.getUserOrder()
    },
    getUserOrder() {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let url = `${api.ApiRootUrl_Shopping}custom/chat/UserOrders`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            this.setData({
              orderList: res.d,
            })
          }
        },
        errorCallback: res => {
          console.log(res)
        },
      })
    },
    // 获取会话历史
    getChatHistory() {
      let postData = {
        MallID: getApp().globalData.mallId,
        PageIndex: 1,
      }
      let url = `${api.ApiRootUrl_Shopping}custom/chat/history`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            this.data.sessionId = res.d.SessionID
          }
        },
        errorCallback: res => {
          console.log(res)
        },
      })
    },
    closePop() {
      this.setData({
        popShow: !this.data.popShow,
      })
    },
    sendOrder(e) {
      if (this.data.outputLoading) return
      let id = e.currentTarget.dataset.id
      let obj = this.data.orderList.find(item => {
        return item.OrderID === id
      })
      this.setData({
        aiContentArr: [...this.data.aiContentArr, { content: '', type: 'text2', orderObj: obj, isRight: true }],
        scrollTop: Number(this.data.scrollTop) + 10000,
        iptValue: '',
        popShow: false,
        outputLoading: true,
      })
      this.chat(id)
    },
    inputBindFocus(e) {
      this.getHeight(e)
    },
    bindKeyInput(e) {
      this.setData({
        iptValue: e.detail.value,
      })
    },
    inputConfirm(e) {
      console.log(e.detail.value)
      this.setData({
        aiContentArr: [...this.data.aiContentArr, { content: `${e.detail.value}`, type: 'text' }],
      })
    },
    selectText(e) {
      this.setData({
        iptValue: e.currentTarget.dataset.value,
      })
      this.bindconfirm()
    },
    inputBindBlur() {
      this.setData({
        iptHeight: 0,
      })
    },
    bindconfirm() {
      this.setData({
        iptHeight: 0,
      })
      if (!this.data.iptValue) {
        wx.showToast({
          title: '内容不能为空！',
          icon: 'none',
        })
        return
      }
      if (this.data.outputLoading) return

      this.setData({
        aiContentArr: [...this.data.aiContentArr, { content: `${this.data.iptValue}`, type: 'text', isRight: true }],
        scrollTop: Number(this.data.scrollTop) + 10000,
        outputLoading: true,
      })
      this.chat()
    },
    outputAnswer() {
      if (this.data.answerLoading) return
      this.data.answerLoading = true
      // console.log(replaceText)
      let i = 0,
        j = 0,
        isStart = false
      let arr = [...this.data.aiContentArr]
      clearInterval(this.timer)
      this.timer = setInterval(() => {
        if (!this.data.outputLoading) {
          this.closeLoading()
          return
        }
        let text = this.data.textInProgress.text
        let reg = /\{[^{}]+\}/g
        let btnList = text.match(reg)
        let replaceText = text
        if (!isStart) {
          this.data.aiContentArr.pop()
          isStart = true
          arr = [...this.data.aiContentArr, { content: [{ text: `${replaceText[i] === '#' ? btnList[j] : replaceText[i]}` }], type: 'text' }]
        } else if (arr[arr.length - 1].content.length < replaceText.length) {
          let a = { text: replaceText[i] === '#' ? btnList[j] : replaceText[i] }
          arr[arr.length - 1].content = [...arr[arr.length - 1].content, a]
          console.log(arr[arr.length - 1].content)
          arr = [...arr]
          this.replaceAiContentArr()
        }
        this.setData({
          aiContentArr: [...arr],
          scrollTop: Number(this.data.scrollTop) + 10000,
        })
        if (i >= replaceText.length) {
          i = i
          j = j
        } else {
          i = i + 1
          j = j + 1
        }
        if (this.data.textInProgress.finish && i >= this.data.textInProgress.text.length) {
          let text = this.data.textInProgress.text
          console.log(text, '结束')
          if (text.indexOf('{1}') > -1 || text.indexOf('{2}') > -1) {
            console.log(text, '结束2')
            this.data.aiContentArr[this.data.aiContentArr.length - 1].artificialServicebutton = true
          }
          clearInterval(this.timer)
          this.outputEnd()
        }
      }, 100)
    },
    replaceAiContentArr() {
      let finshArr = this.data.aiContentArr[this.data.aiContentArr.length - 1]
      let str = finshArr.content
        .map(item => {
          return item.text
        })
        .join('')
      let textArr = str.split(/\{[^{}]+\}/g).map(item => {
        return { text: item, textShow: item.replace(/\{[^\}]*$/gm, '') }
      })
      let btnObj = {
        Artificial_Service_button: { text: '人工客服', tag: 'customerServer' },
        SelectOrder_button: { text: '选择订单', tag: 'closePop' },
      }
      // console.log(textArr)
      this.data.aiContentArr[this.data.aiContentArr.length - 1].content = textArr

      // let btnList = str.match(/\{[^{}]+\}|((13[0-9])|(14[5-9])|(15[0-3,5-9])|(16[5-7])|(17[0135678])|(18[0-9])|(19[89]))\d{8}/g)
      // let btnListPhone = str.match(/((13[0-9])|(14[5-9])|(15[0-3,5-9])|(16[5-7])|(17[0135678])|(18[0-9])|(19[89]))\d{8}/g)
      let btnList = str.match(/\{[^{}]+\}/g)
      // console.log(btnList, '---btnListPhone---', str)
      if (btnList && Array.isArray(btnList)) {
        btnList = btnList.map(item => {
          if (item === '{Artificial_Service_button}') {
            this.data.aiContentArr[this.data.aiContentArr.length - 1].artificialServicebutton = true
          } else if (item === '{SelectOrder_button}') {
            this.data.aiContentArr[this.data.aiContentArr.length - 1].selectOrderButton = true
          }
          let text1 = item.match(/{(.*?)}/)
          let obj = {}
          if (Array.isArray(text1)) {
            obj = {
              text: text1 ? text1[0] : item,
              isBtn: true,
              btnText: btnObj[text1[1]]?.text,
              tag: btnObj[text1[1]]?.tag,
              textShow: item.replace(/\{[^\}]*$/gm, ''),
            }
          } else {
            obj = { text: text1 ? text1[0] : item, isBtn: true, btnText: item, tag: '', textShow: item.replace(/\{[^\}]*$/gm, '') }
          }
          return obj
        })
        // 组合两个数组
        this.data.aiContentArr[this.data.aiContentArr.length - 1].content = this.crossMerge(textArr, btnList)
        // console.log(this.data.aiContentArr[this.data.aiContentArr.length - 1].content)
        // this.data.aiContentArr[this.data.aiContentArr.length - 1].content.map(item => {
        //   // return {text: }
        // })
      } else {
        // this.data.aiContentArr[this.data.aiContentArr.length - 1].content = textArr.map(item => {
        //   return {
        //     text: item.text,
        //     isHidden: true,
        //     textHidden: item.text.replace(/\{[^\}]*$/gm, '')
        //   }
        // })
        // console.log(this.data.aiContentArr[this.data.aiContentArr.length - 1].content[0].text)
      }
    },
    textBtnClick(e) {
      console.log(e.currentTarget.dataset.type)
    },
    crossMerge(arr1, arr2) {
      const result = []
      const maxLength = Math.max(arr1.length, arr2.length)

      for (let i = 0; i < maxLength; i++) {
        if (i < arr1.length) {
          result.push(arr1[i])
        }
        if (i < arr2.length) {
          result.push(arr2[i])
        }
      }

      return result
    },
    outputEnd() {
      // this.replaceAiContentArr()
      this.setData({
        aiContentArr: [...this.data.aiContentArr],
        outputLoading: false,
        answerLoading: false,
        scrollTop: Number(this.data.scrollTop) + 10000,
        textInProgress: {
          text: '',
          finish: false,
        },
      })
    },
    closeLoading() {
      this.data.aiContentArr = this.data.aiContentArr.filter(item => {
        return item.type !== 'loading'
      })
      clearInterval(this.timer)
      this.setData({
        aiContentArr: [...this.data.aiContentArr],
        outputLoading: false,
        answerLoading: false,
        textInProgress: {
          text: '',
          finish: false,
        },
      })
      this.requestTask.abort()
    },
    chat(OrderID) {
      this.data.aiContentArr.push({ type: 'loading' })
      this.setData({
        aiContentArr: [...this.data.aiContentArr],
        scrollTop: Number(this.data.scrollTop) + 10000,
      })
      this.requestTask = wx.request({
        url: `https://aigcstream${this.domain.indexOf('-t') > -1 ? '-t' : ''}.mallcoo.cn/shopping/custom/chat`,
        method: 'POST',
        timeout: 150000,
        enableChunked: true,
        // header: {
        //   'Transfer-Encoding': 'chunked',
        // },
        data: {
          MallID: getApp().globalData.mallId,
          Content: this.data.iptValue,
          OrderID: OrderID ? OrderID : this.data.orderId,
          SessionID: this.data.sessionId,
          Header: {
            Token: common.getCookie(siteCommon.Cookie_TokenName),
          },
        },
        fail: err => {
          console.log(err)
          this.setData({
            outputLoading: false,
          })
        },
      })
      this.setData({
        iptValue: '',
      })
      // let i = 0
      this.requestTask.onChunkReceived(res => {
        var resString = decodeURIComponent(String.fromCharCode.apply(null, new Uint8Array(res.data)))
        var resList = resString.split(/\r\n/g)
        console.log(resList)
        try {
          resList.map(item => {
            if (!item) return
            let taskData = JSON.parse(item)
            if (taskData.code === 1) {
              let obj = taskData.data
              this.data.orderId = obj.OrderID
              this.data.textInProgress = {
                text: this.data.textInProgress.text.replace(/\+/g, '') + (obj.Choices[0].Text ? obj.Choices[0].Text : ' '),
                finish: obj.Finish,
              }
            } else {
              throw '出错了'
            }
          })
          if (this.data.outputLoading) {
            this.outputAnswer()
          }
        } catch (error) {
          console.log(error)
          this.closeLoading()
        }
      })
    },
    getCode() {
      return new Promise(resolve => {
        if (common.isLogin()) {
          common.invokeAPI(
            `${api.ApiRootUrl_Shopping}UserInfo/GetUserNo?_mid=${getApp().globalData.mallId}`,
            {},
            {
              successCallback: res => {
                if (res.m === 1 && res.d) {
                  this.code = res.d.CustomNo
                  this.setData({
                    testParam: JSON.stringify({
                      code: res.d.CustomNo,
                      mallId: getApp().globalData.mallId,
                      from: 'miniApp',
                    }),
                  })
                } else {
                  common.showToast(res?.e || '请求错误')
                }
                resolve(1)
              },
              errorCallback: err => {
                common.showToast(err?.e || '请求错误')
                resolve(2)
              },
            },
          )
        } else {
          this.setData({
            testParam: JSON.stringify({
              code: 'none',
              mallId: getApp().globalData.mallId,
              from: 'miniApp',
            }),
          })
          resolve()
        }
      })
    },
    getUserInfo: function() {
      return new Promise((resolve, rej) => {
        // eslint-disable-next-line @typescript-eslint/no-this-alias
        let self = this
        var url = `${getApp().globalData.domain}api/distribution/user/getUserForCus`
        var data = {
          projectId: getApp().globalData.mallId,
        }
        if (!common.isLogin()) {
          self.setData({
            Avatar: getApp().globalData.defaultImgUrl,
            name: '游客',
          })
          rej()
          return
        } else {
          common.invokeAPI(url, data, {
            successCallback: function(res) {
              if (res !== null && res.d !== null) {
                // self.setData({
                //   Avatar: common.formatImgUrl(res.d.Avatar) || getApp().globalData.defaultImgUrl,
                //   name: res.d.NickName,
                // })
                let d = res.d.data
                self.setData({
                  customerFields: {
                    '06190f0274b24e65991ca64a759c1dfd': d.name, // 用户姓名
                    d743402b950f4edd82f110f58f26c638: d.mobile, // 手机号码
                    f0f61c501de34f0289cea65915efa1f2: d.cardTitle || '', // 会员卡级
                    '3fcc647c847542feac968b0b8689b816': d.cardNo || '', // 会员卡号
                    abb26b12a8ac4536a694432ef877f004: d.bonus, // 酒币总数
                    a403c1b79eed448f8383f378bdb82a67: self.data.userTypeObj[d.type || 1], // 用户属性
                    '26601f53ef194712aff5db5ff3ffcdab': d.parentMobile || '', // 上级手机号
                    '75365f5438104f4c92eae7d6deec7c0f': d.parentName || '', // 上级姓名
                    '90b1919bb35449dcb50c7bfb8030a33f': d.parentNickName || '', // 上级昵称
                    '9a24d1cec8394e1a98a7ff492fc8cc06': d.totalAmount || '', // 订单佣金
                  },
                  Avatar: common.formatImgUrl(d.avatar) || getApp().globalData.defaultImgUrl,
                  name: d.nickName || '默认昵称',
                })
                resolve()
              } else {
                rej()
              }
            },
          })
        }
      })
    },
    getQwStatus() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      return new Promise(resolve => {
        common.invokeAPI(
          `${api.ApiRootUrl_Shopping}Custom/CheckCorpCustomer`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: res => {
              if (res.m === 1) {
                resolve({ status: true, id: res.d })
              } else {
                resolve({ status: false, id: res.d })
              }
            },
            errorCallback: err => {
              if (err.m === 9461) {
                resolve({ status: false, id: err.d })
              }
            },
          },
        )
      })
    },
    async customerServer() {
      let d = await this.getQwStatus()
      this.setData({
        qwId: d.id,
      })
      this.modal.showModal({
        isShowWxQR: true,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
