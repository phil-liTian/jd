<template>
  <div class="editevent" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>
        枚举值维护 <span :style="{ color: '#999' }">({{ description }})</span>
      </h2>
    </div>
    <div class="page-main">
      <div class="manageitem-search">
        <el-input v-model="val" prefix-icon="el-icon-search" @input="onFilter" class="item" size="small" placeholder="输入关键字" />

        <el-button v-if="$commJs._point('BIM_F0045')" type="primary" size="small" @click="onAddEnumValue">+新增枚举值</el-button>
      </div>
      <div class="page-table">
        <el-table :data="paging.tableData" border style="width: 100%" size="small" max-height="650">
          <el-table-column fixed prop="code" label="枚举" />
          <el-table-column prop="nameCN" label="中文名" />
          <el-table-column prop="nameEN" label="英文名" />
          <el-table-column align="center" fixed="right" v-if="$EnvIsMallcoo" label="操作" width="100">
            <template slot-scope="scope">
              <el-button type="text" @click="edit(scope.row)">编辑</el-button>
              <!-- <el-button type="text" :disabled="scope.$index == 0" @click="deleteValue(scope.row.id)">删除</el-button> -->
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
    </div>

    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" :title="dialogTitle" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="enumValue" :model="enumValue" :rules="rules" label-width="100px">
        <el-form-item label="字段名称" prop="code">
          <el-input v-model="enumValue.code" :disabled="enumValue.id > 0" size="small" autocomplete="off" maxlength="100" />
        </el-form-item>
        <el-form-item label="中文名" prop="nameCN">
          <el-input v-model="enumValue.nameCN" size="small" autocomplete="off" maxlength="50" />
        </el-form-item>
        <el-form-item label="英文名" prop="nameEN">
          <el-input v-model="enumValue.nameEN" size="small" autocomplete="off" maxlength="50" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="mini" @click="eidtDialogVisible = false">取 消</el-button>
        <el-button type="primary" size="mini" @click="submitForm('enumValue')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getEnum, UpdateEnumValue, InsertEnumValue, DeleteEnumValue } from './../../api/api'

export default {
  name: 'EnumValue',
  data() {
    let vm = this
    return {
      dialogTitle: '新增枚举值',
      metaSource: 'BI',
      enumValue: {},
      rules: {
        code: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入枚举值'))
              }
              let pattern = /^[\/\\_.-\dA-Za-z]+$/
              if (!pattern.test(value)) {
                callback('不支持中文和特殊字符')
                return
              }
              callback()
            },
            required: true,
            trigger: 'blur',
          },
        ],
        nameCN: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入中文名称'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
          },
          {
            min: 1,
            max: 50,
            message: '中文名不超过50个字',
            trigger: 'blur',
          },
        ],
        nameEN: [
          {
            min: 1,
            max: 50,
            message: '英文名不超过50个字',
            trigger: 'blur',
          },
        ],
      },
      eidtDialogVisible: false,
      description: '',
      totalValues: [],
      showValues: [],
      enumType: '',
      loading: false,
      val: '',
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.showValues.length
        },
        get tableData() {
          return vm.showValues.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
    }
  },
  mounted() {
    this.paging.size = this.paging.sizes[0]
  },
  async created() {
    await this.init()
  },
  methods: {
    async init() {
      let source = this.$route.params.source
      this.metaSource = source
      let type = this.$route.params.type
      this.enumType = type
      let res = await getEnum(type, source)
      this.description = res.data.description
      this.totalValues = [...res.data.values].sort(this.compare('id'))
      this.showValues = [...this.totalValues]
    },
    compare(property) {
      return function(a, b) {
        var value1 = a[property]
        var value2 = b[property]
        return value1 - value2
      }
    },
    onFilter() {
      this.paging.index = 1
      let showValues = [...this.totalValues]
      if (this.val && this.val.trim().length > 0) {
        let val = this.val.trim()
        showValues = showValues.filter(x => x.code.includes(val) || (x.nameCN && x.nameCN.includes(val)) || (x.nameEN && x.nameEN.includes(val)))
      }
      this.showValues = showValues
    },
    onAddEnumValue() {
      this.eidtDialogVisible = true
      this.enumValue = {
        id: 0,
        type: this.enumType,
        code: '',
        nameCN: '',
        nameEN: '',
      }
      this.dialogTitle = '新增枚举值'
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
    },
    handleCurrentChange(index) {
      this.paging.index = index
    },
    edit(row) {
      this.dialogTitle = '编辑枚举值'
      this.enumValue = JSON.parse(JSON.stringify(row))
      this.enumValue.code = this.enumValue.code.replace(this.enumType + '_', '')
      this.eidtDialogVisible = true
    },
    deleteValue(id) {
      let self = this
      this.$confirm(`确定要删除该枚举值吗？`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.$message({
            type: 'success',
            message: '删除成功!',
          })
          DeleteEnumValue({ id: id, metaSource: self.metaSource })
          setTimeout(() => {
            self.init()
          }, 2000)
        })
        .catch(() => {})
    },
    async submitForm(formName) {
      let self = this
      let source = self.metaSource
      this.loading = true
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          let ret = null
          self.enumValue.MetaSource = source

          let model = Object.assign({}, self.enumValue)
          let code = model.code.replace(self.enumType + '_', '')
          model.code = self.enumType + '_' + code
          if (self.enumValue.id) {
            ret = await UpdateEnumValue(model)
          } else {
            var exists = self.totalValues.map(x => x.code).includes(model.code)
            if (exists) {
              self.$message.error(`枚举值重复！`)
              return
            }
            ret = await InsertEnumValue(model)
          }

          if (ret.code == 200) {
            self.$message.success(`${self.enumValue.id > 0 ? '修改' : '新增'}成功！`)
            self.eidtDialogVisible = false
            self.init()
          } else {
            self.$message.error(ret.message)
          }
          this.loading = false
        } else {
          console.log('error submit!!')
          this.loading = false
          return false
        }
      })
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
<style lang="scss">
.editevent {
  .el-dialog {
    .el-dialog__body {
      padding: 20px 30px;
      .el-form {
        .el-form-item {
          margin-bottom: 15px;
          &:last-of-type {
            margin-bottom: 0;
          }
        }
      }
    }
    .el-dialog__footer {
      padding: 10px 30px 20px;
    }
  }
}
</style>
