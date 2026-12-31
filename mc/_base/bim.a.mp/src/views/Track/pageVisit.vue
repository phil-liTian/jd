<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div v-if="!batchAdd">
      <div class="page-title">
        <h2>页面维护（B端）</h2>
      </div>
      <div class="page-main">
        <div class="page-search">
          <div class="page-btn">
            <el-button type="primary" class="addbtn" v-if="$commJs._point('BIM_F0059')" @click="addmark" size="small">+添加页面</el-button>
            <el-button type="text" class="addbtn" @click="opendialog" size="small">标识校验</el-button>
          </div>
          <div class="search-r">
            <el-select v-model="searchParam.pageLevel" clearable filterable size="small" placeholder="页面层级" @change="onSearch">
              <el-option v-for="item in pageLevels" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
            <el-select v-model="searchParam.moduleID" clearable filterable  size="small" placeholder="所属业务" @change="onSearch">
              <el-option v-for="item in modules" :key="item.moduleID" :label="item.name" :value="item.moduleID" />
            </el-select>
            <el-input v-model="searchParam.keyword" size="small" clearable prefix-icon="el-icon-search" @input="onInput" placeholder="请输入关键字" />
          </div>
        </div>
        <el-table :data="tableData" border style="width: 100%">
          <el-table-column label="页面标识" prop="mark" />
          <el-table-column label="页面名称" prop="name" />
          <el-table-column label="页面层级" prop="pageLevelName" />
          <el-table-column label="所属业务" prop="moduleName" />
          <el-table-column label="隐私数据" prop="hasSensitiveInfo">
            <template slot-scope="scope">
              {{ scope.row.hasSensitiveInfo ? '是' : '否' }}
            </template>
          </el-table-column>
          <el-table-column label="更新人" width="150" prop="updater" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column align="center" fixed="right" label="操作" v-if="$commJs._point('BIM_F0059')" width="120">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" @click="editmark(scope.row)">编辑</el-button>
              <el-button type="text" style="cursor: pointer;" @click="deletemark(scope.row)">删除</el-button>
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
      <el-dialog
        custom-class="custom_header"
        :close-on-click-modal="false"
        title="编辑"
        :visible.sync="frommodel.visible"
        :before-close="handleClose"
        width="40%"
        class="el-dialog-mini"
      >
        <el-form ref="mark" :model="frommodel" :rules="fromrules" label-width="150px">
          <el-form-item label="页面标识" prop="mark">
            <el-input v-model="frommodel.mark" style="width: 86%;" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="页面名称" prop="name">
            <el-input v-model="frommodel.name" style="width: 86%;" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="页面层级" prop="pageLevel">
            <el-select v-model="frommodel.pageLevel" clearable filterable style="width: 86%;" size="small" placeholder="页面层级">
              <el-option v-for="item in pageLevels" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
          <el-form-item label="所属业务" prop="moduleID">
            <el-select v-model="frommodel.moduleID" style="width: 86%;" size="small" clearable filterable placeholder="所属业务">
              <el-option v-for="item in modules" :key="item.moduleID" :label="item.name" :value="item.moduleID" />
            </el-select>
          </el-form-item>
          <el-form-item label="隐私数据" prop="moduleID">
            <el-switch v-model="frommodel.hasSensitiveInfo"> </el-switch>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="small" @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" @click="submit('mark')">保 存</el-button>
        </div>
      </el-dialog>
    </div>
    <div v-if="batchAdd" class="batchadd">
      <div class="page-title">
        <h2>新增页面</h2>
      </div>
      <div class="page-main">
        <div class="ltip">
          <span>页面标识，即为页面url地址的前缀部分，用于标识页面的唯一性。</span>
          <span>如 “ 团购列表页 ” 对应的页面标识为 “ tuan.mp.mallcoo.cn/tuan/tuanlist ”</span>
        </div>
        <el-table :data="newlist" border ref="tableref" :max-height="700" style="width: 100%">
          <el-table-column type="index" width="50">
            <template slot-scope="scope">
              <div v-if="scope.row.addbtn">
                <el-button type="text" @click="addrow"><i class="el-icon-plus"></i></el-button>
              </div>
              <span v-else>{{ scope.$index + 1 }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="mark">
            <template slot="header" slot-scope="scope"> <span class="column_required">*</span><span>页面标识</span> </template>
            <template slot-scope="scope">
              <el-input v-if="!scope.row.addbtn" size="small" v-model="scope.row.mark"></el-input>
            </template>
          </el-table-column>
          <el-table-column prop="name" width="340">
            <template slot="header" slot-scope="scope"> <span class="column_required">*</span><span>页面名称</span> </template>
            <template slot-scope="scope">
              <el-input v-if="!scope.row.addbtn" size="small" v-model="scope.row.name"></el-input>
            </template>
          </el-table-column>
          <el-table-column prop="pageLevel" width="240">
            <template slot="header" slot-scope="scope"> <span class="column_required">*</span><span>页面层级</span> </template>
            <template slot-scope="scope">
              <el-select v-if="!scope.row.addbtn" v-model="scope.row.pageLevel" clearable filterable style="width: 86%;" size="small" placeholder="页面层级">
                <el-option v-for="item in pageLevels" :key="item.code" :label="item.name" :value="item.code" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column prop="moduleID" width="240">
            <template slot="header" slot-scope="scope"><span>所属业务</span> </template>
            <template slot-scope="scope">
              <el-select v-if="!scope.row.addbtn" v-model="scope.row.moduleID" style="width: 86%;" size="small" filterable clearable placeholder="所属业务">
                <el-option v-for="item in modules" :key="item.moduleID" :label="item.name" :value="item.moduleID" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column prop="hasSensitiveInfo" width="240">
            <template slot="header" slot-scope="scope"><span>隐私数据</span> </template>
            <template slot-scope="scope">
              <el-switch v-if="!scope.row.addbtn" v-model="scope.row.hasSensitiveInfo"> </el-switch>
            </template>
          </el-table-column>
          <el-table-column align="center" fixed="right" label="操作" width="100">
            <template slot-scope="scope">
              <el-button v-if="!scope.row.addbtn" type="text" style="cursor: pointer;" @click="delrow(scope.$index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="footerbtn">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button type="primary" size="small" @click="save">保 存</el-button>
      </div>
    </div>
    <el-dialog title="页面标识校验" width="40%" :visible.sync="dialogVisible" :before-close="closedialog">
      <el-form>
        <el-form-item label="采集URL" label-width="80px">
          <el-input v-model="validateModel.url" type="textarea" placeholder="请输入采集url" autosize autocomplete="off"></el-input>
        </el-form-item>
        <el-form-item label="项目ID" v-if="validateModel.projectID" label-width="80px">
          <span>{{ validateModel.projectID }}</span>
        </el-form-item>
        <el-form-item label="项目ID" v-if="validateModel.mallID" label-width="80px">
          <span>{{ validateModel.mallID }}</span>
        </el-form-item>
        <el-form-item label="页面标识" v-if="validateModel.mark" label-width="80px">
          <span>{{ validateModel.mark }}</span>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="closedialog">取 消</el-button>
        <el-button type="primary" size="small" @click="validate">提 交</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import {
  getAllBizModules,
  getPageVisitMarks,
  insertPageVisitMarks,
  updatePageVisitMark,
  deletePageVisitMark,
  generatePageVisitMark,
} from './../../api/trackApi'
export default {
  name: 'TrackMarks',
  data() {
    return {
      timer: null,
      modules: [],
      loading: false,
      batchAdd: false,
      loadingText: '',
      dialogVisible: false,
      tableData: [],
      searchParam: {
        keyword: '',
        moduleID: '',
        pageLevel: '',
      },
      pageLevels: [
        {
          name: '运营层',
          code: 'OPERATION',
        },
        {
          name: '集团层',
          code: 'GROUP',
        },
        {
          name: '项目层',
          code: 'PROJECT',
        },
      ],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      frommodel: {
        id: '',
        visible: false,
        mark: '',
        name: '',
        pageLevel: '',
        moduleID: '',
        hasSensitiveInfo: false,
      },
      fromrules: {
        name: [
          {
            validator: (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                callback('请输入页面名称')
                return
              }
              callback()
            },
            required: true,
            trigger: 'change',
          },
        ],
        pageLevel: [{ required: true, message: '请选择页面层级', trigger: 'change' }],
        mark: [
          {
            validator: (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                callback('请输入页面标识')
                return
              }
              callback()
            },
            required: true,
            trigger: 'change',
          },
        ],
      },
      newlist: [],
      validateModel: {
        url: '',
        mallID: '',
        projectID: '',
        mark: '',
      },
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getMoulues()
    this.loadData()
  },
  methods: {
    async getMoulues() {
      let res = await getAllBizModules()
      this.modules = res.data
    },

    opendialog() {
      this.dialogVisible = true
    },
    closedialog() {
      this.dialogVisible = false
      this.validateModel.url = ''
      this.validateModel.mallID = ''
      this.validateModel.projectID = ''
      this.validateModel.mark = ''
    },
    async validate() {
      let res = await generatePageVisitMark({ url: this.validateModel.url })
      this.validateModel.mark = res.data.mark
      this.validateModel.mallID = res.data.mallID
      this.validateModel.projectID = res.data.projectID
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
      this.loadData()
    },

    async loadData() {
      let self = this
      self.loading = true
      let param = {
        keyword: this.searchParam.keyword && this.searchParam.keyword.trim(),
        ModuleID: this.searchParam.moduleID,
        PageLevel: this.searchParam.pageLevel,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      let res = await getPageVisitMarks(param)
      res.data.list.forEach(x => {
        let finded = this.modules.find(m => m.moduleID == x.moduleID)
        if (finded) {
          x.moduleName = finded.name
        } else {
          x.moduleName = ''
        }
        x.pageLevelName = this.pageLevels.find(p => p.code == x.pageLevel).name
      })
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.loadData()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.loadData()
    },

    async editmark(row) {
      this.frommodel = Object.assign(this.frommodel, row)
      this.frommodel.visible = true
    },

    async deletemark(row) {
      this.$confirm(`删除该埋点，将会影响埋点数据统计，是否继续？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await deletePageVisitMark(row.id)
          this.onSearch()
        })
        .catch(() => {})
    },

    addmark() {
      this.batchAdd = true
      this.newlist.push({
        mark: '',
        name: '',
        pageLevel: '',
        moduleID: '',
        addbtn: false,
        hasSensitiveInfo: false,
      })
      this.newlist.push({ addbtn: true })
    },

    addrow() {
      let len = this.newlist.length
      if (len > 1) {
        let lastrow = this.newlist[len - 2]
        if (!lastrow.mark || lastrow.mark.trim().length == 0) {
          this.$message.error('请输入页面标识！')
          return
        }
        if (
          this.newlist
            .filter(x => x.mark)
            .map(x => x.mark.trim().toLowerCase())
            .filter(x => x == lastrow.mark.trim()).length == 2
        ) {
          this.$message.error('页面标识重复输入！')
          return
        }
        if (!lastrow.name || lastrow.name.trim().length == 0) {
          this.$message.error('请输入页面名称！')
          return
        }
        if (!lastrow.pageLevel) {
          this.$message.error('请选择页面层级！')
          return
        }
      }

      this.newlist.splice(len - 1, 0, {
        mark: '',
        name: '',
        pageLevel: '',
        moduleID: '',
        addbtn: false,
      })
    },

    delrow(index) {
      this.newlist.splice(index, 1)
    },

    async save() {
      let list = this.newlist.filter(x => !x.addbtn)
      if (list.some(x => !x.name || x.name.trim().length == 0 || !x.mark || x.mark.trim().length == 0 || !x.pageLevel)) {
        this.$message.error('保存失败! 页面信息必填项未填写')
        return
      }
      await insertPageVisitMarks(list)
      this.handleClose()
      this.onSearch()
    },

    handleClose() {
      this.frommodel = {
        id: '',
        visible: false,
        mark: '',
        name: '',
        pageLevel: '',
        moduleID: '',
        hasSensitiveInfo: false,
      }
      this.batchAdd = false
      this.newlist = []
    },

    async submit(formName) {
      let self = this
      self.$refs[formName].validate(async valid => {
        if (valid) {
          let trackmark = {
            id: self.frommodel.id,
            mark: self.frommodel.mark.trim(),
            name: self.frommodel.name.trim(),
            pageLevel: self.frommodel.pageLevel,
            moduleID: self.frommodel.moduleID,
            hasSensitiveInfo: self.frommodel.hasSensitiveInfo,
          }
          this.$confirm(`修改该埋点配置，将会影响埋点数据统计，是否继续？`, '提示', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            showClose: false,
            closeOnClickModal: false,
            type: 'warning',
          })
            .then(async () => {
              await updatePageVisitMark(trackmark)
              self.$message.success('保存成功！')
              self.handleClose()
              await self.onSearch()
            })
            .catch(() => {})
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
  },
}
</script>
<style lang="scss" scoped>
.search-r {
  .el-cascader {
    margin-right: 20px;
  }
}
.custom_header {
  .el-form-item {
    margin-bottom: 22px;
  }
}
.toopltip {
  span {
    display: block;
    color: red;
    margin-bottom: 5px;
    i {
      margin-right: 5px;
    }
    &:last-child {
      margin-bottom: 20px;
    }
  }
}
.iconchakan {
  cursor: pointer;
  color: #409eff;
  margin-left: 5px;
}
</style>
<style lang="scss" scoped>
.footerbtn {
  width: calc(100% - 280px);
  position: fixed;
  bottom: 0;
  z-index: 99;
  text-align: center;
  padding: 9px 5px;
  background-color: #fff;
  border-top: 1px solid rgba(170, 170, 170, 0.3);
  transition: bottom 0.3s ease 0s;
  box-shadow: 0 0 8px 0 rgb(136 152 170 / 15%);
}
.batchadd {
  .column_required {
    color: red;
    font-size: 15px;
    margin-right: 5px;
  }

  .ltip {
    display: flex;
    color: red;
    flex-direction: column;
    margin-bottom: 15px;
    span {
      margin-bottom: 5px;
    }
  }
}
</style>
