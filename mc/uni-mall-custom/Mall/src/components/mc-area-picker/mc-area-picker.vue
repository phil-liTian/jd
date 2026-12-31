<template>
  <view>
    <!--components/mc-provinces-picker/mc-provinces-picker.wxml-->
    <view class="picker-mask" :hidden="isHiddenProps" @touchmove.stop.prevent="preventTouchMove" @tap="_cancelTap"></view>
    <view :class="'picker-modal ' + (!isHiddenProps ? 'in' : '')">
      <view class="picker-header">
        <text class="btn cancel-btn" @tap="_cancelTap">取消</text>
        <text class="btn confirm-btn" @tap="_confirmTap">确定</text>
      </view>
      <picker-view class="picker-view" indicator-style="height: 50px;" :value="areaPickerProps.value" @change="_bindChange">
        <picker-view-column v-if="areaPickerProps.provinceData.length">
          <view v-for="(item, index) in areaPickerProps.provinceData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
        <picker-view-column v-if="areaPickerProps.cityData.length">
          <view v-for="(item, index) in areaPickerProps.cityData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
        <picker-view-column v-if="!hideDistrict && areaPickerProps.districtData.length">
          <view v-for="(item, index) in areaPickerProps.districtData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
      </picker-view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        defaultCodesProps: '',
        isHiddenProps: true,
        hideDistrictProps: false,
        areaPickerProps: {
          areaData: [],
          //省市区接口数据
          provinceData: [],
          //省
          cityData: [],
          //市
          districtData: [],
          //区
          value: [],
          //选择的索引值
          selected: [],
          // 地址Array值
          address: '', // 地址String值(省 市 区)
        },
        pickStyle: `height:50px; line-height: 50px`,
      }
    },

    components: {},
    props: {
      defaultValue: {
        type: String,
        default: '',
      },
      //是否隐藏模态框和蒙层
      isHidden: {
        type: Boolean,
        default: true,
      },
      //是否隐藏区
      hideDistrict: {
        type: Boolean,
        default: false,
      },
      //是否拉取数据
      loadData: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      defaultValue: {
        handler: function (val) {
          this.defaultCodesProps = val
        },
        immediate: true,
      },
      isHidden: {
        handler: function (val) {
          this.isHiddenProps = val //监听值变化，设置初始值
          if (!this.isHiddenProps) {
            this._initPicker()
          }
        },
        immediate: true,
      },
      loadData: {
        handler: function (val) {
          if (val) {
            this._getData()
          }
        },
        immediate: true,
      },
      hideDistrict: {
        handler: function (val) {
          this.hideDistrictProps = val
        },
        immediate: true,
      },
    },

    mounted() {},

    methods: {
      //禁止页面滚动
      _stopPageScroll() {
        return
      },

      //确认
      _confirmTap() {
        this.isHiddenProps = true
        this.$emit('confirmAreaPicker', {
          detail: {
            address: this.areaPickerProps.address,
            selected: this.areaPickerProps.selected,
            codes: this.areaPickerProps.codes,
            isHidden: this.isHiddenProps,
          },
        })
      },

      //取消
      _cancelTap() {
        this.isHiddenProps = true
        this.$emit('cancelAreaPicker', {
          detail: {
            address: '',
            selected: this.areaPickerProps.selected,
            isHidden: this.isHiddenProps,
          },
        })
      },

      //获取省市区数据
      async _getData() {
        const res = await this.$axios({
          url: 'api/home/RegionV2/GetList',
          data: {},
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.areaPickerProps.areaData = res.d
          if (this.defaultCodesProps) {
            const isAreaWrong = this._isAreasWrong()
            if (isAreaWrong) {
              this.defaultCodesProps = ''
            }
            this.$emit('areaWrong', { detail: { isAreaWrong: isAreaWrong } })
          }
        }
      },

      //获取选择的省市区（预留方法）
      _getSelectedData() {
        return this.areaPickerProps.selected
      },

      //格式化省市区数据
      _formatData(data) {
        var resultData = data.map(function (item, index, input) {
          return {
            code: item.code,
            name: item.name,
          }
        })
        return resultData
      },

      //滑动事件
      _bindChange(e) {
        const cv = e.detail.value
        const i = cv[0]
        const j = cv[1]
        const k = cv[2]
        const hideDistrict = this.hideDistrictProps
        const { value, provinceData, areaData } = this.areaPickerProps
        const provinceCondition = hideDistrict ? value[0] !== i && value[1] === j : value[0] !== i && value[1] === j && value[2] === k
        const cityCondition = hideDistrict ? value[0] === i && value[1] !== j : value[0] === i && value[1] !== j && value[2] === k
        const districtCondition = hideDistrict ? false : value[0] === i && value[1] === j && value[2] !== k

        if (provinceCondition) {
          // 滑动省份
          const cityData = this._formatData(areaData[i].sub)

          const firstCity = areaData[i].sub[0]
          this.areaPickerProps.cityData = cityData

          const districtData = this._formatData(firstCity.sub)

          if (districtData && districtData.length > 0) {
            this.areaPickerProps.districtData = districtData
            this.areaPickerProps.value = [i, 0, 0]
            this.areaPickerProps.address = provinceData[i].name + ' ' + firstCity.name + (hideDistrict ? '' : ' ' + districtData[0].name)
            this.areaPickerProps.codes = provinceData[i].code + ' ' + firstCity.code + (hideDistrict ? '' : ' ' + districtData[0].code)
            this.areaPickerProps.selected = hideDistrict ? [provinceData[i], firstCity] : [provinceData[i], firstCity, districtData[0]]
          } else {
            this.areaPickerProps.districtData = []
            this.areaPickerProps.value = [i, 0, 0]
            this.areaPickerProps.address = provinceData[i].name + ' ' + firstCity.name
            this.areaPickerProps.codes = provinceData[i].code + ' ' + firstCity.code
            this.areaPickerProps.selected = [provinceData[i], firstCity]
          }
        } else if (cityCondition) {
          // 滑动城市
          const { provinceData, cityData } = this.areaPickerProps

          if (cityData.length <= j) {
            this.areaPickerProps.value = value
            return
          }

          const districtData = this._formatData(areaData[i].sub[j].sub)

          if (districtData && districtData.length > 0) {
            this.areaPickerProps.districtData = districtData
            this.areaPickerProps.value = [i, j, 0]
            this.areaPickerProps.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[0].name)
            this.areaPickerProps.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[0].code)
            this.areaPickerProps.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[0]]
          } else {
            this.areaPickerProps.districtData = []
            this.areaPickerProps.value = [i, j, 0]
            this.areaPickerProps.address = provinceData[i].name + ' ' + cityData[j].name
            this.areaPickerProps.codes = provinceData[i].code + ' ' + cityData[j].code
            this.areaPickerProps.selected = [provinceData[i], cityData[j]]
          }
        } else if (districtCondition) {
          // 滑动地区
          const { cityData, districtData } = this.areaPickerProps

          if (districtData.length <= k) {
            this.areaPickerProps.value = value
            return
          }
          this.areaPickerProps.value = cv
          this.areaPickerProps.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[k].name)
          this.areaPickerProps.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[k].code)
          this.areaPickerProps.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]]
        }
      },

      // 初始化省市区
      _initPicker() {
        const val = this.$common.isNullOrEmpty(this.defaultCodesProps) ? '110000 110100 110101' : this.defaultCodesProps
        const currentProvinceID = val.split(' ')[0]
        const currentCityID = val.split(' ')[1]
        const currentDistrictID = val.split(' ')[2]
        const hideDistrict = this.hideDistrictProps
        const areaData = this.areaPickerProps.areaData //省
        const provinceData = this._formatData(areaData)
        let i = provinceData.findIndex((item) => item.code === currentProvinceID)
        i = i == -1 ? 0 : i
        this.areaPickerProps.provinceData = provinceData //市

        const cityData = this._formatData(areaData[i].sub)
        let j = cityData.findIndex((item) => item.code === currentCityID)
        j = j == -1 ? 0 : j
        this.areaPickerProps.cityData = cityData //区

        const districtData = this._formatData(areaData[i].sub[j].sub)
        let k = 0
        if (districtData && districtData.length > 0) {
          k = districtData.findIndex((item) => item.code === currentDistrictID)
          k = k == -1 ? 0 : k
          this.areaPickerProps.districtData = districtData
          this.areaPickerProps.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[k].name)
          this.areaPickerProps.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[k].code)
          this.areaPickerProps.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]]
        } else {
          this.areaPickerProps.address = provinceData[i].name + ' ' + cityData[j].name
          this.areaPickerProps.codes = provinceData[i].code + ' ' + cityData[j].code
          this.areaPickerProps.selected = [provinceData[i], cityData[j]]
        }
        this.areaPickerProps.value = [i, j, k]
      },

      //判断是否有废弃地区数据
      _isAreasWrong() {
        const val = this.defaultCodesProps
        const currentProvinceID = val.split(' ')[0]
        const currentCityID = val.split(' ')[1]
        const currentDistrictID = val.split(' ')[2]
        const areaData = this.areaPickerProps.areaData //省
        const provinceData = this._formatData(areaData)

        const provinceIndex = provinceData.findIndex((item) => item.code === currentProvinceID)
        if (provinceIndex == -1) {
          return true
        }
        const cityData = this._formatData(areaData[provinceIndex].sub)
        const cityIndex = cityData.findIndex((item) => item.code === currentCityID)
        if (cityIndex == -1) {
          return true
        }

        const districtData = this._formatData(areaData[provinceIndex].sub[cityIndex].sub)
        if (districtData && districtData.length > 0) {
          const districtIndex = districtData.findIndex((item) => item.code === currentDistrictID)
          if (districtIndex == -1) {
            return true
          }
        } else {
          return false
        }
        return false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .picker-mask {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    opacity: 0;
    animation: shows 0.5s forwards;
  }
  @keyframes shows {
    0% {
      opacity: 0;
    }
    100% {
      opacity: 1;
    }
  }

  .picker-modal {
    position: fixed;
    right: 0;
    bottom: -100%;
    left: 0;
    z-index: 100;
    border-top: 1rpx solid $gray-200;
    transition: bottom 0.5s ease;
    &.in {
      bottom: 0;
    }
  }
  .picker-header {
    border-bottom: 1rpx $border-gray-color solid;
    background: $bg-gray-color;
    overflow: hidden;
    .btn {
      padding: 24rpx 32rpx;
      text-align: center;
      font-size: $h3-font-size;
      &.cancel-btn {
        float: left;
        color: $black;
      }
      &.confirm-btn {
        float: right;
        color: $theme-color;
      }
    }
  }
  .picker-view {
    position: relative;
    z-index: 100;
    height: 300rpx !important;
    background-color: $block-bg-white;
  }
  .picker-view-column--item {
    text-align: center;
    font-size: $h4-font-size;
    line-height: 50px;
  }
</style>
