// views/activity/jonin.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      isdisable: true,
      isshowMobile: true,
      isshowTime: false,
      applyUrl: '',
      ActID: '',
      inputArr: [{
        tit: '经销商联系人手机号',
        placeholder: '请输入',
        type: 'agentMobile',
        isshowtip: true,
        inputValue: '',
      },
      {
        tit: '品鉴会开始时间',
        placeholder: '请选择',
        type: 'time',
        isshowtip: true,
      },
      {
        tit: '品鉴会酒桌数',
        placeholder: '请输入',
        type: 'pcount',
        isshowtip: true,
        inputValue: '',
      },
      {
        tit: '品鉴会参会人数',
        placeholder: '请输入',
        type: 'count',
        isshowtip: true,
        inputValue: '',
      },
      {
        tit: '提交人 (销售) 姓名',
        placeholder: '请输入',
        type: 'subname',
        isshowtip: true,
        inputValue: '',
      },
      ],
      inputData: {
        time: '',
      },
      timedata: { isshow: false },
      confimrObj: {
        show: false,
        isShowTitle: false,
        content: '确定已核对信息并保存提交？',
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      if (options?.ActID) {
        // 从申请记录跳转过来的
        let actid = options?.ActID
        this.getActDetail(actid)
        this.setData({
          ActID: actid,
        })
      }
      this.setData({
        applyUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/appreciationactive/recordlist`,
      })
    },
    // 确认保存提交信息
    showConModal () {
      let inputArr = this.data.inputArr
      let postData = {}
      if (this.data.isshowTime) {
        postData = {
          MallID: getApp().globalData.mallId,
          Mobile: inputArr[0].inputValue,
          ActTime: this.data.time,
          DeskNbr: inputArr[4].inputValue,
          ParticipantsNbr: inputArr[5].inputValue,
          Applicant: inputArr[6].inputValue,
          ActID: this.data.ActID,
        }
      } else {
        postData = {
          MallID: getApp().globalData.mallId,
          Mobile: inputArr[0].inputValue,
          ActTime: this.data.time,
          DeskNbr: inputArr[2].inputValue,
          ParticipantsNbr: inputArr[3].inputValue,
          Applicant: inputArr[4].inputValue,
          ActID: this.data.ActID,
        }
      }

      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}WineTasteActivity/SaveWineTasteAct`,
        postData,
        {
          successCallback: res => {
            if (res.m === 1) {
              common.showToast(res?.e)
              common.goRoutePage(this.data.applyUrl)
            }
          },
          errorCallback: err => {
            common.showToast(err?.e)
          },
        }
      )
    },
    // 关闭确认弹框
    hideRefuseConModal () {
      this.setData({
        ['confimrObj.show']: false,
      })
    },

    // input 输入
    handleInput (e) {
      const val = e.detail.value
      let isshowMobile = this.data.isshowMobile
      let index = e.currentTarget.dataset.index
      let inputArr = this.data.inputArr
      inputArr[index].inputValue = val
      isshowMobile = index == 0 && inputArr[0].inputValue !== '' ? false : true
      this.setData({
        inputArr,
        isshowMobile,
      })
      this.verifyInfo()
    },

    // input blur
    handleBlur (e) {
      const val = e.detail.value
      let index = e.currentTarget.dataset.index
      let inputArr = this.data.inputArr
      let isshowMobile = this.data.isshowMobile
      inputArr[index].inputValue = val
      isshowMobile = index == 0 && inputArr[0].inputValue !== '' ? false : true
      this.setData({
        inputArr,
        isshowMobile,
      })
      this.verifyInfo()
    },

    // 查询品鉴活动详情
    getActDetail (actid) {
      var postData = {
        MallID: getApp().globalData.mallId,
        ActID: actid,
      }
      var url = `${api.ApiRootUrl_Shopping}WineTasteActivity/GetInfo`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            let inputArr = this.data.inputArr
            let arr = [{
              tit: '活动主办经销商名称',
              placeholder: '请输入',
              type: 'agentName',
              isshowtip: false,
              inputValue: result.AgentName,
            },
            {
              tit: '经销商联系人姓名',
              placeholder: '请输入',
              type: 'name',
              isshowtip: false,
              inputValue: result.Contacts,
            }]
            inputArr.splice(1, 0, ...arr)
            inputArr[0].inputValue = result.Mobile
            inputArr[1].inputValue = result.Sponsor
            inputArr[2].inputValue = result.Contacts
            inputArr[4].inputValue = result.DeskNbr
            inputArr[5].inputValue = result.ParticipantsNbr
            inputArr[6].inputValue = result.Applicant
            this.setData({
              inputArr,
              time: result.ActTime,
              isshowTime: true,
              isdisable: false,
            })
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败')
        },
      })
    },

    // 查询手机号
    pollMobile () {
      const mobile = this.data.inputArr[0].inputValue
      if (mobile == '') {
        common.showToast('请输入手机号')
        return
      }
      if (this.data.isshowMobile) {
        return
      }
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}WineTasteActivity/GetAgentInfo`,
        { MallID: getApp().globalData.mallId, Mobile: mobile },
        {
          successCallback: res => {
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              let result = res.d
              let inputArr = this.data.inputArr
              let isshowTime = this.data.isshowTime
              let arr = [{
                tit: '活动主办经销商名称',
                placeholder: '请输入',
                type: 'agentName',
                isshowtip: false,
                inputValue: result.AgentName,
              },
              {
                tit: '经销商联系人姓名',
                placeholder: '请输入',
                type: 'name',
                isshowtip: false,
                inputValue: result.Contacts,
              }]
              inputArr.splice(1, 0, ...arr)
              isshowTime = true
              this.setData({
                isshowTime,
                inputArr,
                isshowMobile: true,
              })

            } else {
              common.showToast(res?.e || '当前用户不匹配')
            }
          },
          errorCallback: err => {
            let inputArr = this.data.inputArr
            if (inputArr.length > 5) {
              inputArr.splice(1, 2)
              this.setData({
                inputArr,
                isshowTime: false,
              })
            }
            common.showToast(err?.e || '当前用户不匹配')
          },
        }
      )
    },

    // 校验输入信息
    verifyInfo () {
      let inputArr = this.data.inputArr
      let isdisable = this.data.isdisable
      let filternum = inputArr.findIndex((item, index) => {
        if (index == 0 || index > 2) {
          return item.inputValue == ''
        }
      })
      // filternum==-1 说明内容都填了
      isdisable = filternum == -1 ? false : true
      this.setData({
        isdisable,
      })
    },

    // 显示确认弹框
    recordsBtn () {
      this.setData({
        ['confimrObj.show']: true,
      })
    },

    // 设置选取的时间 
    setDataTime: function (e) {
      this.setData({
        time: e.detail.time,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () {

    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {

    },
  }))