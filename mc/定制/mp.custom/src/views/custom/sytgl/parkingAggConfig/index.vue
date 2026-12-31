<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <div class="tit-left">
          <span class="tit-dot"></span>
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <span class="tit-sub">配置车场聚合页的图片与跳转</span>
      </div>

      <div class="mg-con-box">
        <div class="toolbar">
          <div class="toolbar-left">
            <span class="toolbar-title">配置列表</span>
            <!-- <span class="toolbar-tip">建议图片尺寸 668×260</span> -->
          </div>
          <div class="toolbar-actions">
            <el-button size="small" type="primary" icon="el-icon-plus" @click="openRowDialog(-1)" v-if="checkPermission('SYTGLMpParkingAggSave')">新增</el-button>
            <el-button size="small" plain icon="el-icon-refresh-left" @click="resetData" v-if="checkPermission('SYTGLMpParkingAggSave')">重置</el-button>
            <el-button size="small" type="primary" :loading="saving" @click="saveData" v-if="checkPermission('SYTGLMpParkingAggSave')">保存</el-button>
          </div>
        </div>

        <el-table :data="formData.configList" size="small" class="row-table">
          <el-table-column label="图片" width="200" align="center">
            <template slot-scope="{ row }">
              <img v-if="row.imageUrl" :src="formatImgUrl(row.imageUrl, 668, 260)" class="row-img" />
              <span v-else class="img-empty">未上传</span>
            </template>
          </el-table-column>
          <el-table-column label="跳转链接" min-width="280" show-overflow-tooltip>
            <template slot-scope="{ row }">
              <span :class="{ 'text-gray-400': !row.link }">{{ row.link || "-" }}</span>
            </template>
          </el-table-column>
          <el-table-column label="排序" width="180" align="center">
            <template slot-scope="{ $index }">
              <el-button
                type="primary"
                plain
                icon="el-icon-top"
                size="mini"
                :disabled="$index === 0"
                @click="moveUp($index)"
              >上移</el-button>
              <el-button
                type="primary"
                plain
                icon="el-icon-bottom"
                size="mini"
                :disabled="$index === formData.configList.length - 1"
                @click="moveDown($index)"
              >下移</el-button>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120" align="center">
            <template slot-scope="{ $index }">
              <el-button v-if="checkPermission('SYTGLMpParkingAggSave')" type="text" size="small" @click="openRowDialog($index)">编辑</el-button>
              <el-button v-if="checkPermission('SYTGLMpParkingAggSave')" type="text" size="small" class="text-red-500" @click="removeRow($index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div v-if="!formData.configList.length" class="empty-box">
          <i class="el-icon-folder-opened empty-icon"></i>
          <p class="empty-text">暂无数据</p>
          <p class="empty-sub">点击右上角「新增」开始配置</p>
        </div>
      </div>
    </div>

    <!-- 新增/编辑弹框 -->
    <el-dialog
      :title="rowDialog.mode === 'add' ? '新增配置' : '编辑配置'"
      :visible.sync="rowDialog.visible"
      width="680px"
      v-if="rowDialog.visible"
    >
      <el-form ref="rowForm" :model="rowDialog.form" :rules="rowDialogRules" label-width="90px">
        <el-form-item label="图片" prop="imageUrl">
          <custom-upload
            :check="false"
            :ShowSty="{ width: 160, height: 62 }"
            fKey="imageUrl"
            v-model="rowDialog.form"
          ></custom-upload>
          <div class="text-xs text-gray-400 mt-1">建议 668×260</div>
        </el-form-item>
        <el-form-item label="跳转链接">
          <custom-system ref="rowSys" :defaultUrl="rowDialog.form.link"></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="rowDialog.visible = false">取 消</el-button>
        <el-button type="primary" :loading="rowDialog.saving" @click="saveRowDialog">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-systemV2";
import { getParkingAggConfig, saveParkingAggConfig } from "@/api/sytgl-api";
import { mapGetters } from "vuex";

const emptyRow = () => ({
  id: 0,
  imageUrl: "",
  link: ""
});

const MAX_PARKING_AGG_COUNT = 50;

export default {
  name: "SYTGLParkingAggConfig",
  components: { customUpload, customSystem },
  data() {
    const validateImageUrl = (rule, value, callback) => {
      if (!value || !String(value).trim()) {
        callback(new Error("请上传图片"));
      } else {
        callback();
      }
    };
    return {
      loading: false,
      saving: false,
      formData: {
        configList: []
      },
      originalSnapshot: null,
      rowDialog: {
        visible: false,
        mode: "add",
        index: -1,
        saving: false,
        form: emptyRow()
      },
      rowDialogRules: {
        imageUrl: [{ required: true, validator: validateImageUrl, trigger: "change" }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.fetchData();
  },
  methods: {
    fetchData() {
      this.loading = true;
      getParkingAggConfig({ MallID: this.mallId })
        .then(res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            const list = (res.d.data || []).map(c => ({
              id: c.ID || 0,
              imageUrl: c.ImageUrl || "",
              link: c.Link || ""
            }));
            this.formData.configList = list;
            this.originalSnapshot = JSON.parse(JSON.stringify(list));
          } else {
            this.$message.error((res.d && res.d.msg) || res.e || "查询失败");
          }
        })
        .finally(() => {
          this.loading = false;
        });
    },
    resetData() {
      if (this.originalSnapshot) {
        this.formData.configList = JSON.parse(JSON.stringify(this.originalSnapshot));
        this.$message.success("已重置为原始数据");
      }
    },
    removeRow(index) {
      this.formData.configList.splice(index, 1);
    },
    moveUp(index) {
      if (index === 0) return;
      const arr = this.formData.configList;
      const item = arr.splice(index, 1)[0];
      arr.splice(index - 1, 0, item);
    },
    moveDown(index) {
      const arr = this.formData.configList;
      if (index === arr.length - 1) return;
      const item = arr.splice(index, 1)[0];
      arr.splice(index + 1, 0, item);
    },
    openRowDialog(index) {
      if (index < 0 && this.formData.configList.length >= MAX_PARKING_AGG_COUNT) {
        this.$message.error(`车场配置最多添加 ${MAX_PARKING_AGG_COUNT} 个`);
        return;
      }
      this.rowDialog.mode = index < 0 ? "add" : "edit";
      this.rowDialog.index = index;
      const source = index < 0 ? emptyRow() : this.formData.configList[index];
      this.rowDialog.form = Object.assign(emptyRow(), source);
      this.rowDialog.visible = true;
    },
    saveRowDialog() {
      this.$refs.rowForm.validate(async valid => {
        if (!valid) return;
        const sysRaw = this.$refs.rowSys.getData();
        if (sysRaw.CmsType == 2 && !(sysRaw.Url && sysRaw.Url.trim())) {
          this.$message.error("已选择自定义链接，请填写链接地址");
          return;
        }
        this.rowDialog.saving = true;
        try {
          const sysData = await this.$refs.rowSys.getSysfunctionData();
          if (!sysData) {
            return; // 组件内已提示「获取链接失败」
          }
          const form = {
            id: this.rowDialog.form.id || 0,
            imageUrl: this.rowDialog.form.imageUrl,
            link: sysData.Url || ""
          };
          if (this.rowDialog.mode === "add") {
            this.formData.configList.push(form);
          } else {
            this.$set(this.formData.configList, this.rowDialog.index, form);
          }
          this.rowDialog.visible = false;
        } finally {
          this.rowDialog.saving = false;
        }
      });
    },
    validate() {
      for (let i = 0; i < this.formData.configList.length; i++) {
        const row = this.formData.configList[i];
        if (!row.imageUrl || !row.imageUrl.trim()) {
          this.$message.error(`第 ${i + 1} 行图片不能为空`);
          return false;
        }
      }
      return true;
    },
    saveData() {
      if (!this.validate()) return;
      this.saving = true;
      const payload = {
        MallID: this.mallId,
        ConfigList: this.formData.configList.map(c => ({
          ID: c.id || 0,
          ImageUrl: c.imageUrl,
          Link: c.link || ""
        }))
      };
      saveParkingAggConfig(payload)
        .then(res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            this.$message.success("保存成功");
            this.fetchData();
          } else {
            const bizCode = res.d && res.d.bizCode;
            const msg = (res.d && res.d.msg) || res.e || "保存失败";
            if (bizCode === 1201) {
              this.$confirm(msg, "数据已变更", {
                confirmButtonText: "重置",
                cancelButtonText: "取消",
                type: "warning"
              }).then(() => {
                this.fetchData();
              });
            } else {
              this.$message.error(msg);
            }
          }
        })
        .finally(() => {
          this.saving = false;
        });
    }
  }
};
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 80px);
}
.mg-box {
  background: #fff;
  padding: 20px 24px;
  border-radius: 8px;
  box-shadow: 0 1px 4px rgba(0, 21, 41, 0.06);
}
.mg-tit-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 0 16px 0;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 20px;
}
.tit-left {
  display: flex;
  align-items: center;
  gap: 10px;
}
.tit-dot {
  width: 4px;
  height: 18px;
  border-radius: 2px;
  background: linear-gradient(180deg, #409eff, #66b1ff);
}
.mg-tit-bar h1 {
  font-size: 17px;
  font-weight: 600;
  color: #303133;
  margin: 0;
}
.tit-sub {
  font-size: 12px;
  color: #909399;
}
.mg-con-box {
  padding-top: 4px;
}
.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}
.toolbar-left {
  display: flex;
  align-items: baseline;
  gap: 10px;
}
.toolbar-title {
  font-size: 15px;
  font-weight: 600;
  color: #303133;
}
.toolbar-tip {
  font-size: 12px;
  color: #909399;
}
.toolbar-actions {
  display: flex;
  gap: 8px;
}
.row-table ::v-deep .el-table__header th {
  background: #f5f7fa;
  color: #606266;
  font-weight: 600;
}
.row-img {
  width: 160px;
  height: 62px;
  object-fit: cover;
  display: block;
  margin: 0 auto;
  border-radius: 6px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.12);
  transition: transform 0.2s;
}
.row-img:hover {
  transform: scale(1.04);
}
.img-empty {
  font-size: 12px;
  color: #c0c4cc;
}

/* 空状态 */
.empty-box {
  text-align: center;
  padding: 60px 0;
}
.empty-icon {
  font-size: 56px;
  color: #dcdfe6;
}
.empty-text {
  margin: 16px 0 4px;
  font-size: 15px;
  color: #606266;
}
.empty-sub {
  font-size: 12px;
  color: #909399;
}
</style>