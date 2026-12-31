<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getDataList">
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="券名称：">
                  <el-input placeholder="券名称" v-model="searchData.couponName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="分类：">
                  <el-select v-model="searchData.categoryId" clearable placeholder="类型" style="width: 100%">
                    <el-option v-for="item in typeOptions" :key="item.itemId" :label="item.itemName"
                      :value="item.itemId">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="区域：">
                  <el-select v-model="searchData.regionId" clearable placeholder="区域" style="width: 100%">
                    <el-option v-for="item in regionOptions" :key="item.regionId" :label="item.regionName"
                      :value="item.regionId">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="6">
                <el-form-item label="状态：">
                  <el-select v-model="searchData.status" clearable placeholder="请选择状态" style="width: 100%">
                    <el-option label="启用" :value="1"></el-option>
                    <el-option label="禁用" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col> -->
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('BanDao_Coupon_Config')"  @click="showAdd()" type="primary">新增</el-button>
          <el-button plain size="small" v-if="checkPermission('BanDao_Coupon_Config_Export')" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="couponName" label="优惠券名称"></el-table-column>
          <el-table-column prop="categoryName" label="分类名称"></el-table-column>
          <el-table-column prop="itemName" label="类型"></el-table-column>
          <el-table-column prop="regionName" label="区域">
            <template slot-scope="{ row }">
              <el-tag type="success">{{ row.regionName }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="iconUrl" label="图标" width="120">
            <template slot-scope="{ row }">
              <el-image style="margin-bottom: 0px" width="60" height="60" :src="formatImgUrl(row.iconUrl, 80, 80)">
              </el-image>
            </template>
          </el-table-column>

          <!-- <el-table-column prop="status" label="状态" width="100">
            <template slot-scope="{ row }">
              <el-tag :type="row.status === 1 ? 'success' : 'danger'">
                {{ row.status === 1 ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column> -->
          <el-table-column label="最后操作人/修改时间">
            <template slot-scope="{ row }">
              <span>{{ row.updator == null ? row.creator : row.updator }}</span><br />
              <span>
                {{ row.updateTime == null ? row.createTime : row.updateTime }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="editItem(row)">编辑</el-button>
              <!-- <el-button type="text" size="small" style="color: #f56c6c;" @click="deleteItem(row)">删除</el-button> -->
            </template>
          </el-table-column>
        </template>
      </customTable>

      <!-- 新增/编辑弹窗 -->
      <el-dialog :visible.sync="dialogVisible" :title="dialogTitle" width="800px" :close-on-click-modal="false">
        <el-form :model="dialogForm" label-position="right" label-width="110px" ref="dialogForm" :rules="formRules"
          class="coupon-dialog-form">
          <el-form-item label="优惠券名称：" prop="couponName">
            <div style="display: flex; gap: 10px; align-items: center;">
              <el-input v-model="dialogForm.couponName" placeholder="请选择优惠券" style="flex: 1" readonly></el-input>
              <el-button type="primary" size="small" @click="showSelectCoupon = true">选择券</el-button>
            </div>
          </el-form-item>

          <el-form-item label="分类：" prop="categoryId">
            <el-select v-model="dialogForm.categoryId" placeholder="请选择分类" style="width: 100%"
              suffix-icon="el-icon-arrow-down" @change="onCategoryChange">
              <el-option v-for="category in categoryOptions" :key="category.categoryId" :label="category.categoryName"
                :value="category.categoryId">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="类型：" prop="itemId">
            <el-select v-model="dialogForm.itemId" placeholder="请选择类型" style="width: 100%"
              suffix-icon="el-icon-arrow-down" @change="onTypeChange">
              <el-option v-for="item in currentCategoryItems" :key="item.itemId" :label="item.itemName"
                :value="item.itemId">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="区域：" prop="regionId">
            <el-select v-model="dialogForm.regionId" placeholder="请选择区域" style="width: 100%"
              suffix-icon="el-icon-arrow-down" @change="onRegionChange">
              <el-option v-for="item in regionOptions" :key="item.regionId" :label="item.regionName"
                :value="item.regionId">
              </el-option>
            </el-select>
          </el-form-item>
          <!-- 
          <el-form-item label="状态：" prop="status">
            <el-select v-model="dialogForm.status" placeholder="请选择状态" style="width: 100%">
              <el-option label="启用" :value="1"></el-option>
              <el-option label="禁用" :value="0"></el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="描述：" prop="description">
            <el-input v-model="dialogForm.description" type="textarea" :rows="3" 
              placeholder="请输入描述信息" style="width: 100%"></el-input>
          </el-form-item> -->

          <el-form-item label="图标：" prop="iconUrl">
            <custom-upload :height="100" :width="100" :check="false" :ShowSty="{
              width: 80,
              height: 80
            }" fKey="iconUrl" v-model="dialogForm"></custom-upload>
            <span style="color: #999; font-size: 12px; margin-left: 10px;">建议上传正方形图标</span>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogVisible = false" class="cancel-btn">取消</el-button>
          <el-button type="primary" @click="saveItem()" class="save-btn">保存</el-button>
        </div>
      </el-dialog>

      <!-- 选择券弹框 -->
      <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" append-to-body>
        <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"></coupon>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import coupon from "@/components/Coupon";
import {
  GetCouponConfigList,
  GetCouponConfigDetail,
  SaveOrUpdateCouponConfig,
  DeleteCouponConfig
} from "@/api/bandao-api";

export default {
  components: {
    customTable,
    customUpload,
    coupon
  },
  data() {
    return {
      regionOptions: [
        {
          "regionId": "region_001",
          "regionName": "上海半岛酒店"
        },
        {
          "regionId": "region_002",
          "regionName": "香港半岛酒店"
        },
        {
          "regionId": "region_003",
          "regionName": "北京王府半岛酒店"
        },
        {
          "regionId": "region_004",
          "regionName": "北京王府、上海、香港三家半岛酒店"
        },
        {
          "regionId": "region_005",
          "regionName": "全球半岛酒店"
        },
        {
          "regionId": "region_006",
          "regionName": "香港浅水湾影湾园"
        },
        {
          "regionId": "region_007",
          "regionName": "上海新天地旗舰店"
        }
      ],
      typeOptions: [
        {
          "itemId": "exclusive_001",
          "itemName": "精品廊奖赏"
        },
        {
          "itemId": "exclusive_002",
          "itemName": "专属礼遇"
        },
        {
          "itemId": "member_001",
          "itemName": "生日臻礼"
        },
        {
          "itemId": "member_002",
          "itemName": "迎新臻礼"
        },
        {
          "itemId": "member_003",
          "itemName": "全年臻礼"
        },
        {
          "itemId": "member_004",
          "itemName": "季节限定"
        }
      ],
      searchData: {
        couponName: "",
        categoryId: "",
        regionId: "",
        status: null
      },
      dialogVisible: false,
      dialogTitle: "新增",
      dialogForm: {
        id: null,
        couponName: "",
        categoryId: "",
        categoryName: "",
        itemId: "",
        itemName: "",
        regionId: "",
        regionName: "",
        iconUrl: "",
        description: "",
        status: 1,
        ruleNo: "",
        ruleID: "",
        couponYXQ: ""
      },
      formRules: {
        couponName: [
          { required: true, message: "优惠券名称不能为空", trigger: "blur" }
        ],
        categoryId: [
          { required: true, message: "请选择分类", trigger: "change" }
        ],
        itemId: [
          { required: true, message: "请选择类型", trigger: "change" }
        ],
        regionId: [
          { required: true, message: "请选择区域", trigger: "change" }
        ],
        status: [
          { required: true, message: "请选择状态", trigger: "change" }
        ]
      },
      categoryOptions: [
        {
          "categoryName": "专属礼赏",
          "items": [
            {
              "itemId": "exclusive_001",
              "itemName": "精品廊奖赏",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/8868caf0-03e3-4e7f-9638-172f2b55f1d4.png"
            },
            {
              "itemId": "exclusive_002",
              "itemName": "专属礼遇",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/8066cb43-d120-4ea2-a8bd-4ff30ce07385.png"
            }
          ],
          "categoryId": "exclusive"
        },
        {
          "categoryName": "会员礼遇",
          "items": [
            {
              "itemId": "member_001",
              "itemName": "生日臻礼",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/8963ca64-37d2-4148-9c64-f46f1b305e92.png"
            },
            {
              "itemId": "member_002",
              "itemName": "迎新臻礼",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/8062c050-37a5-4fce-8cdc-f1d519cafc0e.png"
            },
            {
              "itemId": "member_003",
              "itemName": "全年臻礼",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/8362c6e2-c9ba-47f4-8c4b-9377314eda95.png"
            },
            {
              "itemId": "member_004",
              "itemName": "季节限定",
              "itemIcon": "https://i1.mallcoo.cn/sp_mall/856bc096-1bab-4782-8adf-281cc6792af4.png"
            }
          ],
          "categoryId": "member"
        }
      ],
      currentCategoryItems: [],
      showSelectCoupon: false,
      objConfig: {
        url: process.env.VUE_APP_COUPON_MP + "/CVRuleTemp/SelCVRule/ListWhole?mallid=" + this.$store.getters.mallId + '&platformsToShow="1,3"&orgurl='
      }
    };
  },
  mounted() {
    // 初始化数据
  },
  methods: {
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/BanDao/ExportCouponConfigList?${parm}`;
    },
    // 获取优惠券配置列表
    getDataList(params) {
      return GetCouponConfigList(params);
    },
    showAdd() {
      this.dialogTitle = "新增";
      this.dialogForm = {
        id: null,
        couponName: "",
        categoryId: "",
        categoryName: "",
        itemId: "",
        itemName: "",
        regionId: "",
        regionName: "",
        iconUrl: "",
        description: "",
        status: 1,
        ruleNo: "",
        ruleID: "",
        couponYXQ: ""
      };
      this.dialogVisible = true;
    },

    async editItem(row) {
      this.dialogTitle = "编辑";
      try {
        // 调用详情接口获取完整信息
        const response = await GetCouponConfigDetail({ id: row.id });
        if (response.m === 1 && response.d.bizCode === 1 && response.d.data) {
          const detail = response.d.data;
          // 根据分类更新可选的类型列表
          const selectedCategory = this.categoryOptions.find(cat => cat.categoryId === detail.categoryId);
          if (selectedCategory) {
            this.currentCategoryItems = selectedCategory.items || [];
          } else {
            this.currentCategoryItems = [];
          }

          this.dialogForm = {
            id: detail.id,
            couponName: detail.couponName || "",
            ruleNo: detail.ruleNo || "",
            ruleID: detail.ruleID || "",
            couponYXQ: detail.couponYXQ || "",
            categoryId: detail.categoryId || "",
            categoryName: detail.categoryName || "",
            itemId: detail.itemId || "",
            itemName: detail.itemName || "",
            regionId: detail.regionId || "",
            regionName: detail.regionName || "",
            iconUrl: detail.iconUrl || "",
            description: detail.description || "",
            status: detail.status || 1
          };
        } else {
          // 如果详情接口失败，使用列表数据
          this.dialogForm = {
            id: row.id,
            couponName: row.couponName || "",
            ruleNo: detail.ruleNo || "",
            ruleID: detail.ruleID || "",
            couponYXQ: detail.couponYXQ || "",
            categoryId: row.categoryId || "",
            categoryName: row.categoryName || "",
            itemId: row.itemId || "",
            itemName: row.itemName || "",
            regionId: row.regionId || "",
            regionName: row.regionName || "",
            iconUrl: row.iconUrl || "",
            description: row.description || "",
            status: row.status || 1
          };
          this.$message.warning("获取详情信息失败，使用基础信息编辑");
        }
      } catch (error) {
        console.error("获取详情失败:", error);
        // 发生错误时使用列表数据
        this.dialogForm = {
          id: row.id,
          couponName: row.couponName || "",
          ruleNo: detail.ruleNo || "",
          ruleID: detail.ruleID || "",
          couponYXQ: detail.couponYXQ || "",
          categoryId: row.categoryId || "",
          categoryName: row.categoryName || "",
          itemId: row.itemId || "",
          itemName: row.itemName || "",
          regionId: row.regionId || "",
          regionName: row.regionName || "",
          iconUrl: row.iconUrl || "",
          description: row.description || "",
          status: row.status || 1
        };
        this.$message.error("获取详情信息失败");
      }
      this.dialogVisible = true;
    },

    saveItem() {
      this.$refs.dialogForm.validate(async (valid) => {
        if (valid) {
          try {
            const response = await SaveOrUpdateCouponConfig(this.dialogForm);
            if (response.m === 1 && response.d.bizCode === 1) {
              this.$message.success(this.dialogForm.id ? "编辑成功" : "新增成功");
              this.dialogVisible = false;
              // 刷新列表
              this.$refs.customTab.getList();
            } else {
              this.$message.error(response.d.msg || "保存失败");
            }
          } catch (error) {
            console.error("保存失败:", error);
            // this.$message.error("保存失败，请重试");
          }
        } else {
          return false;
        }
      });
    },

    onCategoryChange(categoryId) {
      // 当分类变更时，清空类型选择并更新可选类型列表
      this.dialogForm.itemId = "";
      this.dialogForm.itemName = "";

      // 根据分类更新可选的类型列表
      const selectedCategory = this.categoryOptions.find(cat => cat.categoryId === categoryId);
      if (selectedCategory) {
        this.dialogForm.categoryName = selectedCategory.categoryName;
        this.currentCategoryItems = selectedCategory.items || [];
      } else {
        this.currentCategoryItems = [];
      }
    },

    onTypeChange(selectedTypeId) {
      // 更新类型名称
      const selectedType = this.currentCategoryItems.find(item => item.itemId === selectedTypeId);
      if (selectedType) {
        this.dialogForm.itemName = selectedType.itemName;

        // 当iconUrl为空时，根据选择的类型自动填充默认图标
        if (!this.dialogForm.iconUrl && selectedType.itemIcon) {
          this.dialogForm.iconUrl = selectedType.itemIcon;
        }
      }
    },


    onRegionChange(selectedRegionId) {
      // 更新类型名称
      const selectedRegion = this.regionOptions.find(item => item.regionId === selectedRegionId);
      if (selectedRegion) {
        this.dialogForm.regionName = selectedRegion.regionName;
      }
    },

    deleteItem(row) {
      this.$confirm(`确定要删除优惠券"${row.couponName || '此项'}"吗？`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(async () => {
        try {
          const response = await DeleteCouponConfig({ id: row.id });
          if (response.m === 1 && response.d.bizCode === 1) {
            this.$message.success("删除成功");
            // 刷新列表
            this.$refs.customTab.getList();
          } else {
            this.$message.error(response.d.msg || "删除失败");
          }
        } catch (error) {
          console.error("删除失败:", error);
          // this.$message.error("删除失败，请重试");
        }
      }).catch(() => {
        // 用户取消删除
      });
    },

    SelectCoupon(data) {
      console.log("选择券信息：", data.returnItem);
      this.showSelectCoupon = false;
      var couponInfo = data.returnItem;

      // 将选中的券信息填入表单
      this.dialogForm.couponName = couponInfo.Name || "";
      this.dialogForm.ruleNo = couponInfo.RuleNo || "";
      this.dialogForm.ruleID = couponInfo.ID || "";
      this.dialogForm.couponYXQ = couponInfo.YXQ || "";

      // 可以根据需要添加其他券信息到表单中
      console.log("选中券名称：", this.dialogForm.couponName);
    }

  }
};
</script>

<style lang="scss" scoped>
.icon-container {
  display: flex;
  justify-content: center;
  align-items: center;

  .icon-svg {
    width: 24px;
    height: 24px;
  }

  .coupon-icon {
    width: 40px;
    height: 40px;
    object-fit: cover;
    border-radius: 4px;
  }
}

.coupon-dialog-form {
  .el-form-item {
    margin-bottom: 20px;
  }

  .el-form-item__label {
    font-weight: normal;
    color: #333;
  }
}

.icon-upload-container {
  display: flex;
  align-items: center;
  gap: 12px;

  .icon-preview {
    width: 40px;
    height: 40px;
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;

    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      border-radius: 4px;
    }
  }

  .icon-placeholder {
    width: 40px;
    height: 40px;
    border: 1px dashed #dcdfe6;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #c0c4cc;

    i {
      font-size: 20px;
    }
  }

  .upload-btn {
    font-size: 14px;
  }
}

.dialog-footer {
  text-align: right;

  .cancel-btn {
    margin-right: 12px;
  }

  .save-btn {
    background-color: #409eff;
    border-color: #409eff;
  }
}
</style>