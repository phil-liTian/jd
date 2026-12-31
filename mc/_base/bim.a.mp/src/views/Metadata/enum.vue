<template>
  <div class="manageitem">
    <div class="manageitem-search">
      <el-input v-model="val" prefix-icon="el-icon-search" @input="onFilter" class="item" size="small" placeholder="输入关键字" />
    </div>
    <div class="page-table">
      <el-table :data="paging.tableData" border style="width: 100%" size="small" max-height="650">
        <el-table-column fixed prop="type" label="枚举类型" />
        <el-table-column prop="description" label="枚举描述" />
        <el-table-column align="center" fixed="right" v-if="$EnvIsMallcoo" label="操作" width="150">
          <template slot-scope="scope">
            <el-button type="text" @click="edit(scope.row)">编辑</el-button>
            <el-button type="text" @click="editEnumValue(scope.row)">枚举值维护</el-button>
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

    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" title="编辑枚举" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="metaEnum" :model="metaEnum" :rules="rules" label-width="100px">
        <el-form-item label="枚举类型" prop="type">
          <el-input v-model="metaEnum.type" disabled="" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="枚举描述" prop="description">
          <el-input v-model="metaEnum.description" type="textarea" size="small" autocomplete="off" maxlength="50" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="mini" @click="eidtDialogVisible = false">取 消</el-button>
        <el-button type="primary" size="mini" @click="submitForm('metaEnum')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import BI_config from '@/utils/config'
import { UpdateEnum } from '@/api/api'
export default {
  name: 'Enum',
  props: {
    enums: {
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
      metaEnum: {},
      val: '',
      rules: {
        description: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入枚举描述'))
              }
              callback()
            },
            required: true,
            message: '请输入枚举描述',
            trigger: 'blur',
          },
          {
            min: 1,
            max: 50,
            message: '枚举描述不超过50个字',
            trigger: 'blur',
          },
        ],
      },
      eidtDialogVisible: false,
      showEnums: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.showEnums.length
        },
        get tableData() {
          return vm.showEnums.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
    }
  },
  computed: {},
  mounted() {
    this.paging.size = this.paging.sizes[0]
    this.showEnums = [...this.enums]
  },
  methods: {
    onFilter() {
      this.paging.index = 1
      let showEnums = [...this.enums]
      if (this.val && this.val.trim().length > 0) {
        let val = this.val.trim()
        showEnums = showEnums.filter(x => x.type.includes(val) || x.description.includes(val))
      }
      this.showEnums = showEnums
    },
    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
    },
    handleCurrentChange(index) {
      this.paging.index = index
    },
    edit(row) {
      this.metaEnum = JSON.parse(JSON.stringify(row))
      this.eidtDialogVisible = true
    },
    editEnumValue(row) {
      let source = this.metaSource
      window.open(`${BI_config.manageProxy}/manage/metadata/enum/${source}/${row.type}`)
    },
    async submitForm(formName) {
      let self = this
      let source = self.metaSource
      await this.$refs[formName].validate(async valid => {
        if (valid) {
          this.metaEnum.MetaSource = source
          let ret = await UpdateEnum(this.metaEnum)
          if (ret.code == 200) {
            this.eidtDialogVisible = false
            self.$emit('refresh')
            this.$message.success('修改成功！')
          } else {
            this.$message.error(ret.message)
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
  },
  watch: {
    events: {
      handler() {
        this.showEnums = [...this.enums]
      },
      deep: true,
      immediate: true,
    },
  },
}
</script>
<style lang="scss" scope>
.manageitem-search {
  flex-direction: row-reverse;
  display: flex;
  .el-input {
    width: 250px;
  }
  margin-bottom: 20px;
}
</style>
