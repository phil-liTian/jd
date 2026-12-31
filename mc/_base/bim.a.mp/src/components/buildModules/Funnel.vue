<template>
  <div class="funnelTemp">
    <div class="temp-top">
      <h3>组件：漏斗(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '时间')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button size="small" type="info">步骤一</el-button>
        <el-button size="small" class="left_19" type="info">选择事件</el-button>
        按<el-button size="small" class="left_19" type="info">事件属性</el-button>计算
        <el-button size="small" class="addbutton left_19" type="info">＋添加条件</el-button>
        <el-button size="small" class="addbutton  left_19" type="info">＋添加步骤</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>漏斗设置</h3>
        <ul>
          <li>
            <label>步骤设置：</label>
            <div class="set-item-r">
              不超过<el-input v-model="funnelSet.step" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" style="width:130px;margin:0 10px;" />步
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
    metadatas: {
      type: Object,
      default: function() {
        return {}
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
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.funnelSet = this.tempdata.settings
    this.init()
  },
  methods: {
    init() {
      let events = this.metadatas.beMetadata[0].events
      let ids = []
      ids.push(events[0].id)
      ids.push(events[1].id)
      this.funnelSet.event.eventsCode = ids
    },
  },
}
</script>
<style lang="scss" scoped></style>
