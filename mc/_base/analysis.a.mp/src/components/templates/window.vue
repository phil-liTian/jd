<template>
  <div class="window">
    <div class="role">
      <label v-text="setting.windowName ? setting.windowName + '：' : ''"></label>
      <div class="role-con">
        <!-- 预设窗口 -->
        <el-select v-model="preset" size="small" placeholder="请选择" @change="changepreset">
          <el-option v-for="item in showPresetList" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
        <!-- 自定义窗口 -->
        <el-input v-if="preset == 'custom'" v-model="showTemp.quantity" size="small"></el-input>
        <el-select v-if="preset == 'custom'" v-model="showTemp.unit" size="small" placeholder="请选择" @change="changeset">
          <el-option v-for="item in showUnitsList" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  components: {},
  props: ['tempitem'],
  data() {
    return {
      setting: null,
      showTemp: {},
      preset: '',
      presetList: [
        {
          value: '_unlimited',
          type: '_unlimited',
          label: '不限',
        },
        {
          value: '1_hour',
          type: 'hour',
          label: '1小时',
        },
        {
          value: '1_day',
          type: 'day',
          label: '1天',
        },
        {
          value: '7_day',
          type: 'day',
          label: '7天',
        },
        {
          value: '14_day',
          type: 'day',
          label: '14天',
        },
        {
          value: '30_day',
          type: 'day',
          label: '30天',
        },
        {
          value: '1_week',
          type: 'week',
          label: '1周',
        },
        {
          value: '8_week',
          type: 'week',
          label: '8周',
        },
        {
          value: '12_week',
          type: 'week',
          label: '12周',
        },
        {
          value: '24_week',
          type: 'week',
          label: '24周',
        },
        {
          value: '1_month',
          type: 'month',
          label: '1月',
        },
        {
          value: '6_month',
          type: 'month',
          label: '6月',
        },
        {
          value: '12_month',
          type: 'month',
          label: '12月',
        },
      ],
      showPresetList: [],
      units: [
        {
          value: 'second',
          label: '秒',
        },
        {
          value: 'minute',
          label: '分钟',
        },
        {
          value: 'hour',
          label: '小时',
        },
        {
          value: 'day',
          label: '天',
        },
        {
          value: 'week',
          label: '周',
        },
        {
          value: 'month',
          label: '月',
        },
      ],
      showUnitsList: [],
    }
  },
  created() {
    this.setting = this.tempitem.settings
    this.init()
  },
  methods: {
    init() {
      //初始化列表 若新建读取默认值 若编辑看是否在预设里面  最后若是自定义 根据是否编辑显示
      this.showPresetList = this.presetList.filter(x => {
        return this.setting.preset.includes(x.value)
      })
      if (this.setting.advance) {
        let list = {
          value: 'custom',
          type: 'custom',
          label: '自定义',
        }
        this.showPresetList.push(list)
        this.showUnitsList = this.units.filter(x => {
          return this.setting.units.includes(x.value)
        })
      }
      let window = this.tempitem.tempparam.timeWindow
      if (window) {
        this.showTemp = window
      } else {
        if (this.setting.preset.length > 0) {
          let defaultSplit = this.setting.defaultPreset ? this.setting.defaultPreset.split('_') : []
          let fristSplit = this.showPresetList[0].value.split('_')
          let quantity = this.setting.defaultPreset ? defaultSplit[0] : fristSplit[0]
          let unit = this.setting.defaultPreset ? defaultSplit[1] : fristSplit[1]
          this.showTemp = {
            quantity: quantity,
            unit: unit,
          }
        } else {
          this.showTemp = {
            quantity: '7',
            unit: this.setting.defaultUnit,
          }
        }
      }
      let quantity = this.showTemp.quantity
      let cur_key = quantity == 0 ? '_' + this.showTemp.unit : quantity + '_' + this.showTemp.unit
      if (this.setting.preset.includes(cur_key)) {
        this.preset = cur_key
      } else {
        this.preset = 'custom'
      }

      //如果是自定义
      if (this.setting.advance) {
        if (this.preset == 'custom') {
          this.unit = window ? window.unit : this.setting.defaultUnit ? this.setting.defaultUnit : this.showUnitsList[0].value
          this.showTemp.unit = this.unit
        } else {
          this.unit = window ? window.unit : this.showTemp.unit
        }
      }
    },
    changepreset(item) {
      if (item == 'custom') {
        this.showTemp = {
          quantity: '7',
          unit: 'day',
        }
      } else {
        let splitarr = item.split('_')
        this.showTemp = {
          quantity: splitarr[0],
          unit: splitarr[1],
        }
      }
    },
    changeset(item) {},
    exportParam() {
      let param = {
        timeWindow: {},
      }
      param.timeWindow.unit = this.showTemp.unit
      if (param.timeWindow.unit == 'unlimited') {
        param.timeWindow.quantity = 0
      } else {
        param.timeWindow.quantity = this.showTemp.quantity
      }
      if (!param.timeWindow.quantity && param.timeWindow.quantity !== 0) {
        delete param.timeWindow.quantity
      }
      return param
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.window {
  padding-bottom: 10px;
  .role {
    .role-con {
      > .el-input {
        width: 100px;
        margin-right: 15px;
      }
      .el-select {
        width: 100px;
        margin-right: 15px;
      }
    }
  }
}
</style>
