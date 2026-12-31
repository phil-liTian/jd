import { getApartmentIdentity } from '../../extra/apis/userIdentity'
import { saveCleaningDraft } from '../../extra/apis/cleaning'
import {
  CLEANING_DESCRIPTION,
  CLEANING_PRICE,
  formatDateText,
  getAvailableDates,
  normalizeRelation
} from './cleaning.utils'

const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const api = require('../../utils/config/api.js')

function splitMobile (value) {
  const phone = String(value || '').trim()
  const separatorIndex = phone.indexOf('-')
  if (separatorIndex <= 0) return { areaCode: '86', mobile: phone }
  return {
    areaCode: phone.slice(0, separatorIndex),
    mobile: phone.slice(separatorIndex + 1),
  }
}

function getFullMobile (areaCode, mobile) {
  return mobile ? common.getInternationalMobile(areaCode, mobile) : ''
}

Page(master.build({
  data: {
    description: CLEANING_DESCRIPTION,
    price: CLEANING_PRICE,
    availableDates: [],
    serviceDate: '',
    serviceDateText: '',
    dateExpanded: true,
    note: '',
    noteLength: 0,
    noteMaxLength: 200,
    noteEditing: false,
    noteLimitReached: false,
    apartmentName: '',
    roomNo: '',
    residentId: '',
    apartmentId: '',
    mobile: '',
    mobileText: '',
    mobileEditing: false,
    areaCode: [],
    currentID: '37',
    selAreaCode: '86',
    identityChecked: false,
    cleaningUnavailable: false,
  },

  onLoad () {
    const dateValues = getAvailableDates()
    const availableDates = dateValues.map((value, index) => {
      const year = value.slice(0, 4)
      const previousYear = dateValues[index - 1] ? dateValues[index - 1].slice(0, 4) : year
      const nextYear = dateValues[index + 1] ? dateValues[index + 1].slice(0, 4) : year
      return {
        value,
        text: formatDateText(value, previousYear !== year || nextYear !== year),
      }
    })
    const defaultDate = availableDates[0] || {}
    this.setData({
      availableDates,
      serviceDate: defaultDate.value || '',
      serviceDateText: defaultDate.text || '',
    })
    this.loadMobileAreaCodes()
    this.loadApartment()
  },

  onShow () {
    if (this.data.mobile) return
    const accountMobile = String(common.getCookie(siteCommon.Cookie_Mobile) || '').trim()
    const phone = accountMobile !== 'null' ? splitMobile(accountMobile) : splitMobile('')
    const mobileText = getFullMobile(phone.areaCode, phone.mobile)
    const selected = this.data.areaCode.find(item => String(item.Code) === phone.areaCode)
    this.setData({
      mobile: phone.mobile,
      mobileText: mobileText ? common.mobileDimmed(mobileText) : '请输入手机号',
      selAreaCode: phone.areaCode,
      currentID: selected ? selected.ID : this.data.currentID,
    })
  },

  loadMobileAreaCodes () {
    common.invokeAPI(api.HomeGetMallConfig, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: res => {
        const areaCode = res.d && Array.isArray(res.d.InternationalMobileCodeList)
          ? res.d.InternationalMobileCodeList
          : []
        const selected = areaCode.find(item => String(item.Code) === String(this.data.selAreaCode))
        this.setData({
          areaCode,
          currentID: selected ? selected.ID : this.data.currentID,
        })
      },
    })
  },

  async loadApartment () {
    try {
      const identity = await getApartmentIdentity()
      const relations = Array.isArray(identity.relations) ? identity.relations : []
      const firstRelation = relations[0]
      if (!firstRelation || firstRelation.cleaningServiceEnabled === false) {
        this.setData({
          identityChecked: true,
          cleaningUnavailable: true,
        })
        return
      }
      const relation = normalizeRelation(identity.relations)
      this.setData({ ...relation, identityChecked: true })
    } catch {
      this.setData({ ...normalizeRelation([]), identityChecked: true })
    }
  },

  onDateTap (e) {
    const serviceDate = e.currentTarget.dataset.value || ''
    this.setData({
      serviceDate,
      serviceDateText: formatDateText(serviceDate),
    })
  },

  toggleDateList () {
    this.setData({ dateExpanded: !this.data.dateExpanded })
  },

  onMobileEdit () {
    this.setData({ mobileEditing: true })
  },

  showMobileAreaPicker () {
    if (!this.data.areaCode.length) return
    this.selectComponent('#areaCodeComponent').showAreaCodePop()
  },

  confirmMobileAreaCode (e) {
    const codeData = e.detail.codeData || {}
    const selAreaCode = String(codeData.Code || '86')
    const fullMobile = getFullMobile(selAreaCode, this.data.mobile)
    this.setData({
      currentID: codeData.ID,
      selAreaCode,
      mobileText: fullMobile ? common.mobileDimmed(fullMobile) : '请输入手机号',
      mobileEditing: true,
    })
  },

  onMobileInput (e) {
    const mobile = String(e.detail.value || '').trim()
    this.setData({ mobile })
  },

  onMobileBlur (e) {
    const mobile = String(e.detail.value || '').trim()
    const fullMobile = getFullMobile(this.data.selAreaCode, mobile)
    this.setData({
      mobile,
      mobileText: fullMobile ? common.mobileDimmed(fullMobile) : '请输入手机号',
      mobileEditing: false,
    })
  },

  onNoteInput (e) {
    const note = e.detail.value || ''
    const noteLength = note.length
    this.setData({
      note,
      noteLength,
      noteLimitReached: noteLength >= this.data.noteMaxLength,
    })
  },

  onNoteEdit () {
    this.setData({ noteEditing: true })
  },

  onNoteFocus () {
    if (!this.data.noteEditing) {
      this.setData({ noteEditing: true })
    }
  },

  onNoteBlur () {
    this.setData({ noteEditing: false })
  },

  goOrders () {
    wx.navigateTo({ url: '/views/cleaning/orders/index' })
  },

  goNext () {
    const {
      apartmentName,
      roomNo,
      residentId,
      apartmentId,
      mobile,
      selAreaCode,
      serviceDate,
      note,
      price,
    } = this.data
    if (!serviceDate) {
      wx.showToast({ title: '请选择期望服务日期', icon: 'none' })
      return
    }
    saveCleaningDraft({
      apartmentName,
      roomNo,
      residentId,
      apartmentId,
      mobile: getFullMobile(selAreaCode, mobile),
      serviceDate,
      note,
      price,
    })
    wx.navigateTo({ url: '/views/cleaning/confirm/index' })
  },
}))
