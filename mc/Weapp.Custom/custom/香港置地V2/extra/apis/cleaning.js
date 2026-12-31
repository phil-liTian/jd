import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

const DRAFT_KEY = 'hkl-cleaning-draft'
const SUBMIT_URI = `${customV3BaseUrl}/zhongHuan/cleaningRequest/submit`
const MY_LIST_URI = `${customV3BaseUrl}/zhongHuan/cleaningRequest/getMyList`
const PAGE_SIZE = 20
const TIME_PREFIX = '期望服务时间：'
const NOTE_PREFIX = '备注：'
const orderCache = {}

function getScopedKey (key) {
  const { mallId = '' } = getApp().globalData || {}
  return `${key}-${mallId}`
}

function pickData (res, apiName) {
  const detail = res && res.d
  if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
    throw new Error((detail && detail.msg) || `${apiName}失败`)
  }
  return detail.data || {}
}

function encodeRemark (note) {
  return String(note || '')
}

function decodeRemark (value) {
  const remark = String(value || '')
  let serviceTime = ''
  const noteLines = []
  remark.split('\n').forEach(line => {
    if (line.indexOf(TIME_PREFIX) === 0) {
      serviceTime = line.slice(TIME_PREFIX.length)
      return
    }
    noteLines.push(line.indexOf(NOTE_PREFIX) === 0 ? line.slice(NOTE_PREFIX.length) : line)
  })
  return {
    serviceTime,
    note: noteLines.join('\n').trim(),
  }
}

function normalizeStatus (status) {
  return Number(status) === 2 ? 'completed' : 'submitted'
}

function normalizeOrder (order) {
  const parsedRemark = decodeRemark(order.remark || order.Remark)
  const id = order.recordId || order.RecordId || order.id || order.ID
  const expectedServiceDate = order.expectedServiceDate || order.ExpectedServiceDate || ''
  return {
    id: String(id || ''),
    orderNo: order.reservationNo || order.ReservationNo || '',
    apartmentName: '',
    roomNo: order.roomNumber || order.RoomNumber || '',
    phone: order.phone || order.Phone || '',
    serviceDate: String(expectedServiceDate).slice(0, 10),
    serviceTime: parsedRemark.serviceTime,
    note: parsedRemark.note,
    price: '169.9',
    status: normalizeStatus(order.status || order.Status),
    createdAt: order.submitTime || order.SubmitTime || '',
    updatedAt: '',
  }
}

function cacheOrders (orders) {
  orders.forEach(order => {
    if (order.id) orderCache[order.id] = order
  })
  return orders
}

function requestMyList (pageIndex) {
  return instance(MY_LIST_URI, { pageIndex, pageSize: PAGE_SIZE }, false, {
    mallIdKey: 'mallId',
    noShowLoading: true,
  }).then(res => pickData(res, '清扫记录查询'))
}

export async function getCleaningOrders () {
  const firstPage = await requestMyList(1)
  const firstList = Array.isArray(firstPage.data) ? firstPage.data : []
  const totalCount = Number(firstPage.totalCount) || firstList.length
  const pageCount = Math.ceil(totalCount / PAGE_SIZE)
  let rawList = firstList

  if (pageCount > 1) {
    const tasks = []
    for (let pageIndex = 2; pageIndex <= pageCount; pageIndex += 1) {
      tasks.push(requestMyList(pageIndex))
    }
    const pages = await Promise.all(tasks)
    pages.forEach(page => {
      if (Array.isArray(page.data)) rawList = rawList.concat(page.data)
    })
  }

  return cacheOrders(rawList.map(normalizeOrder))
}

export async function getCleaningOrder (id) {
  const cache = orderCache[String(id)]
  if (cache) return cache
  const orders = await getCleaningOrders()
  return orders.find(order => order.id === String(id)) || null
}

export async function submitCleaningRequest (payload) {
  const remark = encodeRemark(payload.note)
  if (remark.length > 200) throw new Error('备注不能超过200字')
  const res = await instance(SUBMIT_URI, {
    expectedServiceDate: payload.serviceDate,
    phone: payload.mobile,
    remark,
  }, false, {
    mallIdKey: 'mallId',
  })
  const data = pickData(res, '清扫服务提交')
  const order = normalizeOrder({
    ...data,
    expectedServiceDate: data.expectedServiceDate || payload.serviceDate,
    phone: data.phone || payload.mobile,
    remark: data.remark || remark,
  })
  cacheOrders([order])
  return order
}

export function saveCleaningDraft (draft) {
  wx.setStorageSync(getScopedKey(DRAFT_KEY), JSON.stringify(draft || {}))
}

export function getCleaningDraft () {
  const value = wx.getStorageSync(getScopedKey(DRAFT_KEY))
  if (!value) return {}
  try {
    return typeof value === 'string' ? JSON.parse(value) : value
  } catch {
    return {}
  }
}

export function clearCleaningDraft () {
  wx.removeStorageSync(getScopedKey(DRAFT_KEY))
}
