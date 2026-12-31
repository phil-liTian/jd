const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      Title: '',
      formData: {},
      canUseSubmit: false
    },

    onLoad: function () {
      this.getCustomData()
    },

    onReachBottom: function () {
    },

    // 获取对应数据
    getCustomData () {
      wx.showLoading({
        title: '数据加载中',
      })
      common.invokeAPI(app.globalData.domain + 'api/custom/yxc/GetAncillaryInfoSetting', {
        mallid: app.globalData.mallId
      }, {
        successCallback: (res) => {
          if (res.d) {
            res.d.Image = common.formatImgUrl(res.d.Image, 690, 360)

            // 处理返回的展示数据
            if (res.d.InfoFieldsSetting) {
              res.d.InfoFieldsSetting.forEach(item => {
                // 首先获取已有Value值,无Value值获取默认值
                if (item.Value) {
                  // 单选时处理返显数据
                  if (item.Type === 5) {
                    const optionsIndex = item.OptionModels.findIndex(option => option.Name == item.Value)
                    item.optionsIndex = optionsIndex
                    this.setData({
                      [`formData.${item.Name}`]: item.OptionModels[optionsIndex].ID
                    })
                  } else {
                    this.setData({
                      [`formData.${item.Name}`]: item.Value
                    })
                  }
                } else if (item.IsDefaultValue) {
                  this.setData({
                    [`formData.${item.Name}`]: item.DefaultValue
                  })
                }
              })
            }

            this.setData({
              ...res.d
            })

            console.log(this.canUseSubmit())
          }
          wx.hideLoading()
        },
        errorCallback: (err) => {
          wx.hideLoading()
          wx.showToast({
            title: err && err.e || '访问异常,请重试',
            icon: 'none',
            duration: 2000
          })
        }
      })
    },

    // Date选择
    bindDateChange (e) {
      const key = e.currentTarget.dataset.name, value = e.detail.value
      this.setData({
        [`formData.${key}`]: value
      })
      this.canUseSubmit()
    },

    // input text number输入
    bindTextChange (e) {
      const key = e.currentTarget.dataset.name, value = e.detail.value
      this.setData({
        [`formData.${key}`]: value
      })
    },

    // 单选
    bindSelectorChange (e) {
      const key = e.currentTarget.dataset.name,
      index = e.detail.value,
      options = e.currentTarget.dataset.options,
      idx = e.currentTarget.dataset.index //InfoFieldsSetting 索引位置

      this.setData({
        [`formData.${key}`]: options[index].ID,
        [`InfoFieldsSetting[${idx}].optionsIndex`]: index
      })
      this.canUseSubmit()
    },

    bindBlur () {
      this.canUseSubmit()
    },

    canUseSubmit () {
      let bool = true, validateMsg = null
      for (let i = 0; i < this.data.InfoFieldsSetting.length; i++) {
        const item = this.data.InfoFieldsSetting[i]
        const val = this.data.formData[item.Name]
        // 必填项不能为空 有则按钮禁止
        if (!(item.IsMust && !common.isNullOrEmpty(val))) {
          bool = false
        }
        // 根据配置的最长最短字符进行校验
        if (val && !validateMsg && [1, 20].includes(item.Type) && (item.MaxLength > 0 || item.MinLength > 0)) {
          const min = item.MinLength > 0 ? item.MinLength : -1
          const max = item.MaxLength > 0 ? item.MaxLength : 99999
          if (val.length < min || val.length > max) {
            validateMsg = `${item.ShowName}限制${item.MinLength > 0 ? ' 最小字符' + item.MinLength : ''}${item.MaxLength > 0 ? ' 最大字符' + item.MaxLength : ''}`
          }
        }
        // 校验手机 (目前暂时只校验手机 后续如需调整改写validate方法)
        if (val && !validateMsg && item.Name === 'Mobile' && !common.isMobile(val)) {
          validateMsg = `${item.ShowName}格式错误`
        }
      }
      this.setData({
        canUseSubmit: bool,
        validateMsg
      })
    },

    submit () {
      if (!this.data.canUseSubmit) {
        return
      }

      if (this.data.validateMsg) {
        common.showToast(this.data.validateMsg)
        return
      }
      
      wx.showLoading({
        title: '请稍后',
      })
      const api = app.globalData.domain + 'api/custom/yxc/SubmitAncillaryInfo'
      common.invokeAPI(api, {
        ...this.data.formData,
        MallID: app.globalData.mallId
      }, {
        successCallback: (res) => {
          wx.hideLoading()
          wx.showToast({
            title: '提交成功',
            icon: 'success'
          })
          setTimeout(() => {
            common.goRoutePage(`${app.globalData.domain}a/home/${app.globalData.mallId}`)
          },1000)
        },
        errorCallback: (err) => {
          wx.hideLoading()
          common.showToast(err && err.e || '访问异常,请稍后')
        }
      })
    }
  })
)
