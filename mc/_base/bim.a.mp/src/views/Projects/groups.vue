<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>集团列表</h2>
    </div>
    <div class="page-main groups">
      <div class="page-search">
        <div v-if="$commJs._point('BIM_F0037')" class="page-btn">
          <el-button type="primary" class="addbtn" size="small" v-if="!$EnvIsMallcoo" @click="showAddDialog()">+新增集团</el-button>
        </div>
        <div class="search-r">
          <el-input v-model="params.keyword" size="small" clearable prefix-icon="el-icon-search" placeholder="请输入关键字" @input="onInput" />
        </div>
      </div>

      <el-table :data="groupList" border style="width: 100%" @sort-change="onSort">
        <el-table-column type="expand">
          <template slot-scope="props">
            <div class="mall_list">
              <label>MP项目:</label>
              <div>
                <span :key="i" v-for="(mall, i) in props.row.malls">
                  {{ mall.mallName + '(' + mall.mallID + ')' }}
                </span>
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="集团ID" sortable prop="groupID" />
        <el-table-column label="集团名称" prop="groupName" />
        <el-table-column label="MP集团" prop="mpgroups">
          <template slot-scope="scope">
            <span style="display: block;" :key="i" v-for="(mpgroup, i) in scope.row.mpgroups">
              {{ mpgroup.mpGroupName + '(' + mpgroup.mpGroupID + ')' }}
            </span>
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
    </div>
    <div v-if="dialogVisible">
      <el-dialog :close-on-click-modal="false" :title="dialogTitle" :visible.sync="dialogVisible" :before-close="closeDialog" width="35%">
        <el-form ref="projectGroup" :model="projectGroup" :rules="rules" label-width="120px" size="small">
          <el-form-item label="集团ID" v-if="projectGroup.groupID">
            <el-input v-model="projectGroup.groupID" size="small" disabled />
          </el-form-item>
          <el-form-item label="集团名称" prop="groupName">
            <el-input v-model="projectGroup.groupName" size="small" placeholder="请输入集团名称" autocomplete="off" />
          </el-form-item>
          <el-form-item label="绑定MP集团" prop="temp">
            <el-input v-model="projectGroup.temp" size="small" v-show="false" />
            <el-tag
              class="tagc"
              :key="item.mpGroupID"
              effect="dark"
              :type="item.type"
              size="small"
              v-for="item in selectedMPGroups"
              @close="removeMPGroup(item.mpGroupID)"
              :closable="canDeleteMpGroup(item)"
              :disable-transitions="false"
            >
              {{ item.label }}
            </el-tag>
            <el-select filterable @change="onSelectGroup" size="mini" clearable v-model="tempValue" placeholder="请输入MP集团关键字">
              <el-option v-for="item in mpgroupOptions" :key="item.id" :label="item.label" :value="item.id" />
            </el-select>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="closeDialog">取 消</el-button>
          <el-button size="small" type="primary" @click="submitForm('projectGroup')">保 存</el-button>
        </span>
      </el-dialog>
    </div>
    <el-dialog title="影响范围" :visible.sync="confirmVisible" width="45%" :before-close="confirmClose">
      <div style="line-height: 20px;" v-html="confirmMsg" />
      <br />
      <div style="color: red;">刷新之前请先告知数仓同步数据，同步完成后再操作，确定要刷新吗？</div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="confirmClose">取 消</el-button>
        <el-button type="primary" @click="confirmOk">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getprojectgrouplist, syncGroupData, addGroup, syncMpGroupMall, syncMpGroupMallcheck, updateGroup, deleteGroup, getMPGroupOptions } from '../../api/api'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
export default {
  name: 'ProjectGroups',
  components: {},
  data() {
    return {
      timer: null,
      loading: false,
      loadingText: '',
      params: {
        keyword: null,
      },
      tempValue: null,
      projectGroup: {
        groupID: null,
        groupName: '',
        type: '',
        mpGroups: [],
        temp: '',
      },
      rules: {
        groupName: [
          { required: true, message: '请输入集团名称', trigger: 'blur' },
          { min: 1, message: '请输入集团名称', trigger: 'blur' },
        ],
        temp: [{ required: true, message: '请绑定MP集团', trigger: 'change' }],
      },
      dialogVisible: false,
      confirmVisible: false,
      groupID: null,

      confirmMsg: '',
      dialogTitle: '新建',
      groupList: [],
      mpgroupOptions: [],
      selectedMPGroups: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      sorting: null,
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  mounted() {},
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getProjectGroups()
  },

  methods: {
    canDeleteMpGroup(mpgroup) {
      //if (!this.projectGroup.mpGroups.some(x => x.mpGroupID == mpgroup.mpGroupID && x.isSync)) return true
      //return false
      return false
    },

    canDeleteBIGroup(row) {
      if (!this.$commJs._point('BIM_F0039')) return false
      if (row.mpgroups.every(x => !x.isSync)) return true
      return false
    },

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getProjectGroups()
    },

    onSort(column) {
      if (column.order) {
        this.sorting = { name: column.prop, hint: column.order == 'ascending' ? 'asc' : 'desc' }
      } else {
        this.sorting = null
      }
      this.onSearch()
    },

    async getProjectGroups() {
      let param = {
        keyword: this.params.keyword && this.params.keyword.trim(),
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.sorting) {
        let { hint, name } = this.sorting || {}
        param.sortings = [
          {
            hint: hint,
            name: this.initialToUpperCase(name),
          },
        ]
      }
      this.loading = true
      let res = await getprojectgrouplist(param)
      let groupList = res.data.list
      groupList.forEach(bigroup => {
        let malls = bigroup.malls
        bigroup.mpgroups = []
        bigroup.malls = []
        malls.forEach(item => {
          if (!bigroup.mpgroups.some(x => x.mpGroupID == item.mpGroupID)) {
            bigroup.mpgroups.push({ mpGroupID: item.mpGroupID, mpGroupName: item.mpGroupName, isSync: item.isSync })
          }
          if (!bigroup.malls.some(x => x.mallID == item.mallID)) {
            bigroup.malls.push({ mallID: item.mallID, mallName: item.mallName, mpGroupID: item.mpGroupID })
          }
        })
      })
      this.groupList = groupList
      this.paging.total = res.data.paging.availCnt
      this.loading = false
    },

    initialToUpperCase(str) {
      if (!str) return null
      let r = str.split('')
      r[0] = r[0].toUpperCase()
      return r.join('')
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getProjectGroups()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getProjectGroups()
    },

    async loadMpGroupOptions() {
      let res = await getMPGroupOptions()
      this.mpgroupOptions = res.data
      this.mpgroupOptions.forEach(x => {
        x.label = `${x.name}(${x.id})`
      })
    },

    async showAddDialog() {
      this.dialogTitle = '新增'
      this.dialogVisible = true
      this.loadMpGroupOptions()
    },

    async showEditDialog(row) {
      this.dialogTitle = '编辑'
      this.projectGroup.type = row.type
      this.projectGroup.groupID = row.groupID
      this.projectGroup.groupName = row.groupName
      this.projectGroup.mpGroups = [...row.mpgroups]
      if (row.mpgroups.length > 0) {
        this.projectGroup.temp = row.mpgroups[0].mpGroupID
        this.selectedMPGroups = row.mpgroups.map(g => {
          return { mpGroupID: g.mpGroupID, mpGroupName: g.mpGroupName, label: `${g.mpGroupName}(${g.mpGroupID})`, type: g.isSync ? 'success' : 'warning' }
        })
      }
      this.dialogVisible = true
      await this.loadMpGroupOptions()
    },

    async refresh(groupID) {
      let res = await syncMpGroupMallcheck(groupID)
      if (res.data) {
        this.confirmVisible = true
        this.confirmMsg = res.data
        this.groupID = groupID
      } else {
        this.$message.success('集团无更新！')
      }
    },

    async confirmOk() {
      await syncMpGroupMall(this.groupID)
      this.$message.success('刷新成功！')
      this.confirmClose()
      this.getProjectGroups()
    },
    confirmClose() {
      this.confirmVisible = false
      this.confirmMsg = ''
      this.groupID = null
    },
    async submitForm(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          try {
            let group = {
              groupName: self.projectGroup.groupName,
              type: self.projectGroup.type || 'Normal',
              mpGroups: self.selectedMPGroups.map(x => x.mpGroupID),
            }
            this.loading = true
            if (self.projectGroup.groupID) {
              group.groupID = self.projectGroup.groupID
              await updateGroup(group)
              self.$message.success('修改成功！')
            } else {
              await addGroup(group)
              self.$message.success('新增成功！')
            }
            this.loading = false
            self.onSearch()
            self.closeDialog()
          } catch (error) {
            this.loading = false
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    async deleteGroup(row) {
      this.$confirm(`确定要删除该集团吗？`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
      })
        .then(async () => {
          await deleteGroup(row.groupID)
          this.onSearch()
        })
        .catch(() => {})
    },

    closeDialog() {
      this.dialogVisible = false
      this.projectGroup.type = null
      this.projectGroup.mpGroups = []
      this.projectGroup.groupID = null
      this.projectGroup.groupName = null
      this.projectGroup.temp = null
      this.selectedMPGroups = []
    },

    onSelectGroup(value) {
      let matched = this.mpgroupOptions.find(x => x.id == value)
      let index = this.mpgroupOptions.findIndex(x => x.id == value)
      this.selectedMPGroups.push({ type: 'warning', label: matched.label, mpGroupID: matched.id, mpGroupName: matched.name })
      this.mpgroupOptions.splice(index, 1)
      this.projectGroup.temp = value
      this.tempValue = null
    },

    removeMPGroup(mpGroupID) {
      let index = this.selectedMPGroups.findIndex(x => x.mpGroupID == mpGroupID)
      this.mpgroupOptions.unshift(this.selectedMPGroups[index])
      this.selectedMPGroups.splice(index, 1)
      if (this.selectedMPGroups.length == 0) {
        this.projectGroup.temp = ''
      }
    },
    async syncGroupData(mpgroupId, groupId) {
      this.$confirm('数据同步开启后不可以撤销，且绑定的MP集团不可以解除绑定，是否继续？', '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
      })
        .then(async () => {
          await syncGroupData(mpgroupId)
          this.$message.success('数据同步已开启！')
          let index = this.groupList.findIndex(x => x.groupID == groupId)
          let group = this.groupList[index]
          let mpgroup = group.mpgroups.find(x => x.mpGroupID == mpgroupId)
          mpgroup.isSync = true
          this.$set(groupList, index, group)
        })
        .catch(() => {})
    },
  },
}
</script>
<style lang="scss">
.el-form-item__content {
  .tagc {
    margin-right: 10px;
    border-radius: 5px;
    font-size: 14px;
    cursor: pointer;
  }
}
</style>

<style lang="scss" scoped>
.groups {
  .syncstate {
    line-height: 18px;
    width: 46px;
    padding: 0;
  }
  .mall_list {
    display: flex;
    label {
      width: 62px;
      display: inline-block;
      flex-shrink: 0;
      line-height: 28px;
      height: 28px;
    }
    div {
      span {
        display: inline-block;
        border: solid 1px #e7e1cd;
        background-color: #ecf5ff;
        border-radius: 6px;
        text-align: center;
        margin-right: 10px;
        margin-bottom: 5px;
        padding: 3px 5px;
      }
    }
  }
  .operation {
    display: flex;
    justify-content: space-evenly;
  }
  .unSyncSpan {
    color: #ffffff;
    line-height: 20px;
    background-color: #f6c57b;
    border-radius: 3px;
    display: block;
    text-align: center;
    width: 54px;
    font-size: 13px;
    cursor: pointer;
  }
  .syncSpan {
    color: #ffffff;
    line-height: 20px;
    background-color: #53be1e;
    border-radius: 3px;
    display: block;
    text-align: center;
    width: 54px;
    font-size: 13px;
  }
}
</style>
