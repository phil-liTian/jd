<template>
  <div class="home defaulttag">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>预设标签</h2>
    </div>
    <div class="page-main">
      <div class="page-left">
        <listLeftTree :key="actorCode" :labelInfo="labelInfo" @nodeClick="nodeClick" />
        <!-- <el-tree :data="treeList" node-key="id" :default-expanded-keys="defaultExpandedKeys" :props="defaultProps" @node-click="treesClick">
          <div slot-scope="{ node, data }">
            <span>
              {{ node.label }}
            </span>
            <el-popover v-model="data.visible" placement="bottom" width="120" trigger="click" :close-delay="0" @show="showpop(data)">
              <ul v-if="activeId == data.id" class="tag-set-btns">
                <li>编辑</li>
                <li>添加子节点</li>
                <li>删除</li>
              </ul>
              <i v-if="data.labels" slot="reference" class="tag-set iconfont iconsandian-down-copy" @click.stop="activeId = data.id"></i>
            </el-popover>
          </div>
        </el-tree> -->
      </div>
      <div class="page-right">
        <div class="conditions">
          <div class="condition">
            <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="keywords" @input="onInput"></el-input>
          </div>
          <div class="condition" v-if="$commonJs._point('BI_F0015')">
            <el-button class="outline" size="small" round @click="createMethod"><i class="plusicon">+</i>预设标签</el-button>
          </div>
        </div>
        <div class="page-table" style="width: 100%;">
          <el-table :data="showTableData" :max-height="maxHeight" stripe border size="mini" style="width: 100%;">
            <el-table-column prop="nameCN" label="预设标签/标签组" max-width="200" align="left">
              <template slot-scope="scope">
                <div class="tag" style="display: inline-block;" :style="{ backgrounnd: scope.row.color }" :title="scope.row.nameCN">{{ scope.row.nameCN }}</div>
                <el-popover v-if="scope.row.content" popper-class="wenhao-pop" placement="top-start" title="" width="300" trigger="click">
                  {{ scope.row.content }}
                  <i class="wenhao iconfont iconwenhao4" slot="reference" style="margin-top: 5px;margin-left: 5px;font-size: 14px;cursor: pointer;"></i>
                </el-popover>
              </template>
            </el-table-column>
            <el-table-column prop="updateMode" label="更新方式">
              <template slot-scope="scope">
                <div>{{ updateModes[scope.row.updateMode] || '手动' }}</div>
              </template>
            </el-table-column>
            <el-table-column prop="updater" label="更新人"></el-table-column>
            <el-table-column prop="updateTime" label="更新时间"></el-table-column>
            <el-table-column label="操作" fixed="right" width="120">
              <template slot-scope="scope">
                <el-button v-if="$commonJs._point('BI_F0016')" type="text" @click.native.prevent="edit(scope.row)" size="medium">编辑</el-button>
                <el-button v-if="$commonJs._point('BI_F0017')" type="text" @click.native.prevent="del(scope.row)" size="medium">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="[10, 20, 50, 100]"
          :current-page="paging.index + 1"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
        ></el-pagination>
      </div>
    </div>

    <!-- 标签模型 -->
    <el-dialog class=" thmemBottomMenu" title="标签模型" :visible.sync="createMethodVisible">
      <labelCreateMethod ref="labelcreatemethodRef" />
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="createMethodVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="redirectToBuild">下一步</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { deleteLabel, putTagCategory, postTagCategory, deleteTagCategory, getDefaultCategorySummaries } from '@/api/bi'
import { getDefaultCategoryBadge, getV3DefaultCategoryBadge } from '@/api/tagtree'
import listLeftTree from './components/defaultLeftTree.vue'
import labelCreateMethod from './components/labelCreateMethod.vue'

export default {
  name: 'tagDefault',
  data() {
    return {
      treeList: [],
      defaultExpandedKeys: [],
      defaultProps: {
        children: 'children',
        label: 'labelCategoryName',
      },
      keywords: '',
      activeId: '',
      tableData: [],
      showTableData: [],
      paging: {
        availCnt: 0,
        size: 10,
        index: 0,
      },
      maxHeight: 0,
      updateModes: {
        immediate: '立刻',
        regular_day: '定时_每日',
        regular_week: '定时_每周',
        regular_month: '定时_每月',
        regular_year: '定时_每年',
      },

      labelInfo: '',
      actorCode: 'user',

      // 创建方式
      createMethodVisible: false,
      isGroupLabel: false,
    }
  },
  components: { listLeftTree, labelCreateMethod },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  created() {
    this.getSummaries()
    this.$trackView({ system: 'BI', module: '标签管理', pageName: this.$route.meta.name, path: this.$route.path })
    this.$router.push({
      path: this.$route.path,
      query: { ...this.$route.query, actorCode: this.actorCode },
    })
  },
  methods: {
    createMethod(isGroupLabel) {
      this.createMethodVisible = true
      this.isGroupLabel = isGroupLabel
    },
    async pageData() {
      const param = {
        actor: this.$route.query.actorCode,
        categoryID: (this.labelInfo && this.labelInfo.labelCategoryID) || 0,
      }
      const result = await getV3DefaultCategoryBadge(param)
      this.paging.availCnt = result.data.length
      this.tableData = result.data
      this.filterPage()
      this.initHeight()
    },
    async getSummaries() {
      let result = await getDefaultCategoryBadge({ actor: 'user' })
      this.treeList = [result.data]
      this.treeList[0].children.forEach(x => {
        x.children.forEach(c => {
          this.$set(c, 'visible', false)
        })
      })
      this.defaultExpandedKeys = this.treeList[0].children.map(x => x.id)
    },

    onSizeChanged(size) {
      this.paging.size = size
      this.filterPage()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.filterPage()
    },
    filterPage() {
      let filterList = []
      if (this.keywords) {
        filterList = this.tableData.filter(x => x.nameCN.includes(this.keywords))
      } else {
        filterList = _.cloneDeep(this.tableData)
      }
      this.paging.availCnt = filterList.length
      this.showTableData = filterList.splice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
    },
    onInput: _.debounce(function() {
      this.paging.index = 0
      this.filterPage()
    }, 1000),
    showpop(item) {
      this.treeList[0].children.forEach(x => {
        x.children.forEach(c => {
          this.$set(c, 'visible', c.id == this.activeId)
        })
      })
    },
    nodeClick(item) {
      this.labelInfo = item
      this.pageData()
    },
    redirectToBuild() {
      const methodRadio = this.$refs['labelcreatemethodRef'].methodRadio
      this.$router.push({
        path: `${BI_config.analysisProxy}/tag/builddefault/default/${this.$route.params.projectID}/category/${this.labelInfo.labelCategoryID}`,
        query: { labelSource: methodRadio },
      })
    },
    edit(row) {
      this.$router.push({
        path: `${BI_config.analysisProxy}/tag/builddefault/default/${this.$route.params.projectID}/${row.id}`,
        query: { labelSource: row.labelSource },
      })
    },
    del(row) {
      if (!this.$commonJs._point('BI_F0017')) {
        this.$alert(`您的权限不足, 无法删除`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }

      this.$confirm(`即将删除预设标签 <b>${row.nameCN}</b>, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteLabel(row.id)
        this.$message.success('删除成功')
        this.pageData()
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 260
    },
  },
  mounted() {
    this.pageData()
    const _this = this
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>

<style lang="scss" scoped>
.home.defaulttag {
  width: calc(100% - 40px);
  height: 100%;
  position: relative;
  margin: 0 20px;
  .page-main {
    height: 100%;
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 15px 15px 15px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    display: flex;
    .page-left {
      flex-shrink: 0;
      width: 240px;
      max-height: 100%;
      border-right: 1px solid #e8ecf6;
      padding: 15px 0 15px 0;
      overflow: auto;
    }
    .page-right {
      padding: 15px;
      padding-right: 0;
      width: calc(100% - 240px);
      .conditions {
        display: flex;
        justify-content: space-between;
        margin-bottom: 15px;
        .el-input {
          width: 200px;
        }
      }
    }
  }
}
::v-deep .el-tree {
  .el-tree-node__content {
    position: relative;
    &:hover {
      .tag-set {
        display: inline-block;
      }
    }
  }
}
.tag-set {
  width: 20px;
  height: 20px;
  position: absolute;
  right: 0;
  cursor: pointer;
  display: none;
  font-size: 18px;
  &:hover {
    @include high_color1($highcolor-cheng);
  }
}
.tag-set-btns {
  li {
    line-height: 28px;
    cursor: pointer;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
