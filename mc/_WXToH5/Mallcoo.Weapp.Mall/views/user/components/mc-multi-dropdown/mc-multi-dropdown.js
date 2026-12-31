// components/mc-provinces-picker/mc-provinces-picker.js
import common from '../../../../utils/common.js';
const api = require('../../../../utils/config/api.js');
const provincesApi = api.ApiRootUrl_Home + "Region/GetListV2";

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    paramAtoB:{
      type:String,
      value:'default value'
    },
    multiDropdownData: {
      type: Array,
      value: [],
      observer: function(val){
        console.log('Data = ',val)
        this.setData({
          '_areaPicker.areaData': val
        })
      }
    },
    getMultiDropdownPicker:{
      type: String,
      value:[],
      observer:function(val){
        console.log('Picker = ',val)
        this.setData({
          _defaultCodes: val
        })
      }
    },

    // //是否隐藏模态框和蒙层
    // isHidden: {
    //   type: Boolean,
    //   value: true,
    //   observer: function(val) {
    //     this.setData({
    //       _isHidden: val
    //     })
    //     //监听值变化，设置初始值
    //     this._initPicker();
    //   }
    // },
    //是否隐藏区
    hideDistrict: {
      type: Boolean,
      value: false,
      observer: function(val) {
        this.setData({
          _hideDistrict: val
        })
      }
    },
    defaultCodes: {
      type: String,
      value: '',
      observer: function (val){
        this.setData({
          _defaultCodes:val
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _defaultCodes: '',
    _isHidden: true,
    _hideDistrict: false,
    _areaPicker: {
      areaData: [], //省市区接口数据
      provinceData: [], //省
      cityData: [],  //市
      districtData: [], //区
      value: [],  //选择的索引值
      selected: [], // 地址Array值
      address: '', // 地址String值(省 市 区)
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showMultiDropDown(){
      this.setData({
        _isHidden: false
      })
      this._initPicker();
    },
    //禁止页面滚动
    _stopPageScroll() {
      return
    },

    //确认
    _confirmTap() {
      this.setData({
        _isHidden: true,
      })

      this.triggerEvent('multiDropdownPicker', {
        'address': this.data._areaPicker.address,//''
        'selected': this.data._areaPicker.selected,
        'codes': this.data._areaPicker.codes
        // 'isHidden': this.data._isHidden
      });
    },

    //取消
    _cancelTap() {
      this.setData({
        _isHidden: true,
      })

      // this.triggerEvent('cancelAreaPicker', {
      //   'address': '',
      //   'selected': this.data._areaPicker.selected,
      //   // 'isHidden': this.data._isHidden
      // });
    },

    //获取省市区数据
    // _getData() {
    //   common.invokeAPI(provincesApi, {}, {
    //     successCallback: (res) => {
    //       if (res != null && res.d != null) {
    //         console.log('getData')
    //         this.setData({
    //           '_areaPicker.areaData': res.d
    //         });
    //       }
    //     },
    //     errorCallback: function(res) {
    //       common.showToast(typeof(res.e) == 'undefined' ? "网络异常,请重试" : res.e);
    //     }
    //   }, 1);
    // },

    //获取选择的省市区（预留方法）
    _getSelectedData(){
      return this.data._areaPicker.selected;
    },

    //格式化省市区数据
    _formatData(data) {
      var resultData = data.map(function(item, index, input) {
        return {
          code: item.code,
          name: item.name
        };
      })
      return resultData;
    },

    //滑动事件
    _bindChange(e) {
      const cv = e.detail.value;
      const i = cv[0];
      const j = cv[1];
      const k = cv[2];
      const hideDistrict = this.data._hideDistrict;

      const {
        value,
        provinceData,
        areaData
      } = this.data._areaPicker;

      const provinceCondition = hideDistrict ? (value[0] !== i && value[1] === j ): (value[0] !== i && value[1] === j && value[2] === k);
      const cityCondition = hideDistrict ? (value[0] === i && value[1] !== j ): (value[0] === i && value[1] !== j && value[2] === k);
      const districtCondition = hideDistrict ? false : (value[0] === i && value[1] === j && value[2] !== k);


      if (provinceCondition) { // 滑动省份
        let cityData = this._formatData(areaData[i].sub);
        let firstCity = areaData[i].sub[0];
        this.setData({
          '_areaPicker.cityData': cityData
        });

        let districtData = firstCity.sub ? this._formatData(firstCity.sub):'';
        if (districtData && districtData.length > 0) {
          this.setData({
            '_areaPicker.districtData': districtData,
            '_areaPicker.value': [i, 0, 0],
            '_areaPicker.address': provinceData[i].name + ' ' + firstCity.name + (hideDistrict ? '' : ' ' + districtData[0].name),
            '_areaPicker.codes': provinceData[i].code + ' ' + firstCity.code + (hideDistrict ? '' : ' ' + districtData[0].code),
            '_areaPicker.selected': hideDistrict ? [provinceData[i], firstCity] : [provinceData[i], firstCity, districtData[0]]
          });
        } else {
          this.setData({
            '_areaPicker.districtData': [],
            '_areaPicker.value': [i, 0, 0],
            '_areaPicker.address': provinceData[i].name + ' ' + firstCity.name,
            '_areaPicker.codes': provinceData[i].code + ' ' + firstCity.code,
            '_areaPicker.selected': [provinceData[i], firstCity]
          });
        }
      } else if (cityCondition) { // 滑动城市
        const {
          provinceData,
          cityData
        } = this.data._areaPicker;

        if (cityData.length <= j) {
          this.setData({
            '_areaPicker.value': value
          })
          return;
        }

        let districtData = areaData[i].sub[j].sub ? this._formatData(areaData[i].sub[j].sub) : '';
        if (districtData && districtData.length > 0) {
          this.setData({
            '_areaPicker.districtData': districtData,
            '_areaPicker.value': [i, j, 0],
            '_areaPicker.address': provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[0].name),
            '_areaPicker.codes': provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[0].code),
            '_areaPicker.selected': hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[0]]
          });
        } else {
          this.setData({
            '_areaPicker.districtData': [],
            '_areaPicker.value': [i, j, 0],
            '_areaPicker.address': provinceData[i].name + ' ' + cityData[j].name,
            '_areaPicker.codes': provinceData[i].code + ' ' + cityData[j].code,
            '_areaPicker.selected': [provinceData[i], cityData[j]]
          });
        }
      } else if (districtCondition) { // 滑动地区
        const {
          cityData,
          districtData
        } = this.data._areaPicker;

        if (districtData.length <= k) {
          this.setData({
            '_areaPicker.value': value
          })
          return;
        }

        this.setData({
          '_areaPicker.value': cv,
          '_areaPicker.address': provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[k].name),
          '_areaPicker.codes': provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[k].code),
          '_areaPicker.selected': hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]]
        });
      }
    },
    // 初始化省市区
    _initPicker(){
      //let val = common.isNullOrEmpty(this.data._defaultValue) ? '北京 北京市 东城区' : this.data._defaultValue;
      let val = common.isNullOrEmpty(this.data._defaultCodes) ? '0 0 0' : this.data._defaultCodes;
      let currentProvinceID = val.split(" ")[0];
      let currentCityID = val.split(" ")[1];
      let currentDistrictID = val.split(" ")[2];

      const hideDistrict = this.data._hideDistrict;
      let areaData = this.data._areaPicker.areaData;

      //省
      let provinceData = this._formatData(areaData);
      let i = provinceData.findIndex(item => item.code === currentProvinceID);
      i = i == -1 ? 0 : i;
      this.setData({
        '_areaPicker.provinceData': provinceData
      });

      //市
      let cityData = this._formatData(areaData[i].sub);
      let j = cityData.findIndex(item => item.code === currentCityID);
      j = j == -1 ? 0 : j;
      this.setData({
        '_areaPicker.cityData': cityData
      });

      //区
      let districtData = areaData[i].sub[j].sub ? this._formatData(areaData[i].sub[j].sub):'';
      if (districtData && districtData.length > 0) {
        let k = districtData.findIndex(item => item.code === currentDistrictID);
        k = k == -1 ? 0 : k;
        this.setData({
          '_areaPicker.districtData': districtData,
          '_areaPicker.value': [i, j, k],
          '_areaPicker.address': provinceData[i].name + ' ' + cityData[j].name + ' ' + (hideDistrict ? '' : ' ' + districtData[k].name),
          '_areaPicker.selected': hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]],
        });
      } else {
        this.setData({
          '_areaPicker.value': [i, j, 0],
          '_areaPicker.address': provinceData[i].name + ' ' + cityData[j].name,
          '_areaPicker.selected': [provinceData[i], cityData[j]]
        });
      }
    }
  },
  ready() {
    this._initPicker();
    // this._getData();
  }
})