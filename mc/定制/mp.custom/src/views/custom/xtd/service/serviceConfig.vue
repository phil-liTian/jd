<template>
  <div>
    <div class="mg-operation-box op-bar">
      <el-button type="primary" size="small" @click="handleAdd">新建服务分类</el-button>
      <span class="tip op-hint">拖动表格行可调整服务分类顺序</span>
    </div>
    <div class="mg-result-box">
      <el-draggable-table
        :data="tableData"
        border
        row-key="id"
        v-loading="loading"
        class="full-width"
        @sort-data="handleSortData"
      >
        <el-table-column label="排序" width="70" align="center">
          <template>
            <i class="el-icon-rank drag-icon"></i>
          </template>
        </el-table-column>
        <el-table-column prop="id" label="服务分类ID" width="120" align="center" />
        <el-table-column prop="serviceName" label="服务分类名称" min-width="150" align="center" />
        <el-table-column label="图片展示" width="140" align="center">
          <template slot-scope="scope">
            <img
              v-if="scope.row.image"
              :src="formatImgUrl(scope.row.image)"
              class="cat-img"
            />
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="置顶横图" width="160" align="center">
          <template slot-scope="scope">
            <el-switch
              :value="!!scope.row.top"
              active-color="#13ce66"
              inactive-color="#dcdfe6"
              @change="val => handleChangeTop(scope.row, val)"
            />
            <span class="switch-label">
              {{ scope.row.top ? '已置顶' : '-' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="服务" min-width="220" align="center">
          <template slot-scope="scope">
            <template v-if="scope.row.modules && scope.row.modules.length">
              <el-tag
                v-for="m in scope.row.modules"
                :key="m.moduleId"
                size="mini"
                class="module-tag"
              >{{ m.moduleName }}</el-tag>
            </template>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="140" align="center">
          <template slot-scope="scope">
            <el-switch
              :value="scope.row.bizStatus === 1"
              active-color="#13ce66"
              inactive-color="#dcdfe6"
              @change="val => handleChangeStatus(scope.row, val)"
            />
            <span class="switch-label">
              {{ scope.row.bizStatus === 1 ? '启用' : '禁用' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180" align="center">
          <template slot-scope="scope">
            <el-button type="text" size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="text" size="small" class="btn-danger" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-draggable-table>
    </div>

    <!-- 新建/编辑对话框 -->
    <el-dialog
      :title="formData.id > 0 ? '编辑服务分类' : '新建服务分类'"
      :visible.sync="dialogVisible"
      width="600px"
      :close-on-click-modal="false"
      @close="handleDialogClose"
    >
      <el-form ref="formData" :model="formData" label-width="120px">
        <el-form-item
          label="服务分类名称："
          prop="serviceName"
          :rules="[{ required: true, message: '请填写服务分类名称', trigger: 'blur' }]"
        >
          <el-input
            v-model="formData.serviceName"
            placeholder="请填写服务分类名称"
            maxlength="10"
            show-word-limit
            class="form-input"
          />
        </el-form-item>
        <el-form-item
          label="图片展示："
          prop="image"
          :rules="[{ required: true, message: '请上传图片', trigger: 'change' }]"
        >
          <custom-upload
            :height="308"
            :width="308"
            :check="false"
            :ShowSty="{ width: 100, height: 100 }"
            fKey="image"
            v-model="formData"
          />
          <div class="el-upload__tip upload-tip">
            图片尺寸：308*308，支持 PNG / JPG / JPEG，图片大小不超过 4M
          </div>
        </el-form-item>
        <el-form-item label="是否置顶：" prop="top">
          <el-switch
            v-model="formData.top"
            active-color="#13ce66"
            inactive-color="#dcdfe6"
          />
          <span class="tip form-tip">
            同一商场下最多一个服务分类置顶
          </span>
        </el-form-item>
        <el-form-item
          v-if="formData.top"
          label="置顶大图："
          prop="topImage"
          :rules="[{ required: true, message: '请上传置顶大图', trigger: 'change' }]"
        >
          <custom-upload
            :height="200"
            :width="652"
            :check="false"
            :ShowSty="{ width: 326, height: 100 }"
            fKey="topImage"
            v-model="formData"
          />
          <div class="el-upload__tip upload-tip">
            图片尺寸：652*200，置顶时必传，支持 PNG / JPG / JPEG，图片大小不超过 4M
          </div>
        </el-form-item>
        <el-form-item label="服务：" prop="moduleIds">
          <div v-loading="moduleLoading" class="module-box">
            <el-checkbox-group v-model="formData.moduleIds">
              <el-checkbox
                v-for="item in moduleOptions"
                :key="item.ID"
                :label="item.ID"
                class="module-checkbox"
              >{{ item.Title }}</el-checkbox>
            </el-checkbox-group>
            <div v-if="!moduleLoading && !moduleOptions.length" class="module-empty">
              暂无可选服务
            </div>
          </div>
          <div class="el-upload__tip module-source-tip">
            数据来源于<a
              :href="moduleSourceUrl"
              target="_blank"
              class="module-source-link"
            >公共设施与服务配置模块</a>，可多选
          </div>
        </el-form-item>
      </el-form>
      <span slot="footer">
        <el-button size="small" @click="dialogVisible = false">取消</el-button>
        <el-button size="small" type="primary" @click="submitForm">保存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import ElDraggableTable from "@/components/ElDraggableTable";
import { formatImgUrl } from "@/utils";
import {
  getXtdServiceList,
  saveXtdService,
  deleteXtdService,
  changeXtdServiceStatus,
  changeXtdServiceTop,
  sortXtdService
} from "@/api/xtd-api";
import { getModuleList } from "@/api/common";

export default {
  name: "XTDServiceConfig",
  components: {
    customUpload,
    ElDraggableTable
  },
  data() {
    return {
      loading: false,
      tableData: [],
      dialogVisible: false,
      moduleLoading: false,
      moduleOptions: [],
      formData: {
        id: 0,
        serviceName: "",
        image: "",
        top: false,
        topImage: "",
        moduleIds: []
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    moduleSourceUrl() {
      // 将 VUE_APP_MPHost（形如 https://mp-t.mallcoo.cn/）拼接为 content 子域
      const mpHost = (process.env.VUE_APP_MPHost || "").replace(/\/$/, "");
      const contentHost = mpHost.replace(/^(https?:\/\/)/, "$1content.");
      return `${contentHost}/ServiceModule/ServiceModuleList/?mallID=${this.mallId}&groupID=6`;
    }
  },
  mounted() {
    this.loadList();
  },
  methods: {
    formatImgUrl(path) {
      return formatImgUrl(path);
    },
    loadList() {
      this.loading = true;
      getXtdServiceList({ mallID: this.mallId })
        .then(res => {
          this.loading = false;
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.tableData = res.d.data || [];
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.e);
          }
        })
        .catch(() => {
          this.loading = false;
        });
    },
    loadModuleList() {
      this.moduleLoading = true;
      return getModuleList({
        MallID: this.mallId,
        PageIndex: 1,
        PageSize: 1000
      })
        .then(res => {
          this.moduleLoading = false;
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.moduleOptions = res.d.data || [];
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.e);
          }
        })
        .catch(() => {
          this.moduleLoading = false;
        });
    },
    openDialog() {
      this.dialogVisible = true;
      // 每次打开都拉取一次模块列表，保证数据最新
      this.loadModuleList();
      this.$nextTick(() => {
        this.$refs.formData && this.$refs.formData.clearValidate();
      });
    },
    handleAdd() {
      this.formData = { id: 0, serviceName: "", image: "", top: false, topImage: "", moduleIds: [] };
      this.openDialog();
    },
    handleEdit(row) {
      this.formData = {
        id: row.id,
        serviceName: row.serviceName,
        image: row.image,
        top: row.top === true,
        topImage: row.topImage || "",
        moduleIds: (row.modules || []).map(m => m.moduleId)
      };
      this.openDialog();
    },
    handleDialogClose() {
      this.$refs.formData && this.$refs.formData.resetFields();
    },
    buildModulesPayload() {
      const ids = this.formData.moduleIds || [];
      return ids.map(id => {
        const hit = this.moduleOptions.find(m => m.ID === id);
        return {
          moduleId: id,
          moduleName: hit ? hit.Title : ""
        };
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (!valid) return false;
        // 入参参考 XTDServiceRequest：置顶时 topImage 必传
        if (this.formData.top && !this.formData.topImage) {
          this.$message.error("置顶服务必须上传置顶大图");
          return false;
        }
        const payload = {
          id: this.formData.id,
          serviceName: this.formData.serviceName,
          image: this.formData.image,
          top: this.formData.top,
          topImage: this.formData.top ? this.formData.topImage : "",
          modules: this.buildModulesPayload(),
          mallID: this.mallId
        };
        saveXtdService(payload).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.dialogVisible = false;
            this.loadList();
          } else {
            this.$message.error(res.d ? res.d.msg : res.e);
          }
        });
      });
    },
    handleDelete(row) {
      this.$confirm(`确认删除服务分类【${row.serviceName}】吗？`, "提示", {
        type: "warning"
      })
        .then(() => {
          deleteXtdService({ id: row.id, mallID: this.mallId }).then(res => {
            if (res.m == 1 && res.d.bizCode == 1) {
              this.$message.success("删除成功");
              this.loadList();
            } else {
              this.$message.error(res.d ? res.d.msg : res.e);
            }
          });
        })
        .catch(() => {});
    },
    handleChangeStatus(row, val) {
      const status = val ? 1 : 2;
      changeXtdServiceStatus({
        id: row.id,
        status,
        mallID: this.mallId
      }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("操作成功");
          row.bizStatus = status;
        } else {
          this.$message.error(res.d ? res.d.msg : res.e);
        }
      });
    },
    handleChangeTop(row, val) {
      // 入参参考 XTDChangeServiceTopRequest：id、top(Boolean)、topImage、mallID
      // 置顶时传已有置顶大图（后端在未传新图时沿用已配置图，都无则报错）
      changeXtdServiceTop({
        id: row.id,
        top: val,
        topImage: val ? row.topImage || "" : "",
        mallID: this.mallId
      }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("操作成功");
          // 同一时间只允许一个分类置顶：本地更新时清理其他行
          if (val) {
            this.tableData.forEach(item => {
              item.top = item.id === row.id;
            });
          } else {
            row.top = false;
          }
        } else {
          this.$message.error(res.d ? res.d.msg : res.e);
        }
      });
    },
    handleSortData(newData) {
      // 置顶的分类永远排在第一位：拖拽后若置顶项不在首位，强制移回
      const topIdx = newData.findIndex(item => !!item.top);
      if (topIdx > 0) {
        const topItem = newData.splice(topIdx, 1)[0];
        newData.unshift(topItem);
        this.$message.warning("置顶分类须保持在第一位");
      }
      this.tableData = newData;
      const sortItems = newData.map((item, idx) => ({
        id: item.id,
        sortOrder: idx + 1
      }));
      sortXtdService({ sortItems, mallID: this.mallId }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("排序成功");
        } else {
          this.$message.error(res.d ? res.d.msg : res.e);
          this.loadList();
        }
      });
    }
  }
};
</script>

<style scoped>
.op-bar {
  margin-bottom: 12px;
}
.op-hint {
  margin-left: 12px;
  color: #999;
}
.full-width {
  width: 100%;
}
.drag-icon {
  cursor: move;
  font-size: 18px;
  color: #909399;
}
.cat-img {
  width: 60px;
  height: 60px;
  object-fit: cover;
}
.switch-label {
  margin-left: 6px;
}
.module-tag {
  margin: 2px;
}
.btn-danger {
  color: #f56c6c;
}
.form-input {
  width: 320px;
}
.upload-tip {
  color: #f56c6c;
  background-color: #fef0f0;
  padding: 6px 10px;
  border-radius: 4px;
  display: inline-block;
  margin-top: 6px;
}
.form-tip {
  margin-left: 12px;
  color: #999;
}
.module-box {
  width: 420px;
}
.module-checkbox {
  margin-right: 16px;
  margin-bottom: 6px;
}
.module-empty {
  color: #909399;
}
.module-source-tip {
  color: #909399;
  margin-top: 6px;
}
.module-source-link {
  color: #409eff;
  text-decoration: underline;
  margin: 0 4px;
}
.tip {
  font-size: 12px;
}
</style>