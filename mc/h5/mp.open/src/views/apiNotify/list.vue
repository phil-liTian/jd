<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            ref="form"
            label-width="130px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="首次上线时间">
                  <el-date-picker
                    v-model="searchData.createTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                    align="right"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="通知名称" prop="name">
                  <el-input
                    v-model="searchData.name"
                    style="width: 100%"
                    clearable
                    placeholder="请输入名称"
                    filterable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用属性">
                  <el-select
                    v-model="searchData.useType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="标准"></el-option>
                    <el-option :value="2" label="定制"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业务类别">
                  <el-select
                    v-model="searchData.bizId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in bizList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="通知状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="待启用"></el-option>
                    <el-option :value="1" label="预发布"></el-option>
                    <el-option :value="2" label="已下架"></el-option>
                    <el-option :value="3" label="已上线"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作人">
                  <el-input
                    v-model="searchData.updator"
                    style="width: 100%"
                    placeholder="操作人账号"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                v-if="checkPermission('QueryApiNotify')"
                size="small"
                icon="el-icon-search"
                round
                @click="searchHandle"
              >
                查询
              </el-button>
              <el-button
                v-if="checkPermission('QueryApiNotify')"
                size="small"
                icon="el-icon-delete"
                round
                @click="clearSearchData"
              >
                重置
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" plain @click="add" v-if="checkPermission('AddApiNotify')"
            >新增通知业务</el-button
          >
        </div>
        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              ref="multipleTable"
              v-if="table.pageData.length"
              :data="table.pageData"
              stripe
            >
              <el-table-column label="ID" prop="id" width="80" />
              <el-table-column label="通知Code" prop="code" width="150" show-overflow-tooltip />
              <el-table-column label="通知名称" prop="name" width="200" show-overflow-tooltip />
              <el-table-column label="使用属性" prop="useType" width="80">
                <template slot-scope="scope">
                  {{ useTypeEnum[scope.row.useType] }}
                </template>
              </el-table-column>
              <el-table-column label="业务类别" prop="bizName" width="100" />
              <el-table-column label="当前版本" prop="version" width="100" />
              <el-table-column label="首次上线时间" prop="firstOnlineTime" width="180" />
              <el-table-column label="状态" prop="status">
                <template slot-scope="scope">
                  {{ statusEnum[scope.row.status] }}
                </template>
              </el-table-column>
              <el-table-column label="最后操作时间" prop="updateTime" width="180" />
              <el-table-column label="操作人" prop="updator" width="150" />
              <el-table-column label="操作" fixed="right" width="180"
                ><template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="detail(scope.row)"
                    v-if="checkPermission('QueryApiNotify')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row)"
                    v-if="checkFreeEdit(scope.row) && checkPermission('EditApiNotify')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="checkHotEdit(scope.row) && checkPermission('LimitEditApiNotify')"
                    @click="hotEdit(scope.row)"
                    >热更新</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status > 1"
                    @click="historyList(scope.row)"
                    >热更新记录</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 0 && checkPermission('EnableApiNotify')"
                    @click="updateStatus(scope.row.id, 1)"
                    >启用</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="
                      (scope.row.status == 1 || scope.row.status == 2) &&
                      checkPermission('GoOnlineApiNotify')
                    "
                    @click="showGoOnlineDilog(scope.row)"
                    >上线</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 3 && checkPermission('DisableApiNotify')"
                    @click="showOffShelfDilog(scope.row)"
                    >下架</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status <= 1 && checkPermission('DeleteApiNotify')"
                    @click="showRemoveDialog(scope.row)"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 1"
                    @click="
                      showMarkdownDialog(scope.row) && checkPermission('GenerateDocumentNotify')
                    "
                    >生成文档</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.docId != null && checkPermission('PreviewDocumentNotify')"
                    @click="previewDoc(scope.row)"
                    >预览文档</el-button
                  >
                  <!-- <el-button type="text" size="small" @click="operateHistory(scope.row)"
                    >操作记录</el-button
                  > -->
                </template></el-table-column
              >
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>

        <!-- 下架提醒弹窗 -->
        <el-dialog
          title="温馨提示"
          :visible.sync="offShelfDialogVisible"
          width="30%"
          @close="offShelfDialogVisible = false"
        >
          <span>下架前请制定下架策略告知开发者，下架后该通知将不再提供服务，是否确认下架</span>
          <span slot="footer" class="dialog-footer">
            <el-button @click="offShelfDialogVisible = false">取 消</el-button>
            <el-button type="primary" @click="updateStatus(id, 2)">确 定</el-button>
          </span>
        </el-dialog>

        <!-- 删除提醒弹窗 -->
        <el-dialog
          title="温馨提示"
          :visible.sync="removeDialogVisible"
          width="30%"
          @close="removeDialogVisible = false"
        >
          <span>删除后数据将无法恢复，确定删除吗？</span>
          <span slot="footer" class="dialog-footer">
            <el-button @click="removeDialogVisible = false">取 消</el-button>
            <el-button type="primary" @click="drop()">确 定</el-button>
          </span>
        </el-dialog>

        <!-- 上线提醒弹窗 -->
        <el-dialog
          title="温馨提示"
          :visible.sync="goOnlineDialogVisible"
          width="30%"
          @close="goOnlineDialogVisible = false"
        >
          <span>上线后，记录将无法任意编辑，是否上线？</span>
          <span slot="footer" class="dialog-footer">
            <el-button @click="goOnlineDialogVisible = false">取 消</el-button>
            <el-button type="primary" @click="updateStatus(id, 3)">确 定</el-button>
          </span>
        </el-dialog>

        <!-- 生成文档弹窗 -->
        <el-dialog
          title="温馨提示"
          :visible.sync="generateDocDialogVisible"
          width="30%"
          @close="generateDocDialogVisible = false"
        >
          <span>当前接口已生成过文档，确定要覆盖之前的文档吗？</span>
          <span slot="footer" class="dialog-footer">
            <el-button @click="previewMarkdownDoc()">查看文档</el-button>
            <el-button type="primary" @click="generateMarkdownDoc()">继续生成</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import {
  getApiNotifyPageList,
  updateApiNotifyStatus,
  deleteApiNotify,
  generateMarkdownDoc
} from "@/api/apiNotify";
import { getBizList } from "@/api/basic";
export default {
  name: "apiNotifyList",
  components: {
    Pagination,
    EmptyArea
  },
  data() {
    return {
      statusEnum: {
        0: "待启用",
        1: "预发布",
        2: "已下架",
        3: "已上线"
      },
      useTypeEnum: {
        1: "标准",
        2: "定制"
      },
      bizList: [],
      form: {
        name: "",
        bizId: "",
        useType: "",
        status: "",
        updator: "",
        createTime: []
      },
      rules: {},
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      offShelfDialogVisible: false,
      goOnlineDialogVisible: false,
      removeDialogVisible: false,
      id: null,
      docId: null,
      generateDocDialogVisible: false
    };
  },
  mounted() {
    this.getBizList();
    this.searchHandle();
  },
  methods: {
    async getBizList() {
      await getBizList().then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.bizList = data;
        } else {
          this.$message.error(msg);
        }
      });
    },
    clearSearchData() {
      this.searchData = this.$options.data().searchData;
      this.searchHandle();
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    // 调用后台列表查询接口
    async getList() {
      let submitdata = {};
      submitdata = { ...this.searchData, ...this.table };

      if (submitdata.createTime != null) {
        submitdata.firstOnlineDateTimeStart = submitdata.createTime[0] + " 00:00:00";
        submitdata.firstOnlineDateTimeEnd = submitdata.createTime[1] + " 23:59:59";
      }

      let res = await getApiNotifyPageList(submitdata);
      let result = res.d || {};
      let { data, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    // 分页函数
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    detail(row) {
      this.$router.push({
        name: "apiNotifyDetail",
        query: { id: row.id }
      });
    },
    add() {
      this.$router.push({
        name: "apiNotifyEdit",
        query: { opt: 1 }
      });
    },
    edit(row) {
      this.$router.push({
        name: "apiNotifyEdit",
        query: { opt: 2, id: row.id }
      });
    },
    hotEdit(row) {
      this.$router.push({
        name: "apiNotifyEdit",
        query: { opt: 3, id: row.id }
      });
    },
    historyList(row) {
      this.$router.push({
        name: "apiNotifyHisList",
        query: { code: row.code, id: row.id }
      });
    },
    // 校验是否自由编辑，已下架的不支持编辑
    checkFreeEdit(row) {
      return row.status < 2 && !row.limitEditFlag;
    },
    // 校验是否可以热更新
    checkHotEdit(row) {
      return row.status == 3 && !row.limitEditFlag;
    },
    // 下架弹窗
    showOffShelfDilog(row) {
      this.id = row.id;
      this.offShelfDialogVisible = true;
    },
    // 上线弹窗
    showGoOnlineDilog(row) {
      this.id = row.id;
      this.goOnlineDialogVisible = true;
    },
    // 删除弹窗
    showRemoveDialog(row) {
      this.removeDialogVisible = true;
      this.id = row.id;
    },
    // 状态变更
    async updateStatus(id, newStatus) {
      var req = { id: id, status: newStatus };
      await updateApiNotifyStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("保存成功");
          this.getList();
          this.removeDialogVisible = false;
          this.offShelfDialogVisible = false;
          this.goOnlineDialogVisible = false;
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 删除
    async drop() {
      var req = { id: this.id };
      await deleteApiNotify(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("删除成功");
          this.removeDialogVisible = false;
          this.getList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 生成 markdown文档
    async generateMarkdownDoc() {
      var req = { id: this.id };
      await generateMarkdownDoc(req).then(res => {
        let { bizCode, data, msg } = res.d || {};
        if (bizCode == 1) {
          this.generateDocDialogVisible = false;
          let url = `${process.env.VUE_APP_DOC_PREVIEW}` + data.docId;
          setTimeout(() => {
            window.open(url, "_blank");
          }, 100);
          this.getList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    showMarkdownDialog(row) {
      this.id = row.id;
      this.docId = row.docId;

      if (!row.docId) {
        this.generateDocDialogVisible = false;
        this.generateMarkdownDoc();
        return;
      }

      this.generateDocDialogVisible = true;
    },
    previewMarkdownDoc() {
      this.generateDocDialogVisible = false;

      setTimeout(() => {
        let url = `${process.env.VUE_APP_DOC_PREVIEW}` + this.docId;
        window.open(url, "_blank");
      }, 100);
    },
    previewDoc(row) {
      let url = `${process.env.VUE_APP_DOC_PREVIEW}` + row.docId;
      window.open(url, "_blank");
    },
    // 操作记录
    operateHistory() {
      let url = `${process.env.VUE_APP_BZLOG_URL}`;
      window.open(url, "_blank");
    }
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.mg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}
.wd-158 {
  width: 158px;
}
</style>
