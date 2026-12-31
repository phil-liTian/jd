<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              ref="multipleTable"
              v-if="table.pageData.length"
              :data="table.pageData"
              stripe
            >
              <el-table-column prop="id" label="接口编号" width="100"></el-table-column>
              <el-table-column
                prop="apiName"
                label="接口名称"
                width="200"
                show-overflow-tooltip
              ></el-table-column>
              <el-table-column prop="apiUrl" label="接口地址" width="300" show-overflow-tooltip>
                <template slot-scope="scope">
                  {{ scope.row.apiUrl ? getPathname(scope.row.apiUrl) : '' }}
                </template>
              </el-table-column>
              <el-table-column prop="bizName" label="业务类别" width="80"></el-table-column>
              <el-table-column prop="useType" label="使用属性" width="80">
                <template slot-scope="scope">
                  {{ useTypeEnum[scope.row.useType] }}
                </template>
              </el-table-column>
              <el-table-column prop="status" label="接口状态" width="80">
                <template slot-scope="scope">
                  {{ statusEnum[scope.row.status] }}
                </template>
              </el-table-column>
              <el-table-column prop="requestType" label="请求类型" width="80">
                <template slot-scope="scope">
                  {{ requestTypeEnum[scope.row.requestType] }}
                </template>
              </el-table-column>
              <el-table-column
                prop="firstOnlineTime"
                label="首次上线时间"
                width="150"
              ></el-table-column>
              <el-table-column prop="updateTime" label="最后操作时间" width="150"></el-table-column>
              <el-table-column prop="updator" label="操作人"></el-table-column>
              <el-table-column label="操作" width="280" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 0 && checkPermission('PublishApiConfig')"
                    @click="publish(scope.row)"
                    >启用</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="
                      (scope.row.status == 1 || scope.row.status == 2) &&
                      checkPermission('GoOnlineApiConfig')
                    "
                    @click="showGoOnlineDilog(scope.row)"
                    >上线</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 3 && checkPermission('DisableApiConfig')"
                    @click="showOffShelfDilog(scope.row)"
                    >下架</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row, 1)"
                    v-if="checkFreeEdit(scope.row) && checkPermission('EditApiConfig')"
                    >自由编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row, 2)"
                    v-if="checkSimEdit(scope.row) && checkPermission('SimEditApiConfig')"
                    >基础编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row, 3)"
                    v-if="checkLimitEdit(scope.row) && checkPermission('LimitEditApiConfig')"
                    >热编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row, 3)"
                    v-if="checkHotLimitEdit(scope.row) && checkPermission('LimitEditApiConfig')"
                    >热更新</el-button
                  >
                  <el-button type="text" size="small" @click="detail(scope.row)">查看</el-button>
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status <= 1 && checkPermission('DeleteApiConfig')"
                    @click="showRemoveDialog(scope.row)"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 1 && checkPermission('GenerateDocument')"
                    @click="showMarkdownDialog(scope.row)"
                    >生成文档</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.docId != null"
                    @click="previewDoc(scope.row)"
                    >预览文档</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 1 || scope.row.status == 3"
                    @click="debugApiConfig(scope.row)"
                    >接口调试</el-button
                  >
                  <!-- <el-button type="text" size="small" @click="operateHistory()">操作记录</el-button> -->
                </template>
              </el-table-column>
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      </div>

      <!-- 下架提醒弹窗 -->
      <el-dialog
        title="温馨提示"
        :visible.sync="offShelfDialogVisible"
        width="30%"
        @close="offShelfDialogVisible = false"
      >
        <span>下架后，接口将不支持调用，是否下架</span>
        <span slot="footer" class="dialog-footer">
          <el-button @click="offShelfDialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="offShelf()">确 定</el-button>
        </span>
      </el-dialog>

      <!-- 上线提醒弹窗 -->
      <el-dialog
        title="温馨提示"
        :visible.sync="goOnlineDialogVisible"
        width="30%"
        @close="goOnlineDialogVisible = false"
      >
        <span>如果存在已上线接口，则该接口上线时会覆盖之前版本，是否覆盖？</span>
        <span slot="footer" class="dialog-footer">
          <el-button @click="goOnlineDialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="goOnline()">确 定</el-button>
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
</template>

<script>
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import config from "@/utils/config";
import {
  updatePublishStatus,
  deleteApiConfig,
  generateMarkdownDoc,
  getDiffVersionApiList
} from "@/api/apiconfig";
export default {
  name: "apiConfigHistory",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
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
      requestTypeEnum: {
        1: "POST"
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      dialogOperateVisible: false,
      routerApiUrl: null,
      routerApiId: null,
      id: null,
      docId: null,
      generateDocDialogVisible: false,
      offShelfDialogVisible: false,
      goOnlineDialogVisible: false,
      goOnlineId: null,
      removeDialogVisible: false,
      removeId: null
    };
  },
  created() {},
  mounted() {
    this.routerApiId = this.$route.query.id;
    this.routerApiUrl = this.$route.query.url;
    this.getDiffVersionApi();
  },
  computed: {},
  methods: {
    // 启用
    async publish(row) {
      var req = { id: row.id, status: 1 };
      await updatePublishStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("启用成功");
          this.getDiffVersionApi();
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 上线
    async goOnline() {
      var req = { id: this.goOnlineId, status: 3 };
      await updatePublishStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("上线成功");
          this.getDiffVersionApi();
          this.goOnlineDialogVisible = false;
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 下架
    async offShelf() {
      var req = { id: this.id, status: 2 };
      await updatePublishStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("下架成功");
          this.offShelfDialogVisible = false;
          this.getDiffVersionApi();
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 编辑
    edit(row, type) {
      // type 1:自由编辑 2:基础编辑 3:热更新
      if (type == 2) {
        this.$router.push({
          name: "editSimApiConfig",
          query: { id: row.id }
        });
      } else if (type == 1) {
        this.$router.push({
          name: "editApiConfig",
          query: { id: row.id }
        });
      } else if (type == 3) {
        if (row.status != 3) {
          this.$router.push({
            name: "limitEditApiConfig",
            query: { id: row.id }
          });
        } else {
          this.$router.push({
            name: "limitEditApiConfig",
            query: { refConfigID: row.id }
          });
        }
      }
    },
    // 详情
    detail(row) {
      this.$router.push({
        name: "apiConfigDetail",
        query: { id: row.id }
      });
    },
    showRemoveDialog(row) {
      this.removeDialogVisible = true;
      this.removeId = row.id;
    },
    // 删除
    async drop() {
      var req = { id: this.removeId };
      await deleteApiConfig(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("删除成功");
          this.removeDialogVisible = false;
          this.getDiffVersionApi();
        } else {
          this.$message.error(msg);
        }
      });
    },
    showOffShelfDilog(row) {
      this.id = row.id;
      this.offShelfDialogVisible = true;
    },
    showGoOnlineDilog(row) {
      this.goOnlineId = row.id;
      this.goOnlineDialogVisible = true;
    },
    // 生成 markdown文档
    async generateMarkdownDoc() {
      var req = { id: this.id };
      await generateMarkdownDoc(req).then(res => {
        let { bizCode, data, msg } = res.d || {};
        if (bizCode == 1) {
          this.generateDocDialogVisible = false;
          let url = `${config.docUrl}` + data.docId;
          setTimeout(() => {
            window.open(url, "_blank");
          }, 100);
          this.getDiffVersionApi();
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
        let url = `${config.docUrl}` + this.docId;
        window.open(url, "_blank");
      }, 100);
    },
    previewDoc(row) {
      let url = `${config.docUrl}` + row.docId;
      window.open(url, "_blank");
    },
    debugApiConfig(row) {
      this.$router.push({
        name: "apiConfigDebug",
        query: { apiUrl: row.apiUrl, id: row.id }
      });
    },
    // 校验是否自由编辑
    checkFreeEdit(row) {
      let status = row.status;
      let limitEditFlag = row.limitEditFlag;
      let refConfigID = row.refConfigID;
      if (status == 3 || status == 2) {
        return false;
      }
      // 当前记录存在关联热更新的记录，则该条记录不允许再次热更新，也不支持任意其它编辑
      if (limitEditFlag) {
        return false;
      }
      // 如果此记录是复制的其它的记录，且状态不对（上上步已判断过），则不能自由编辑
      if (refConfigID > 0) {
        return false;
      }
      return true;
    },
    // 校验是否可以基础编辑
    checkSimEdit(row) {
      let status = row.status;
      let limitEditFlag = row.limitEditFlag;
      // 当前记录存在关联热更新的记录，则该条记录不允许再次热更新，也不支持任意其它编辑
      if (limitEditFlag) {
        return false;
      }
      if (status == 3) {
        return true;
      }
      return false;
    },
    // 校验是否可以热编辑
    checkLimitEdit(row) {
      let status = row.status;
      let refConfigID = row.refConfigID;
      let limitEditFlag = row.limitEditFlag;
      // 当前记录存在关联热更新的记录，则该条记录不允许再次热更新，也不支持任意其它编辑
      if (limitEditFlag) {
        return false;
      }
      // 已上线了就不能再热编辑了，但是可以继续热更新
      if (status == 3) {
        return false;
      }
      // 当前热更新记录支持多次编辑
      if (refConfigID && status != 2) {
        return true;
      }
      return false;
    },
    // 校验是否可以热更新
    checkHotLimitEdit(row) {
      let status = row.status;
      let limitEditFlag = row.limitEditFlag;
      // 当前记录存在关联热更新的记录，则该条记录不允许再次热更新，也不支持任意其它编辑
      if (limitEditFlag) {
        return false;
      }
      if (status == 3) {
        return true;
      }
      return false;
    },
    // 查询不同版本
    getDiffVersionApi() {
      this.table.listLoading = true;
      var req = {
        url: this.routerApiUrl,
        id: this.routerApiId
      };
      getDiffVersionApiList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          if (res.d.data) {
            this.table.pageData = res.d.data;
          } else {
            this.table.pageData = [];
          }
        }
      });

      this.table.listLoading = false;
    },
    // 操作记录
    operateHistory() {
      let url = `${config.bzlogUrl}`;
      window.open(url, "_blank");
    },
    getPathname(url) {
      return new URL(url).pathname
    }
  }
};
</script>
