<template>
  <div class="scatterTemp">
    <div class="temp-top">
      <h3>组件：分布(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '时间')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="scatterSet.scatterName ? scatterSet.scatterName : '标题名称'" />
        <el-button size="small" class="left_19">选择事件<i class="el-icon-arrow-down"/></el-button>
        <el-button size="small" type="info">选择指标<i class="el-icon-arrow-down"/></el-button>
        <span class="addbtn el-icon-setting" />
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>分布设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="scatterSet.scatterName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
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
      scatterSet:null,
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.scatterSet = this.tempdata.settings
    this.init()
  },
  methods: {
    init() {
      
    },
  },
}
</script>
<style lang="scss" scoped></style>
