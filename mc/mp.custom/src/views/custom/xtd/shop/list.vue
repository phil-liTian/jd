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
        :SearchFun="getShopList"
        rowkey="Id"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户名称">
                  <el-input
                    placeholder="请输入商户名称"
                    v-model="searchData.ShopName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户编号">
                  <el-input
                    placeholder="请输入商户编号"
                    v-model="searchData.ShopCode"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="街区">
                  <el-select
                    v-model="searchData.BlockID"
                    placeholder="请选择"
                    clearable
                    filterable
                  >
                    <el-option
                      v-for="item in blockList"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户业态">
                  <el-select
                    v-model="searchData.CommercialTypeID"
                    placeholder="请选择"
                    clearable
                    filterable
                  >
                    <el-option
                      v-for="item in oneLevelCategory"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="特色服务">
                  <el-input
                    placeholder="请输入特色服务"
                    v-model="searchData.Tag"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="楼层">
                  <el-select
                    v-model="searchData.FloorID"
                    placeholder="请选择"
                    clearable
                    filterable
                  >
                    <el-option
                      v-for="item in floorList"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="开业时间">
                  <custom-date-time
                    ref="openingTimeStr"
                    v-model="searchData"
                    beginKey="OpeningTimeStart"
                    endKey="OpeningTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>



        <template #ActionBtn>
          <span style="display:inline-block;margin-right:8px;">
            <el-button
              plain
              size="small"
              type="primary"
              @click="goCategory"
            >
              业态增值服务维护
            </el-button>
          </span>
          <span style="display:inline-block;margin-right:8px;">
            <el-button
              plain
              size="small"
              type="primary"
              :loading="syncLoading"
              @click="handleSyncShopData"
            >
              同步商户
            </el-button>
          </span>
          <el-upload
            class="upload-demo"
            ref="uploadBrandBannerZip"
            accept=".zip"
            action=""
            :multiple="false"
            :on-change="handleImportBrandBannerChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
            style="display:inline-block;margin-right:8px;"
          >
            <el-button slot="trigger" plain size="small" type="primary" :loading="importLoading">
              批量导入品牌广告图
            </el-button>
          </el-upload>
          <el-upload
            class="upload-demo"
            ref="uploadRecommendDishesZip"
            accept=".zip"
            action=""
            :multiple="false"
            :on-change="handleImportRecommendDishesChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
            style="display:inline-block;margin-right:8px;"
          >
            <el-button slot="trigger" plain size="small" type="primary" :loading="importDishesLoading">
              批量导入推荐菜
            </el-button>
          </el-upload>
          <el-upload
            class="upload-demo"
            ref="uploadCateringTagsZip"
            accept=".zip"
            action=""
            :multiple="false"
            :on-change="handleImportCateringTagsChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
            style="display:inline-block;margin-right:8px;"
          >
            <el-button slot="trigger" plain size="small" type="primary" :loading="importTagsLoading">
              批量导入餐饮标签
            </el-button>
          </el-upload>
          <el-upload
            class="upload-demo"
            ref="uploadOpeningTimeExcel"
            accept=".xls,.xlsx"
            action=""
            :multiple="false"
            :on-change="handleImportOpeningTimeChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
            style="display:inline-block;margin-right:8px;"
          >
            <el-button slot="trigger" plain size="small" type="primary" :loading="importOpeningTimeLoading">
              批量导入商户信息
            </el-button>
          </el-upload>
          <el-link
            type="primary"
            :href="shopImportTemplateUrl"
            target="_blank"
            style="margin-right:8px;"
          >
            批量导入商户信息模板
          </el-link>
          <el-link type="danger" disabled style="color:#f56c6c;margin-left:10px;">
            品牌广告图/推荐菜/餐饮标签请上传zip包（内含以ShopID命名的文件夹，推荐菜图片需以菜名命名）；商户信息请上传Excel（列：商户ID、开业时间、是否含包厢预定、品牌简介；开业时间格式：yyyy-MM-dd HH:mm:ss；是否含包厢预定填"是/否"，仅餐饮商户生效；品牌简介仅非餐饮商户生效）
          </el-link>
        </template>

        <template #TableContent>
          <el-table-column prop="ShopID" label="商户ID" min-width="120"></el-table-column>
          <el-table-column prop="ShopCode" label="商户编号（外部ID）" min-width="140"></el-table-column>
          <el-table-column prop="ShopName" label="商户名称" min-width="120"></el-table-column>
          <el-table-column prop="CommercialTypeName" label="一级业态" min-width="100"></el-table-column>
          <el-table-column prop="SubCommercialTypeName" label="二级业态" min-width="100"></el-table-column>
          <el-table-column prop="FloorName" label="楼层" min-width="80"></el-table-column>
          <el-table-column prop="BlockName" label="商区" min-width="80"></el-table-column>
          <el-table-column label="特色服务" min-width="120">
            <template slot-scope="{ row }">
              {{ row.TagList ? row.TagList.join('、') : '' }}
            </template>
          </el-table-column>
          <el-table-column prop="OpeningTime" label="开业时间" min-width="120"></el-table-column>
          <el-table-column prop="UpdateTime" label="操作时间" min-width="120"></el-table-column>
          <el-table-column prop="Updator" label="操作人" min-width="100"></el-table-column>
          <el-table-column prop="CreateTime" label="创建时间" min-width="120"></el-table-column>
          <el-table-column label="操作" fixed="right" width="120">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="editShop(row)">编辑</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import { getShopExtraFieldPageList, importBrandBannerImages, importRecommendDishes, importCateringTags, importShopExtraField, syncShopData } from "@/api/xtd-api";
import { getMallCategoryListV2, getMallInfo } from "@/api/common";
import { uploadFile } from "@/utils";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        ShopName: null,
        ShopCode: null,
        BlockID: null,
        CommercialTypeID: null,
        Tag: null,
        FloorID: null,
        OpeningTimeStart: null,
        OpeningTimeEnd: null
      },
      oneLevelCategory: [],
      blockList: [],
      floorList: [],
      tagList: [],
      importLoading: false,
      importDishesLoading: false,
      importTagsLoading: false,
      importOpeningTimeLoading: false,
      syncLoading: false,
      shopImportTemplateUrl: "https://oss.mallcoo.cn/public/84ce6582-f3e7-448e-87aa-d8aa7027da81.xlsx?alias=%e5%af%bc%e5%85%a5%e6%a8%a1%e6%9d%bf.xlsx"
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created() {
    this.searchData.MallID = this.mallId;
    this.getOneLevelCategory();
    this.getMallInfoData();
  },
  methods: {
    getShopList: getShopExtraFieldPageList,
    resetFun() {
      this.searchData = {
        MallID: this.mallId,
        ShopName: null,
        ShopCode: null,
        BlockID: null,
        CommercialTypeID: null,
        Tag: null,
        FloorID: null,
        OpeningTimeStart: null,
        OpeningTimeEnd: null
      };
    },
    getOneLevelCategory() {
      getMallCategoryListV2({ MallID: this.mallId }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data) {
          const list = (response.d.data || []).filter(item => item.ParentID === 0);
          const map = new Map();
          list.forEach(item => { if (!map.has(item.ID)) map.set(item.ID, item); });
          this.oneLevelCategory = [...map.values()];
        }
      }).catch(() => {});
    },
    getMallInfoData() {
      getMallInfo({ MallID: this.mallId }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data) {
          this.blockList = response.d.data.BlockList || [];
          this.floorList = response.d.data.FloorList || [];
        }
      }).catch(() => {});
    },
    editShop(row) {
      this.$router.push(`/a/custom/xtd/shop/edit?mallID=${this.mallId}&id=${row.Id}`);
    },
    goCategory() {
      this.$router.push(`/a/custom/xtd/shop/category?mallID=${this.mallId}`);
    },
    handleSyncShopData() {
      this.$confirm("确定同步商户数据吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.syncLoading = true;
        syncShopData({ MallID: this.mallId })
          .then(response => {
            if (response.m == 1 && response.d && response.d.bizCode == 1) {
              this.$message.success("同步商户成功");
              this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
            } else {
              this.$message.error((response.d && response.d.msg) || "同步商户失败");
            }
          })
          .catch(() => {
            this.$message.error("网络异常，请稍后重试");
          })
          .finally(() => {
            this.syncLoading = false;
          });
      }).catch(() => {});
    },
    handleImportBrandBannerChange(file) {
      this.handleImportUpload({
        file,
        accept: /\.zip$/i,
        acceptTip: "请上传 zip 压缩包",
        uploadRef: "uploadBrandBannerZip",
        loadingKey: "importLoading",
        api: importBrandBannerImages,
        successMsg: "批量导入品牌广告图任务已提交"
      });
    },
    handleImportRecommendDishesChange(file) {
      this.handleImportUpload({
        file,
        accept: /\.zip$/i,
        acceptTip: "请上传 zip 压缩包",
        uploadRef: "uploadRecommendDishesZip",
        loadingKey: "importDishesLoading",
        api: importRecommendDishes,
        successMsg: "批量导入推荐菜任务已提交"
      });
    },
    handleImportCateringTagsChange(file) {
      this.handleImportUpload({
        file,
        accept: /\.zip$/i,
        acceptTip: "请上传 zip 压缩包",
        uploadRef: "uploadCateringTagsZip",
        loadingKey: "importTagsLoading",
        api: importCateringTags,
        successMsg: "批量导入餐饮标签任务已提交"
      });
    },
    handleImportOpeningTimeChange(file) {
      this.handleImportUpload({
        file,
        accept: /\.(xls|xlsx)$/i,
        acceptTip: "请上传 Excel 文件",
        uploadRef: "uploadOpeningTimeExcel",
        loadingKey: "importOpeningTimeLoading",
        api: importShopExtraField,
        successMsg: "批量导入商户信息任务已提交"
      });
    },
    handleImportUpload({ file, accept, acceptTip, uploadRef, loadingKey, api, successMsg }) {
      if (!file) return;
      const raw = file.raw;
      const fileName = (raw && raw.name) || file.name || "";
      const clearUpload = () => {
        if (this.$refs[uploadRef] && this.$refs[uploadRef].clearFiles) {
          this.$refs[uploadRef].clearFiles();
        }
      };
      if (!accept.test(fileName)) {
        this.$message.error(acceptTip);
        clearUpload();
        return;
      }
      this[loadingKey] = true;
      uploadFile({ file: raw })
        .then(res => {
          if (res && res.m == 1 && res.d) {
            api({
              MallID: this.mallId,
              FileUrl: res.d,
              FileName: fileName
            })
              .then(response => {
                if (response.m == 1 && response.d && response.d.bizCode == 1) {
                  this.$message.success(successMsg);
                  this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
                } else {
                  this.$message.error((response.d && response.d.msg) || "批量导入失败");
                }
              })
              .catch(() => {
                this.$message.error("网络异常，请稍后重试");
              })
              .finally(() => {
                this[loadingKey] = false;
                clearUpload();
              });
          } else {
            this[loadingKey] = false;
            this.$message.error((res && res.e) || "上传文件失败");
            clearUpload();
          }
        })
        .catch(() => {
          this[loadingKey] = false;
          this.$message.error("上传文件失败");
          clearUpload();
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