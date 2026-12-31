<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :model="formData" label-width="0px">
          <el-card class="box-card" shadow="never" style="margin-bottom: 20px">
            <div slot="header" class="card-header">
              <span class="card-title">Tab菜单配置</span>
              <el-button type="primary" size="small" @click="editTab('添加Tab', -1)"
                >添加</el-button
              >
            </div>
            <el-table :data="formData.Tabs" border>
              <el-table-column prop="Code" label="Code" width="200"> </el-table-column>
              <el-table-column prop="Name" label="名称">
                <template slot-scope="{ row }">
                  <el-input v-model="row.Name" placeholder="请输入名称"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="IsShow" label="显示" width="120">
                <template slot-scope="{ row }">
                  <el-switch v-model="row.IsShow"></el-switch>
                </template>
              </el-table-column>
              <el-table-column label="位置顺序" width="140">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.Tabs)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.Tabs.length - 1"
                    @click="moveDownFuncItem($index, formData.Tabs)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="140">
                <template slot-scope="{ $index }">
                  <!-- <el-button type="text" size="small" @click="editTab('编辑Tab', $index, row)"
                    >编辑</el-button
                  > -->
                  <el-button type="text" size="small" @click="formData.Tabs.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-card>

          <el-card class="box-card" shadow="never" style="margin-bottom: 20px">
            <div slot="header" class="card-header">
              <span class="card-title">底部金刚位配置</span>
              <el-button type="primary" size="small" @click="editKingKong('添加', -1)"
                >添加</el-button
              >
            </div>
            <el-table :data="formData.KingKong" border>
              <el-table-column prop="Photo" label="图片" width="200">
                <template slot-scope="{ row }">
                  <img v-if="row.Photo" :src="formatImgUrl(row.Photo, 0, 0)" style="width: 60px" />
                  <span v-else>-</span>
                </template>
              </el-table-column>
              <el-table-column prop="Url" label="链接">
                <template slot-scope="{ row }">
                  {{ row.Url }}
                </template>
              </el-table-column>
              <el-table-column label="位置顺序" width="140">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.KingKong)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.KingKong.length - 1"
                    @click="moveDownFuncItem($index, formData.KingKong)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="140">
                <template slot-scope="{ $index }">
                  <el-button
                    type="text"
                    size="small"
                    @click="editKingKong('编辑金刚位', $index, formData.KingKong[$index])"
                    >编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.KingKong.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-card>

          <el-card class="box-card" shadow="never" style="margin-bottom: 20px">
            <div slot="header" class="card-header">
              <span class="card-title">社区巴士配置</span>
            </div>

            <quill-editor
              ref="busEditor"
              :value="busConfig.Content"
              :height="300"
              toolbarMode="4"
              placeholder="请输入社区巴士富文本内容"
              @input="onBusContentChange"
            ></quill-editor>
          </el-card>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            <el-button size="medium" type="primary" @click="getConfig">取消</el-button>
          </el-form-item>
        </el-form>
      </div>

      <el-dialog
        :visible.sync="tabDialogVisible"
        :title="editTabData.dialogTitle"
        v-if="tabDialogVisible"
        width="600px"
      >
        <el-form :model="editTabData" label-position="right" label-width="120px" ref="editTabData">
          <el-form-item
            label="Code："
            prop="Code"
            :rules="[{ required: true, message: '请选择Code', trigger: 'change' }]"
          >
            <el-select v-model="editTabData.Code" placeholder="请选择Code" style="width: 320px">
              <el-option
                v-for="item in codeOptions"
                :key="item"
                :label="item"
                :value="item"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item
            label="名称："
            prop="Name"
            :rules="[{ required: true, message: '请输入名称', trigger: 'blur' }]"
          >
            <el-input
              v-model="editTabData.Name"
              placeholder="请输入名称"
              style="width: 320px"
            ></el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveTab()">保存</el-button>
            <el-button size="small" @click="tabDialogVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>

      <el-dialog
        :visible.sync="kingKongDialogVisible"
        :title="editKingKongData.dialogTitle"
        v-if="kingKongDialogVisible"
        width="600px"
      >
        <el-form
          :model="editKingKongData"
          label-position="right"
          label-width="120px"
          ref="editKingKongData"
        >
          <el-form-item
            label="图片："
            prop="Photo"
            :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
          >
            <custom-upload
              :check="false"
              :ShowSty="{ width: 196, height: 214 }"
              fKey="Photo"
              v-model="editKingKongData"
            ></custom-upload>
          </el-form-item>
          <el-form-item label="链接：" prop="Url">
            <!-- <custom-system
              ref="editKingKongSys"
              :sysId="editKingKongData.SystemId"
              v-model="editKingKongData.SystemId"
            ></custom-system> -->
            <el-input
              v-model="editKingKongData.Url"
              placeholder="请输入名称"
            ></el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveKingKong()">保存</el-button>
            <el-button size="small" @click="kingKongDialogVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import quillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { updateParkHomeConfig, getParkHomeConfig, getCommunityBusConfig, updateCommunityBusConfig } from "@/api/xtd-api";

const DEFAULT_TABS = [
  { Code: 1, Name: "车牌缴费", IsShow: true },
  { Code: 2, Name: "找停车场", IsShow: true },
  { Code: 3, Name: "社区巴士", IsShow: false },
  { Code: 4, Name: "船运信息", IsShow: false }
];

export default {
  components: { customUpload, quillEditor },
  data() {
    return {
      loading: false,
      formData: {
        Tabs: [],
        KingKong: []
      },
      codeOptions: [1, 2, 3, 4],
      tabDialogVisible: false,
      kingKongDialogVisible: false,
      editTabData: {},
      editKingKongData: {},
      busConfig: {
        Content: ""
      },
      busConfigOriginal: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
    this.getBusConfig();
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    moveUpFuncItem(index, data) {
      data[index] = data.splice(index - 1, 1, data[index])[0];
    },
    moveDownFuncItem(index, data) {
      data[index] = data.splice(index + 1, 1, data[index])[0];
    },
    editTab(dialogTitle, index, row) {
      if (index < 0) {
        row = { Code: "", Name: "", IsShow: true };
      }
      this.editTabData = this._.cloneDeep({ ...row, dialogTitle, Index: index });
      this.tabDialogVisible = true;
    },
    saveTab() {
      this.$refs.editTabData.validate(async valid => {
        if (!valid) return;
        const duplicate = this.formData.Tabs.some(
          (t, i) => t.Code === this.editTabData.Code && i !== this.editTabData.Index
        );
        if (duplicate) {
          this.$message.error("该Code已存在，请勿重复添加");
          return;
        }
        const item = {
          Code: this.editTabData.Code,
          Name: this.editTabData.Name,
          IsShow: this.editTabData.IsShow !== false
        };
        if (this.editTabData.Index > -1) {
          this.$set(this.formData.Tabs, `${this.editTabData.Index}`, item);
        } else {
          this.formData.Tabs.push(item);
        }
        this.tabDialogVisible = false;
      });
    },
    editKingKong(dialogTitle, index, row) {
      if (index < 0) {
        row = { Photo: "", Url: "" };
      }
      this.editKingKongData = this._.cloneDeep({ ...row, dialogTitle, Index: index });
      this.kingKongDialogVisible = true;
    },
    saveKingKong() {
      this.$refs.editKingKongData.validate(async valid => {
        if (!valid) return;
        // const sysData = await this.$refs.editKingKongSys.getSysfunctionData();
        // this.editKingKongData.Url = sysData.Url;
        // this.editKingKongData.SystemId = sysData.SysId;
        // this.editKingKongData.SystemDesc = sysData.ResDesc;
        const item = {
          Photo: this.editKingKongData.Photo,
          Url: this.editKingKongData.Url
        };
        if (this.editKingKongData.Index > -1) {
          this.$set(this.formData.KingKong, `${this.editKingKongData.Index}`, item);
        } else {
          this.formData.KingKong.push(item);
        }
        this.kingKongDialogVisible = false;
      });
    },
    getConfig() {
      this.loading = true;
      getParkHomeConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              const content = JSON.parse(res.d.data);
              this.formData = this._.cloneDeep({
                Tabs: content.Tabs && content.Tabs.length ? content.Tabs : DEFAULT_TABS,
                KingKong: content.KingKong || []
              });
            } else {
              this.formData = this._.cloneDeep({ Tabs: DEFAULT_TABS, KingKong: [] });
            }
            this.loading = false;
          } else {
            this.loading = false;
            this.$message.error(res.d.msg);
          }
        } else {
          this.loading = false;
          this.$message.error(res.m);
        }
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (!valid) return;
        this.formData.Tabs.forEach((t, i) => (t.Sort = i));
        this.formData.KingKong.forEach((k, i) => (k.Sort = i));
        updateParkHomeConfig({
          MallID: this.mallId,
          ComponentContent: JSON.stringify(this.formData)
        }).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              // 如果社区巴士内容有变化，同步保存
              if (this.busConfig.Content !== this.busConfigOriginal) {
                this.saveBusConfig();
              }
              this.$message.success("保存成功");
              this.getConfig();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        });
      });
    },
    getBusConfig() {
      getCommunityBusConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              const content = JSON.parse(res.d.data);
              this.busConfig = this._.cloneDeep({
                Content: content.Content || ""
              });
              this.busConfigOriginal = this.busConfig.Content;
            } else {
              this.busConfig = { Content: "" };
              this.busConfigOriginal = "";
            }
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    onBusContentChange(html) {
      this.busConfig.Content = html || "";
    },
    saveBusConfig() {
      updateCommunityBusConfig({
        MallID: this.mallId,
        ComponentContent: JSON.stringify(this.busConfig)
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.busConfigOriginal = this.busConfig.Content;
            this.$message.success("社区巴士配置保存成功");
            this.getBusConfig();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.box-card {
  ::v-deep .el-card__header {
    padding: 12px 20px;
    background-color: #fafafa;
  }
  .card-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }
  .card-title {
    font-size: 16px;
    font-weight: 600;
    color: #333;
  }
}
</style>
