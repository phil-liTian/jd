<template>
  <div class="manageitem">
    <div class="manageitem-search">
      <el-input v-model="keyword" class="item" size="small" prefix-icon="el-icon-search" placeholder="输入关键字" @input="onFilter" />
      <el-select v-model="filterGroups" multiple collapse-tags class="item" size="small" filterable placeholder="事件分类" @change="onFilter">
        <el-option v-for="item in groups" :key="item.id" :label="item.nameCN" :value="item.nameCN" />
      </el-select>
    </div>
    <div class="page-table">
      <el-table :data="paging.tableData" border style="width: 100%" size="small" max-height="650">
        <el-table-column fixed prop="id" label="事件编号" />
        <el-table-column prop="code" label="事件名称" />
        <el-table-column prop="nameCN" label="中文名" />
        <el-table-column prop="nameEN" label="英文名" />
        <el-table-column prop="groupNameCN" label="事件分类" />
        <el-table-column prop="description" label="备注" />
        <el-table-column v-if="$commJs._point('BIM_F0017') || $commJs._point('BIM_F0018')" align="center" fixed="right" label="操作" width="150">
          <template slot-scope="scope">
            <el-button v-if="$commJs._point('BIM_F0017') && $EnvIsMallcoo" type="text" @click="edit(scope.row)">编辑</el-button>
            <el-button v-if="$commJs._point('BIM_F0018')" type="text" @click="editProperty(scope.row)">事件属性</el-button>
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
    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" title="编辑属性" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="property" :model="event" :rules="rules" label-width="110px">
        <el-form-item label="事件名称" prop="code">
          <el-input v-model="event.code" size="small" disabled autocomplete="off" />
        </el-form-item>
        <el-form-item label="中文名" prop="nameCN">
          <el-input v-model="event.nameCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="英文名" prop="nameEN">
          <el-input v-model="event.nameEN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="事件分类" prop="groupID">
          <el-select v-model="event.groupID" size="small" style="width: 100%" filterable placeholder="事件分类">
            <el-option v-for="item in groups" :key="item.id" :label="item.nameCN" :value="item.id" />
          </el-select>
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
import BI_config from '@/utils/config'
import { UpdateEvent } from '@/api/api'
export default {
  name: 'Event',
  props: {
    events: {
      type: Array,
      default: function() {
        return []
      },
    },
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
      event: {},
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
        groupID: [
          {
            required: true,
            message: '请选择事件分类',
            trigger: 'change',
          },
        ],
      },
      eidtDialogVisible: false,
      keyword: '',
      filterGroups: [],
      showEvents: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.showEvents.length
        },
        get tableData() {
          return vm.showEvents.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
    }
  },
  mounted() {
    this.paging.size = this.paging.sizes[0]
    this.showEvents = [...this.events]
  },
  methods: {
    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
    },
    handleCurrentChange(index) {
      this.paging.index = index
    },
    onFilter() {
      this.paging.index = 1
      let showEvents = [...this.events]
      if (this.keyword && this.keyword.trim().length > 0) {
        showEvents = showEvents.filter(x => Object.values(x).some(v => v && this.$commJs.matchSoftly(v.toString(), this.keyword)))
      }
      if (this.filterGroups.length > 0) {
        showEvents = showEvents.filter(x => this.filterGroups.includes(x.groupNameCN))
      }
      this.showEvents = showEvents
    },
    edit(row) {
      this.event = JSON.parse(JSON.stringify(row))
      this.eidtDialogVisible = true
    },
    editProperty(row) {
      let source = this.metaSource
      window.open(`${BI_config.manageProxy}/manage/metadata/event/${source}/${row.id}`)
    },
    async submitForm(formName) {
      let self = this
      let source = self.metaSource
      await this.$refs[formName].validate(async valid => {
        if (valid) {
          this.event.MetaSource = source

          let ret = await UpdateEvent(this.event)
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
        this.showEvents = [...this.events]
      },
      deep: true,
      immediate: true,
    },
  },
}
</script>
