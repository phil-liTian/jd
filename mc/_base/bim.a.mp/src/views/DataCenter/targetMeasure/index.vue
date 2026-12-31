<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>经营目标值</h1>
      </div>
      <div class="page-main targetList">
        <div class="page-search">
          <div v-if="$commJs._point('BIM_F0043')" class="page-btn">
            <el-button type="primary" class="addbtn" size="large" style="margin-left: 10px;" @click="showAddDialog()">+新增经营目标值</el-button>
          </div>
          <div class="search-r">
            <el-select style="margin:  0 16px 0 0 ;" v-model="params.groupID" size="large" filterable clearable placeholder="项目所属集团" @change="onSearch()">
              <el-option v-for="item in groups" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
            <el-input
              class="input_round"
              v-model="params.keyword"
              size="large"
              clearable
              prefix-icon="el-icon-search"
              placeholder="请输入关键字"
              @input="onInput"
            />
          </div>
        </div>

        <el-table v-if="maxHeight" :data="targetList" border style="width: 100%" :max-height="maxHeight">
          <el-table-column type="expand">
            <template slot-scope="props">
              <div class="div_col">
                <div class="item event_list">
                  <label>适用事件：</label>
                  <div>
                    <span :key="i" v-for="(name, i) in props.row.eventNames">
                      {{ name }}
                    </span>
                  </div>
                </div>
                <div class="item">
                  <label>备注：</label>
                  <span>{{ props.row.description }}</span>
                </div>
              </div>
            </template>
          </el-table-column>
          <el-table-column label="集团名称" prop="groupName" />
          <el-table-column label="目标值名称" width="220" prop="nameCN" />
          <el-table-column label="英文名" width="230" prop="nameEN" />
          <el-table-column label="单位(中文)" prop="unitCN" />
          <el-table-column label="单位(英文)" prop="unitEN" />
          <el-table-column label="显示格式" width="250" prop="displayType">
            <template slot-scope="scope">
              {{ scope.row.displayType ? metaDataDisplayType[scope.row.displayType] : '' }}
            </template>
          </el-table-column>
          <el-table-column label="是否显示" width="100" prop="display">
            <template slot-scope="scope">
              {{ scope.row.display ? '是' : '否' }}
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="180">
            <template #default="scope">
              <el-button type="text" style="margin-right: 10px;" v-if="$commJs._point('BIM_F0043')" @click="showEditDialog(scope.row)">编辑</el-button>
              <el-button type="text" style="margin-right: 10px;" v-if="$commJs._point('BIM_F0043') && !scope.row.hasDetail" @click="deleteTarget(scope.row)"
                >删除</el-button
              >
              <el-link :underline="false" :href="'targetMeasure/' + scope.row.code + '?projectID=' + projectID" type="primary"
                ><span style="color: #5F99FF;">数据明细</span></el-link
              >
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
      <div v-if="dialogVisible" class="targetDialog">
        <el-dialog :title="dialogTitle" :close-on-click-modal="false" :visible.sync="dialogVisible" :before-close="closeDialog" width="35%">
          <el-form ref="targetMeasureModel" :model="targetMeasureModel" :rules="rules" label-width="120px" size="small" status-icon>
            <el-form-item label="集团名称" prop="groupID">
              <el-select
                v-model="targetMeasureModel.groupID"
                :disabled="!!targetMeasureModel.code"
                style="width: 100%;"
                size="small"
                filterable
                placeholder="请选择项目所属的集团"
              >
                <el-option v-for="item in groups" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="目标值名称" prop="nameCN">
              <el-input v-model="targetMeasureModel.nameCN" size="small" clearable maxlength="10" show-word-limit placeholder="不超过10个字" />
            </el-form-item>
            <el-form-item label="英文名" prop="nameEN">
              <el-input v-model="targetMeasureModel.nameEN" size="small" clearable />
            </el-form-item>
            <el-form-item label="适用事件" prop="events">
              <el-select v-model="targetMeasureModel.events" style="width: 100%;" size="small" multiple filterable placeholder="请选择适用事件">
                <el-option v-for="item in events" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="显示格式" prop="displayType">
              <el-select v-model="targetMeasureModel.displayType" style="width: 100%;" size="small" clearable filterable placeholder="请选择">
                <el-option v-for="item in displayFormatOptions" :key="item.value" :label="item.text" :value="item.value" />
              </el-select>
            </el-form-item>
            <el-form-item label="单位(中文)" prop="unitCN">
              <el-input v-model="targetMeasureModel.unitCN" size="small" clearable />
            </el-form-item>
            <el-form-item label="单位(英文)" prop="unitEN">
              <el-input v-model="targetMeasureModel.unitEN" size="small" clearable />
            </el-form-item>
            <el-form-item label="备注" prop="description">
              <el-input
                v-model="targetMeasureModel.description"
                type="textarea"
                :rows="3"
                maxlength="100"
                show-word-limit
                placeholder="100字以内"
                size="small"
                clearable
                autocomplete="off"
              />
            </el-form-item>
            <el-form-item label="是否显示" prop="display">
              <el-radio-group v-model="targetMeasureModel.display">
                <el-radio :label="true">是</el-radio>
                <el-radio :label="false">否</el-radio>
              </el-radio-group>
              <div class="display_tip" v-show="!targetMeasureModel.display">目标值若不显示，将会影响该目标值相关的数据报表</div>
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="closeDialog">取 消</el-button>
            <el-button size="small" type="primary" @click="submitForm('targetMeasureModel')">保 存</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import { getEvents } from '../../../api/api'
import {
  getTargetMeasures,
  addTargetMeasure,
  updateTargetMeasure,
  deleteTargetMeasure,
  getProjectGroups,
  validateNameCN,
  validateNameEN,
} from '../../../api/targetMeasureApi'
export default {
  name: 'TargetMeasure',
  components: {},
  data() {
    let vm = this
    return {
      loadingText: '',
      loading: false,
      timer: null,
      events: [],
      groups: [],
      targetList: [],
      targetMeasureModel: {
        code: null,
        groupID: null,
        nameCN: '',
        nameEN: '',
        displayType: '',
        display: true,
        events: [],
        description: '',
        unitEN: '',
        unitCN: '',
      },
      rules: {
        groupID: [
          {
            validator: (rule, value, callback) => {
              let model = vm.targetMeasureModel
              if (!model.groupID) {
                callback('请选择项目所属的集团')
                return
              }
              if ((model.nameCN || '').trim()) {
                this.$refs.targetMeasureModel.validateField('nameCN')
              }
              if ((model.nameEN || '').trim()) {
                this.$refs.targetMeasureModel.validateField('nameEN')
              }
              callback()
            },
            required: true,
            trigger: 'change',
          },
        ],
        nameCN: [
          { required: true, message: '请输入目标值名称', trigger: 'change' },
          {
            validator: (rule, value, callback) => {
              let model = vm.targetMeasureModel
              let name = (model.nameCN || '').trim()
              if (!model.groupID || !name) {
                callback()
                return
              }
              return validateNameCN({ groupID: model.groupID, nameCN: name, code: model.code }).then(res => {
                if (res.data == false) {
                  callback('已存在相同的目标值名称')
                } else {
                  callback()
                }
              })
            },
            required: true,
            trigger: 'change',
          },
        ],
        nameEN: [
          {
            validator: (rule, value, callback) => {
              let model = vm.targetMeasureModel
              let name = (model.nameEN || '').trim()
              if (!model.groupID || !name) {
                callback()
                return
              }
              return validateNameEN({ groupID: model.groupID, nameEN: name, code: model.code }).then(res => {
                if (res.data == false) {
                  callback('已存在相同的英文名称')
                } else {
                  callback()
                }
              })
            },
            trigger: 'change',
          },
        ],
        events: [{ required: true, message: '请选择适用事件', trigger: 'change' }],
      },
      dialogVisible: false,
      dialogTitle: '新建',
      params: {
        keyword: null,
        groupID: '',
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      get displayFormatOptions() {
        var list = []
        Object.keys(vm.metaDataDisplayType).forEach(key => {
          list.push({ text: vm.metaDataDisplayType[key], value: key })
        })
        return list
      },

      projectID: '',

      maxHeight: 0,
    }
  },

  mounted() {},
  async created() {
    this.projectID = this.$route.query.projectID
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    let eventRes = await getEvents()
    this.events = eventRes.data

    let groupRes = await getProjectGroups()
    groupRes.data.forEach(x => {
      x.name = `${x.name}(${x.id})`
    })
    this.groups = groupRes.data

    await this.getTargetList()
    this.loading = false
  },

  methods: {
    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getTargetList()
    },

    async getTargetList() {
      this.loading = true
      let keyword = this.params.keyword
      if (keyword) {
        keyword = keyword.trim()
      }
      let param = {
        name: keyword,
        groupID: this.params.groupID || 0,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getTargetMeasures(param)
      let targetList = res.data.list
      console.clear()
      targetList.forEach(x => {
        let matched = this.groups.find(g => g.id == x.groupID)
        if (matched) {
          x.groupName = matched.name
        } else {
          x.groupName = x.groupID
          console.log(`BI集团${x.groupID}不存在`)
        }
        let eventNames = []
        x.events.forEach(e => {
          let item = this.events.find(d => d.id == e)
          if (item) {
            eventNames.push(item.name)
          } else {
            console.log(`元数据code:${e} 事件 不存在`)
          }
        })
        x.eventNames = eventNames
      })
      this.targetList = targetList
      this.paging.total = res.data.paging.availCnt
      this.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getTargetList()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getTargetList()
    },

    async showAddDialog() {
      this.dialogTitle = '新增经营目标值'
      this.dialogVisible = true
    },

    async showEditDialog(row) {
      this.dialogTitle = '编辑经营目标值'
      Object.assign(this.targetMeasureModel, row)
      this.dialogVisible = true
    },

    async submitForm(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          try {
            self.loading = true
            self.targetMeasureModel.nameCN = self.targetMeasureModel.nameCN.trim()
            self.targetMeasureModel.nameEN = self.targetMeasureModel.nameEN.trim()
            self.targetMeasureModel.unitEN = self.targetMeasureModel.unitEN.trim()
            self.targetMeasureModel.unitCN = self.targetMeasureModel.unitCN.trim()
            self.targetMeasureModel.description = self.targetMeasureModel.description.trim()
            if (self.targetMeasureModel.code) {
              await updateTargetMeasure(self.targetMeasureModel)
              self.$message.success('修改成功！')
            } else {
              await addTargetMeasure(self.targetMeasureModel)
              self.$message.success('新增成功！')
            }
            self.onSearch()
            self.closeDialog()
            self.loading = false
          } catch (error) {
            self.loading = false
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    async deleteTarget(row) {
      this.$confirm(`确定要删除该经营目标值吗？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteTargetMeasure({ code: row.code })
          await this.onSearch()
        })
        .catch(() => {})
    },

    closeDialog() {
      this.dialogVisible = false
      this.targetMeasureModel = {
        code: null,
        groupID: null,
        nameCN: '',
        nameEN: '',
        displayType: '',
        display: true,
        events: [],
        description: '',
        unitEN: '',
        unitCN: '',
      }
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 260
    },
  },
  mounted() {
    const _this = this
    _this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>
<style lang="scss">
.targetDialog {
  .display_tip {
    color: red;
  }
}
</style>

<style lang="scss" scoped>
.targetList {
  .div_col {
    display: inline-block;
    &:nth-child(1) {
      margin-right: 300px;
    }
    .item {
      display: flex;
      line-height: 20px;
      &:nth-child(1) {
        margin-bottom: 8px;
        label {
          margin-top: 5px;
        }
      }
      label {
        width: 80px;
        text-align: right;
        color: #7b829e;
      }
    }
    .event_list {
      display: flex;
      div {
        span {
          display: inline-block;
          border: solid 1px #e8ecf6;
          background-color: #ecf5ff;
          border-radius: 16px;
          text-align: center;
          margin-right: 10px;
          padding: 3px 5px;
        }
      }
    }
  }

  .operation {
    display: flex;
    justify-content: space-evenly;
  }
}
:deep(.el-button) {
  height: fit-content;
}
</style>
