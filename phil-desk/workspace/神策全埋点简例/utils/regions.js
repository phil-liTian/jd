const { defaultRegions, getEntry } = require('../data/mock')
const STORAGE_KEY = 'demo_regions_v1'
const RESERVED_IDS = ['carousel', 'popup']

function clone(value) {
  return JSON.parse(JSON.stringify(value))
}

function validate(regions) {
  if (!Array.isArray(regions) || !regions.length || regions.length > 10) return false
  const seen = {}
  return regions.every(region => {
    if (!region || !/^[a-zA-Z][a-zA-Z0-9_]{0,39}$/.test(region.id) || RESERVED_IDS.indexOf(region.id) !== -1 || seen[region.id]) return false
    seen[region.id] = true
    return typeof region.name === 'string' && region.name.trim().length > 0 &&
      region.name.trim().length <= 30 && typeof region.enabled === 'boolean' &&
      ['grid', 'cards'].indexOf(region.layout) !== -1 &&
      Array.isArray(region.itemIds) && region.itemIds.length > 0 &&
      region.itemIds.length <= 4 && region.itemIds.every(id => !!getEntry(id)) &&
      new Set(region.itemIds).size === region.itemIds.length
  })
}

function load() {
  const stored = wx.getStorageSync(STORAGE_KEY)
  return clone(validate(stored) ? stored : defaultRegions)
}

function save(regions) {
  if (!validate(regions)) throw new Error('区域 ID 需以英文字母开头且不重复，不能使用 carousel / popup，名称和入口不能为空')
  wx.setStorageSync(STORAGE_KEY, clone(regions))
}

function reset() {
  wx.removeStorageSync(STORAGE_KEY)
}

function resolve(id) {
  return load().find(region => region.id === id)
}

function decorate() {
  return load().map(region => Object.assign({}, region, {
    items: region.itemIds.map(id => getEntry(id))
  }))
}

module.exports = { load, save, reset, resolve, decorate, validate }

