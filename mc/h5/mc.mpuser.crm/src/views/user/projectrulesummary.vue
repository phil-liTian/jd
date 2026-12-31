<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head :name="'项目规则汇总'" />
      <el-form
        ref="form"
        class="memberpool-search-form search-form"
        size="large"
        label-width="170px"
        :rules="rules"
        :model="formData"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="入口名称" prop="entryName">
              <el-input
                v-model="formData.entryName"
                maxlength="30"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
          <el-col v-if="level == 0" :span="8">
            <el-form-item label="项目" prop="projectId">
              <el-select v-model="formData.projectId" placeholder="请选择项目" clearable>
                <el-option
                  v-for="item in projectOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()">搜索</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div class="pg-operation-box">
        <el-button type="primary" plain @click="showSummaryAddDialog" v-if="checkPermission('ProjectRuleSummaryAdd')">新增</el-button>
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            ref="multipleTable"
            :data="table.data"
            stripe
          >
            <el-table-column prop="entryName" label="入口名称" />
            <el-table-column label="路径" width="200">
              <template slot-scope="scope">
                <span v-if="scope.row.projectId.length > 1 || scope.row.projectId.includes(0)" class="path-text">{{ scope.row.urlPath }}</span>
                <span v-else class="empty-path"></span>
              </template>
            </el-table-column>
            <el-table-column prop="projectName" label="包含项目" />
            <el-table-column prop="updateTime" label="最后操作时间" />
            <el-table-column prop="updater" label="操作人" />
            <el-table-column label="操作" fixed="right" width="200">
              <template slot-scope="scope">
                <div style="display: flex; gap: 8px; align-items: center;">
                  <el-button
                    v-if="checkPermission('ProjectRuleSummaryEdit')"
                    type="text"
                    size="small"
                    @click="editSummary(scope.row)"
                  >编辑</el-button>
                  <el-button
                    v-if="checkPermission('ProjectRuleSummaryDelete')"
                    type="text"
                    size="small"
                    @click="deleteSummaryConfirm(scope.row)"
                  >删除</el-button>
                  <el-button
                    v-if="scope.row.projectId && scope.row.projectId.length <= 1 && !scope.row.projectId.includes(0)"
                    type="text"
                    size="small"
                    @click="goToDirectUrl(scope.row)"
                  >直达</el-button>
                  <el-button
                    v-else
                    type="text"
                    size="small"
                    @click="showProjectVisitDialog(scope.row)"
                  >访问项目</el-button>
                </div>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
      <div class="pg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          :current-page.sync="pageIndex"
          :page-size="pageSize"
          layout="total, prev, pager, next"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>

    <el-dialog
      :title="addForm.id > 0 ? '编辑路径' : '新增路径'"
      :visible.sync="addForm.dialogVisible"
      width="600px"
      :before-close="addFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form
          ref="addForm"
          :model="addForm"
          label-width="140px"
          :rules="formRules"
          @submit.native.prevent
        >
          <el-form-item label="入口名称" prop="entryName">
            <el-input v-model.trim="addForm.entryName" maxlength="128"  />
          </el-form-item>
          <el-form-item label="路径" prop="urlPath">
            <el-input v-model.trim="addForm.urlPath" maxlength="128"  />
            <div><p style="color: #AAAAAA;">说明：使用占位符{mallid}字段时，点击“前往项目”可支持选择项目</p></div>
          </el-form-item>
          <el-form-item v-if="level == 0" label="包含项目" prop="projectId">
            <div class="inner-box">
              <el-select
                v-model="addForm.projectId"
                clearable multiple
                @change="changeProjetHandle"
                @clear="changeProjetHandle"
              >
                <el-option
                  :value="0"
                  label="全选"
                />
                <el-option
                  v-for="item in projectOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                />
              </el-select>
            </div>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" :loading="addForm.loading" @click="addOrEditSummary">保 存</el-button>
        <el-button @click="addFormhandleClose">关 闭</el-button>
      </span>
    </el-dialog>

    <el-dialog
      title="访问项目"
      :visible.sync="visitProject.dialogVisible"
      width="600px"
      :before-close="visitProjecthandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form
          ref="visitProject"
          :model="visitProject"
          label-width="140px"
          :rules="visitRules"
          @submit.native.prevent
        >
          <el-form-item label="入口名称" prop="entryName">
            <el-input v-model.trim="visitProject.entryName" maxlength="128" show-word-limit disabled />
          </el-form-item>
          <el-form-item label="路径" prop="urlPath">
            <el-input v-model.trim="visitProject.urlPath" maxlength="128" show-word-limit disabled />
          </el-form-item>
          <el-form-item v-if="level == 0" label="包含项目" prop="projectId">
            <div class="inner-box">
              <el-select
                v-model="visitProject.projectId"
                clearable
                @change="handleVisitProjectChange"
              >
                <el-option
                  v-for="item in visitProjectOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                />
              </el-select>
            </div>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="handleVisitAccess">访 问</el-button>
        <el-button @click="visitProjecthandleClose">关 闭</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
import PageHead from "@/components/pagehead/index";
import {
  getProjectList,
  getProjectRuleSummaryList,
  addProjectRuleSummary,
  editProjectRuleSummary,
  deleteProjectRuleSummary
} from "@/api/logs";

// 工具函数
const URL_PLACEHOLDER = '{mallid}';
const PROJECT_ID_PARAM = '?projectId=';

// URL 处理工具函数
const urlUtils = {
  /**
   * 替换URL中的占位符
   */
  replacePlaceholder(url, projectId) {
    if (!url || !projectId) return url;
    return url.replaceAll(URL_PLACEHOLDER, projectId);
  },
  
  /**
   * 移除URL中的项目ID参数
   */
  removeProjectIdParam(url) {
    if (!url || !url.includes(PROJECT_ID_PARAM)) return url;
    return url.split(PROJECT_ID_PARAM)[0];
  },
  
  /**
   * 构建完整的URL
   */
  buildFullUrl(url) {
    if (!url) return '';
    
    // 如果已经是完整URL，直接返回
    if (url.startsWith('http')) return url;
    
    // 相对路径处理
    const baseUrl = window.location.origin;
    const cleanPath = url.replace(/^\//, '');
    return `${baseUrl}/${cleanPath}`;
  }
};

// API 错误处理工具函数
const apiErrorHandler = {
  /**
   * 处理API响应错误
   */
  handleResponseError(res, defaultMessage = '操作失败') {
    const message = res?.msg || defaultMessage;
    this.$message.error(message);
    return message;
  },
  
  /**
   * 处理网络请求错误
   */
  handleNetworkError(error, context = '') {
    console.error(`${context} 请求错误:`, error);
    this.$message.error('网络请求失败，请稍后重试');
  }
};

export default {
  name: "ProjectRuleSummaryList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea,
    PageHead
  },
  data() {
    return {
      formData: {
        entryName: "",
        projectId: null
      },
      projectOptions: [],
      visitProjectOptions: [],
      rules: {
        entryName: [{ required: false, message: "请输入入口名称", trigger: "blur" }],
        //projectId: [{ required: false, message: "请选择项目", trigger: "change" }]
      },
      addForm: {
        id: 0,
        dialogVisible: false,
        loading: false,
        entryName: "",
        urlPath: "",
        projectId: undefined
      },
      formRules: {
        projectId: [{ required: false, message: "请选择项目", trigger: "blur" }],
        entryName: [{ required: true, message: "请输入入口名称", trigger: "blur" }],
        urlPath: [{ required: true, message: "请填写路径", trigger: "blur" }]
      },
      visitRules: {
        projectId: [{ required: true, message: "请选择项目", trigger: "blur" }]
      },
      table: {
        loading: true,
        data: [],
        total: 0
      },
      lastId: null,
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      currentPage: 1,
      level: 0,
      visitProject: {
        dialogVisible: false,
        id: null,
        projectId: null,
        entryName: "",
        urlPath: "",
        loading: false
      }
    };
  },
  created() {
    this.getList();
  },
  
  async mounted() {
    await this.getProjectList();
  },
  computed: {
    //...mapGetters(["groupId", "projectId"])
    ...mapGetters(["groupId"])
  },
  methods: {
    handleCurrentChange(currentPage) {
      this.pagePreIndex = this.pageIndex;
      this.pageIndex = currentPage;

      this.updateLastIdForPagination();
      this.getList();
    },
    
    /**
     * 根据分页方向更新最后一条记录ID
     */
    updateLastIdForPagination() {
      if (!this.table.data?.length) {
        this.lastId = null;
        return;
      }
      
      if (this.pageIndex > this.pagePreIndex) {
        this.lastId = this.table.data[this.table.data.length - 1].id;
      } else if (this.pageIndex < this.pagePreIndex) {
        this.lastId = this.table.data[0].id;
      }
    },
    /**
     * 获取项目列表
     */
    async getProjectList() {
      try {
        const res = await getProjectList({ groupId: this.$store.getters.groupId });
        
        if (res?.bizCode === 1) {
          this.projectOptions = res.data.map(item => ({
            label: item.name,
            value: item.id
          }));
        } else {
          apiErrorHandler.handleResponseError.call(this, res, '获取项目列表失败');
        }
      } catch (error) {
        apiErrorHandler.handleNetworkError.call(this, error, 'getProjectList');
      } finally {
        this.table.loading = false;
      }
    },
    /**
     * 搜索表格数据
     */
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) return false;
        
        this.resetPagination();
        this.getList();
      });
    },
    
    /**
     * 重置分页参数
     */
    resetPagination() {
      this.table.data = [];
      this.pageIndex = 1;
      this.pageSize = 10;
      this.pagePreIndex = 1;
      this.lastId = null;
    },
    /**
     * 获取数据列表
     */
    async getList() {
      this.table.loading = true;
      
      try {
        const res = await getProjectRuleSummaryList({
          entryName: this.formData.entryName,
          projectId: this.formData.projectId,
          groupId: this.$store.getters.groupId,
          pageIndex: this.pageIndex,
          pageSize: this.pageSize,
          prePageIndex: this.pagePreIndex,
          lastId: this.lastId
        });
        
        if (res?.bizCode === 1) {
          this.pagePreIndex = this.pageIndex;
          this.table.data = res.data.list;
          this.table.total = res.data.totalCount;
        } else {
          apiErrorHandler.handleResponseError.call(this, res, '获取数据失败');
          this.table.data = [];
          this.table.total = 0;
        }
      } catch (error) {
        apiErrorHandler.handleNetworkError.call(this, error, 'getList');
        this.table.data = [];
        this.table.total = 0;
      } finally {
        this.table.loading = false;
      }
    },
    /**
     * 显示新增对话框
     */
    showSummaryAddDialog() {
      this.resetAddForm();
      this.addForm.dialogVisible = true;
    },
    
    /**
     * 重置新增表单
     */
    resetAddForm() {
      this.addForm.id = null;
      this.addForm.projectId = [0];
      this.addForm.entryName = "";
      this.addForm.urlPath = "";
    },
    /**
     * 编辑项目规则汇总
     */
    editSummary(item) {
      this.addForm = {
        ...this.addForm,
        id: item.id,
        projectId: item.projectId,
        urlPath: item.urlPath,
        entryName: item.entryName,
        dialogVisible: true
      };
    },
    /**
     * 新增或编辑项目规则汇总
     */
    async addOrEditSummary() {
      const valid = await this.$refs.addForm.validate();
      if (!valid) return;
      
      this.addForm.loading = true;
      
      try {
        const data = {
          id: this.addForm.id,
          groupId: this.$store.getters.groupId,
          projectId: this.addForm.projectId,
          entryName: this.addForm.entryName,
          urlPath: this.addForm.urlPath
        };
        
        const isEdit = this.addForm.id != null && this.addForm.id !== 0;
        const apiMethod = isEdit ? editProjectRuleSummary : addProjectRuleSummary;
        
        const res = await apiMethod(data);
        
        if (res?.bizCode === 1) {
          this.addForm.dialogVisible = false;
          this.searchHandle();
        } else {
          apiErrorHandler.handleResponseError.call(this, res, isEdit ? '编辑失败' : '新增失败');
        }
      } catch (error) {
        apiErrorHandler.handleNetworkError.call(this, error, isEdit ? 'editProjectRuleSummary' : 'addProjectRuleSummary');
      } finally {
        this.addForm.loading = false;
      }
    },
    /**
     * 显示删除确认对话框
     */
    async deleteSummaryConfirm(data) {
      try {
        await this.$confirm("是否删除?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        });
        await this.deleteSummary(data.id);
      } catch {
        this.$message.info("已取消删除");
      }
    },
    /**
     * 删除项目规则汇总
     */
    async deleteSummary(id) {
      try {
        const res = await deleteProjectRuleSummary({ id });
        
        if (res?.bizCode === 1) {
          this.$message.success("删除成功");
          this.searchHandle();
        } else {
          apiErrorHandler.handleResponseError.call(this, res, '删除失败');
        }
      } catch (error) {
        apiErrorHandler.handleNetworkError.call(this, error, 'deleteProjectRuleSummary');
      }
    },
    /**
     * 关闭新增/编辑对话框
     */
    addFormhandleClose() {
      this.addForm.dialogVisible = false;
    },
    /**
     * 直接访问URL
     */
    goToDirectUrl(data) {
      const fullUrl = urlUtils.replacePlaceholder(data.urlPath, data.projectId[0]);
      const finalUrl = urlUtils.buildFullUrl(fullUrl);
      
      if (finalUrl) {
        window.open(finalUrl, '_blank');
      }
    },
    /**
     * 关闭访问项目对话框
     */
    visitProjecthandleClose() {
      this.visitProject.dialogVisible = false;
    },
    /**
     * 显示访问项目对话框
     */
    async showProjectVisitDialog(data) {
      this.initVisitProjectData(data);
      await this.loadVisitProjectOptions(data);
      this.setDefaultProjectSelection(data);
      this.visitProject.dialogVisible = true;
    },
    
    /**
     * 初始化访问项目数据
     */
    initVisitProjectData(data) {
      this.visitProject = {
        ...this.visitProject,
        id: data.id,
        entryName: data.entryName,
        urlPath: data.urlPath
      };
    },
    
    /**
     * 加载访问项目选项
     */
    async loadVisitProjectOptions(data) {
      try {
        const res = await getProjectList({ groupId: this.$store.getters.groupId });
        
        if (res?.bizCode === 1) {
          this.visitProjectOptions = res.data
            .filter(item => data.projectId.includes(0) || data.projectId.includes(item.id))
            .map(item => ({
              label: item.name,
              value: item.id
            }));
        } else {
          apiErrorHandler.handleResponseError.call(this, res, '获取项目列表失败');
        }
      } catch (error) {
        apiErrorHandler.handleNetworkError.call(this, error, 'getProjectList');
      } finally {
        this.table.loading = false;
      }
    },
    
    /**
     * 设置默认项目选择
     */
    setDefaultProjectSelection(data) {
      if (this.projectOptions?.length > 0) {
        this.visitProject.projectId = this.visitProjectOptions[0].value;
        this.handleVisitProjectChange();
      } else {
        this.visitProject.projectId = data.projectId || null;
        if (this.visitProject.projectId) {
          this.handleVisitProjectChange();
        }
      }
    },
    /**
     * 搜索处理
     */
    searchHandle() {
      this.searchTable();
    },
    
    /**
     * 输入处理
     */
    inputHandle() {
      // 防抖处理可以在这里实现
    },
    
    /**
     * 权限检查
     */
    checkPermission(permission) {
      // TODO: 根据实际权限系统实现
      return true;
    },
    /**
     * 处理项目选择变化
     */
    changeProjetHandle() {
      if (!this.validateProjectSelection()) return;
      this.updateUrlPathForProject();
    },
    
    /**
     * 验证项目选择
     */
    validateProjectSelection() {
      if (this.addForm.projectId && !this.addForm.urlPath) {
        this.$message.warning('请先填写路径');
        this.$nextTick(() => {
          this.addForm.projectId = null;
        });
        return false;
      }
      return true;
    },
    
    /**
     * 根据项目选择更新URL路径
     */
    updateUrlPathForProject() {
      // if (this.addForm.projectId && this.addForm.urlPath) {
      //   this.addForm.urlPath = urlUtils.replacePlaceholder(this.addForm.urlPath, this.addForm.projectId);
      // } else if (!this.addForm.projectId && this.addForm.urlPath) {
      //   this.addForm.urlPath = urlUtils.removeProjectIdParam(this.addForm.urlPath);
      // }
    },
    /**
     * 处理访问项目选择变化
     */
    handleVisitProjectChange() {
      // if (this.visitProject.projectId) {
      //   this.visitProject.urlPath = urlUtils.replacePlaceholder(this.visitProject.urlPath, this.visitProject.projectId);
      // }
    },
    /**
     * 处理访问操作
     */
    handleVisitAccess() {
      if (!this.visitProject.projectId) {
        this.$message.warning('请选择项目');
        return;
      }

      this.visitProject.dialogVisible = false;
      
      const finalUrl = urlUtils.buildFullUrl(urlUtils.replacePlaceholder(this.visitProject.urlPath, this.visitProject.projectId));
      if (finalUrl) {
        window.open(finalUrl, '_blank');
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.memberpool-list-main {
  .memberpool-search-form {
    padding-top: 20px;
    padding-right: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
  .green {
    color: #67c23a;
  }
  .red {
    color: #f56c6c;
  }
}

// 操作按钮样式优化
::v-deep .el-table__row {
  .el-button--text {
    padding: 0 4px;
    margin: 0;
    min-height: auto;
    line-height: 1;
  }
}

// 操作列按钮容器样式 - 确保按钮在一行显示
::v-deep .operation-buttons {
  display: flex;
  gap: 8px;
  align-items: center;
  flex-wrap: nowrap;
  
  .el-button {
    flex-shrink: 0;
    white-space: nowrap;
  }
}

// 路径列样式
.path-text {
  color: #606266;
  font-size: 12px;
  word-break: break-all;
  line-height: 1.4;
}

.empty-path {
  color: #c0c4cc;
  font-style: italic;
}

// 编辑对话框中的项目选择器样式优化
::v-deep .el-dialog {
  .el-select {
    width: 100%;
  }
}
</style>