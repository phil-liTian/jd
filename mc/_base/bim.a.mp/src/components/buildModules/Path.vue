<template>
  <div class="pathTemp">
    <div class="temp-top">
      <h3>组件：路径(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '时间')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button size="small" type="info">事件一</el-button>
        <el-button size="small" class="left_19" type="info">选择事件</el-button>
        <div class="block_group">
          <label>按</label>
          <el-button size="small" type="info">选择分组<i class="el-icon-arrow-down"/></el-button>
          <span>查看</span>
        </div>
        <el-button size="small" class="addbutton  left_19" type="info">＋添加事件</el-button>
      </div>
      <div class="temp-item">
        <el-button size="small" type="info">路径设置</el-button>
        <label>将</label>
        <el-button size="small" type="info">选择事件<i class="el-icon-arrow-down"/></el-button>
        <span>作为</span>
        <el-button size="small" type="info">初始事件<i class="el-icon-arrow-down"/></el-button>
        <el-button size="small" class="addbutton  left_19" type="info">＋添加条件</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>路径事件</h3>
        <ul>
          <li>
            <label>事件数量：</label>
            <div class="set-item-r">
              不超过<el-input v-model="pathSet.step" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" style="width:130px;margin:0 10px;" />步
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
      pathSet: null,
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.pathSet = this.tempdata.settings
    this.init()
  },
  methods: {
    init() {
      let events = this.metadatas.beMetadata[0].events
      let ids = []
      ids.push(events[0].id) 
      this.pathSet.event.eventsCode = ids
    },
  },
}
</script>
<style lang="scss" scoped></style>
