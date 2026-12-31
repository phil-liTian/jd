import common from '../../utils/common'

function loginError () {
  const error = new Error('请先登录会员账号')
  error.code = 'LOGIN_REQUIRED'
  return error
}

function normalizeIdentity (data, requireAuthenticated) {
  if (!data || typeof data !== 'object' || Array.isArray(data) || typeof data.authenticated !== 'boolean') {
    throw new Error('身份信息返回异常，请重试')
  }
  if ((requireAuthenticated && !data.authenticated) || (data.authenticated && (typeof data.employeeId !== 'string' || !data.employeeId.trim()))) {
    throw new Error('认证结果返回异常，请重试')
  }
  return {
    authenticated: data.authenticated,
    type: data.authenticated && (data.type === 1 || data.type === 2) ? data.type : null,
    isAdidasEmployee: typeof data.isAdidasEmployee === 'boolean' ? data.isAdidasEmployee : false,
    employeeId: data.authenticated ? data.employeeId : null,
    name: data.authenticated && typeof data.name === 'string' ? data.name : null,
    company: data.authenticated && typeof data.company === 'string' ? data.company.trim() : null,
    officeBuildingId: data.authenticated && typeof data.officeBuildingId === 'string' ? data.officeBuildingId : null,
    officeBuildingName: data.authenticated && typeof data.officeBuildingName === 'string' ? data.officeBuildingName : null,
    floor: data.authenticated && typeof data.floor === 'string' ? data.floor : null,
  }
}

function normalizeApartmentIdentity (data, requireVerified) {
  if (!data || typeof data !== 'object' || Array.isArray(data) || typeof data.verified !== 'boolean') {
    throw new Error('公寓身份信息返回异常，请重试')
  }
  if (requireVerified && !data.verified) throw new Error('公寓认证结果返回异常，请重试')
  const relations = data.relations === undefined || data.relations === null ? [] : data.relations
  if (!Array.isArray(relations) || relations.some(item => !item || typeof item !== 'object' || Array.isArray(item))) {
    throw new Error('公寓入住关系返回异常，请重试')
  }
  // 在线管家开关在入住关系列表第一条（relations[0].butlerPageEnabled），外层无该字段
  const firstRelation = relations[0] || {}
  return {
    verified: data.verified,
    butlerPageEnabled: firstRelation.butlerPageEnabled === true,
    relations: data.verified ? relations.map(item => ({
      residentId: typeof item.residentId === 'string' ? item.residentId : '',
      apartmentBrandId: typeof item.apartmentBrandId === 'string' ? item.apartmentBrandId : '',
      apartmentBrandName: typeof item.apartmentBrandName === 'string' ? item.apartmentBrandName.trim() : '',
      apartmentId: typeof item.apartmentId === 'string' ? item.apartmentId : '',
      apartmentName: typeof item.apartmentName === 'string' ? item.apartmentName.trim() : '',
      roomNumber: typeof item.roomNumber === 'string' ? item.roomNumber.trim() : '',
      residentType: typeof item.residentType === 'string' ? item.residentType : '',
      arrivalDate: typeof item.arrivalDate === 'string' ? item.arrivalDate : null,
      departureDate: typeof item.departureDate === 'string' ? item.departureDate : null,
      cleaningServiceEnabled: typeof item.cleaningServiceEnabled === 'boolean' ? item.cleaningServiceEnabled : null,
    })) : [],
  }
}

function normalizeFacilities (data, type) {
  if (!data || typeof data !== 'object' || Array.isArray(data) || typeof data.verified !== 'boolean') {
    throw new Error('可用设施返回异常，请重试')
  }
  const facilities = data.facilities === undefined || data.facilities === null ? [] : data.facilities
  if (!Array.isArray(facilities) || facilities.some(item => !item || typeof item !== 'object' || Array.isArray(item))) {
    throw new Error('可用设施列表返回异常，请重试')
  }
  const result = {
    verified: data.verified,
    facilities: facilities.map(item => ({
      name: typeof item.name === 'string' ? item.name.trim() : '',
      subtitle: typeof item.subtitle === 'string' ? item.subtitle.trim() : '',
      desc: typeof item.desc === 'string' ? item.desc.trim() : '',
      listImage: typeof item.listImage === 'string' ? item.listImage.trim() : '',
      content: typeof item.content === 'string' ? item.content : '',
    })),
  }
  if (type === 'apartment') {
    result.apartmentBrandId = typeof data.apartmentBrandId === 'string' ? data.apartmentBrandId : ''
    result.apartmentBrandName = typeof data.apartmentBrandName === 'string' ? data.apartmentBrandName : ''
    result.apartmentId = typeof data.apartmentId === 'string' ? data.apartmentId : ''
    result.apartmentName = typeof data.apartmentName === 'string' ? data.apartmentName : ''
    result.roomNumber = typeof data.roomNumber === 'string' ? data.roomNumber : ''
  } else {
    result.officeBuildingId = typeof data.officeBuildingId === 'string' ? data.officeBuildingId : ''
    result.officeBuildingName = typeof data.officeBuildingName === 'string' ? data.officeBuildingName : ''
  }
  return result
}

function requestZhongHuan (resource, action, normalize) {
  if (!common.isLogin()) return Promise.reject(loginError())
  const { domain, mallId } = getApp().globalData
  return new Promise((resolve, reject) => {
    const timer = setTimeout(() => reject(new Error('请求超时，请稍后重试')), 30000)
    const fail = error => {
      clearTimeout(timer)
      reject(error)
    }
    common.invokeAPI(`${domain}api/customv3/zhongHuan/${resource}/${action}`, { mallId }, {
      tokenInvalid: () => fail(loginError()),
      successCallback: res => {
        const { m, d, e } = res || {}
        if (m !== 1 || !d || d.bizCode !== 1) return fail(new Error((d && d.msg) || e || '请求失败，请重试'))
        try {
          const data = normalize(d.data)
          clearTimeout(timer)
          resolve(data)
        } catch (error) {
          fail(error)
        }
      },
      errorCallback: res => fail(new Error((res && (res.e || (res.d && res.d.msg))) || '网络异常，请重试')),
    }).catch(fail)
  })
}

export function getCurrentOfficeIdentity () {
  return requestZhongHuan('officeIdentity', 'getCurrent', data => normalizeIdentity(data, false))
}

export function authenticateOfficeIdentity () {
  return requestZhongHuan('officeIdentity', 'authenticate', data => normalizeIdentity(data, true))
}

export function getCurrentApartmentIdentity () {
  return requestZhongHuan('apartmentResident', 'getIdentity', data => normalizeApartmentIdentity(data, false))
}

export function verifyApartmentIdentity () {
  return requestZhongHuan('apartmentResident', 'verify', data => normalizeApartmentIdentity(data, true))
}

export function getApartmentFacilities () {
  return requestZhongHuan('facility', 'getApartmentList', data => normalizeFacilities(data, 'apartment'))
}

export function getOfficeFacilities () {
  return requestZhongHuan('facility', 'getOfficeList', data => normalizeFacilities(data, 'office'))
}
