// 身份配置仅来自 UserIdentityList，不读取普通筛选标签或 ExternalCode。
const IDENTITY_CODES = {
  OFFICE: 'OFFICE',
  APARTMENT: 'APARTMENT',
  办公用户: 'OFFICE',
  公寓用户: 'APARTMENT',
  办公: 'OFFICE',
  公寓: 'APARTMENT',
}

function getUserIdentityRequirement (list) {
  const identities = []
  const values = Array.isArray(list) ? list : []
  values.forEach(item => {
    if (!item) return
    const value = typeof item === 'string' ? item : (item.Code || item.Name || item.Title)
    const name = typeof value === 'string' ? value.trim() : ''
    const code = IDENTITY_CODES[name.toUpperCase()]
    if (!code || identities.some(identity => identity.code === code)) return
    const title = typeof item.Title === 'string' && item.Title.trim()
      ? item.Title.trim()
      : (code === 'APARTMENT' ? '公寓' : '办公')
    identities.push({ code, title })
  })
  if (!identities.length) return null
  return {
    needOffice: identities.some(identity => identity.code === 'OFFICE'),
    needApartment: identities.some(identity => identity.code === 'APARTMENT'),
    identities,
  }
}

module.exports = { getUserIdentityRequirement }
