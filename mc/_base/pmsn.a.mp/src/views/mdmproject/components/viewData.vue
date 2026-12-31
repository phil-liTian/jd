<template>
  <div>
    <el-radio
      v-if="viewData.canVisitAll"
      v-model="viewData.visitAll"
      :label="true"
      style="display:block;margin-bottom: 20px;"
      @change="selectedAll(viewData.visitAll)"
      >{{ desc }}</el-radio
    >
    <div v-if="projectID != -1">
      <el-radio v-model="viewData.visitAll" :label="false">{{ desc2 }}</el-radio>
      <span v-if="!showPop">
        共{{ count }}个
        <i class="el-icon-caret-bottom icon" @click="showPop = true" />
      </span>
      <el-popover v-if="showPop" placement="right" width="330" trigger="hover" popper-class="popover_400">
        <el-checkbox
          v-if="viewData.tree && viewData.tree.length > 0"
          v-model="viewData.checkedall"
          :indeterminate="viewData.isIndeterminate"
          @change="selectedAll(viewData.checkedall)"
          >全选</el-checkbox
        >
        <el-tree
          :key="key"
          class="dashboardtree"
          :data="viewData.tree"
          :default-checked-keys="viewData.ids"
          show-checkbox
          node-key="id"
          :props="defaultProps"
          @check="(a, b) => handleNodeClick(a, b)"
        />
        <span slot="reference">
          共{{ count }}个
          <i class="el-icon-caret-bottom icon" />
        </span>
      </el-popover>
    </div>
  </div>
</template>
<script>
export default {
  props: {
    viewData: {
      type: Object,
      default: function() {
        return {}
      },
    },

    projectID: {
      type: Number,
      default: function() {
        return 0
      },
    },
    category: {
      type: String,
      default: function() {
        return 'dashboard'
      },
    },
  },
  data() {
    return {
      showPop: false,
      key: 0,
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      count: 0,
      desc: '',
      desc2: '',
    }
  },
  created() {
    this.desc = this.category == 'dashboard' ? '全部页面（包括后续新增页面）' : '全部事件（包括后续新增事件）'
    this.desc2 = this.category == 'dashboard' ? '部分页面' : '部分事件'
    let ids = this.getAllIds()
    if (this.viewData.visitAll) {
      this.viewData.ids = ids
    } else {
      let temp = []
      if (this.viewData.dashboards) temp.push(...this.viewData.dashboards)
      if (this.viewData.folders) temp.push(...this.viewData.folders)
      let list = ids.filter((x) => temp.some((y) => x == y))
      this.viewData.checkedall = list.length == ids.length
      this.viewData.ids = list
    }
    this.viewData.isIndeterminate = this.viewData.ids.length > 0 && !this.viewData.checkedall
    this.count = this.viewData.ids.length
  },
  methods: {
    selectedAll(checkedall) {
      this.viewData.checkedall = checkedall
      this.viewData.ids = checkedall ? this.getAllIds() : []
      this.viewData.isIndeterminate = this.viewData.ids.length > 0 && !checkedall
      this.count = this.viewData.ids.length
      this.key++
    },

    handleNodeClick(a, b) {
      let ids = this.getAllIds()
      this.viewData.ids = b.checkedKeys.filter((x) => ids.includes(x))
      this.viewData.checkedall = this.viewData.ids.length == ids.length
      this.viewData.isIndeterminate = this.viewData.ids.length > 0 && !this.viewData.checkedall
      this.count = this.viewData.ids.length
    },

    getAllIds() {
      let ids = []
      let tree = this.viewData.tree || []
      tree.forEach((t) => {
        if (t.isFolder) {
          if (t.children.length == 0) {
            ids.push(t.id)
          } else {
            ids.push(...t.children.map((y) => y.id))
          }
        } else {
          ids.push(t.id)
        }
      })
      return ids
    },
  },
}
</script>
<style scoped lang="scss">
.icon {
  cursor: pointer;
}
</style>
