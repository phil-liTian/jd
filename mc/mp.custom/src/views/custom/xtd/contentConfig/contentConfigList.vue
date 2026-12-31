<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 查询区 -->
        <div class="mg-search-box">
          <el-form ref="searchForm" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="一级分类名称">
                  <el-input
                    v-model="searchData.FirstName"
                    clearable
                    placeholder="请输入名称"
                    class="w-400"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    class="w-400"
                    v-model="searchData.Status"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option label="启用" :value="1"></el-option>
                    <el-option label="禁用" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <!-- 操作区 -->
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="openAddDialog"
            >新增内容配置</el-button
          >
        </div>
        <!-- 表格 -->
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" stripe style="width: 100%">
            <el-table-column prop="ID" label="ID" width="80" align="center"></el-table-column>
            <!-- <el-table-column prop="Rank" label="排序" width="80" align="center"></el-table-column> -->
            <el-table-column prop="FirstName" label="一级分类名称"></el-table-column>
            <el-table-column label="一级图片">
              <template slot-scope="{ row }">
                <el-image
                  v-if="row.FirstImage"
                  :src="formatImgUrl(row.FirstImage)"
                  class="thumb-img"
                  fit="cover"
                ></el-image>
              </template>
            </el-table-column>
            <el-table-column label="展示形式">
              <template slot-scope="{ row }">
                {{ displayTypeEnum[row.DisplayType] || "-" }}
              </template>
            </el-table-column>
            <el-table-column label="二级分类">
              <template slot-scope="{ row }">
                {{ (row.Modules || []).length + " 个" }}
              </template>
            </el-table-column>
            <el-table-column label="状态">
              <template slot-scope="{ row }">
                <span :class="row.Status === 1 ? 'status-on' : 'status-off'">
                  {{ statusEnum[row.Status] }}
                </span>
              </template>
            </el-table-column>
            <el-table-column label="修改人/修改时间">
              <template slot-scope="{ row }">
                {{
                  `${row.Updator || "-"}/${
                    row.UpdateTime ? $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") : "-"
                  }`
                }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="260" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editRow(row)">编辑</el-button>
                <el-button type="text" size="small" @click="copyLink(row)">复制链接</el-button>
                <!-- <el-button
                  type="text"
                  size="small"
                  v-if="row.Status === 0"
                  @click="toggleStatus(row, 1)"
                  >启用</el-button
                > -->
                <!-- <el-button
                  type="text"
                  size="small"
                  v-if="row.Status === 1"
                  @click="toggleStatus(row, 0)"
                  >禁用</el-button
                > -->
                <el-button type="text" size="small" @click="deleteRow(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <!-- 分页 -->
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <!-- 新增/编辑弹窗 -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="800px"
      :close-on-click-modal="false"
      @close="resetDialogForm"
    >
      <el-form ref="dialogForm" :model="dialogForm" :rules="dialogRules" label-width="120px">
        <el-form-item label="一级分类名称" prop="FirstName">
          <el-input
            v-model="dialogForm.FirstName"
            placeholder="请输入一级分类名称"
            class="w-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="一级图片" prop="FirstImage">
          <custom-upload
            :height="200"
            :width="200"
            :check="false"
            :ShowSty="{ width: 120, height: 120 }"
            fKey="FirstImage"
            v-model="dialogForm"
          ></custom-upload>
          <!-- <div class="upload-tip">建议尺寸 200x200</div> -->
        </el-form-item>
        <el-form-item label="展示形式" prop="DisplayType">
          <el-select v-model="dialogForm.DisplayType" placeholder="请选择" clearable class="w-400">
            <el-option
              v-for="(label, val) in displayTypeEnum"
              :key="val"
              :label="label"
              :value="Number(val)"
            ></el-option>
          </el-select>
        </el-form-item>
        <!-- <el-form-item label="排序" prop="Rank">
          <el-input
            v-model="dialogForm.Rank"
            type="number"
            placeholder="数字，升序"
            class="w-400"
          ></el-input>
        </el-form-item> -->
        <el-form-item label="二级分类">
          <div class="mb-8" style="margin-bottom: 15px;">
            <el-button size="small" type="primary" plain @click="openSecondCategoryDialog"
              >添加二级分类</el-button
            >
          </div>
          <el-table :data="dialogForm.Modules" border style="width: 100%">
            <el-table-column prop="Name" label="名称"></el-table-column>
            <el-table-column label="图片（选填）">
              <template slot-scope="{ row }">
                <custom-upload
                  :height="120"
                  :width="120"
                  :check="false"
                  :ShowSty="{ width: 80, height: 80 }"
                  fKey="Image"
                  v-model="row"
                ></custom-upload>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="80">
              <template slot-scope="{ $index }">
                <el-button type="text" size="small" @click="removeModule($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="submitting" @click="submitDialog">保 存</el-button>
      </span>
    </el-dialog>
    <!-- 二级分类选择弹窗 -->
    <select-second-category
      :visible.sync="secondCategoryVisible"
      :value="dialogForm.Modules"
      @OK="onSecondCategorySelected"
    ></select-second-category>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import selectSecondCategory from "./components/selectSecondCategory.vue";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  getContentConfigList,
  getContentConfig,
  deleteContentConfig,
  saveContentConfig
} from "@/api/xtd-api";

export default {
  name: "XTDContentConfigList",
  components: { Pagination, customUpload, selectSecondCategory },
  data() {
    return {
      searchData: {
        FirstName: "",
        Status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      displayTypeEnum: {
        1: "企业服务",
        2: "尊享服务",
        3: "社群福利",
        4: "在建项目"
      },
      statusEnum: {
        1: "启用",
        0: "禁用",
        "-1": "删除"
      },
      dialogVisible: false,
      dialogTitle: "新增内容配置",
      submitting: false,
      secondCategoryVisible: false,
      detailLoadingId: null,
      dialogForm: {
        ID: 0,
        FirstName: "",
        FirstImage: "",
        DisplayType: null,
        Rank: 0,
        Status: 1,
        Modules: []
      },
      dialogRules: {
        FirstName: [{ required: true, message: "请输入一级分类名称", trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getList(c) {
      if (c) {
        this.table.pageIndex = 1;
      }
      this.table.listLoading = true;
      const params = {
        FirstName: this.searchData.FirstName,
        Status: this.searchData.Status,
        PageIndex: this.table.pageIndex,
        PageSize: this.table.pageSize
      };
      getContentConfigList(params)
        .then(response => {
          if (response.m === 1 && response.d && response.d.bizCode === 1) {
            const data = response.d.data || {};
            this.tableData = data.data || [];
            this.table.total = data.totalCount || 0;
          } else {
            this.$message.error(
              (response.d && response.d.msg) || response.e || "网络异常，请稍后重试"
            );
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        })
        .finally(() => {
          this.table.listLoading = false;
        });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    openAddDialog() {
      this.dialogTitle = "新增内容配置";
      this.dialogForm = {
        ID: 0,
        FirstName: "",
        FirstImage: "",
        DisplayType: null,
        Rank: "",
        Status: 1,
        Modules: []
      };
      this.detailLoadingId = null;
      this.dialogVisible = true;
    },
    copyLink(row) {
      const link = `https://m.mallcoo.cn/a/custom/${this.mallId}/content/articelist?id=${row.ID}`;
      const doCopy = () => {
        const input = document.createElement("textarea");
        input.value = link;
        document.body.appendChild(input);
        input.select();
        document.execCommand("copy");
        document.body.removeChild(input);
      };
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(link).then(
          () => this.$message.success("链接已复制"),
          () => {
            doCopy();
            this.$message.success("链接已复制");
          }
        );
      } else {
        doCopy();
        this.$message.success("链接已复制");
      }
    },
    editRow(row) {
      this.dialogTitle = "编辑内容配置";
      this.dialogForm = {
        ID: row.ID,
        FirstName: row.FirstName,
        FirstImage: row.FirstImage,
        DisplayType: row.DisplayType,
        Rank: row.Rank,
        Status: row.Status,
        Modules: []
      };
      this.dialogVisible = true;
      this.detailLoadingId = row.ID;
      this.fetchDetail(row.ID);
    },
    fetchDetail(id) {
      getContentConfig({ id })
        .then(res => {
          // 防竞态：若用户已切到新增或别的行，丢弃本次回调
          if (this.detailLoadingId !== id) return;
          if (res.m === 1 && res.d && res.d.bizCode === 1 && res.d.data) {
            const d = res.d.data;
            this.dialogForm.FirstName = d.FirstName;
            this.dialogForm.FirstImage = d.FirstImage;
            this.dialogForm.DisplayType = d.DisplayType;
            this.dialogForm.Rank = d.Rank;
            this.dialogForm.Status = d.Status;
            this.dialogForm.Modules = (d.Modules || []).map(m => ({
              Id: m.Id,
              Name: m.Name,
              Image: m.Image || ""
            }));
          } else {
            this.$message.error((res.d && res.d.msg) || res.e || "获取详情失败");
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        });
    },
    openSecondCategoryDialog() {
      this.secondCategoryVisible = true;
    },
    onSecondCategorySelected(list) {
      const existIds = (this.dialogForm.Modules || []).map(m => m.Id);
      list.forEach(item => {
        if (!existIds.includes(item.id)) {
          this.dialogForm.Modules.push({ Id: item.id, Name: item.name, Image: "" });
        }
      });
    },
    removeModule(index) {
      this.dialogForm.Modules.splice(index, 1);
    },
    resetDialogForm() {
      if (this.$refs.dialogForm) {
        this.$refs.dialogForm.clearValidate();
      }
    },
    submitDialog() {
      this.$refs.dialogForm.validate(valid => {
        if (!valid) return;
        this.submitting = true;
        const payload = {
          ID: this.dialogForm.ID,
          FirstName: this.dialogForm.FirstName,
          FirstImage: this.dialogForm.FirstImage,
          DisplayType: this.dialogForm.DisplayType,
          Rank: this.dialogForm.Rank,
          Status: this.dialogForm.Status,
          Modules: (this.dialogForm.Modules || []).map(m => ({
            Id: m.Id,
            Name: m.Name,
            Image: m.Image || ""
          }))
        };
        saveContentConfig(payload)
          .then(res => {
            if (res.m === 1 && res.d && res.d.bizCode === 1) {
              this.$message.success("保存成功");
              this.dialogVisible = false;
              this.getList(1);
            } else {
              this.$message.error((res.d && res.d.msg) || res.e || "保存失败");
            }
          })
          .catch(() => {
            this.$message.error("网络异常，请稍后重试");
          })
          .finally(() => {
            this.submitting = false;
          });
      });
    },
    toggleStatus(row, status) {
      const action = status === 1 ? "启用" : "禁用";
      this.$confirm(`将对【${row.FirstName}】执行${action}操作, 是否确认?`, action, {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          // 先查后存：取详情全量，再带新 Status 保存，避免 Save 整体替换清空二级分类
          getContentConfig({ id: row.ID })
            .then(detailRes => {
              if (
                !(detailRes.m === 1 && detailRes.d && detailRes.d.bizCode === 1 && detailRes.d.data)
              ) {
                this.$message.error(
                  (detailRes.d && detailRes.d.msg) || detailRes.e || "获取详情失败"
                );
                return;
              }
              const d = detailRes.d.data;
              const payload = {
                ID: d.ID,
                FirstName: d.FirstName,
                FirstImage: d.FirstImage,
                DisplayType: d.DisplayType,
                Rank: d.Rank,
                Status: status,
                Modules: (d.Modules || []).map(m => ({
                  Id: m.Id,
                  Name: m.Name,
                  Image: m.Image || ""
                }))
              };
              saveContentConfig(payload)
                .then(res => {
                  if (res.m === 1 && res.d && res.d.bizCode === 1) {
                    this.$message.success(`${action}成功!`);
                    this.getList(1);
                  } else {
                    this.$message.error((res.d && res.d.msg) || res.e || "网络异常，请稍后重试");
                  }
                })
                .catch(() => {
                  this.$message.error("网络异常，请稍后重试");
                });
            })
            .catch(() => {
              this.$message.error("网络异常，请稍后重试");
            });
        })
        .catch(() => {});
    },
    deleteRow(row) {
      this.$confirm(`将对【${row.FirstName}】执行删除操作, 是否确认?`, "删除", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteContentConfig({ id: row.ID })
            .then(res => {
              if (res.m === 1 && res.d && res.d.bizCode === 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error((res.d && res.d.msg) || res.e || "网络异常，请稍后重试");
              }
            })
            .catch(() => {
              this.$message.error("网络异常，请稍后重试");
            });
        })
        .catch(() => {});
    }
  }
};
</script>

<style scoped>
/* 覆盖 Element UI 组件内部样式 / Tailwind 不可用场景的局部样式 */
.thumb-img {
  width: 60px;
  height: 60px;
}
.status-on {
  color: #67c23a;
}
.status-off {
  color: #909399;
}
.upload-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
}
.mb-8 {
  margin-bottom: 8px;
}
</style>
