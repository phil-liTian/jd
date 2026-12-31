<template>
  <div v-if="project" class="bindMall">
    <div class="row_item">
      <span>BI项目ID：</span>
      <div>{{ project.projectID }}({{ projectTypes[project.projectType] }})</div>
    </div>
    <div class="row_item add_btn" v-if="canAddMall">
      <el-button type="primary" class="addbtn" @click="add" size="small">+新增项目</el-button>
    </div>
    <el-table :data="showTableData" style="width: 100%">
      <el-table-column prop="mallID" label="项目ID"> </el-table-column>
      <el-table-column prop="mallName" label="项目名称"> </el-table-column>
      <el-table-column label="集团ID" prop="groupID"> </el-table-column>
      <el-table-column label="集团名称" prop="groupName"> </el-table-column>
      <el-table-column prop="isEnableImportSourceMode" label="CRM同步是否跟随系统">
        <template slot-scope="scope">
          {{ scope.row.isEnableImportSourceMode ? '否' : '是' }}
        </template>
      </el-table-column>
      <el-table-column prop="importSourceMode" label="CRM同步方式"> </el-table-column>
      <el-table-column prop="updater" label="更新人"> </el-table-column>
      <el-table-column prop="updateTime" label="更新时间"> </el-table-column>
      <el-table-column align="center" v-if="$commJs._point('BIM_F0003')" fixed="right" label="操作" width="80">
        <template slot-scope="scope">
          <div class="operation">
            <el-button type="text"> <i class="el-icon-edit" @click="edit(scope.row.mallID)"></i></el-button>
            <el-button type="text" v-if="!$EnvIsMallcoo"> <i class="el-icon-delete" @click="remove(scope.row.mallID)"></i></el-button>
          </div>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      :current-page="paging.index"
      :page-sizes="paging.sizes"
      :page-size="paging.size"
      layout="total, sizes, prev, pager, next, jumper"
      :total="paging.total"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
    <el-dialog
      :close-on-click-modal="false"
      title="CRM数据同步"
      :destroy-on-close="true"
      :visible.sync="dialogVisible"
      :before-close="handleClose"
      width="35%"
      class="el-dialog-mini"
    >
      <el-form :model="mallModel" label-width="150px">
        <el-form-item v-if="!mallModel.isAdd" label="项目ID" prop="mallID">
          <template slot-scope="scope">
            <span>{{ mallModel.mallID }}</span>
          </template>
        </el-form-item>
        <el-form-item v-if="!mallModel.isAdd" label="项目名称" prop="name">
          <span>{{ mallModel.name }}</span>
        </el-form-item>
        <el-form-item v-if="mallModel.isAdd" label="项目" prop="mallID">
          <template slot-scope="scope">
            <el-select filterable @change="onSelectMall" size="mini" style="width: 180px;" v-model="mallModel.mallID" placeholder="请输入项目或ID">
              <el-option v-for="item in mallOptions" :key="item.mallID" :label="item.namex" :value="item.mallID">{{ item.namex }} </el-option>
            </el-select>
          </template>
        </el-form-item>
        <el-form-item v-if="mallModel.mallID" label="跟随系统" prop="isFollowSystem">
          <el-switch v-model="mallModel.isFollowSystem"> </el-switch>
          <el-popover width="620" popper-class="wenhao-pop" placement="bottom-start" title="" trigger="hover">
            <p>“跟随系统” 打开，即表示当前BI项目下该项目的CRM数据同步方式跟随数据治理平台的配置；</p>
            <p>“跟随系统” 关闭，即表示当前BI项目下该项目的CRM数据同步方式以该页面配置为准。</p>
            <i slot="reference" :style="{ marginLeft: '5px', cursor: 'pointer' }" class="wenhao iconfont iconwenhao" />
          </el-popover>
        </el-form-item>
        <el-form-item label="同步方式" v-if="mallModel.mallID && !mallModel.isFollowSystem" prop="importSourceMode">
          <el-radio-group v-model="mallModel.importSourceMode">
            <el-radio label="MP">MP</el-radio>
            <el-radio label="DP">DP</el-radio>
            <el-radio label="DP3">DP3</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button type="primary" size="small" @click="submit()">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { getBindedMalls, bindMall, unBindMall, updateImportSourceMode, getProjectBindingMallOptions } from '../../../api/api'
export default {
  name: 'BindMall',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    let vm = this
    return {
      mallOptions: [],
      malls: [],
      loading: true,
      tempValue: null,
      get canAddMall() {
        if (!vm.$commJs._point('BIM_F0003')) return false
        if (vm.loading) return false
        if (vm.$EnvIsMallcoo) return false
        if (vm.project.projectType == 'Single') return vm.malls.length == 0
        return true
      },
      projectTypes: {
        Single: '单项目',
        Group: '项目组',
      },
      showTableData: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      dialogVisible: false,
      mallModel: {
        isAdd: true,
        mallID: null,
        isFollowSystem: true,
      },
    }
  },
  async created() {
    await this.getBindedMalls()
    this.loading = false
  },
  methods: {
    async getBindedMalls() {
      let res = await getBindedMalls(this.project.projectID)
      this.malls = res.data
      this.paging.size = this.paging.sizes[0]
      this.paging.total = this.malls.length
      this.handleCurrentChange(1)
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.showTableData = this.malls.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.showTableData = this.malls.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },

    handleClose() {
      this.dialogVisible = false
    },

    async add() {
      this.mallModel = { isAdd: true, mallID: null, isFollowSystem: true }
      this.dialogVisible = true
      await this.getMallOptions()
    },

    edit(id) {
      this.dialogVisible = true
      let mall = this.malls.find(x => x.mallID == id)
      this.mallModel = {
        isAdd: false,
        mallID: mall.mallID,
        name: mall.mallName,
        isFollowSystem: !mall.isEnableImportSourceMode,
        importSourceMode: mall.importSourceMode,
      }
    },

    async remove(id) {
      let self = this
      self
        .$confirm('确定要删除此项目吗?', '确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
        .then(async () => {
          let param = { projectID: this.project.projectID, mallID: id }
          await unBindMall(param)
          self.getBindedMalls()
          self.$message({
            type: 'success',
            message: '删除成功!',
          })
        })
        .catch(() => {})
    },

    async getMallOptions() {
      if (this.project.groupIDs && this.project.groupIDs.length > 0) {
        let res = await getProjectBindingMallOptions(this.project.projectID)
        this.mallOptions = res.data
        this.mallOptions.forEach(x => {
          x.namex = `${x.mallName}(${x.mallID})`
        })
      }
    },

    onSelectMall(id) {
      let mall = this.mallOptions.find(x => x.mallID == id)
      this.mallModel = { isAdd: true, mallID: id, name: mall.mallName, isFollowSystem: true, importSourceMode: mall.importSourceMode }
      this.$forceUpdate()
    },

    async submit() {
      let self = this
      let param = {
        projectId: self.project.projectID,
        importSourceMode: self.mallModel.importSourceMode,
        isEnableImportSourceMode: !self.mallModel.isFollowSystem,
      }
      if (!self.mallModel.mallID) {
        self.$message.error('请选择项目！')
        return
      }
      param.mallID = self.mallModel.mallID
      if (self.mallModel.isAdd) {
        await bindMall(param)
      } else {
        await updateImportSourceMode(param)
      }
      await this.getBindedMalls()
      self.dialogVisible = false
      self.$message.success('保存成功！')
    },
  },
}
</script>
<style lang="scss">
.mallList {
  .tagc {
    margin-right: 10px;
    border-radius: 5px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    cursor: pointer;
    height: 26px;
    line-height: 26px;
  }
  .el-select {
    .el-input {
      .el-input__inner {
        height: 26px;
        line-height: 26px;
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.bindMall {
  display: flex;
  flex-direction: column;
  .row_item {
    display: flex;
    > span {
      display: inline-block;
      line-height: 40px;
      width: 85px;
      text-align: right;
    }
    > div {
      max-width: 800px;
      display: flex;
      flex-wrap: wrap;
      align-items: center;
    }
    .mallList {
      .el-tag {
        margin-right: 5px;
        margin-top: 8px;
      }
      .el-select {
        margin-top: 8px;
      }
    }
  }
  .add_btn {
    margin-top: 20px;
    margin-bottom: 20px;
  }
}
</style>
