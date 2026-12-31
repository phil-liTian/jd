<template>
  <div class="groupTemp">
    <div class="temp-top">
      <h3>组件：时间(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '时间')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="timeSet.timedateName ? timeSet.timedateName : '标题名称'" />
        <el-button size="small" class="left_19" type="info">日期选择器</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>时间设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="timeSet.timedateName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li>
            <label>选择样式：</label>
            <div class="set-item-r">
              <el-radio v-model="timeSet.timeStyle" label="range">日期范围</el-radio>
              <el-radio v-model="timeSet.timeStyle" label="single">日期</el-radio>
            </div>
          </li>
          <li v-if="timeSet.timeStyle === 'range'">
            <label>默认时间：</label>
            <div class="set-item-r">最近<el-input v-model="timeSet.defaultDate" size="small" style="width:140px;margin:0 10px;" />天</div>
          </li>
          <li v-if="timeSet.timeStyle === 'range'">
            <label>时间限制：</label>
            <div class="set-item-r">距今不超过<el-input v-model="timeSet.dateLimit" size="small" style="width:95px;margin:0 10px;" />天</div>
          </li>
          <li v-if="timeSet.timeStyle === 'range'">
            <label>时间跨度：</label>
            <div class="set-item-r">
              <el-select :key="key" v-model="timeSet.interval" size="small" placeholder="请选择" @change="key++">
                <el-option v-for="item in intervalOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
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
      key: 1,
      tempdata: null,
      intervalOptions: [
        {
          value: '-1',
          label: '不限',
        },
        {
          value: '31d',
          label: '不超过31天',
        },
        {
          value: '12m',
          label: '不超过12个月',
        },
      ],
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.timeSet = this.tempdata.settings
    this.$set(this.timeSet, 'timeStyle', this.timeSet.timeStyle || 'range')
    this.$set(this.timeSet, 'dateLimit', this.timeSet.dateLimit || '')
    this.init()
  },
  methods: {
    init() {},
  },
}
</script>
<style lang="scss" scoped></style>
