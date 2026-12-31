// views/general/comingsoon.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      subscribeMessageConfig: [
        {
          msgkey: 10011,
          template: null,
        },
      ],
      code: '',
      FieldsList: [],
      submitFieldList: [],
      disabled: false,
      msgContent: '',
      showModal: false,
      showPage: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      if (options.code) {
        this.setData({
          code: options.code,
        })
      }
      this._getInptCont()
    },

    onShow () {},
    modalClose () {
      this.setData({
        showModal: false,
      })
    },
    _getInptCont () {
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      const postData = {
        mallID: getApp().globalData.mallId,
        code: this.data.code,
        uuid: wxMNPOpenID,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/ChannelCode/CollectFields`, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m !== 1) {
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/scan/regiResult?code=${this.data.code}&from='front'`
            common.goRoutePage(url)
            return
          }
          const msgContent = res.e

          const FieldsList = res.d
          for (const item of FieldsList) {
            if (item.fieldType === 1) {
              if (item.maxLength) {
                item.maxlength = item.maxLength
              } else {
                item.maxlength = -1
              }
            }
            if (item.fieldType === 3) {
              for (const ele of item.selectItemsExt) {
                ele.status = 0
              }
              const fieldValue = item.fieldValue.split(',')
              if (fieldValue) {
                for (let i = 0; i < item.selectItemsExt.length; i++) {
                  if (fieldValue.indexOf(item.selectItemsExt[i].value) !== -1) {
                    item.selectItemsExt[i].status = 1
                  }
                }
              }
            }
            if (item.fieldType === 2) {
              // 单选
              const fieldValue = item.fieldValue
              for (const ele of item.selectItemsExt) {
                if (fieldValue === ele.value) {
                  ele.status = 1
                }
              }
            }

            if (item.fieldType === 5 && item.fieldValue) {
              // 图片
              const idlistmore = item.fieldValue.split(',')
              const fieldValue = []
              for (let i = 0; i < idlistmore.length; i++) {
                fieldValue.push({
                  path: idlistmore[i],
                })
              }
              item.fieldValue = fieldValue
            }
          }
          this.setData({
            showPage: true,
            FieldsList,
            msgContent,
          })
          if (msgContent) {
            this.setData({
              showModal:true,
            })
          }
        },
        errorCallback: error => {
          wx.hideLoading()
          this.setData({
            disabled: true,
          })
          setTimeout(() => {
            if (error.m !== 1) {
              const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/scan/regiResult?code=${this.data.code}&from='front'`
              common.goRoutePage(url)
            }
          }, 1000)
        },
      })
    },
    bindText (e) {
      const value = e.detail.value
      const { FieldsList } = this.data
      const { fieldcode } = e.currentTarget.dataset

      for (const item of FieldsList) {
        if (fieldcode === item.fieldCode) {
          item.fieldValue = value
        }
      }
      this.setData({
        FieldsList,
      })
    },
    bindDateChange (e) {
      const value = e.detail.value
      console.log(e)
      const { FieldsList } = this.data
      const { fieldcode } = e.currentTarget.dataset

      for (const item of FieldsList) {
        if (fieldcode === item.fieldCode) {
          item.fieldValue = value
        }
      }
      this.setData({
        FieldsList,
      })
    },
    bindRadioBtnTap (e) {
      const { idx, index } = e.currentTarget.dataset
      console.log(e)
      const { FieldsList } = this.data
      const n = FieldsList[index]
      console.log('n', n)
      for (const ele of n.selectItemsExt) {
        ele.status = 0
      }
      n.selectItemsExt[idx].status = 1
      this.setData({
        FieldsList: this.data.FieldsList,
      })
    },
    // 多选
    bindMultiSelectorTap (e) {
      const { index, idx } = e.currentTarget.dataset
      const { FieldsList } = this.data
      const n = FieldsList[index]
      console.log('n.selectItemsExt[idx].status ', n.selectItemsExt[idx].status)
      if (n.selectItemsExt[idx].status === 1) {
        n.selectItemsExt[idx].status = 0
      } else {
        n.selectItemsExt[idx].status = 1
      }
      this.setData({
        FieldsList: this.data.FieldsList,
      })
    },
    binduploadImg (e) {
      console.log('上传的图片', e)
      let value = e.detail
      const { FieldsList } = this.data
      const { fieldcode } = e.currentTarget.dataset
      for (const item of FieldsList) {
        if (fieldcode === item.fieldCode) {
          item.fieldValue = value
        }
      }
      this.setData({
        FieldsList: FieldsList,
      })
    },
    // uploadStatus(e) {
    //   console.log('e', e)
    //   if (e.detail.hasOwnProperty('folderFilePaths')) {
    //     let value = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : ''
    //     const { FieldsList } = this.data
    //     const { fieldcode } = e.currentTarget.dataset

    //     for (const item of FieldsList) {
    //       if (fieldcode === item.fieldCode) {
    //         item.fieldValue = value
    //       }
    //     }
    //     this.setData({
    //       FieldsList: this.data.FieldsList,
    //     })
    //   }
    // },

    submitBtn: common.throttle(function () {
      let self = this
      const { FieldsList } = JSON.parse(JSON.stringify(self.data))
      const submitFieldList = []

      for (const item of FieldsList) {
        if (item.fieldType === 3) {
          // 多选
          const selectItemsExt = item.selectItemsExt
          const values = []
          for (const ele of selectItemsExt) {
            if (ele.status === 1) {
              values.push(ele.value)
            }
          }
          item.fieldValue = values.join(',')
        }
        if (item.fieldType === 2) {
          // 单选
          const selectItemsExt = item.selectItemsExt
          for (const ele of selectItemsExt) {
            if (ele.status === 1) {
              item.fieldValue = ele.value
            }
          }
        }
        if (item.fieldType === 5) {
          // 图片
          const fieldValue = item.fieldValue
          const values = []

          for (const item of fieldValue) {
            values.push(item.path)
          }
          item.fieldValue = values.join(',')
        }

        if (item.isMustInput && !item.fieldValue) {
          common.showToast(`请完善${item.fieldName}信息`)
          return
        }
        if (item.fieldType === 1 && item.minLength && item.fieldValue.length < item.minLength) {
          common.showToast(`${item.fieldName}至少${item.minLength}个字符`)
          return
        }

        submitFieldList.push({
          fieldType: item.fieldType,
          id: item.id,
          fieldName: item.fieldName,
          fieldCode: item.fieldCode,
          fieldValue: item.fieldValue,
        })
      }
      console.log('FieldsList', FieldsList)
      console.log('submitFieldList', submitFieldList)
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      const params = {
        mallID: getApp().globalData.mallId,
        code: self.data.code,
        uuid: wxMNPOpenID,
        submitFieldList,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/ChannelCode/SubmitFields`, params, {
        successCallback: () => {
          common.showToast('提交成功', 'success')
          const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/scan/regiResult?code=${self.data.code}&from='front'`
          common.goRoutePage(url)
        },
      })
    }),

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
