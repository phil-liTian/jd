<template>
  <div v-if="project && groups" class="bindGroup">
    <div>
      <span>项目ID:{{ project.projectID }}</span>
      <span>（{{ project.projectTypeDesc }}）</span>
      <el-button v-if="groups.length == 0" class="addbtn" type="text" size="small" @click="addGroupMall()">关联集团项目</el-button>
      <span class="tip">仅用于IMS集团项目营销，不做数据同步</span>
    </div>
    <el-divider />
    <el-table key="groups" :data="groups" style="width: 100%">
      <el-table-column label="集团项目">
        <template slot-scope="scope">
          <span v-if="scope.row.status != 'add'">{{ scope.row.groupMall }}</span>
          <el-select v-else v-model="scope.row.groupMall" size="small" filterable placeholder="请选择">
            <el-option v-for="mall in malls" :key="mall.id" :label="mall.name" :value="mall.id" />
          </el-select>
        </template>
      </el-table-column>
      <el-table-column prop="createDate" label="绑定时间" />
      <el-table-column align="center" fixed="right" label="操作">
        <template slot-scope="scope">
          <el-button v-if="scope.row.status != 'add'" type="text" @click="unBindGroupMall()">删除</el-button>
          <div v-else>
            <el-button type="text" @click="postBindGroupMall()">保存</el-button>
            <el-button type="text" @click="cancelBindGroupMall()">取消</el-button>
          </div>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>
<script>
import { unBindGroupMall, getMpGroups, bindGroup } from '@/api/api'
export default {
  name: 'BindGroup',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    return {
      groups: null,
      malls: [],
    }
  },
  created() {
    this.getMpGroups()
  },
  methods: {
    async getMpGroups() {
      let res = await getMpGroups()
      res.data.forEach(x => (x.name = `${x.name}(${x.id})`))
      this.malls = res.data
      if (this.project.groupMallID) {
        var mall = this.malls.find(x => x.id == this.project.groupMallID)
        if (mall) {
          this.groups = [{ createDate: this.project.groupMallBindingDate, groupMall: mall.name }]
        }
      } else {
        this.groups = []
      }
    },

    addGroupMall() {
      this.groups = [{ status: 'add', groupMall: '' }]
    },

    cancelBindGroupMall() {
      this.groups.shift()
    },

    async unBindGroupMall() {
      let self = this
      self
        .$confirm('确定要删除此集团项目吗?', '确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
        .then(async () => {
          await unBindGroupMall(this.project.projectID)
          this.groups.pop()
          this.$emit('reload')
          self.$message({
            type: 'success',
            message: '删除成功!',
          })
        })
        .catch(() => {})
    },

    async postBindGroupMall() {
      let self = this
      if (!self.groups[0].groupMall) {
        self.$message('请选择集团项目')
        return
      }
      let param = {
        projectID: self.project.projectID,
        mallID: self.groups[0].groupMall,
      }
      await bindGroup(param)
      await this.getMpGroups()
      this.$emit('reload', 'bindGroup')
    },
  },
}
</script>

<style lang="scss" scoped>
.bindGroup {
  .tip {
    color: #999;
    margin-left: 10px;
  }
  .el-divider {
    margin-top: 10px;
    margin-bottom: 0;
  }
}
</style>
