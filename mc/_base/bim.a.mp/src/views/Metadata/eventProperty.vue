<template>
  <div class="editevent" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>
        编辑事件属性 <span :style="{ color: '#999' }">({{ nameCN }})</span>
      </h2>
    </div>
    <div class="page-main">
      <div class="manageitem-search">
        <el-input v-model="val" prefix-icon="el-icon-search" @input="onFilter" class="item" clearable size="small" placeholder="输入关键字" />
      </div>
      <div class="page-table">
        <el-table :data="paging.tableData" border style="width: 100%" size="small" :key="key" max-height="650">
          <el-table-column fixed prop="code" label="字段名称" />
          <el-table-column prop="nameCN" label="中文名" />
          <el-table-column prop="nameEN" label="英文名" />
          <el-table-column prop="defaultCN" label="缺省值" />
          <el-table-column prop="dataType" label="数据类型" />
          <el-table-column prop="displayType" label="显示格式">
            <template slot-scope="scope">
              {{ scope.row.displayType ? metaDataDisplayType[scope.row.displayType] : '' }}
            </template>
          </el-table-column>
          <el-table-column prop="unitCN" label="单位(中文)" />
          <el-table-column prop="unitEN" label="单位(英文)" />
          <el-table-column prop="description" label="备注" />
          <el-table-column align="center" fixed="right" label="联想状态" width="100">
            <template slot-scope="scope">
              <el-tooltip
                v-if="scope.row.config.status == 4 || scope.row.config.status == 0"
                class="item"
                effect="dark"
                :content="scope.row.config.remark"
                placement="top"
              >
                <span :style="getStatusColor(scope.row.config.status)">{{ scope.row.config.statustext }} <i class="el-icon-question"/></span>
              </el-tooltip>
              <span v-else :style="getStatusColor(scope.row.config.status)"> {{ scope.row.config.statustext }}</span>
            </template>
          </el-table-column>
          <el-table-column v-if="$commJs._point('BIM_F0019')" align="center" fixed="right" label="操作" width="170">
            <template slot-scope="scope">
              <div style="display: flex;">
                <el-button type="text" v-if="$EnvIsMallcoo" @click="edit(scope.row)">编辑</el-button>
                <el-button type="text" v-if="scope.row.config.status == 1" @click="enableauto(scope.row)">开启联想</el-button>
                <autocompleteConfig :config="scope.row.config" @save="item => save(scope.$index, item)" v-else-if="scope.row.config.status >= 3" />
                <el-button type="text" v-if="scope.row.config.status == 3" @click="sync(scope.row)">同步</el-button>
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
      </div>
    </div>
    <el-dialog :close-on-click-modal="false" v-if="eidtDialogVisible" title="编辑属性" :visible.sync="eidtDialogVisible" width="30%" class="el-dialog-mini">
      <el-form ref="property" :model="property" :rules="rules" label-width="110px">
        <el-form-item label="字段名称" prop="code">
          <el-input v-model="property.code" size="small" disabled autocomplete="off" />
        </el-form-item>
        <el-form-item label="中文名" prop="nameCN">
          <el-input v-model="property.nameCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="英文名" prop="nameEN">
          <el-input v-model="property.nameEN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="缺省值" prop="defaultCN">
          <el-input v-model="property.defaultCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item v-if="['int', 'double'].includes(property.dataType.toLowerCase())" label="显示格式" prop="displayType">
          <el-select v-model="property.displayType" style="width: 100%;" size="small" filterable clearable placeholder="请选择">
            <el-option v-for="item in displayTypes" :key="item.value" :label="item.text" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="单位(中文)" prop="unitCN">
          <el-input v-model="property.unitCN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="单位(英文)" prop="unitEN">
          <el-input v-model="property.unitEN" size="small" autocomplete="off" />
        </el-form-item>
        <el-form-item label="备注" prop="description">
          <el-input v-model="property.description" type="textarea" size="small" autocomplete="off" />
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
import { getEvent, UpdateEventProperty, getautocompletepropertyconfigs, autocompletepropertyconfig, syncautocompleteproperty } from './../../api/api'
import autocompleteConfig from './autocompleteConfig'
export default {
  name: 'EventProperty',
  components: {
    autocompleteConfig,
  },
  data() {
    let vm = this
    return {
      metaSource: 'BI',
      property: {},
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
      nameCN: '',
      totalproperties: [],
      showproperties: [],
      val: '',
      key: 1,
      loading: false,
      statusjson: {
        0: '不支持',
        1: '未开启',
        2: '开启中',
        3: '已开启',
        4: '开启失败',
      },

      eventID: this.$route.params.eventID,
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        get total() {
          return vm.showproperties.length
        },
        get tableData() {
          return vm.showproperties.slice((vm.paging.index - 1) * vm.paging.size, vm.paging.index * vm.paging.size)
        },
      },
      get displayTypes() {
        var list = []
        Object.keys(vm.metaDataDisplayType).forEach(key => {
          list.push({ text: vm.metaDataDisplayType[key], value: key })
        })
        return list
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
    exclude(row) {
      let excludeCodes = ['event_id', 'user_id', '_uid', 'order_id', 'mobile', 'time', 'year', 'month', 'week', 'day', 'hour', 'ts'] //不支持配置
      return (
        row.dataType != 'STRING' ||
        row.code.endsWith('_mid') || //ID类型不支持
        excludeCodes.includes(row.code)
      )
    },

    getStatusColor(status) {
      if (status == 3) return { color: '#67c23a' }
      if (status == 4) return { color: 'red' }
    },

    save() {
      this.getconfigs()
    },

    async sync(row) {
      var param = {
        event: this.eventID,
        field: row.code,
        category: 'event',
        metaSource: this.metaSource,
      }
      await syncautocompleteproperty(param)
      this.$message.success('数据同步请求已提交，请稍后!')
    },

    async getconfigs() {
      this.loading = true
      let res = await getautocompletepropertyconfigs('event', this.metaSource)
      let configs = res.data
      this.totalproperties.forEach(x => {
        let key = `${this.eventID}~${x.code}`
        let config = configs.find(c => c.key == key)
        x.config = config || {
          event: this.eventID,
          field: x.code,
          category: 'event',
          excludeValues: [],
          unionValues: [],
          status: 1,
        }
        if (x.enums && x.enums.length > 0) {
          x.config.status = 3
        } else if (this.exclude(x)) {
          x.config.status = 0
          if (x.dataType != 'STRING') {
            x.config.remark = '仅字符类型字段支持联想'
          } else {
            x.config.remark = '业务ID类型字段不支持联想'
          }
        }

        x.config.excludeValues = x.config.excludeValues || []
        x.config.unionValues = x.config.unionValues || []
        x.config.metaSource = this.metaSource
        x.config.statustext = this.statusjson[x.config.status]
      })
      this.loading = false
      this.key++
    },

    async init() {
      this.loading = true
      let source = this.$route.params.source
      this.metaSource = source
      let eventID = this.$route.params.eventID
      let res = await getEvent(eventID, source)
      this.nameCN = res.data.nameCN
      this.totalproperties = [...res.data.properties]
      await this.getconfigs()
      this.showproperties = [...this.totalproperties]
      this.loading = false
    },

    onFilter() {
      this.paging.index = 1
      let showproperties = [...this.totalproperties]
      if (this.val && this.val.trim().length > 0) {
        let val = this.val.trim()
        showproperties = showproperties.filter(x => x.code.includes(val) || (x.nameCN && x.nameCN.includes(val)) || (x.nameEN && x.nameEN.includes(val)))
      }
      this.showproperties = showproperties
      this.key++
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.key++
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.key++
    },

    edit(row) {
      this.property = JSON.parse(JSON.stringify(row))
      this.eidtDialogVisible = true
    },

    async enableauto(row) {
      let param = {
        field: row.config.field,
        event: row.config.event,
        category: row.config.category,
        metaSource: row.config.metaSource,
        status: 2,
      }
      await autocompletepropertyconfig(param)
      this.getconfigs()
      this.$message.success('联想开启中，请耐心等待!')
    },

    async submitForm(formName) {
      let self = this
      let source = self.metaSource
      await this.$refs[formName].validate(async valid => {
        if (valid) {
          this.property.MetaSource = source
          let ret = await UpdateEventProperty(this.property)
          if (ret.code == 200) {
            this.eidtDialogVisible = false
            this.$message.success('修改成功！')
            this.init()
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
