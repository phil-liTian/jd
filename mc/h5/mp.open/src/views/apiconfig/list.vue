<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="接口名称">
                  <el-input
                    v-model="searchData.apiName"
                    style="width: 100%"
                    clearable
                    placeholder="请输入名称"
                    filterable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="接口地址">
                  <el-input
                    v-model="searchData.apiUrl"
                    style="width: 100%"
                    placeholder="请输入接口地址"
                  ></el-input>
                </el-form-item>
              </el-col>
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
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="请求类型">
                  <el-select
                    v-model="searchData.requestType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="POST"></el-option>
                    <el-option :value="2" label="GET"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="接口状态">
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
                <el-form-item label="操作人">
                  <el-input
                    v-model="searchData.updator"
                    style="width: 100%"
                    placeholder="操作人账号"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item label="首次上线时间">
                  <el-date-picker
                    v-model="searchData.firstOnlineTime"
                    type="datetimerange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :picker-options="pickerOptions"
                    align="right"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >查询</el-button
              >
              <el-button size="small" icon="el-icon-refresh-left" round @click="reset"
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button type="primary" plain @click="add" v-if="checkPermission('AddApiConfig')"
            >新增接口</el-button
          >
          <el-button type="primary" plain @click="showImportDialog">导入配置</el-button>
        </div>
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
                  {{ scope.row.apiUrl.substring(29) }}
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
                    v-if="checkHotLimitEdit(scope.row) && checkPermission('LimitEditApiConfig')"
                    >热更新</el-button
                  >
                  <el-button type="text" size="small" @click="getDiffVersionApi(scope.row)"
                    >热更新记录</el-button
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
                  <el-button type="text" size="small" @click="exportApiConfig(scope.row)"
                    >导出配置</el-button
                  >
                  <el-button type="text" size="small" @click="operateHistory()">操作记录</el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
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

      <!-- 导入配置弹窗 -->
      <el-dialog
        title="导入配置"
        :visible.sync="importApiConfigDialogVisible"
        width="30%"
        @close="closeImportDialog()"
      >
        <el-form
          ref="importform"
          :model="importform"
          :rules="importrules"
          label-width="150px"
          size="large"
        >
          <el-form-item prop="fileList" label="导入">
            <el-upload
              action="#"
              :file-list="importform.fileList"
              :on-change="changeHandle"
              :on-remove="removeHandle"
              :limit="1"
              :auto-upload="false"
            >
              <el-button size="small" type="primary">点击上传</el-button>
            </el-upload>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="closeImportDialog()">取 消</el-button>
          <el-button type="primary" @click="importApiConfigFile()">确 定</el-button>
        </span>
      </el-dialog>

      <!-- 上线提醒弹窗 -->
      <el-dialog
        title="温馨提示"
        :visible.sync="goOnlineDialogVisible"
        width="30%"
        @close="goOnlineDialogVisible = false"
      >
        <span>上线后，接口将无法任意编辑，是否上线？</span>
        <span slot="footer" class="dialog-footer">
          <el-button @click="goOnlineDialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="goOnlineOut()">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import { getBizList } from "@/api/basic";
import {
  getList,
  updatePublishStatus,
  deleteApiConfig,
  generateMarkdownDoc,
  getApiConfig
} from "@/api/apiconfig";
export default {
  name: "apiConfigList",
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
        1: "POST",
        2: "GET"
      },
      pickerOptions: {
        shortcuts: [
          {
            text: "今天",
            onClick(picker) {
              const end = new Date();
              const start = new Date(new Date().toLocaleDateString());
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "昨天",
            onClick(picker) {
              const end = new Date(new Date().toLocaleDateString());
              const start = new Date();
              start.setTime(end.getTime() - 3600 * 1000 * 24 * 1);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近3天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 3);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近7天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近1个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近3个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      },
      bizList: [],
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      dialogOperateVisible: false,
      operateHistoryTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      },
      id: null,
      docId: null,
      generateDocDialogVisible: false,
      offShelfDialogVisible: false,
      goOnlineDialogVisible: false,
      goOnlineId: null,
      removeDialogVisible: false,
      removeId: null,
      importApiConfigDialogVisible: false,
      importform: {
        fileList: [],
        apiConfig: {}
      },
      importrules: {
        fileList: [{ required: true, message: "请上传Json文件", trigger: "blur" }]
      }
    };
  },
  created() {},
  mounted() {
    this.getBizList();
    this.searchHandle();
  },
  computed: {},
  methods: {
    reset() {
      this.searchData = {};
      this.searchHandle();
    },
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
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    async getList() {
      let submitdata = { ...this.searchData, ...this.table };
      if (submitdata.firstOnlineTime != null) {
        submitdata.firstOnlineDateTimeStart = submitdata.firstOnlineTime[0];
        submitdata.firstOnlineDateTimeEnd = submitdata.firstOnlineTime[1];
      }

      let res = await getList(submitdata);
      let result = res.d || {};
      let { data, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data || [];
      this.table.total = totalCount || 0;
    },
    // 分页
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    // 新增
    add() {
      this.$router.push({
        name: "addApiConfig"
      });
    },
    // 启用
    async publish(row) {
      var req = { id: row.id, status: 1 };
      await updatePublishStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("启用成功");
          this.getList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 上线
    async goOnlineOut() {
      var req = { id: this.goOnlineId, status: 3 };
      await updatePublishStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("上线成功");
          this.getList();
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
          this.getList();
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
          this.getList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    showOffShelfDilog(row) {
      this.id = row.id;
      this.offShelfDialogVisible = true;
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
    debugApiConfig(row) {
      this.$router.push({
        name: "apiConfigDebug",
        query: { apiUrl: row.apiUrl, id: row.id }
      });
    },
    // 操作记录
    operateHistory() {
      let url = `${process.env.VUE_APP_BZLOG_URL}`;
      window.open(url, "_blank");
    },
    // 校验是否自由编辑
    checkFreeEdit(row) {
      let status = row.status;
      let limitEditFlag = row.limitEditFlag;
      if (status == 3 || status == 2) {
        return false;
      }
      // 当前记录存在关联热更新的记录，则该条记录不允许再次热更新，也不支持任意其它编辑
      if (limitEditFlag) {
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
    getDiffVersionApi(row) {
      this.$router.push({
        name: "apiConfigHistory",
        query: { url: row.apiUrl, id: row.id }
      });
    },
    // 导出接口配置
    async exportApiConfig(row) {
      var req = { id: row.id };
      let res = await getApiConfig(req);
      let { bizCode, msg, data } = res.d || {};
      if (bizCode == 1) {
        var apiConfig = JSON.stringify(data, null, 2);
        //encodeURIComponent解决中文乱码
        let uri = "data:text/csv;charset=utf-8,\ufeff" + encodeURIComponent(apiConfig);
        //通过创建a标签实现
        let link = document.createElement("a");
        link.href = uri;
        //对下载的文件命名
        link.download = "接口配置.json";
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
      } else {
        this.$message.error(msg);
      }
    },
    // 从Json文件导入配置
    showImportDialog() {
      this.importApiConfigDialogVisible = true;
    },
    closeImportDialog() {
      this.importApiConfigDialogVisible = false;
      this.importform.fileList = [];
      this.importform.apiConfig = {};
    },
    importApiConfigFile() {
      this.$refs.importform.validate(async val => {
        if (!val) {
          return;
        }

        this.$router.push({
          name: "addImportApiConfig",
          query: { apiConfig: this.importform.apiConfig }
        });
      });
    },
    // 解析Json文件内容
    changeHandle(file, fileList) {
      this.importform.fileList.push(file);
      let reader = new FileReader();
      reader.readAsText(file.raw);
      reader.onload = e => {
        this.importform.apiConfig = JSON.parse(e.target.result);
      };
    },
    removeHandle(file, fileList) {
      this.importform.fileList.splice(0, 1);
    },
    showGoOnlineDilog(row) {
      this.goOnlineId = row.id;
      this.goOnlineDialogVisible = true;
    }
  }
};
</script>
