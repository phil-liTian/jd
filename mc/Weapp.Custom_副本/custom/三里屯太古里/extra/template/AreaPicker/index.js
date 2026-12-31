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
  var common = require("../../../utils/common.js");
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
   * 滑动事件
   * @param {object} e 事件对象
   */
  bindChange: function(e) {
    const currentValue = e.detail.value;
    const self = _getCurrentPage();
    const cv0 = currentValue[0];
    const cv1 = currentValue[1];
    const cv2 = currentValue[2];
    const hideDistrict = self.config.hideDistrict;
    const {
      value,
      provinceData,
      areaData
    } = this.data.areaPicker;
    const provinceCondition = hideDistrict ? value[0] !== cv0 && value[1] === cv1 : value[0] !== cv0 && value[1] === cv1 && value[2] === cv2;
    const cityCondition = hideDistrict ? value[0] === cv0 && value[1] !== cv1 : value[0] === cv0 && value[1] !== cv1 && value[2] === cv2;
    const districtCondition = hideDistrict ? false : value[0] === cv0 && value[1] === cv1 && value[2] !== cv2;
    if (provinceCondition) { // 滑动省份
      let cityData = conf.formatAreaData(areaData[cv0].sub);
      let firstCity = areaData[cv0].sub[0];
      self.setData({
        'areaPicker.cityData': cityData
      });
      let districtData = conf.formatAreaData(firstCity.sub);
      if (districtData && districtData.length > 0) {
        this.setData({
          'areaPicker.districtData': districtData,
          'areaPicker.value': [cv0, 0, 0],
          'areaPicker.address': provinceData[cv0].name + ' ' + firstCity.name + (hideDistrict ? '' : ' ' + districtData[0].name),
          'areaPicker.codes': provinceData[cv0].code + ' ' + firstCity.code + (hideDistrict ? '' : ' ' + districtData[0].code),
          'areaPicker.selected': hideDistrict ? [provinceData[cv0], firstCity] : [provinceData[cv0], firstCity, districtData[0]]
        });
      } else {
        this.setData({
          'areaPicker.districtData': [],
          'areaPicker.value': [cv0, 0, 0],
          'areaPicker.address': provinceData[cv0].name + ' ' + firstCity.name,
          'areaPicker.codes': provinceData[cv0].code + ' ' + firstCity.code,
          'areaPicker.selected': [provinceData[cv0], firstCity]
        });
      }
    } else if (cityCondition) { // 滑动城市
      const {
        provinceData,
        cityData
      } = this.data.areaPicker;
      if (cityData.length <= cv1) {
        this.setData({
          'areaPicker.value': value
        })
        return;
      }
      let districtData = conf.formatAreaData(areaData[cv0].sub[cv1].sub);
      if (districtData && districtData.length > 0) {
        this.setData({
          'areaPicker.districtData': districtData,
          'areaPicker.value': [cv0, cv1, 0],
          'areaPicker.address': provinceData[cv0].name + ' ' + cityData[cv1].name + (hideDistrict ? '' : ' ' + districtData[0].name),
          'areaPicker.codes': provinceData[cv0].code + ' ' + cityData[cv1].code + (hideDistrict ? '' : ' ' + districtData[0].code),
          'areaPicker.selected': hideDistrict ? [provinceData[cv0], cityData[cv1]] : [provinceData[cv0], cityData[cv1], districtData[0]]
        });
      } else {
        this.setData({
          'areaPicker.districtData': [],
          'areaPicker.value': [cv0, cv1, 0],
          'areaPicker.address': provinceData[cv0].name + ' ' + cityData[cv1].name,
          'areaPicker.codes': provinceData[cv0].code + ' ' + cityData[cv1].code,
          'areaPicker.selected': [provinceData[cv0], cityData[cv1]]
        });
      }
    } else if (districtCondition) {
      const {
        cityData,
        districtData
      } = this.data.areaPicker;
      if (districtData.length <= cv2) {
        this.setData({
          'areaPicker.value': value
        })
        return;
      }
      // 滑动地区
      this.setData({
        'areaPicker.value': currentValue,
        'areaPicker.address': provinceData[cv0].name + ' ' + cityData[cv1].name + (hideDistrict ? '' : ' ' + districtData[cv2].name),
        'areaPicker.codes': provinceData[cv0].code + ' ' + cityData[cv1].code + (hideDistrict ? '' : ' ' + districtData[cv2].code),
        'areaPicker.selected': hideDistrict ? [provinceData[cv0], cityData[cv1]] : [provinceData[cv0], cityData[cv1], districtData[cv2]]
      });
    }
  }
};

function _getCurrentPage() {
  const pages = getCurrentPages();
  const last = pages.length - 1;
  return pages[last];
}

export const getSelectedAreaData = () => {
  const self = _getCurrentPage();
  return self.data.areaPicker.selected;
};
export const showAreaPicker = (config = {}) => {
  const self = _getCurrentPage();
  const hideDistrict = self.config.hideDistrict;
  var common = require("../../../utils/common.js");
  //let val = common.isNullOrEmpty(config.defaultValue) ? '北京 北京市 东城区' : config.defaultValue;
  let val = common.isNullOrEmpty(config.defaultCodes) ? '110000 110100 110101' : config.defaultCodes;
  let currentProvinceID = val.split(" ")[0];
  let currentCityID = val.split(" ")[1];
  let currentDistrictID = val.split(" ")[2];
  let areaData = self.data.areaPicker.areaData;
  let provinceData = conf.formatAreaData(self.data.areaPicker.areaData);
  let provinceIndex = provinceData.findIndex(item => item.code === currentProvinceID);
  provinceIndex = provinceIndex == -1 ? 0 : provinceIndex;
  self.setData({
    'areaPicker.provinceData': provinceData
  });
  let cityData = conf.formatAreaData(areaData[provinceIndex].sub);
  let cityIndex = cityData.findIndex(item => item.code === currentCityID);
  cityIndex = cityIndex == -1 ? 0 : cityIndex;
  self.setData({
    'areaPicker.cityData': cityData
  });
  let districtData = conf.formatAreaData(areaData[provinceIndex].sub[cityIndex].sub);
  if (districtData && districtData.length > 0) {
    let districtIndex = districtData.findIndex(item => item.code === currentDistrictID);
    districtIndex = districtIndex == -1 ? 0 : districtIndex;
    self.setData({
      'areaPicker.districtData': districtData,
      'areaPicker.value': [provinceIndex, cityIndex, districtIndex],
      'areaPicker.address': provinceData[provinceIndex].name + ' ' + cityData[cityIndex].name  + (hideDistrict ? '' : ' ' + districtData[districtIndex].name),
      'areaPicker.codes': provinceData[provinceIndex].code + ' ' + cityData[cityIndex].code  + (hideDistrict ? '' : ' ' + districtData[districtIndex].code),
      'areaPicker.selected': hideDistrict ? [provinceData[provinceIndex], cityData[cityIndex]] : [provinceData[provinceIndex], cityData[cityIndex], districtData[districtIndex]]
    });
  } else {
    self.setData({
      'areaPicker.value': [provinceIndex, cityIndex, 0],
      'areaPicker.address': provinceData[provinceIndex].name + ' ' + cityData[cityIndex].name,
      'areaPicker.codes': provinceData[provinceIndex].code + ' ' + cityData[cityIndex].code,
      'areaPicker.selected': [provinceData[provinceIndex], cityData[cityIndex]]
    });
  }
};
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
  //getAreaData();
  const self = _getCurrentPage();
  self.setData({
    'areaPicker.hideDistrict': !config.hideDistrict
  });
  self.config = config;
  self.bindChange = conf.bindChange.bind(self);
};