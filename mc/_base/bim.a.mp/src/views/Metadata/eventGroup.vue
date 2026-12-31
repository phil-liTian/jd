<template>
  <div class="manageitem">
    <div v-if="$commJs._point('BIM_F0021') && $EnvIsMallcoo" class="manageitem-search">
      <el-button type="primary" size="small" @click="onAddGroup">+新增事件分类</el-button>
    </div>
    <div class="page-table">
      <el-table :data="paging.tableData" border style="width: 100%" size="small" max-height="650">
        <el-table-column fixed prop="id" label="事件分类ID" />
        <el-table-column prop="nameCN" label="事件分类(中文)" />
        <el-table-column prop="nameEN" label="事件分类(英文)" />
        <el-table-column v-if="$commJs._point('BIM_F0022') && $EnvIsMallcoo" align="center" fixed="right" label="操作" width="150">
          <template slot-scope="scope">
            <el-button type="text" @click="edit(scope.row)">编辑</el-button>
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
    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" :title="dialogTitle" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="property" :model="group" :rules="rules" label-width="130px">
        <el-form-item label="事件分类(中文)" prop="nameCN">
          <el-input v-model="group.nameCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="事件分类(英文)" prop="nameEN">
          <el-input v-model="group.nameEN" size="small" autocomplete="off" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="eidtDialogVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="submitForm('property')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { UpdateEventGroup, InsertEventGroup } from './../../api/api'
export default {
  name: 'EventGroup',
  props: {
    groups: {
      type: Array,
      default: function() {
        return []
      },
    },
    metaSource: {
      type: String,
      default: function() {
        return 'BI'
      },
    },
  },
  data() {
    let vm = this
    return {
      group: {
        nameCN: '',
        nameEN: '',
      },
      rules: {
        nameCN: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入中文名称'))
              }
              callback()
            },
            required: true,
            message: '请输入中文名称',
            trigger: 'blur',
          },
        ],
        nameEN: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入英文名称'))
              }
              callback()
            },
            required: true,
            message: '请输入英文名称',
            trigger: 'blur',
          },
        ],
      },
      dialogTitle: '',
      eidtDialogVisible: false,
      filter: {
        keyword: '',
        groups: [],
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.groups.length
        },
        get tableData() {
          let ret = vm.groups
          if (vm.filter.keyword && vm.filter.keyword.trim().length > 0) {
            ret = ret.filter(x => Object.values(x).some(v => v && v.toString().includes(vm.filter.keyword)))
          }
          if (vm.filter.groups.length > 0) {
            ret = ret.filter(x => vm.filter.groups.includes(x.groupNameCN))
          }
          vm.paging.total = ret.length
          return ret.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
    }
  },
  mounted() {
    this.paging.size = this.paging.sizes[0]
  },
  methods: {
    onAddGroup() {
      this.eidtDialogVisible = true
      this.group = {
        nameCN: '',
        nameEN: '',
      }
      this.dialogTitle = '新增事件分类'
    },
    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
    },
    handleCurrentChange(index) {
      this.paging.index = index
    },
    edit(row) {
      this.group = JSON.parse(JSON.stringify(row))
      this.eidtDialogVisible = true
      this.dialogTitle = '编辑事件分类'
    },
    async submitForm(formName) {
      let self = this
      let source = self.metaSource
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          let ret = null
          self.group.MetaSource = source
          if (self.group.id) {
            ret = await UpdateEventGroup(self.group)
          } else {
            ret = await InsertEventGroup(self.group)
          }
          if (ret.code == 200) {
            self.$message.success(`${self.group.id > 0 ? '修改' : '新增'}成功！`)
            self.eidtDialogVisible = false
            self.$emit('refresh')
          } else {
            self.$message.error(ret.message)
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
  },
}
</script>
