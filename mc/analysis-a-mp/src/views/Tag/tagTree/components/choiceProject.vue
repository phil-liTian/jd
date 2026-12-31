<template>
  <div class="choice-project">
    <div class="select-btn">
      <el-select v-model="groupProjectIDs" multiple collapse-tags size="small" placeholder="请选择项目">
        <el-option v-for="item in groupLabelProjects" :key="item.id" :label="item.name" :value="item.id"> </el-option>
      </el-select>
      <span class="popover-ben" @click="popVisible = true"></span>
    </div>
    <el-dialog class="thmemBottomMenu" title="选择项目" :visible.sync="popVisible" width="700px" @opened="opened">
      <div class="dialog-body">
        <el-input v-model="searchWords" size="small" placeholder="请输入关键字" @input="filtKeyup"></el-input>
        <el-table
          ref="tableref"
          v-if="showTableData"
          :data="showTableData"
          max-height="300"
          size="mini"
          border
          :row-key="getRowKeys"
          @select="rowSelect"
          @select-all="rowSelectAll"
        >
          <el-table-column type="selection" width="55" :reserve-selection="true"> </el-table-column>
          <el-table-column property="id" label="BI 项目ID" width="110"></el-table-column>
          <el-table-column property="name" label="BI 项目名称"></el-table-column>
          <!-- <el-table-column property="address" label="绑定Mall ID"></el-table-column> -->
        </el-table>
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
      <div class="dialog-footer">
        <el-button size="small" @click="cancel">取消</el-button>
        <el-button type="primary" size="small" @click="save">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { deleteLabel, putTagCategory, deleteTagCategory, getDefaultCategorySummaries } from '@/api/bi'
import { getDefaultCategoryBadge, postLabelCategory, getLabelCategoryRectifyOrder } from '@/api/tagtree'

export default {
  name: 'choiceProject',
  props: ['propInfo'],
  data() {
    return {
      isinit: true,
      popVisible: false,
      groupProjectIDs: [],
      searchWords: '',
      copyLabelProjects: [],
      showTableData: '',
      paging: {
        availCnt: 0,
        size: 10,
        index: 0,
      },
      getRowKeys: row => {
        return row.id //唯一性
      },
    }
  },
  async created() {
    this.groupProjectIDs = (this.propInfo && this.propInfo.groupProjectIDs) || []
    this.copyLabelProjects = _.cloneDeep(this.groupLabelProjects).map(x => {
      x.selection = this.groupProjectIDs.includes(x.id) ? true : false
      return x
    })
    this.paging.availCnt = this.groupLabelProjects.length
    this.filterTableData()
  },
  computed: {
    ...mapState({
      groupLabelProjects: state => state.groupLabelProjects,
    }),
  },
  methods: {
    filtKeyup() {
      this.filterTableData()
    },
    filterTableData() {
      let filterList = []
      if (this.searchWords) {
        filterList = this.copyLabelProjects.filter((x, i) => {
          return String(x.id).includes(this.searchWords) || x.name.includes(this.searchWords)
        })
      } else {
        filterList = this.copyLabelProjects
      }
      this.showTableData = filterList.filter((x, i) => {
        return i >= this.paging.index * this.paging.size && i < (this.paging.index + 1) * this.paging.size
      })
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.filterTableData()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.filterTableData()
    },

    rowSelect(selection, row) {
      row.selection = !row.selection
    },
    rowSelectAll(selection) {
      this.copyLabelProjects.forEach(x => {
        x.selection = selection.length ? true : false
      })
    },

    opened() {
      if (!this.isinit) return
      this.groupProjectIDs.forEach(x => {
        const findrow = this.copyLabelProjects.find(c => c.id == x)
        this.$refs.tableref.toggleRowSelection(findrow)
      })
      this.isinit = false
    },
    cancel() {
      this.popVisible = false
    },
    save() {
      const selectIds = this.copyLabelProjects.filter(x => x.selection).map(x => x.id)
      this.groupProjectIDs = selectIds
      this.popVisible = false
      this.$emit('changeProjects', selectIds)
    },
  },
  mounted() {},
  beforeDestroy() {},
}
</script>

<style lang="scss" scoped>
.choice-project {
  .select-btn {
    position: relative;
    width: 170px;
  }
  .popover-ben {
    display: inline-block;
    width: 100%;
    height: 100%;
    position: absolute;
    left: 0;
    top: 0;
    cursor: pointer;
  }
  ::v-deep .el-dialog {
    .el-dialog__header {
    }
    .el-dialog__body {
      padding-top: 10px;
      .dialog-body {
        > .el-input {
          width: 200px;
          margin-bottom: 10px;
        }
      }
      .el-pagination {
        margin-top: 10px;
      }
      .dialog-footer {
        margin-top: 15px;
      }
    }
  }
}
.el-select {
  pointer-events: none;
}
</style>
<style lang="scss">
.choice-project {
  .el-table {
    .cell {
      line-height: 36px;
    }
  }
}
</style>
