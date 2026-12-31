const defaultOptions = {
  method: 'post'
};

/**
 * @param {function} fun 接口
 * @param {object} options 接口参数
 * @returns {Promise} Promise对象
 */
/**
 * 获取地区data
 */
function fetch(url) {
  let options = {};
  options.url = url;
  return new Promise((resolve, reject) => {
    options.success = resolve;
    options.fail = reject;
    wx.request({ ...defaultOptions,
      ...options
    });
  });
}
/**
 * 获取地区data
 */
export const getAreaData = (callback) => {
  const _this = _getCurrentPage();
  var common = require("../../utils/common.js");
  common.invokeAPI(getApp().globalData.domain + "api/home/RegionV2/GetList", {}, {
    successCallback: function(res) {
      if (res != null && res.d != null) {
        _this.setData({
          'areaPicker.areaData': res.d
        });   
        if(callback) {
          console.log('isAreasWrong = ' + isAreasWrong(_this.data.areaPicker.codes))
          callback(isAreasWrong(_this.data.areaPicker.codes))
        }   
      }
    },
    errorCallback: function(res) {
      common.showToast(typeof(res.e) == 'undefined' ? "网络异常,请重试" : res.e);
    }
  }, 1);
}
const API = getApp().globalData.domain + "api/home/RegionV2/GetList";

const conf = {
  addDot: function(arr) {
    if (arr instanceof Array) {
      const tmp = arr.slice();
      tmp.map(val => {
        if (val.fullName.length > 4) {
          val.fullNameDot = val.fullName.slice(0, 4) + '...';
        } else {
          val.fullNameDot = val.fullName;
        }
      });
      return tmp;
    }
  },
  /**
   * 格式化省市区
   */
  formatAreaData: function(data) {
    var resultData = data.map(function(item, index, input) {
      return {
        code: item.code,
        name: item.name
      };
    })
    return resultData;
  },
  /**
   * 单一层级的列表数据：[省, 市, 区]
   */
  getLevelData: function (areaPicker, level) {
    if (level === 1) {
      return areaPicker.cityData || []
    }
    if (level === 2) {
      return areaPicker.districtData || []
    }
    return areaPicker.provinceData || []
  },

  /**
   * 由已选路径生成面包屑：只保留到当前所在层级
   */
  getSteps: function (areaPicker, selectorStep) {
    const { value, provinceData, cityData, districtData } = areaPicker
    const levels = [provinceData, cityData, districtData]
    const steps = []
    for (let i = 0; i <= selectorStep && i < levels.length; i++) {
      if (!levels[i] || levels[i].length === 0) {
        break
      }
      const item = levels[i][value[i]]
      steps.push({
        level: i,
        label: item ? item.name : '',
      })
    }
    if (steps.length === 0) {
      steps.push({ level: 0, label: '' })
    }
    return steps
  },

  /**
   * 写回选择结果：末级即提交、收起面板；中间层级只下钻
   */
  commitArea: function (areaPicker, level) {
    const self = _getCurrentPage()
    const nextLevel = level === 2 ? null : conf.getLevelData(areaPicker, level + 1)
    // 没有下一级可选（如隐藏区县、直辖市无下级）时，当前层就是末级
    const isLast = level >= 2 || !nextLevel || nextLevel.length === 0
    const targetStep = isLast ? level : level + 1
    const data = {
      'areaPicker.value': areaPicker.value,
      'areaPicker.pickedIndex': areaPicker.pickedIndex,
      'areaPicker.provinceData': areaPicker.provinceData,
      'areaPicker.cityData': areaPicker.cityData,
      'areaPicker.districtData': areaPicker.districtData,
      'areaPicker.selectorStep': targetStep,
      'areaPicker.steps': conf.getSteps(areaPicker, targetStep),
      'areaPicker.listScrollTop': conf.nextScrollTop(self),
    }
    // 中间层级只下钻，不写 address/codes/selected：用户点遮罩取消时可保持原值
    if (isLast) {
      data['areaPicker.address'] = areaPicker.address
      data['areaPicker.codes'] = areaPicker.codes
      data['areaPicker.selected'] = areaPicker.selected
    }
    self.setData(data)
    if (isLast && typeof self.cfmbtap === 'function') {
      // picker 没有确认按钮：落定末级即提交，页面方法负责收起
      self.cfmbtap()
    } else if (!isLast) {
      // 列表已切到下一级，记一个时间戳，吞掉紧跟着的第二次点击
      self.areaPickerSwitchedAt = Date.now()
    }
  },

  /**
   * scroll-top 只在值变化时生效，用 0 / 0.5 交替把列表顶回顶部
   */
  nextScrollTop: function (page) {
    return page.data.areaPicker.listScrollTop === 0 ? 0.5 : 0
  },

  /**
   * 选中某一层级的一行
   * @param {number} level 0 省 / 1 市 / 2 区
   * @param {number} index 行索引
   */
  pickLevel: function (level, index) {
    const self = _getCurrentPage()
    // 双击会命中刚切换出来的下一级列表，200ms 内的连击直接忽略
    if (Date.now() - (self.areaPickerSwitchedAt || 0) < 200) {
      return
    }
    const areaPicker = self.data.areaPicker
    const list = conf.getLevelData(areaPicker, level)
    const item = list[index]
    if (!item) {
      return
    }
    const areaData = areaPicker.areaData
    const { value, pickedIndex, provinceData, cityData, districtData } = areaPicker
    const next = {
      value: value.slice(),
      pickedIndex: (pickedIndex || []).slice(),
      provinceData,
      cityData: cityData.slice(),
      districtData: (districtData || []).slice(),
      address: areaPicker.address,
      codes: areaPicker.codes,
      selected: areaPicker.selected,
    }
    next.value[level] = index
    next.pickedIndex[level] = index
    // 重新选了上层，下层全部作废，避免回退后仍显示旧的市县高亮
    for (let i = level + 1; i < next.value.length; i++) {
      next.value[i] = -1
      next.pickedIndex[i] = -1
    }

    if (level === 0) {
      next.cityData = conf.formatAreaData(areaData[index].sub || [])
      next.districtData = []
      next.address = item.name
      next.codes = item.code
      next.selected = [item]
    } else if (level === 1) {
      const province = provinceData[value[0]]
      if (!province) {
        return
      }
      // hideDistrict：页面只登记到市级，选完城市即末级
      next.districtData = areaPicker.hideDistrict ? [] : conf.formatAreaData(areaData[value[0]].sub[index].sub || [])
      next.address = `${province.name} ${item.name}`
      next.codes = `${province.code} ${item.code}`
      next.selected = [province, item]
    } else {
      const province = provinceData[value[0]]
      const city = cityData[value[1]]
      if (!province || !city) {
        return
      }
      next.address = `${province.name} ${city.name} ${item.name}`
      next.codes = `${province.code} ${city.code} ${item.code}`
      next.selected = [province, city, item]
    }

    conf.commitArea(next, level)
  },

  /**
   * 面包屑点击：回到已完成的层级，清除更深层的选择
   */
  jumpLevel: function (level) {
    const self = _getCurrentPage()
    const areaPicker = self.data.areaPicker
    const maxLevel = (areaPicker.steps || []).length - 1
    if (level < 0 || level > maxLevel || level === areaPicker.selectorStep) {
      return
    }
    // 已提交过的深层选择在回退后清空，重新逐级选择
    const value = (areaPicker.value || []).slice()
    const pickedIndex = (areaPicker.pickedIndex || []).slice()
    for (let i = level + 1; i < value.length; i++) {
      value[i] = -1
      pickedIndex[i] = -1
    }
    self.setData({
      'areaPicker.value': value,
      'areaPicker.pickedIndex': pickedIndex,
      'areaPicker.selectorStep': level,
      'areaPicker.steps': conf.getSteps(areaPicker, level),
      'areaPicker.listScrollTop': conf.nextScrollTop(self),
    })
  },
}

function _getCurrentPage () {
  const pages = getCurrentPages()
  const last = pages.length - 1
  return pages[last]
}

export const getSelectedAreaData = () => {
  const self = _getCurrentPage()
  return self.data.areaPicker.selected
}
export const showAreaPicker = (config = {}) => {
  const self = _getCurrentPage()
  var common = require('../../utils/common.js')
  const hideDistrict = !!(self.config && self.config.hideDistrict)
  // 没有已选编码时进入「请选择」态，不再默认落到第一个省份
  const codes = common.isNullOrEmpty(config.defaultCodes) ? '' : String(config.defaultCodes).trim()
  // 兼容服务端拼出来的多空格 / 逗号分隔
  const codeList = codes ? codes.split(/[\s,]+/).filter(Boolean) : []
  const areaData = self.data.areaPicker.areaData || []
  const provinceData = conf.formatAreaData(areaData)
  const provinceIndex = provinceData.findIndex(item => item.code === codeList[0])
  const province = provinceData[provinceIndex]

  let cityData = []
  let cityIndex = -1
  if (province) {
    cityData = conf.formatAreaData(areaData[provinceIndex].sub || [])
    cityIndex = cityData.findIndex(item => item.code === codeList[1])
  }
  const city = cityData[cityIndex]

  // hideDistrict：页面只登记到市级，末级即提交点
  let districtData = []
  let districtIndex = -1
  if (city && !hideDistrict) {
    districtData = conf.formatAreaData(areaData[provinceIndex].sub[cityIndex].sub || [])
    districtIndex = districtData.findIndex(item => item.code === codeList[2])
  }

  // 已选层级（-1 表示该层还没选），只有选中的那一层高亮
  const value = [province ? provinceIndex : -1, city ? cityIndex : -1, districtData[districtIndex] ? districtIndex : -1]
  const selectorStep = districtData.length > 0 ? 2 : cityData.length > 0 ? 1 : 0
  // 打开只准备列表与面包屑，不改 address/codes/selected：那是提交时才写入的结果
  self.setData({
    'areaPicker.provinceData': provinceData,
    'areaPicker.cityData': cityData,
    'areaPicker.districtData': districtData,
    'areaPicker.value': value,
    'areaPicker.pickedIndex': value.slice(),
    'areaPicker.selectorStep': selectorStep,
    'areaPicker.steps': conf.getSteps({ value, provinceData, cityData, districtData }, selectorStep),
    'areaPicker.listScrollTop': conf.nextScrollTop(self),
  })
}

export const isAreasWrong = (defaultCodes) => {
  if(!defaultCodes) {
    return false
  }
  const self = _getCurrentPage();
  let val = defaultCodes;
  let currentProvinceID = val.split(" ")[0];
  let currentCityID = val.split(" ")[1];
  let currentDistrictID = val.split(" ")[2];
  let areaData = self.data.areaPicker.areaData;
  let provinceData = conf.formatAreaData(self.data.areaPicker.areaData);
  
  let provinceIndex = provinceData.findIndex(item => item.code === currentProvinceID);
  if(provinceIndex == -1) {
    return true
  }
  let cityData = conf.formatAreaData(areaData[provinceIndex].sub);
  let cityIndex = cityData.findIndex(item => item.code === currentCityID);
  if(cityIndex == -1) {
    return true
  }
  
  let districtData = conf.formatAreaData(areaData[provinceIndex].sub[cityIndex].sub);
  if (districtData && districtData.length > 0) {
    let districtIndex = districtData.findIndex(item => item.code === currentDistrictID);
    if(districtIndex == -1) {
      return true
    }
  } else {
    return false
  }
  return false
};
export default (config = {}) => {
  const self = _getCurrentPage();
  const data = {
    'areaPicker.hideDistrict': !!config.hideDistrict
  };
  // 可选标题 / 辅助说明，未传时沿用上次的值，模板兜底
  if (config.title) {
    data['areaPicker.title'] = config.title;
  }
  if (config.description) {
    data['areaPicker.description'] = config.description;
  }
  self.setData(data);
  self.config = config;
  self.areaPickerPick = (e) => {
    const dataset = e.currentTarget.dataset;
    conf.pickLevel(Number(dataset.level), Number(dataset.index));
  };
  self.areaPickerStep = (e) => {
    conf.jumpLevel(Number(e.currentTarget.dataset.level));
  };
};
