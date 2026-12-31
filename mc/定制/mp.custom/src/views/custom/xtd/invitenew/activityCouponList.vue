<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
                <el-col :span="6">
                    <el-form-item label="商户：">
              <el-select v-model="searchData.ShopId" clearable filterable>
                <el-option
                  v-for="item in shopData"
                  :value="item.id"
                  :label="`${item.name}【${item.id}】`"
                  :key="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
                </el-col>
              <el-col :span="6">
                <el-form-item label="券名称">
                  <el-input v-model="searchData.CouponName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                    <el-option label="已上线" :value="1"> </el-option>
                    <el-option label="已下线" :value="0"> </el-option>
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
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addCoupon()">新增商户券</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column
              prop="ID"
              label="唯一编号"
              width="100"
              align="center"
            ></el-table-column>
            <el-table-column prop="ShopName" label="商户名称" width="220"> \
                <template slot-scope="{ row }">
                {{ `${row.ShopName}【${row.ShopId}】`}}
              </template>
            </el-table-column>
            <el-table-column prop="RuleID" label="券模板ID" width="100"> </el-table-column>
            <el-table-column prop="CouponName" label="券名称" width="230"> </el-table-column>
            <el-table-column prop="CouponSubtitle" label="券副标题" width="230"> </el-table-column>
            <el-table-column prop="RemainCount" label="剩余量" width="100"> </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="200">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="状态" width="200">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="修改人/修改时间" width="300">
              <template slot-scope="{ row }">
                {{ `${row.Updator}/${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editActivity(row.ID)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="offActivity(row.ID, row.ShopName)"
                  v-if="row.Status == 1"
                  >下线</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="onlineActivity(row.ID, row.ShopName)"
                  v-if="row.Status == 0"
                  >上线</el-button
                >
                <el-button type="text" size="small" @click="deleteActivity(row.ID, row.ShopName)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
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
    <el-dialog :visible.sync="dialogEditCouponInfoVisible" title="编辑商品券配置">
      <el-form
        :model="editCouponInfo"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editCouponInfo"
      >
        <el-row :gutter="24">
          <el-col :span="10">
            <el-form-item label="商户：" v-if="editCouponInfo.ID <= 0">
              <el-select v-model="editCouponInfo.ShopId" clearable filterable @change="changeShop">
                <el-option
                  v-for="item in shopData"
                  :value="item.id"
                  :label="`${item.name}【${item.id}】`"
                  :key="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="商户Id：" prop="ShopId" v-if="editCouponInfo.ShopId > 0">
              <span>{{ editCouponInfo.ShopId }}</span>
            </el-form-item>
            <el-form-item label="商户名称：" prop="ShopName" v-if="editCouponInfo.ShopId > 0">
              <span>{{ editCouponInfo.ShopName }}</span>
            </el-form-item>
            <el-form-item label="商户Logo：" prop="ShopLogo" v-if="editCouponInfo.ShopId > 0">
              <img :src="formatImgUrl(editCouponInfo.ShopLogo)" width="150" />
            </el-form-item>
            <el-form-item label="商户头图：" prop="ShopPhoto" v-if="editCouponInfo.ShopId > 0">
              <img :src="formatImgUrl(editCouponInfo.ShopPhoto)" width="150" />
            </el-form-item>
            <el-form-item
              label="商户券分享图："
              prop="SharePicture"
              :rules="[{ required: true, message: '请选择商户券分享图', trigger: 'change' }]"
            >
              <custom-upload
                :height="776"
                :width="610"
                :check="false"
                :ShowSty="{
                  width: 152,
                  height: 194
                }"
                fKey="SharePicture"
                v-model="editCouponInfo"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为610PX*776PX的图片</span
              >
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item label="券：" v-if="editCouponInfo.ID <= 0">
              <el-button @click="selectCoupon()" type="primary">{{
                editCouponInfo.RuleID > 0 ? "变更券" : "选择券"
              }}</el-button>
            </el-form-item>
            <template v-if="editCouponInfo.RuleID > 0">
              <el-form-item label="券模板ID：" prop="RuleID">
                <span>{{ editCouponInfo.RuleID }}</span>
              </el-form-item>
              <el-form-item label="券模板编号：" prop="RuleNo">
                <span>{{ editCouponInfo.RuleNo }}</span>
              </el-form-item>
              <el-form-item label="券名称：" prop="CouponName">
                <span>{{ editCouponInfo.CouponName }}</span>
              </el-form-item>
              <el-form-item label="券副标题：" prop="CouponSubtitle">
                <span>{{ editCouponInfo.CouponSubtitle }}</span>
              </el-form-item>
              <el-form-item label="总库存：" prop="StoreCount">
                <span>{{ editCouponInfo.StoreCount }}</span>
              </el-form-item>
              <el-form-item label="总可用：" prop="StoreOverCount">
                <span>{{ editCouponInfo.StoreOverCount }}</span>
              </el-form-item>
              <el-form-item label="投放量：" prop="PutInCount">
                <el-input-number
                  v-if="editCouponInfo.PutID == '' || editCouponInfo.PutID <= 0"
                  v-model="editCouponInfo.PutInCount"
                  controls-position="right"
                  :step="1"
                  :step-strictly="true"
                  :controls="false"
                  :min="1"
                  @change="putInCountChange()"
                ></el-input-number>
                <el-link
                  v-if="editCouponInfo.PutID != '' && editCouponInfo.PutID > 0"
                  type="primary"
                  @click="updatePutInCount"
                >
                  <i class="el-icon-edit"></i>
                  {{ editCouponInfo.PutInCount }}
                </el-link>
                <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
                <!-- <span v-if="editCouponInfo.PutID != '' && editCouponInfo.PutID > 0">
                    <i class="el-icon-edit" type="primary"></i>
                    {{editCouponInfo.PutInCount}}
                </span> -->
              </el-form-item>
              <el-form-item label="剩余量：" prop="remainCount">
                <span>{{ editCouponInfo.RemainCount }}</span>
              </el-form-item>
            </template>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="saveEditCouponInfo()">保存</el-button>
          <el-button @click="dialogEditCouponInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
    <el-dialog width="80%" title="选择券" :visible.sync="showSelectCouponVisible" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>
    <el-dialog width="30%" title="修改券投放量" :visible.sync="modifyDialogVisible" append-to-body>
      <el-form :model="modifyFormData" label-position="right" label-width="150px">
        <el-form-item label="调整投放量：">
          <el-input-number v-model="modifyFormData.count"></el-input-number>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >正数为增加数量,负数为减少数量</span
          >
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="modifyDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doModify">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
  
  <script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import customUpload from "@/components/customUpload";
import coupon from "@/components/Coupon";
import {
  getInviteNewActivityCouponList,
  updateInviteNewActivityCouponStatus,
  getShopInfo,
  updateInviteNewActivityCoupon,
  getInviteNewActivityCoupon
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";
export default {
  components: { Pagination, customDateTime, customUpload, coupon },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        CouponName: "",
        Status: "",
        ActivityId: "",
        ShopId:""
      },
      editCouponInfo: {
        ID: 0,
        PutID: 0,
        PutInCount: "",
        updatePutInCount: "",
        CouponName: "",
        CouponSubtitle: "",
        RuleNo: "",
        RuleID: 0,
        StoreCount: "",
        StoreOverCount: "",
        TypeName: "",
        Type: 0,
        SharePicture: "",
        RewardCount: "",
        RemainCount: "",
        ShopId: "",
        ShopName: "",
        ShopLogo: "",
        ShopPhoto: "",
        ActivityID: 0
      },
      shopData: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "已上线",
        0: "已下线"
      },
      dialogEditCouponInfoVisible: false,
      confirmLoading: false,
      showSelectCouponVisible: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          "&platformsToShow=1&orgurl="
      },
      modifyDialogVisible: false,
      modifyFormData: {
        count: 0
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.ActivityId = this.$route.query.id || "";
    if (!this.searchData.ActivityId) {
      this.$message.error("参数异常");
      this.$router.go(-1)
      return;
    }
    this.getList();
    this.getShopData();
  },
  methods: {
    updatePutInCount() {
       this.modifyFormData= _.cloneDeep({
        count: 0
      })
      this.modifyDialogVisible = true;
    },
    doModify() {
      if (!this.modifyFormData.count) {
        this.$message.error("请输入需要调整的投放量");
        return;
      }
      var newRemainCount= this.editCouponInfo.RemainCount + this.modifyFormData.count;
      if (newRemainCount < 0) {
        this.$message.error("剩余量不够扣减");
        return;
      }
      if(this.modifyFormData.count>this.editCouponInfo.StoreOverCount){
        this.$message.warning("可用库存不够");
        return;
      }
      this.editCouponInfo.RemainCount=this.editCouponInfo.RemainCount+this.modifyFormData.count;
      this.editCouponInfo.PutInCount=this.editCouponInfo.PutInCount+this.modifyFormData.count;
      this.editCouponInfo.UpdatePutInCount=this.editCouponInfo.UpdatePutInCount+this.modifyFormData.count;
      this.editCouponInfo.StoreOverCount=   this.editCouponInfo.StoreOverCount-this.modifyFormData.count
      this.modifyDialogVisible = false;
    },
    saveEditCouponInfo() {
      this.$refs.editCouponInfo.validate(valid => {
        if (valid) {
            updateInviteNewActivityCoupon({ ...this.editCouponInfo }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("操作成功!");
                this.getList(1);
                this.dialogEditCouponInfoVisible = false;
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试！");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        }
      });
    },
    doSelectCoupon(data) {
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      var couponInfoRes = data.returnItem;
      if (couponInfoRes.StoreOverCount <= 0) {
        this.$message.warning("可用库存不足");
        return;
      }
      var couponInfo = {
        CouponName: couponInfoRes.Name,
        CouponSubtitle: couponInfoRes.Subtitle,
        RuleNo: couponInfoRes.RuleNo,
        RuleID: couponInfoRes.ID,
        StoreCount: couponInfoRes.StoreCount,
        StoreOverCount: couponInfoRes.StoreOverCount,
        TypeName: couponInfoRes.TypeName,
        Type: couponInfoRes.Type,
        RewardCount: 1,
        PutInCount: 1,
        RemainCount: 1
      };
      this.editCouponInfo = { ...this.editCouponInfo, ...couponInfo };
      this.showSelectCouponVisible = false;
    },
    putInCountChange() {
      if (this.editCouponInfo.PutInCount > this.editCouponInfo.StoreOverCount) {
        this.$message.warning("投放量不能超过可用库存");
        this.editCouponInfo.PutInCount = this.editCouponInfo.StoreOverCount;
      }
      this.editCouponInfo.RemainCount = this.editCouponInfo.PutInCount;
    },
    selectCoupon() {
      this.showSelectCouponVisible = true;
    },
    addCoupon() {
      this.getShopData();
      this.editCouponInfo = _.cloneDeep({
        ID: 0,
        PutID: 0,
        PutInCount: "",
        updatePutInCount: "",
        CouponName: "",
        CouponSubtitle: "",
        RuleNo: "",
        RuleID: 0,
        StoreCount: "",
        StoreOverCount: "",
        TypeName: "",
        Type: 0,
        SharePicture: "",
        RewardCount: "",
        RemainCount: "",
        ShopId: "",
        ShopName: "",
        ShopLogo: "",
        ShopPhoto: "",
        ActivityId: this.searchData.ActivityId
      });
      this.dialogEditCouponInfoVisible = true;
    },
    changeShop(shopId) {
      if (shopId) {
        getShopInfo({ id: shopId }).then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              this.editCouponInfo = { ...this.editCouponInfo, ...response.d.data };
            } else {
              this.editCouponInfo = {
                ...this.editCouponInfo,
                ...{ ShopId: "", ShopName: "", ShopLogo: "", ShopPhoto: "" }
              };
              this.$message.error(response.d.msg || "网络异常，请稍后重试！");
            }
          } else {
            this.editCouponInfo = {
              ...this.editCouponInfo,
              ...{ ShopId: "", ShopName: "", ShopLogo: "", ShopPhoto: "" }
            };
            this.$message.error(response.e || "网络异常，请稍后重试！");
          }
        });
      } else {
        this.editCouponInfo = {
          ...this.editCouponInfo,
          ...{ ShopId: "", ShopName: "", ShopLogo: "", ShopPhoto: "" }
        };
      }
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    editActivity(id) {
      this.getShopData();
      getInviteNewActivityCoupon({ id }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.editCouponInfo = _.cloneDeep({ ...response.d.data });
            this.dialogEditCouponInfoVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试！");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试！");
        }
      });
    },
    deleteActivity(id, name) {
      this.$confirm(`将对【${name}】执行删除操作, 是否确认?`, "删除", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
            updateInviteNewActivityCouponStatus({ id: id, status: -1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    offActivity(id, name) {
      this.$confirm(`将对【${name}】执行下线操作, 是否确认?`, "下线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
            updateInviteNewActivityCouponStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("下线成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    onlineActivity(id, name) {
      this.$confirm(`将对【${name}】执行上线操作, 是否确认?`, "上线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
            updateInviteNewActivityCouponStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("上线成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getInviteNewActivityCouponList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
  <style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
  