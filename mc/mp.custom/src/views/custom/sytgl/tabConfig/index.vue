<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <div class="tit-left">
          <span class="tit-dot"></span>
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <span class="tit-sub">配置小程序底部 Tab 及子项内容</span>
      </div>

      <div class="mg-con-box">
        <div class="toolbar">
          <div class="toolbar-left">
            <span class="toolbar-title">Tab 列表</span>
            <!-- <span class="toolbar-tip">建议图片尺寸 443×552</span> -->
          </div>
          <div class="toolbar-actions">
            <el-button size="small" type="primary" icon="el-icon-plus" @click="openTabDialog(-1)" v-if="checkPermission('SYTGLMpTabConfigSave')">新增 Tab</el-button>
            <el-button size="small" plain icon="el-icon-refresh-left" @click="resetData" v-if="checkPermission('SYTGLMpTabConfigSave')">重置</el-button>
            <el-button size="small" type="primary" :loading="saving" @click="saveData" v-if="checkPermission('SYTGLMpTabConfigSave')">保存</el-button>
          </div>
        </div>

        <el-collapse v-model="activeTabNames" class="tab-collapse">
          <el-collapse-item v-for="(tab, tabIndex) in formData.tabList" :key="tabIndex" :name="tabIndex" class="tab-item">
            <template slot="title">
              <div class="tab-head" @click.stop>
                <span class="tab-index">{{ tabIndex + 1 }}</span>
                <span class="tab-name-text flex-1" :title="tab.tabName">{{ tab.tabName || "未命名 Tab" }}</span>
                <span class="tab-count">{{ tab.itemList.length }} 个子项</span>
                <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="primary" plain icon="el-icon-edit" size="mini" title="编辑 Tab" @click.stop="openTabDialog(tabIndex)">编辑</el-button>
                <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="primary" plain icon="el-icon-top" size="mini" :disabled="tabIndex === 0" @click.stop="moveUp(tabIndex)">上移</el-button>
                <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="primary" plain icon="el-icon-bottom" size="mini" :disabled="tabIndex === formData.tabList.length - 1" @click.stop="moveDown(tabIndex)">下移</el-button>
                <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="danger" plain icon="el-icon-delete" size="mini" @click.stop="removeTab(tabIndex)">删除</el-button>
              </div>
            </template>

            <div class="tab-body">
              <div class="sub-head">
                <span class="sub-title">子项列表</span>
                <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" size="mini" type="primary" plain icon="el-icon-plus" @click="openItemDialog(tabIndex, -1)">新增子项</el-button>
              </div>

              <el-table :data="tab.itemList" size="small" class="item-table">
                <el-table-column label="图片" width="140" align="center">
                  <template slot-scope="{ row }">
                    <img v-if="row.imageUrl" :src="formatImgUrl(row.imageUrl, 443, 552)" class="item-img" />
                    <span v-else class="img-empty">未上传</span>
                  </template>
                </el-table-column>
                <el-table-column prop="title" label="主标题" min-width="120" show-overflow-tooltip></el-table-column>
                <el-table-column prop="subTitle" label="副标题" min-width="120" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <span :class="{ 'text-gray-400': !row.subTitle }">{{ row.subTitle || "-" }}</span>
                  </template>
                </el-table-column>
                <el-table-column label="跳转链接" min-width="200" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <span :class="{ 'text-gray-400': !row.link }">{{ row.link || "-" }}</span>
                  </template>
                </el-table-column>
                <el-table-column label="排序" width="180" align="center">
                  <template slot-scope="{ $index }">
                    <el-button type="primary" plain icon="el-icon-top" size="mini" :disabled="$index === 0" @click="moveItemUp(tabIndex, $index)">上移</el-button>
                    <el-button type="primary" plain icon="el-icon-bottom" size="mini" :disabled="$index === tab.itemList.length - 1" @click="moveItemDown(tabIndex, $index)">下移</el-button>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120" align="center">
                  <template slot-scope="{ $index }">
                    <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="text" size="small" @click="openItemDialog(tabIndex, $index)">编辑</el-button>
                    <el-button v-if="checkPermission('SYTGLMpTabConfigSave')" type="text" size="small" class="text-red-500" @click="removeItem(tabIndex, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-collapse-item>
        </el-collapse>

        <div v-if="!formData.tabList.length" class="empty-box">
          <i class="el-icon-folder-opened empty-icon"></i>
          <p class="empty-text">暂无数据</p>
          <p class="empty-sub">点击右上角「新增 Tab」开始配置</p>
        </div>
      </div>
    </div>

    <!-- Tab 新增/编辑弹框 -->
    <el-dialog
      :title="tabDialog.mode === 'add' ? '新增 Tab' : '编辑 Tab'"
      :visible.sync="tabDialog.visible"
      width="480px"
      v-if="tabDialog.visible"
    >
      <el-form ref="tabForm" :model="tabDialog.form" :rules="tabDialogRules" label-width="90px">
        <el-form-item label="Tab 名称" prop="tabName">
          <el-input v-model="tabDialog.form.tabName" placeholder="请输入 Tab 名称" maxlength="50" show-word-limit></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="tabDialog.visible = false">取 消</el-button>
        <el-button type="primary" @click="saveTabDialog">确 定</el-button>
      </div>
    </el-dialog>

    <!-- 子项新增/编辑弹框 -->
    <el-dialog
      :title="itemDialog.mode === 'add' ? '新增子项' : '编辑子项'"
      :visible.sync="itemDialog.visible"
      width="680px"
      v-if="itemDialog.visible"
    >
      <el-form ref="itemForm" :model="itemDialog.form" :rules="itemDialogRules" label-width="90px">
        <el-form-item label="图片" prop="imageUrl">
          <custom-upload
            :check="false"
            :ShowSty="{ width: 120, height: 150 }"
            fKey="imageUrl"
            v-model="itemDialog.form"
          ></custom-upload>
          <div class="text-xs text-gray-400 mt-1">建议 443×552</div>
        </el-form-item>
        <el-form-item label="主标题" prop="title">
          <el-input v-model="itemDialog.form.title" placeholder="请输入主标题" maxlength="50" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="副标题" prop="subTitle">
          <el-input v-model="itemDialog.form.subTitle" placeholder="请输入副标题（选填）" maxlength="100" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="跳转链接">
          <custom-system ref="itemSys" :defaultUrl="itemDialog.form.link"></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="itemDialog.visible = false">取 消</el-button>
        <el-button type="primary" :loading="itemDialog.saving" @click="saveItemDialog">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-systemV2";
import { getTabConfig, saveTabConfig } from "@/api/sytgl-api";
import { mapGetters } from "vuex";

const emptyItem = () => ({
  id: 0,
  imageUrl: "",
  title: "",
  subTitle: "",
  link: ""
});

const MAX_TAB_COUNT = 50;
const MAX_ITEM_COUNT_PER_TAB = 200;

export default {
  name: "SYTGLTabConfig",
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
      activeTabNames: [],
      formData: {
        tabList: []
      },
      originalSnapshot: null,
      tabDialog: {
        visible: false,
        mode: "add",
        tabIndex: -1,
        form: {
          tabName: ""
        }
      },
      itemDialog: {
        visible: false,
        mode: "add",
        tabIndex: -1,
        itemIndex: -1,
        saving: false,
        form: emptyItem()
      },
      tabDialogRules: {
        tabName: [
          { required: true, message: "请输入 Tab 名称", trigger: "blur" },
          { max: 50, message: "Tab 名称不能超过 50 字", trigger: "blur" }
        ]
      },
      itemDialogRules: {
        imageUrl: [{ required: true, validator: validateImageUrl, trigger: "change" }],
        title: [
          { required: true, message: "请输入主标题", trigger: "blur" },
          { max: 50, message: "主标题不能超过 50 字", trigger: "blur" }
        ],
        subTitle: [
          { max: 100, message: "副标题不能超过 100 字", trigger: "blur" }
        ]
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
      getTabConfig({ MallID: this.mallId })
        .then(res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            const list = (res.d.data || []).map(t => ({
              id: t.ID || 0,
              tabName: t.TabName || "",
              itemList: (t.ItemList || []).map(i => ({
                id: i.ID || 0,
                imageUrl: i.ImageUrl || "",
                title: i.Title || "",
                subTitle: i.SubTitle || "",
                link: i.Link || ""
              }))
            }));
            this.formData.tabList = list;
            this.originalSnapshot = JSON.parse(JSON.stringify(list));
            this.activeTabNames = list.map((_, idx) => idx);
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
        this.formData.tabList = JSON.parse(JSON.stringify(this.originalSnapshot));
        this.activeTabNames = this.formData.tabList.map((_, idx) => idx);
        this.$message.success("已重置为原始数据");
      }
    },
    removeTab(index) {
      this.formData.tabList.splice(index, 1);
    },
    moveUp(index) {
      if (index === 0) return;
      const arr = this.formData.tabList;
      const item = arr.splice(index, 1)[0];
      arr.splice(index - 1, 0, item);
    },
    moveDown(index) {
      const arr = this.formData.tabList;
      if (index === arr.length - 1) return;
      const item = arr.splice(index, 1)[0];
      arr.splice(index + 1, 0, item);
    },
    removeItem(tabIndex, itemIndex) {
      this.formData.tabList[tabIndex].itemList.splice(itemIndex, 1);
    },
    moveItemUp(tabIndex, itemIndex) {
      if (itemIndex === 0) return;
      const arr = this.formData.tabList[tabIndex].itemList;
      const item = arr.splice(itemIndex, 1)[0];
      arr.splice(itemIndex - 1, 0, item);
    },
    moveItemDown(tabIndex, itemIndex) {
      const arr = this.formData.tabList[tabIndex].itemList;
      if (itemIndex === arr.length - 1) return;
      const item = arr.splice(itemIndex, 1)[0];
      arr.splice(itemIndex + 1, 0, item);
    },
    openTabDialog(tabIndex) {
      if (tabIndex < 0 && this.formData.tabList.length >= MAX_TAB_COUNT) {
        this.$message.error(`Tab 最多添加 ${MAX_TAB_COUNT} 个`);
        return;
      }
      this.tabDialog.mode = tabIndex < 0 ? "add" : "edit";
      this.tabDialog.tabIndex = tabIndex;
      this.tabDialog.form.tabName =
        tabIndex < 0 ? "" : this.formData.tabList[tabIndex].tabName || "";
      this.tabDialog.visible = true;
    },
    saveTabDialog() {
      this.$refs.tabForm.validate(valid => {
        if (!valid) return;
        const name = this.tabDialog.form.tabName.trim();
        if (this.tabDialog.mode === "add") {
          this.formData.tabList.push({
            id: 0,
            tabName: name,
            itemList: []
          });
          this.activeTabNames.push(this.formData.tabList.length - 1);
        } else {
          this.formData.tabList[this.tabDialog.tabIndex].tabName = name;
        }
        this.tabDialog.visible = false;
      });
    },
    openItemDialog(tabIndex, itemIndex) {
      if (itemIndex < 0 && this.formData.tabList[tabIndex].itemList.length >= MAX_ITEM_COUNT_PER_TAB) {
        this.$message.error(`单个 Tab 下子项最多添加 ${MAX_ITEM_COUNT_PER_TAB} 个`);
        return;
      }
      this.itemDialog.mode = itemIndex < 0 ? "add" : "edit";
      this.itemDialog.tabIndex = tabIndex;
      this.itemDialog.itemIndex = itemIndex;
      const source =
        itemIndex < 0 ? emptyItem() : this.formData.tabList[tabIndex].itemList[itemIndex];
      this.itemDialog.form = Object.assign(emptyItem(), source);
      this.itemDialog.visible = true;
    },
    saveItemDialog() {
      this.$refs.itemForm.validate(async valid => {
        if (!valid) return;
        const sysRaw = this.$refs.itemSys.getData();
        if (sysRaw.CmsType == 2 && !(sysRaw.Url && sysRaw.Url.trim())) {
          this.$message.error("已选择自定义链接，请填写链接地址");
          return;
        }
        this.itemDialog.saving = true;
        try {
          const sysData = await this.$refs.itemSys.getSysfunctionData();
          if (!sysData) {
            return; // 组件内已提示「获取链接失败」
          }
          const form = {
            id: this.itemDialog.form.id || 0,
            imageUrl: this.itemDialog.form.imageUrl,
            title: this.itemDialog.form.title.trim(),
            subTitle: this.itemDialog.form.subTitle || "",
            link: sysData.Url || ""
          };
          const itemList = this.formData.tabList[this.itemDialog.tabIndex].itemList;
          if (this.itemDialog.mode === "add") {
            itemList.push(form);
          } else {
            this.$set(itemList, this.itemDialog.itemIndex, form);
          }
          this.itemDialog.visible = false;
        } finally {
          this.itemDialog.saving = false;
        }
      });
    },
    validate() {
      if (!this.formData.tabList.length) {
        this.$message.error("至少配置一个 Tab");
        return false;
      }
      for (let i = 0; i < this.formData.tabList.length; i++) {
        const tab = this.formData.tabList[i];
        if (!tab.tabName || !tab.tabName.trim()) {
          this.$message.error(`第 ${i + 1} 个 Tab 名称不能为空`);
          return false;
        }
        if (tab.tabName.trim().length > 50) {
          this.$message.error(`第 ${i + 1} 个 Tab 名称不能超过 50 字`);
          return false;
        }
        for (let j = 0; j < tab.itemList.length; j++) {
          const item = tab.itemList[j];
          if (!item.imageUrl || !item.imageUrl.trim()) {
            this.$message.error(`第 ${i + 1} 个 Tab 下第 ${j + 1} 个子项图片不能为空`);
            return false;
          }
          if (!item.title || !item.title.trim()) {
            this.$message.error(`第 ${i + 1} 个 Tab 下第 ${j + 1} 个子项标题不能为空`);
            return false;
          }
          if (item.title.trim().length > 50) {
            this.$message.error(`第 ${i + 1} 个 Tab 下第 ${j + 1} 个子项标题不能超过 50 字`);
            return false;
          }
          if (item.subTitle && item.subTitle.trim().length > 100) {
            this.$message.error(`第 ${i + 1} 个 Tab 下第 ${j + 1} 个子项副标题不能超过 100 字`);
            return false;
          }
        }
      }
      return true;
    },
    saveData() {
      if (!this.validate()) return;
      this.saving = true;
      const payload = {
        MallID: this.mallId,
        TabList: this.formData.tabList.map(t => ({
          ID: t.id || 0,
          TabName: t.tabName,
          ItemList: t.itemList.map(i => ({
            ID: i.id || 0,
            ImageUrl: i.imageUrl,
            Title: i.title,
            SubTitle: i.subTitle || "",
            Link: i.link || ""
          }))
        }))
      };
      saveTabConfig(payload)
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

/* 折叠面板 */
.tab-collapse {
  border: none;
}
.tab-collapse ::v-deep .el-collapse-item {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  margin-bottom: 12px;
  overflow: hidden;
  transition: box-shadow 0.2s;
}
.tab-collapse ::v-deep .el-collapse-item:hover {
  box-shadow: 0 2px 8px rgba(0, 21, 41, 0.08);
}
.tab-collapse ::v-deep .el-collapse-item__header {
  height: 52px;
  line-height: 52px;
  padding: 0 16px;
  background: #fafafa;
  border-bottom: 1px solid transparent;
}
.tab-collapse ::v-deep .el-collapse-item__header.is-active {
  border-bottom-color: #ebeef5;
  background: #f5f7fa;
}
.tab-collapse ::v-deep .el-collapse-item__wrap {
  border-bottom: none;
}
.tab-collapse ::v-deep .el-collapse-item__content {
  padding-bottom: 0;
}
.tab-head {
  display: flex;
  align-items: center;
  gap: 10px;
  width: 100%;
}
.tab-index {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 22px;
  height: 22px;
  border-radius: 50%;
  background: #409eff;
  color: #fff;
  font-size: 12px;
  font-weight: 600;
  flex-shrink: 0;
}
.tab-name-text {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.tab-count {
  font-size: 12px;
  color: #909399;
  flex-shrink: 0;
}
.tab-body {
  padding: 16px;
}
.sub-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}
.sub-title {
  font-size: 13px;
  font-weight: 600;
  color: #606266;
  padding-left: 8px;
  border-left: 3px solid #409eff;
}
.item-table ::v-deep .el-table__header th {
  background: #f5f7fa;
  color: #606266;
  font-weight: 600;
}
.item-img {
  width: 88px;
  height: 110px;
  object-fit: cover;
  display: block;
  margin: 0 auto;
  border-radius: 6px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.12);
  transition: transform 0.2s;
}
.item-img:hover {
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