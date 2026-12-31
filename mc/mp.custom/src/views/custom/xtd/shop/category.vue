<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :ResetFun="resetFun"
        :SearchFun="getCategoryList"
        rowkey="CategoryID"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="一级业态名称">
                  <el-input
                    placeholder="请输入一级业态名称"
                    v-model="searchData.CategoryName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-upload
            class="upload-demo"
            ref="uploadCategoryValueServicesExcel"
            accept=".xls,.xlsx"
            action=""
            :multiple="false"
            :on-change="handleImportValueServicesChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
            style="display:inline-block;margin-right:8px;"
          >
            <el-button slot="trigger" plain size="small" type="primary" :loading="importLoading">
              批量导入增值服务
            </el-button>
          </el-upload>
          <el-link type="danger" disabled style="color:#f56c6c;margin-left:6px;">
            一级业态由
          </el-link>
          <el-link type="primary" @click="handleGoCategoryConfig" style="margin: 0 4px;">
            业态配置
          </el-link>
          <el-link type="danger" disabled style="color:#f56c6c;">
            维护，此处仅可编辑各一级业态下的增值服务清单；导入 Excel 表头必须为：一级业态ID、增值服务（多个用英文逗号隔开）
          </el-link>
        </template>

        <template #TableContent>
          <el-table-column prop="CategoryID" label="一级业态ID" min-width="120"></el-table-column>
          <el-table-column prop="CategoryName" label="一级业态名称" min-width="160"></el-table-column>
          <el-table-column prop="ShopCount" label="商户数量" min-width="100" align="center"></el-table-column>
          <el-table-column label="增值服务清单" min-width="320">
            <template slot-scope="{ row }">
              <template v-if="row.ValueServices && row.ValueServices.length">
                <el-tag
                  v-for="(tag, idx) in row.ValueServices"
                  :key="idx"
                  size="small"
                  style="margin-right: 4px; margin-bottom: 4px;"
                >{{ tag }}</el-tag>
              </template>
              <span v-else style="color: #999;">暂无</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" width="140">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="openEdit(row)">编辑增值服务</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog
      :title="'编辑增值服务 - ' + (editRow.CategoryName || '')"
      :visible.sync="dialogVisible"
      width="560px"
      :close-on-click-modal="false"
      @closed="resetDialog"
    >
      <el-form label-width="120px" size="small">
        <el-form-item label="一级业态">
          <span>{{ editRow.CategoryName }}（ID：{{ editRow.CategoryID }}）</span>
        </el-form-item>
        <el-form-item label="增值服务">
          <div>
            <el-tag
              v-for="(tag, idx) in editValueServices"
              :key="idx"
              closable
              :disable-transitions="false"
              style="margin-right: 6px; margin-bottom: 6px;"
              @close="handleRemoveTag(idx)"
            >{{ tag }}</el-tag>
            <el-input
              v-if="inputVisible"
              ref="tagInput"
              v-model="inputValue"
              size="small"
              style="width: 140px; vertical-align: bottom;"
              @keyup.enter.native="handleInputConfirm"
              @blur="handleInputConfirm"
            ></el-input>
            <el-button
              v-else
              size="small"
              @click="showInput"
            >+ 新增</el-button>
          </div>
          <div style="color: #999; font-size: 12px; margin-top: 6px;">
            回车确认，点击标签右侧 x 移除。
          </div>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="dialogVisible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="saving" @click="submitEdit">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import { getShopCategoryList, updateShopCategory, importShopCategoryValueServices } from "@/api/xtd-api";
import { uploadFile } from "@/utils";

export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        CategoryName: null
      },
      importLoading: false,
      dialogVisible: false,
      saving: false,
      editRow: {},
      editValueServices: [],
      inputVisible: false,
      inputValue: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created() {
    this.searchData.MallID = this.mallId;
  },
  methods: {
    getCategoryList(params) {
      return getShopCategoryList(params);
    },

    handleGoCategoryConfig() {
      const url = `${process.env.VUE_APP_MPHost}/MallCategory/List/?mallID=${this.mallId}&groupID=4`;
      window.open(url);
    },

    handleImportValueServicesChange(file) {
      if (!file) return;
      const raw = file.raw;
      const fileName = (raw && raw.name) || file.name || "";
      const uploadRef = "uploadCategoryValueServicesExcel";
      const clearUpload = () => {
        if (this.$refs[uploadRef] && this.$refs[uploadRef].clearFiles) {
          this.$refs[uploadRef].clearFiles();
        }
      };
      if (!/\.(xls|xlsx)$/i.test(fileName)) {
        this.$message.error("请上传 Excel 文件");
        clearUpload();
        return;
      }
      this.importLoading = true;
      uploadFile({ file: raw })
        .then(res => {
          if (res && res.m == 1 && res.d) {
            importShopCategoryValueServices({
              MallID: this.mallId,
              FileUrl: res.d,
              FileName: fileName
            })
              .then(response => {
                if (response.m == 1 && response.d && response.d.bizCode == 1) {
                  this.$message.success("批量导入增值服务任务已提交");
                  this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
                } else {
                  this.$message.error((response.d && response.d.msg) || "批量导入失败");
                }
              })
              .catch(() => {
                this.$message.error("网络异常，请稍后重试");
              })
              .finally(() => {
                this.importLoading = false;
                clearUpload();
              });
          } else {
            this.importLoading = false;
            this.$message.error((res && res.e) || "上传文件失败");
            clearUpload();
          }
        })
        .catch(() => {
          this.importLoading = false;
          this.$message.error("上传文件失败");
          clearUpload();
        });
    },

    resetFun() {
      this.searchData = {
        MallID: this.mallId,
        CategoryName: null
      };
    },
    openEdit(row) {
      this.editRow = { ...row };
      this.editValueServices = Array.isArray(row.ValueServices) ? [...row.ValueServices] : [];
      this.inputVisible = false;
      this.inputValue = "";
      this.dialogVisible = true;
    },
    resetDialog() {
      this.editRow = {};
      this.editValueServices = [];
      this.inputVisible = false;
      this.inputValue = "";
    },
    handleRemoveTag(idx) {
      this.editValueServices.splice(idx, 1);
    },
    showInput() {
      this.inputVisible = true;
      this.$nextTick(() => {
        if (this.$refs.tagInput && this.$refs.tagInput.$refs.input) {
          this.$refs.tagInput.$refs.input.focus();
        }
      });
    },
    handleInputConfirm() {
      const value = (this.inputValue || "").trim();
      if (value) {
        if (this.editValueServices.indexOf(value) === -1) {
          this.editValueServices.push(value);
        } else {
          this.$message.warning("该增值服务已存在");
        }
      }
      this.inputVisible = false;
      this.inputValue = "";
    },
    submitEdit() {
      if (!this.editRow.CategoryID) {
        this.$message.error("一级业态ID不能为空");
        return;
      }
      this.saving = true;
      updateShopCategory({
        MallID: this.mallId,
        CategoryID: this.editRow.CategoryID,
        ValueServices: this.editValueServices
      })
        .then(response => {
          if (response.m == 1 && response.d && response.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.dialogVisible = false;
            this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
          } else {
            this.$message.error((response.d && response.d.msg) || "保存失败");
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        })
        .finally(() => {
          this.saving = false;
        });
    }
  }
};
</script>

<style lang="scss" scoped>
.el-select {
  width: 100%;
}
</style>