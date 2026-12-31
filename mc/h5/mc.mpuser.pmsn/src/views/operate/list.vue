<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 搜索与操作区：标签列对齐，内容统一缩进（与C#横向表单布局一致） -->
        <div class="mg-search-box">
          <el-form label-width="340px" size="large" class="search-form" style="margin-bottom: 4px">
            <el-form-item label="运营用户账号">
              <div style="display: inline-block; width: 320px; margin-right: 12px">
                <el-input
                  v-model="searchName"
                  placeholder="请输入运营用户的账号"
                  clearable
                  @keyup.enter.native="searchUser"
                />
              </div>
              <el-button type="primary" :loading="searchLoading" @click="searchUser">查询</el-button>
            </el-form-item>
            <el-form-item label="添加管理的商场">
              <template v-if="userInfo">
                <el-button type="primary" size="small" icon="el-icon-plus" @click="openAddMallDialog">新增</el-button>
                <el-button type="primary" size="small" icon="el-icon-upload2" @click="importDialogVisible = true">批量导入</el-button>
                <el-button type="default" size="small" icon="el-icon-download" @click="downloadTemplate">下载模板</el-button>
              </template>
            </el-form-item>
          </el-form>
        </div>

        <!-- 商场列表 -->
        <div v-if="userInfo" style="margin-left: 230px; margin-right: 24px; max-width: 760px">
          <el-table
            :data="pagedMalls"
            border
            size="small"
            style="width: 100%"
          >
            <!-- 与C#普通bootstrap表格一致：禁止拖拽列边框改宽度 -->
            <el-table-column label="商场ID" prop="id" min-width="40" :resizable="false" />
            <el-table-column label="商场名称" prop="name" min-width="240" :resizable="false" />
            <el-table-column label="操作" width="120" :resizable="false">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" style="color: #f56c6c" @click="removeMall(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            v-if="selectedMalls.length > 0"
            style="margin-top: 12px; text-align: right"
            background
            layout="total, prev, pager, next"
            :total="selectedMalls.length"
            :page-size="pageSize"
            :current-page.sync="currentPage"
          />
        </div>

        <!-- 保存/取消 -->
        <div v-if="userInfo" style="margin-top: 16px; margin-left: 230px">
          <el-button type="success" size="large" :loading="saveLoading" @click="confirmSave">保存</el-button>
          <el-button size="large" @click="resetPage">取消</el-button>
          <span style="margin-left: 12px; color: #909399; font-size: 13px">
            共 {{ selectedMalls.length }} 家商场（原始 {{ originalMallIds.length }} 家）
          </span>
        </div>
      </div>
    </div>

    <!-- 新增商场弹窗 -->
    <el-dialog title="新增商场" :visible.sync="addDialogVisible" width="560px" :close-on-click-modal="false">
      <el-select
        v-model="addSelectedIds"
        style="width: 100%"
        multiple
        filterable
        clearable
        placeholder="请选择商场（支持搜索）"
        size="small"
      >
        <el-option
          v-for="item in availableMallOptions"
          :key="item.id"
          :label="'[' + item.id + ']' + item.name"
          :value="item.id"
        />
      </el-select>
      <span slot="footer">
        <el-button size="small" @click="addDialogVisible = false">取消</el-button>
        <el-button type="primary" size="small" :disabled="addSelectedIds.length === 0" @click="confirmAddMalls">确定</el-button>
      </span>
    </el-dialog>

    <!-- 批量导入弹窗 -->
    <el-dialog title="批量导入商场数据" :visible.sync="importDialogVisible" width="500px" :close-on-click-modal="false">
      <el-alert title="请使用下载的模板填写数据，列：MallID、MallName" type="info" :closable="false" style="margin-bottom: 12px" />
      <el-upload
        ref="importUpload"
        class="import-upload"
        drag
        action="#"
        accept=".xls,.xlsx"
        :auto-upload="false"
        :show-file-list="false"
        :on-change="handleFileChange"
      >
        <i class="el-icon-upload" />
        <div class="el-upload__text">将文件拖到此处，或<em>点击选择</em></div>
        <div slot="tip" class="el-upload__tip">仅支持 xls、xlsx 格式的文件，选中后自动导入</div>
      </el-upload>
      <div v-if="importErrors.length > 0" style="margin-top: 12px; color: #f56c6c; font-size: 13px; white-space: pre-line">{{ importErrors.join('\n') }}</div>
      <span slot="footer">
        <el-button size="small" @click="closeImportDialog">取消</el-button>
      </span>
    </el-dialog>

    <!-- 保存确认弹窗 -->
    <el-dialog title="确认保存" :visible.sync="saveConfirmVisible" width="500px" :close-on-click-modal="false">
      <div style="font-size: 14px; line-height: 1.8">
        <p>用户：{{ userInfo ? userInfo.userName : '' }}</p>
        <p>新增商场：{{ addedMalls.length }} 家</p>
        <p v-if="addedMalls.length > 0" style="color: #67c23a; font-size: 13px; max-height: 120px; overflow-y: auto">{{ addedMalls.map(m => m.name).join('、') }}</p>
        <p>移除商场：{{ removedMallIds.length }} 家</p>
        <p v-if="removedMallIds.length > 0" style="color: #f56c6c; font-size: 13px">{{ removedMallNames.join('、') }}</p>
        <p>最终商场数：{{ selectedMalls.length }} 家</p>
      </div>
      <span slot="footer">
        <el-button size="small" @click="saveConfirmVisible = false">取消</el-button>
        <el-button type="primary" size="small" :loading="saveLoading" @click="doSave">确认保存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import {
  getOperatorUserApi,
  getAllMallApi,
  importMallApi,
  saveMallsApi,
} from "@/api/operate";

export default {
  name: "OperateList",
  data() {
    return {
      searchName: "",
      searchLoading: false,
      userInfo: null,
      allMalls: [],
      selectedMalls: [],
      originalMallIds: [],
      originalMallMap: {},
      currentPage: 1,
      pageSize: 10,
      // 新增弹窗
      addDialogVisible: false,
      addSelectedIds: [],
      // 导入弹窗
      importDialogVisible: false,
      importErrors: [],
      // 保存确认
      saveConfirmVisible: false,
      saveLoading: false,
    };
  },
  computed: {
    pagedMalls() {
      var start = (this.currentPage - 1) * this.pageSize;
      return this.selectedMalls.slice(start, start + this.pageSize);
    },
    availableMallOptions() {
      var selectedIds = new Set(this.selectedMalls.map(function (m) { return m.id; }));
      return this.allMalls.filter(function (m) { return !selectedIds.has(m.id); });
    },
    addedMalls() {
      var origSet = new Set(this.originalMallIds);
      return this.selectedMalls.filter(function (m) { return !origSet.has(m.id); });
    },
    removedMallIds() {
      var currentSet = new Set(this.selectedMalls.map(function (m) { return m.id; }));
      return this.originalMallIds.filter(function (id) { return !currentSet.has(id); });
    },
    removedMallNames() {
      var self = this;
      return this.removedMallIds.map(function (id) {
        var mall = self.originalMallMap[id];
        return mall ? mall.name : String(id);
      });
    },
  },
  methods: {
    // 查询运营用户
    async searchUser() {
      if (!this.searchName.trim()) {
        this.$message.warning("请输入运营用户的账号");
        return;
      }
      this.searchLoading = true;
      try {
        var res = await getOperatorUserApi({ name: this.searchName.trim() });
        if (res && res.m === 1 && res.d) {
          this.applyUserInfo(res.d);
        }
      } catch (e) {
        // 错误由拦截器统一提示
      }
      this.searchLoading = false;
    },

    // 把查询到的用户及其商场填充到页面
    applyUserInfo(data) {
      this.userInfo = { userId: data.userId, userName: data.userName };
      this.selectedMalls = (data.malls || []).map(function (m) {
        return { id: m.id, name: m.name, groupId: m.groupId, city: m.city };
      });
      this.originalMallIds = this.selectedMalls.map(function (m) { return m.id; });
      var map = {};
      this.selectedMalls.forEach(function (m) { map[m.id] = m; });
      this.originalMallMap = map;
      this.currentPage = 1;
      if (!this.allMalls.length) {
        this.loadAllMalls();
      }
    },

    // 加载全部商场
    async loadAllMalls() {
      try {
        var res = await getAllMallApi();
        if (!res || res.m !== 1 || !res.d) return;
        this.allMalls = (res.d || []).map(function (m) {
          return { id: m.id, name: m.name, groupId: m.groupId, city: m.city };
        });
      } catch (e) {
        // ignore
      }
    },

    // 新增商场
    openAddMallDialog() {
      this.addSelectedIds = [];
      this.addDialogVisible = true;
    },

    confirmAddMalls() {
      var self = this;
      var existingIds = new Set(this.selectedMalls.map(function (m) { return m.id; }));
      this.allMalls.forEach(function (m) {
        if (self.addSelectedIds.indexOf(m.id) !== -1 && !existingIds.has(m.id)) {
          self.selectedMalls.push({ id: m.id, name: m.name, groupId: m.groupId, city: m.city });
        }
      });
      this.addDialogVisible = false;
    },

    // 删除单条
    removeMall(row) {
      this.selectedMalls = this.selectedMalls.filter(function (m) { return m.id !== row.id; });
    },

    // Excel 导入
    async handleFileChange(uploadFile) {
      var self = this;
      var file = uploadFile && uploadFile.raw;
      if (!file) return;
      if (!/\.(xls|xlsx)$/i.test(file.name)) {
        this.$message.error("请选择 xls 或 xlsx 格式的文件");
        return;
      }
      this.importErrors = [];
      // 直接上传到服务端解析
      var formData = new FormData();
      formData.append("file", file);
      try {
        var res = await importMallApi(formData);
        if (!res || res.m !== 1 || !res.d) return;
        var result = res.d;
        var validMalls = result.validMalls || [];
        var existingIds = new Set(this.selectedMalls.map(function (m) { return m.id; }));
        var added = [];
        validMalls.forEach(function (m) {
          if (!existingIds.has(m.id)) {
            self.selectedMalls.push({ id: m.id, name: m.name, groupId: m.groupId, city: m.city });
            added.push(m);
          }
        });
        var errors = result.errors || [];
        if (errors.length > 0) {
          // 有错误的行不导入，弹窗保留并展示错误；校验通过的商场已经加入列表
          this.importErrors = errors;
          if (added.length > 0) {
            this.$message.success("成功导入 " + added.length + " 家商场，其余行见下方提示");
          }
          return;
        }
        var skipped = validMalls.length - added.length;
        var tips = ["成功导入 " + added.length + " 家商场"];
        if (skipped > 0) {
          tips.push("跳过 " + skipped + " 家（已在列表中）");
        }
        this.$message.success(tips.join("，"));
        this.closeImportDialog();
      } catch (e) {
        // 错误由拦截器统一提示
      }
    },

    closeImportDialog() {
      this.importDialogVisible = false;
      this.importErrors = [];
      if (this.$refs.importUpload) {
        this.$refs.importUpload.clearFiles();
      }
    },

    // 下载模板
    downloadTemplate() {
      // 模板文件由后端提供，内容与C#版模板一致
      window.location.href = process.env.VUE_APP_ROOT + "api/pmsn/mallBatch/template";
    },

    // 保存
    confirmSave() {
      this.saveConfirmVisible = true;
    },

    async doSave() {
      this.saveLoading = true;
      try {
        var mallIds = this.selectedMalls.map(function (m) { return m.id; });
        var res = await saveMallsApi({ userId: this.userInfo.userId, mallIds: mallIds });
        if (!res || res.m !== 1 || res.d !== true) return;
        this.$message.success("保存成功");
        this.saveConfirmVisible = false;
        // 保存成功后重新加载
        await this.searchUser();
      } catch (e) {
        // 错误由拦截器统一提示
      }
      this.saveLoading = false;
    },

    // 取消重置
    resetPage() {
      this.searchName = "";
      this.userInfo = null;
      this.selectedMalls = [];
      this.originalMallIds = [];
      this.originalMallMap = {};
      this.currentPage = 1;
    },
  },
};
</script>

<style scoped>
.import-upload,
.import-upload ::v-deep .el-upload,
.import-upload ::v-deep .el-upload-dragger {
  width: 100%;
}
</style>
