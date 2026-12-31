<template>
  <div class="app-container">
    <div class="bonus-list-main pg-box">
      <page-head name="商户列表" />
      <el-form
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        label-width="170px"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="商户名称" prop="name">
              <el-input v-model="formData.name" placeholder="请输入" clearable maxlength="25" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="业态" prop="format">
              <el-cascader
                v-model="formData.format"
                :options="parentOptions"
                style="width: 100%"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商户类型" prop="shopType">
              <el-select v-model="formData.shopType" style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in levelOptions"
                  :key="index"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="状态" prop="bizStatus">
              <el-select v-model="formData.bizStatus" style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in bizStatusOptions"
                  :key="index"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item class="large-box" label="创建时间" prop="createTime">
              <el-date-picker
                v-model="formData.createTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div v-if="checkPermission('ShopEdit')" class="btns-box">
        <el-button
          plain
          size="small"
          type="primary"
          @click="
            $router.push(
              `/projectbase/merchantadd?projectId=${$route.query.projectId}&groupId=${$route.query.groupId}`
            )
          "
        >
          新增商户
        </el-button>
        <el-button size="small" type="primary" plain @click="importHandle"> 批量导入 </el-button>
        <el-button
          v-if="checkPermission('ShopListExport') && table.total > 0"
          icon="el-icon-download"
          plain
          size="small"
          type="primary"
          @click="exportHandle"
          >导出</el-button
        >
        <el-button
          v-if="checkPermission('ShopSync') && table.total > 0 && this.$store.getters.version == 1"
          icon="el-icon-refresh"
          plain
          size="small"
          type="primary"
          @click="sync2UserCenter"
          >同步到Mallcoo</el-button
        >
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
            <el-table-column prop="id" label="商户ID" fixed width="120" />
            <el-table-column prop="name" label="商户名称" fixed min-width="160" />
            <el-table-column prop="commercialTypeId" label="业态">
              <template slot-scope="{ row }">
                <span>{{ row.commercialTypeName }}</span>
                <span v-if="row.subCommercialTypeName">- {{ row.subCommercialTypeName }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="shopType" label="商户类型">
              <template slot-scope="{ row }">
                <span>{{ row.shopType ? levels[row.shopType] : "" }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bizStatus" label="状态">
              <template slot-scope="{ row }">
                <span>
                  {{ row.bizStatus ? bizStatuss[row.bizStatus] : "" }}
                </span>
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" min-width="160">
              <template slot-scope="{ row }"
                >{{ row.createTime }}{{ row.creater ? "," + row.creater : "" }}</template
              >
            </el-table-column>
            <el-table-column prop="updateTime" label="最后更新时间" min-width="160">
              <template slot-scope="{ row }"
                >{{ row.updateTime }}{{ row.updater ? "," + row.updater : "" }}</template
              >
            </el-table-column>
            <el-table-column label="操作" min-width="120">
              <template slot-scope="{ row }">
                <el-button type="text" @click="goLink(row, 2)">查看</el-button>
                <template v-if="checkPermission('ShopEdit')">
                  <el-button
                    v-if="row.bizStatus == 2"
                    type="text"
                    @click="changeState(row, 1, '启用')"
                    >启用</el-button
                  >
                  <el-button
                    v-if="row.bizStatus == 1"
                    type="text"
                    @click="changeState(row, 2, '冻结')"
                    >冻结</el-button
                  >
                  <el-button v-if="row.bizStatus != 3" type="text" @click="goLink(row, 1)"
                    >编辑</el-button
                  >
                </template>
                <template v-if="checkPermission('ShopDelete')">
                  <el-button
                    v-if="row.bizStatus != 3"
                    type="text"
                    class="red"
                    @click="changeState(row, 3, '删除')"
                    >删除</el-button
                  >
                </template>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>

      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
        />
      </div>
      <el-dialog
        title="消费积分明细"
        :visible.sync="dialogVisible"
        width="1000px"
        top="50px"
        :before-close="dialoghandleClose"
        :close-on-click-modal="false"
      >
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose">取 消</el-button>
          <el-button type="primary" @click="dialoghandleClose">确 定</el-button>
        </span>
      </el-dialog>
      <el-dialog
        title="批量导入商户"
        :visible.sync="isShowImportDialog"
        width="700px"
        :before-close="closeHandle"
      >
        <el-form ref="importform" label-width="130px" :rules="rules" :model="importForm">
          <el-form-item label="上传文件：" prop="fileList" class="mg-b-0">
            <el-upload
              :key="Math.random()"
              ref="upload"
              class="upload-format"
              action="#"
              :file-list="importForm.fileList"
              :on-change="changeHandle"
              :on-remove="removeHandle"
              :auto-upload="false"
            >
              <el-button slot="trigger" size="small" type="primary"> 选取文件 </el-button>
            </el-upload>
          </el-form-item>
          <div style="color: red">
            <p class="mg-b-10">注意：</p>
            <p>
              1、请使用"下载模板"或"Excel导出"中提供的excel文件作为模板导入。
              <el-link type="primary" @click.prevent.stop="downTemplateHandle">
                点击这里下载模板
              </el-link>
            </p>
            <p>2、表格内容请按照模板中要求填写</p>
          </div>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="medium" @click="cancelImportHandle"> 取 消 </el-button>
          <el-button type="primary" size="medium" @click="confirmImportHandle"> 确 定 </el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { parseTime } from "@/utils/index";
import {
  getProjectFormat,
  getShopList,
  updateMerchantState,
  downTemplate,
  uploadShop,
  exportShopList,
  syncShop
} from "@/api/projectbase";

export default {
  name: "ProjectbaseMerchantlist",
  components: {
    Pagination
  },
  data() {
    return {
      formData: {
        name: "",
        createTime: ["", ""],
        format: "",
        shopType: "",
        bizStatus: ""
      },
      importForm: { fileList: [] },
      isShowImportDialog: false,
      rules: {},
      parentOptions: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      dialogVisible: false,
      message: null,
      levels: {
        1: "普通",
        2: "餐饮",
        3: "影院",
        4: "KTV",
        5: "冰场"
      },
      bizStatuss: {
        1: "正常",
        2: "冻结",
        3: "已删除"
      }
    };
  },
  // /* 从List组件离开时,修改keepAlive值为false，保证进入该页面时页面刷新
  //  */
  beforeRouteLeave(to, from, next) {
    if (to.name == "projectbase-merchantedit") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  computed: {
    levelOptions() {
      return Object.keys(this.levels).map(m => {
        return {
          id: m,
          name: this.levels[m]
        };
      });
    },
    bizStatusOptions() {
      return Object.keys(this.bizStatuss).map(m => {
        return {
          id: m,
          name: this.bizStatuss[m]
        };
      });
    }
  },
  activated() {
    this.getList();
    this.getOptions();
  },
  created() {
    this.getList();
    this.getOptions();
  },
  methods: {
    changeHandle(data, fileList) {
      const arr = fileList.slice(fileList.length - 1);
      this.importForm = { file: data.raw, fileList: [...arr] };
    },
    removeHandle() {
      this.importForm = { fileList: [] };
    },
    closeHandle() {
      this.importForm = { fileList: [] };
      this.isShowImportDialog = false;
    },
    importHandle() {
      this.isShowImportDialog = true;
    },
    confirmImportHandle() {
      uploadShop(this.importForm).then(res => {
        const { m, d, e } = res;
        if (m === 1) {
          if (d.bizCode === 1) {
            this.isShowImportDialog = false;
            this.importForm = {};
            this.$message({
              message: "导入成功",
              type: "success",
              duration: 2000,
              onClose: () => {
                this.getList();
              }
            });
          } else {
            this.$message({
              showClose: true,
              message: d.msg || "导入失败",
              type: "warning",
              duration: 2000,
              onClose: () => {
                this.importForm.fileList = [];
              }
            });
          }
        } else {
          this.$message({
            showClose: true,
            message: e || "导入失败",
            type: "warning"
          });
        }
      });
    },
    cancelImportHandle() {
      this.importForm = { fileList: [] };
      this.isShowImportDialog = false;
    },
    downTemplateHandle() {
      downTemplate({ type: "shop" });
    },
    changeState(row, code, type) {
      this.$confirm(`是否${type}此商户?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateMerchantState({
            bizStatus: code,
            id: row.id
          })
            .then(res => {
              if (res && res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: `${type}成功!`
                });
                this.getList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {});
        })
        .catch(() => {});
    },
    dialoghandleClose() {
      this.dialogVisible = false;
    },
    goLink(row, isEdit) {
      this.$router.push(
        `/projectbase/merchantedit?projectId=${this.$route.query.projectId}&groupId=${this.$route.query.groupId}&id=${row.id}&ht=${isEdit}`
      );
    },
    getOptions() {
      getProjectFormat({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.parentOptions = res.data.map(m => {
              const children =
                m.children && m.children.length
                  ? m.children.map(_m => {
                      return {
                        label: _m.name,
                        value: _m.code
                      };
                    })
                  : null;
              return {
                label: m.name,
                value: m.code,
                children: children
              };
            });
          }
        })
        .catch(err => {});
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.table.data = [];
      this.table.loading = true;
      this.getList();
    },
    getList() {
      this.table.loading = true;

      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0])
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1])
          : "";
      getShopList({
        bizStatus: this.formData.bizStatus,
        createTimeStart: createTimeStart,
        createTimeEnd: createTimeEnd,
        commercialTypeId:
          this.formData.format && this.formData.format[0] ? this.formData.format[0] : "",
        subCommercialTypeId:
          this.formData.format && this.formData.format[1] ? this.formData.format[1] : "",
        groupId: this.$store.getters.groupId,
        name: this.formData.name,
        shopType: this.formData.shopType,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(() => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportShopList(res.type);
          }
        });
    },
    async exportShopList(exportCount) {
      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0])
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1])
          : "";
      const submitdata = {
        bizStatus: this.formData.bizStatus,
        createTimeStart: createTimeStart,
        createTimeEnd: createTimeEnd,
        commercialTypeId:
          this.formData.format && this.formData.format[0] ? this.formData.format[0] : "",
        subCommercialTypeId:
          this.formData.format && this.formData.format[1] ? this.formData.format[1] : "",
        groupId: this.$store.getters.groupId,
        name: this.formData.name,
        shopType: this.formData.shopType,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId
      };
      let res = await exportShopList(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          const that = this;
          const groupId = submitdata.groupId;
          const projectId = submitdata.projectId;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          }).then(() => {
            that.$router.push({
              name: "exportList",
              query: { groupId, projectId }
            });
          });
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    },
    // 同步到猫酷用户中心
    sync2UserCenter() {
      this.$confirm("是否同步商户数据到Mallcoo?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
        beforeClose: (action, instance, done) => {
          if (action === "confirm") {
            instance.confirmButtonLoading = true;
            instance.confirmButtonText = "同步中...";

            syncShop({ projectId: this.$store.getters.projectId }).then(res => {
              instance.confirmButtonLoading = false;
              done();
              const { bizCode, msg } = res || {};
              if (bizCode == 1) {
                this.$message({
                  message: "同步成功",
                  type: "success"
                });
              } else {
                this.$message({
                  message: msg,
                  type: "warning"
                });
              }
            });
          } else {
            done();
          }
        }
      }).then(() => {});
    }
  }
};
</script>

<style lang="scss" scoped>
.upload-format {
  height: 78px;
}
.bonus-list-main {
  .memberpool-search-form {
    padding: 20px;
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
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #e4e7ed !important;
  }
  .btns {
    padding: 0 20px;
    margin-bottom: 20px;
  }
}
</style>
