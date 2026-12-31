<template>
  <ul class="prop-r dis_flex">
    <el-tooltip class="item" effect="dark" content="千分位" placement="top-start">
      <li @click="propclick(idx, 'thousands')" :class="{ active: format && format.thousands }">
        <span>,</span>
      </li>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="增加小数位数" placement="top-start">
      <li @click="decpointlick(idx, 'add')">
        <a href="javascript:;">
          <span><i class="iconfont iconjiantouarrow506"></i>.0 .00</span>
        </a>
      </li>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="减少小数位数" placement="top-start">
      <li @click="decpointlick(idx, 'sub')">
        <a href="javascript:;">
          <span>.00 <i class="iconfont iconjiantouarrow484"></i>.0</span>
        </a>
      </li>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="百分比" placement="top-start">
      <li @click="propclick(idx, 'percent')" :class="{ active: format && format.percent }">
        <span>%</span>
      </li>
    </el-tooltip>
  </ul>
</template>

<script>
import _ from 'lodash'
export default {
  props: ['propformat'],
  components: {},
  data() {
    return {
      idx: 0,
      format: {},
      copyColumns: [],
    }
  },
  created() {
    this.format = this.propformat
  },
  methods: {
    propclick(idx, type) {
      this.$set(this.format, type, !this.format[type])
      this.setChange()
    },
    decpointlick(idx, type) {
      // format.digit 位数null 时根据值的最大小数位数来加减 位数有值时根据当前位数加减
      let format = this.format
      if (!format.digit && format.digit !== 0) {
        // const max_pointlen = this.getres_pointlen(this.propsets.props[idx].alias)
        // format.digit = max_pointlen
        format.digit = 0
      }
      if (type === 'add') {
        format.digit++
      } else {
        format.digit = format.digit > 0 ? format.digit - 1 : 0
      }
      this.setChange()
    },
    setChange() {
      // const setting = this.emitSetting()
      this.$emit('set-change')
    },
  },
}
</script>

<style lang="scss" scoped>
ul {
  li {
    flex: 1;
    // flex-shrink: 0;
    // width: 26px;
    height: 32px;
    box-sizing: border-box;
    border: 1px solid #e8ecf6;
    border-left: 0;
    cursor: pointer;
    color: #909399;
    display: flex;
    align-items: center;
    justify-content: center;
    &:first-of-type {
      border-left: 1px solid #e8ecf6;
      span {
        font-weight: bold;
        font-size: 18px;
        height: 20px;
      }
    }
    &.active {
      @include high_border1($highcolor-cheng);
      @include high_color1($highcolor-cheng);
    }
    a {
      flex-shrink: 0;
      display: block;
      width: calc(100% + 1px);
      height: 32px;
      color: #909399;
      border-top: 1px solid #e8ecf6;
      border-bottom: 1px solid #e8ecf6;
      display: flex;
      align-items: center;
      justify-content: center;
      &:active {
        @include high_border1($highcolor-cheng);
        @include high_color1($highcolor-cheng);
      }
      i {
        font-size: 10px;
      }
    }
    span {
      display: block;
      width: 100%;
      text-align: center;
      font-size: 12px;
      line-height: 10px;
      word-wrap: break-word;
      transform: scale(0.95);
    }
  }
}
</style>
