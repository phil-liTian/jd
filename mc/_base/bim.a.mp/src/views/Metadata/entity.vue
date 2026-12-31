<template>
  <div class="manageitem">
    <div class="manageitem-search">
      <el-input v-model="val" prefix-icon="el-icon-search" @input="onFilter" class="item" size="small" placeholder="输入关键字" />
    </div>
    <div class="page-table">
      <el-table :data="paging.tableData" border style="width: 100%" size="small" max-height="650">
        <el-table-column fixed prop="code" label="实体名称" />
        <el-table-column prop="nameCN" label="中文名" />
        <el-table-column prop="nameEN" label="英文名" />
        <el-table-column prop="isActor" label="实体类型">
          <template slot-scope="scope">
            {{ scope.row.isActor ? '非扩展' : '扩展' }}
          </template>
        </el-table-column>
        <el-table-column prop="description" label="备注" />
        <el-table-column v-if="$commJs._point('BIM_F0013') && $EnvIsMallcoo" align="center" fixed="right" label="操作" width="70">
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
    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" title="编辑实体" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="property" :model="event" :rules="rules" label-width="110px">
        <el-form-item label="实体名称" prop="code">
          <el-input v-model="event.code" disabled="" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="中文名" prop="nameCN">
          <el-input v-model="event.nameCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="英文名" prop="nameEN">
          <el-input v-model="event.nameEN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="备注" prop="description">
          <el-input v-model="event.description" type="textarea" size="small" autocomplete="off" />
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
import { UpdateEntity } from './../../api/api'
export default {
  name: 'Entity',
  props: {
    categories: {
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
      event: {},
      val: '',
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
      },
      eidtDialogVisible: false,
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.showEntities.length
        },
        get tableData() {
          return vm.showEntities.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
      showEntities: [],
    }
  },
  computed: {},
  mounted() {
    this.paging.size = this.paging.sizes[0]
    this.showEntities = [...this.categories]
  },
  methods: {
    onFilter() {
      this.paging.index = 1
      let showEntities = [...this.categories]
      if (this.val && this.val.trim().length > 0) {
        let val = this.val.trim()
        showEntities = showEntities.filter(x => x.code.includes(val) || (x.nameCN && x.nameCN.includes(val)) || (x.nameEN && x.nameEN.includes(val)))
      }
      this.showEntities = showEntities
    },
    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
    },
    handleCurrentChange(index) {
      this.paging.index = index
    },
    edit(row) {
      this.event = JSON.parse(JSON.stringify(row))
      this.eidtDialogVisible = true
    },
    async submitForm(formName) {
      let source = this.metaSource
      await this.$refs[formName].validate(async valid => {
        if (valid) {
          this.event.MetaSource = source
          let ret = await UpdateEntity(this.event)
          if (ret.code == 200) {
            this.eidtDialogVisible = false
            this.$emit('refresh')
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
        this.showEntities = [...this.categories]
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
