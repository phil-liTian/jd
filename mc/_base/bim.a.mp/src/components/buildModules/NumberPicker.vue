<template>
  <div class="groupTemp">
    <div class="temp-top">
      <h3>组件：计数器(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '计数器')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="numberSet.countName ? numberSet.countName : '标题名称'" />
        <el-button size="small" class="left_19" type="info">数值</el-button>
        <template v-if="numberSet.countType == '2'">
          <span>~</span>
          <el-button size="small" type="info">数值</el-button>
        </template>
        <!-- <el-button class="addbutton" size="small" type="info">+添加分组</el-button> -->
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>计数器设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="numberSet.countName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li>
            <label>数值类型：</label>
            <div class="set-item-r">
              <el-radio v-model="numberSet.countType" label="1" @change="changeRadio">数值</el-radio>
              <el-radio v-model="numberSet.countType" label="2" @change="changeRadio">数组区间</el-radio>
            </div>
          </li>
          <li>
            <label>默认值：</label>
            <div class="set-item-r dis_flex">
              <el-input v-model="numberSet.countDefaultValue[0]" size="small"></el-input>
              <span v-if="numberSet.countType == 2"> ~ </span>
              <el-input v-if="numberSet.countType == 2" v-model="numberSet.countDefaultValue[1]" size="small"></el-input>
            </div>
          </li>
          <li v-if="numberSet.countType == 1">
            <label>阀值设置：</label>
            <div class="set-item-r dis_flex">
              <el-input v-model="numberSet.threshold[0]" size="small"></el-input>
              <span> ≤ 数值 ≤ </span>
              <el-input v-model="numberSet.threshold[1]" size="small"></el-input>
            </div>
          </li>
          <!-- <li>
            <label>数值数量：</label>
            <div class="set-item-r">
              <el-radio v-model="numberSet.moreCount" label="1">单个</el-radio>
              <el-radio v-model="numberSet.moreCount" label="2">多个</el-radio>
            </div>
          </li> -->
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
      numberSet: null,
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.numberSet = this.tempdata.settings
    if (!this.numberSet.threshold) {
      this.$set(this.numberSet, 'threshold', [])
    }
    if (!this.numberSet.countDefaultValue) {
      this.$set(this.numberSet, 'countDefaultValue', [])
    }

    this.init()
  },
  methods: {
    init() {},
    changeRadio() {
      this.$set(this.numberSet, 'countDefaultValue', [])
    },
  },
}
</script>
<style lang="scss" scoped>
.temp-set {
  .set-item-r {
    > span {
      display: inline-block;
      white-space: nowrap;
      margin: 0 5px;
    }
  }
}
</style>
