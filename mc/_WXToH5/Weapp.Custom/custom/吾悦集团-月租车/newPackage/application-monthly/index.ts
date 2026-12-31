/*
 * @Author: your name
 * @Date: 2022-01-26 15:04:43
 * @LastEditTime: 2022-03-10 10:32:04
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\application-monthly\index.ts
 */
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
import { createApply, getApplyById, submitApply, reshApply } from '../../extra/apis/apply/index'
import { getParkConfig, getArrayItem } from '../../extra/extraUtils/extraUtils'
import { effectiveModeEnum, wyFormStatusEnum } from '../../extra/extraUtils/config'
import { getMouthDate } from '../../extra/extraUtils/extraDate'
type IInitApply = {
  bindCardId: number
  applyType: any
  applyId?: number
  force?: boolean
  hasParkInfo: boolean
}
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyyzc/applicationMonthly',
        _signid: 0,
        _tit: '申请包月',
      },
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      applyInfo: null,
      monthlyList: [],
      parkInfos: [],
      cardInfo: null,
      uploadList: [
        {
          name: '行驶证复印件',
          key: 'drivingLicenseList',
          count: 5,
          require: true,
        },
        {
          name: '车辆保险复印件',
          key: 'vehicleInsuranceList',
          count: 5,
          require: false,
        },
        {
          name: '经过审批停车场收费标准',
          key: 'chargingStandardList',
          count: 5,
          require: false,
        },
        {
          name: '身份证复印件',
          key: 'identityCardList',
          count: 2,
          require: true,
        },
        {
          name: '员工证',
          key: 'employeeCardList',
          count: 5,
          require: true,
        },
        {
          name: '店员员工证',
          key: 'shopEmployeeCardList',
          count: 5,
          require: true,
        },
        {
          name: '房产证复印件',
          key: 'houseLicenseList',
          count: 5,
          require: false,
        },
        {
          name: '营业执照复印件',
          key: 'businessLicenseList',
          count: 5,
          require: false,
        },
        {
          name: '租赁合同复印件',
          key: 'leaseContractList',
          count: 5,
          require: false,
        },
        {
          name: '结婚证复印件',
          key: 'marriageCertificateList',
          count: 5,
          require: false,
        },
      ],
      effectiveModeEnum: effectiveModeEnum,
      submitBtnStatus: false,
      showApplyTip: false,
      type: '',
      parkName: '',
      hidePicker: false, // 是否隐藏车场选择
      preInvalidDate: '',
    },
    onLoad: function(option) {
      this.setParkList(option)
    },
    onReady: function() {},
    gotoRoute() {
      var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/wyyzc/monthlyRule'
      common.goRoutePage(url)
    },
    async setParkList(option) {
      const parkConfig = await getParkConfig()
      this.setData({
        monthlyList: parkConfig.monthlyList || [],
        parkInfos: parkConfig.parkInfos || [],
      })
      this.initApply(option)
    },
    async initApply(option) {
      // 创建申请单
      if (option.type === 'created') {
        // applyType 1创建 0续费
        let data: IInitApply = {
          bindCardId: parseInt(option.bindCardId),
          applyType: option.applyType,
          hasParkInfo: option.hasParkInfo === 'true' ? true : false,
        }
        if (parseInt(option.applyType) === 0) {
          // 车场存在数据情况
          if (!option.applyId) {
            data.force = true
          } else {
            data.applyId = parseInt(option.applyId)
          }
          // 设置续费的开始日期
          if (option.invalidDate) {
            this.setData({
              preInvalidDate: option.invalidDate,
            })
          }
        }
        const applyID = await createApply(data)
        this.getApplyById(applyID)
      } else if (option.type === 'reshapply') {
        const data = { id: parseInt(option.applyId) }
        const applyID = await reshApply(data)
        this.getApplyById(applyID)
      }
    },
    async getApplyById(id) {
      const res = await getApplyById({ id: id })
      wyFormStatusEnum.forEach(status => {
        if (status.value === res.examineStatus) {
          res.examineStatusName = status.label
        }
      })
      res.effectiveDate = res.effectiveDate ? (<string>res.effectiveDate).split('T')[0].split(' ')[0] : ''
      res.invalidDate = res.invalidDate ? (<string>res.invalidDate).split('T')[0].split(' ')[0] : ''
      if (!res.formType) {
        res.effectiveMode = 2
      }

      const { isRenewalAfterExpiration } = this.options
      if (isRenewalAfterExpiration === '1') {
        res.effectiveMode = 3
      }

      this.setData({
        isRenewalAfterExpiration,
        type: res.formType ? '新包月' : '续租',
        applyInfo: res,
        cardInfo: res.carOwnerInfo,
        parkName: getArrayItem(this.data.parkInfos, 'parkId', res.parkId, 'parkName'),
      })
      // 当车场数量为1时，默认带入车场信息
      if (this.data.parkInfos?.length === 1) {
        this.setData({
          'applyInfo.parkId': this.data.parkInfos[0].parkId,
          parkName: getArrayItem(this.data.parkInfos, 'parkId', this.data.parkInfos[0].parkId, 'parkName'),
          hidePicker: true,
        })
      }
      this.verifySubmit()
    },
    setPickerValue(e) {
      const key = e.currentTarget.dataset.key,
        value = e.detail
      this.setData({
        [key]: value,
      })
      this.verifySubmit()
      if (
        (key === 'applyInfo.effectiveMode' || key === 'applyInfo.monthlyTime') &&
        typeof this.data.applyInfo.effectiveMode === 'number' &&
        typeof this.data.applyInfo.monthlyTime === 'number'
      ) {
        const date = getMouthDate(this.data.applyInfo.effectiveMode, this.data.applyInfo.monthlyTime, this.data.preInvalidDate)
        this.setData({
          'applyInfo.effectiveDate': date.startDate,
          'applyInfo.invalidDate': date.endDate,
        })
      } else if (key === 'applyInfo.parkId') {
        this.setData({
          parkName: getArrayItem(this.data.parkInfos, 'parkId', value, 'parkName'),
        })
      }
    },
    verifySubmit: function() {
      this.setData({
        submitBtnStatus:
          this.data.applyInfo.parkId && typeof this.data.applyInfo.effectiveMode === 'number' && typeof this.data.applyInfo.monthlyTime === 'number',
      })
    },
    verify() {
      if (typeof this.data.applyInfo.effectiveMode !== 'number') {
        common.showToast('请选择生效方式')
        return false
      }
      if (typeof this.data.applyInfo.monthlyTime !== 'number') {
        common.showToast('请选择包月时长')
        return false
      }
      if (!this.data.applyInfo.parkId) {
        common.showToast('请选择车场')
        return false
      }
      return true
    },
    cancelConfirm() {
      this.setData({
        showApplyTip: false,
      })
    },
    showApplyTipModal() {
      if (!this.verify()) return
      this.setData({
        showApplyTip: true,
      })
    },
    async submitApply() {
      const { remark } = this.data
      const data = {
        effectiveDate: this.data.applyInfo.effectiveDate,
        effectiveMode: this.data.applyInfo.effectiveMode,
        id: this.data.applyInfo.id,
        invalidDate: this.data.applyInfo.invalidDate,
        monthlyTime: this.data.applyInfo.monthlyTime,
        parkId: this.data.applyInfo.parkId,
        remark,
      }
      await submitApply(data)
      wx.showToast({
        title: '提交成功',
        icon: 'success',
        duration: 1500,
      })
      setTimeout(() => {
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationRecords?cardNo=${this.data.cardInfo?.carNum}`
        common.goRoutePage(url, 'reLaunch')
      }, 1500)
    },
    remarkChange(e) {
      this.setData({
        remark: e.detail.value,
      })
    },
  }),
)
