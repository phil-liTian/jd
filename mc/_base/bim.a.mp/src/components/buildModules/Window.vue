<template>
  <div class="windowTemp">
    <div class="temp-top">
      <h3>组件：窗口期(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '时间')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="windowSet.windowName ? windowSet.windowName : '标题名称'" />
        <el-button size="small" class="left_19" type="info">窗口期选择</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>窗口期设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="windowSet.windowName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li>
            <label>预设窗口：</label>
            <div class="set-item-r">
              <el-select v-model="windowSet.preset" multiple size="small" placeholder="请选择" @change="presetChange">
                <el-option v-for="(item, evidx) in presetList" :key="evidx" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
          <li>
            <label>默认值：</label>
            <div class="set-item-r">
              <el-select v-model="windowSet.defaultPreset" size="small" placeholder="请选择" @change="presetChange">
                <el-option v-for="(item, evidx) in defaultList" :key="evidx" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
          <li>
            <label style="width:90px">自定义窗口：</label>
            <div class="set-item-r" style="width:calc(100% - 90px)">
              <el-switch v-model="windowSet.advance" @change="changeRadio"> </el-switch>
            </div>
          </li>
          <li v-if="windowSet.advance">
            <label>时间单位：</label>
            <div class="set-item-r">
              <el-select v-model="windowSet.units" multiple size="small" placeholder="请选择" @change="presetChange">
                <el-option v-for="item in unitsList" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
          <li>
            <label>默认值：</label>
            <div class="set-item-r">
              <el-select v-model="windowSet.defaultUnit" size="small" placeholder="请选择" @change="presetChange">
                <el-option v-for="(item, evidx) in defaultUnitList" :key="evidx" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    showtemp: {
      type: Array,
      default: function() {
        return []
      },
    },
    tempidx: {
      type: Number,
      default: 101,
    },
  },
  data() {
    return {
      tempdata: null,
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
      unitsList: [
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
    }
  },
  computed: {
    defaultList() {
      let list = this.presetList.filter(x => {
        return this.windowSet.preset.includes(x.value)
      })
      return list
    },
    defaultUnitList() {
      let list = this.unitsList.filter(x => {
        return this.windowSet.units.includes(x.value)
      })
      return list
    },
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.windowSet = this.tempdata.settings
    this.init()
  },
  methods: {
    init() {},
    changeset() {
      this.$emit('changeTemp')
    },
    presetChange() {},
    changeRadio() {},
  },
}
</script>
<style lang="scss" scoped>
.el-switch {
  ::v-deep .el-switch__core {
    width: 50px !important;
  }
}
</style>
