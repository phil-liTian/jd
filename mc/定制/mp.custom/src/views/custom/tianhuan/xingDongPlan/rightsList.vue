<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>管理权益-{{ categoryName }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="权益名称">
                  <el-input placeholder="权益名称" v-model="searchData.Name" clearable> </el-input>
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
          <el-button plain size="small" @click="add()" type="primary">新增权益</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="Id" label="编号" width="100"></el-table-column>
            <el-table-column prop="Name" label="权益名称" width="200"></el-table-column>
            <el-table-column prop="Description" label="权益介绍" show-overflow-tooltip></el-table-column>
            <el-table-column
              prop="CouponId"
              :label="categoryType === 1 ? '全民惠ID' : '猫酷券ID'"
              width="300"
            >
              <template slot-scope="{ row }">
                {{ row.CouponName }} 【 {{ row.CouponNo }}】
              </template>
            </el-table-column>
            <el-table-column prop="Rank" label="排序权重" width="100" v-if="categoryType != 1">
              <template slot-scope="scope">
                <el-link type="primary" @click="changeRank(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.Rank }}</i>
                </el-link>
              </template>
            </el-table-column>
            <el-table-column label="投放量" width="120" v-if="categoryType != 1" prop="StockCount">
              <template slot-scope="scope">
                <el-link type="primary" @click="changeStock(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.StockCount }}</i>
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100">
              <template slot-scope="{ row }">
                {{ row.StatusName }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 2)"
                  v-if="row.Status == 1"
                  >冻结</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 2"
                  >解冻</el-button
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
    <!-- 新增/编辑权益弹窗 -->
    <el-dialog
      :title="isEditMode ? '编辑权益' : '新增权益'"
      :visible.sync="dialogVisible"
      width="800px"
    >
      <el-form ref="addForm" :model="formData" label-width="120px">
        <el-form-item label="权益名称：" :rules="[{ required: true, message: '请输入权益名称', trigger: 'blur' }]" prop="Name">
          <el-input v-model="formData.Name" placeholder="请输入权益名称"></el-input>
        </el-form-item>
        <el-form-item label="权益介绍：" :rules="[{ required: true, message: '请输入权益介绍', trigger: 'blur' }]" prop="Description">
          <el-input v-model="formData.Description" placeholder="请输入权益介绍"></el-input>
        </el-form-item>
        <el-form-item label="详情介绍：" prop="Introduction">
          <QuillEditor v-model="formData.Introduction" :height="300" :toolbarMode="4" placeholder="请输入详情介绍（支持富文本）" />
        </el-form-item>
        <el-form-item label="权益图标：" :rules="[{ required: true, message: '请选择权益图标', trigger: 'blur' }]" prop="Icon">
          <customUpload
            :ShowSty="{ width: 200, height: 200 }"
            :height="750"
            :width="750"
            :check="true"
            fKey="Icon"
            v-model="formData"
          >
          </customUpload>
        </el-form-item>
        <el-form-item v-if="categoryType === 1" label="全民惠活动：" :rules="[{ required: true, message: '请选择全民惠活动', trigger: 'blur' }]" prop="CouponId">
          <el-button
            size="small"
            type="primary"
            @click="selectQuanminhuiActivity"
            v-if="!isEditMode"
            >选择活动</el-button
          >
          <span v-if="formData.CouponId" style="margin-left: 10px; color: #409eff">{{
            formData.CouponName
          }} 【 {{formData.CouponNo}}】</span>
        </el-form-item>
        <el-form-item v-if="categoryType === 2" label="关联券：" :rules="[{ required: true, message: '请选择券', trigger: 'blur' }]" prop="CouponId">
          <el-button
            size="small"
            type="primary"
            @click="selectCoupon"
            v-if="!isEditMode"
            >选择券</el-button
          >
          <span v-if="formData.CouponId" style="margin-left: 10px; color: #409eff">{{
            formData.CouponName
          }} 【 {{formData.CouponNo}}】</span>
        </el-form-item>
        <el-form-item v-if="categoryType === 2" label="投放总量：" required class="wd-600" prop="StockCount" :rules="[{ required: true, message: '请输入投放量', trigger: 'blur' }]">
          <el-input
            v-model.number="formData.StockCount"
            placeholder="请输入投放总量"
            type="number"
            :disabled="isEditMode && categoryType === 2"
          ></el-input>
          <div
            v-if="isEditMode && categoryType === 2"
            style="color: #909399; font-size: 12px; margin-top: 5px"
          >
            投放总量不可编辑，如需修改请使用"投放量"列的编辑功能
          </div>
        </el-form-item>
        <!-- 2026年9月23日调整：领取周期逻辑说明
          比如设置了周期是1个月，9.22首次领，下次领取就是10.1可领，领取周期是10.1-10.31，10月内任意时间都可以再领；
          10月内领了之后，下一领取周期是11.1-11.30，提示时间是2026-11-01可领
        -->
        <!-- 抢占配置开始 -->
        <!-- <el-form-item label="投放方式：" prop="PutInTime" :rules="[{ required: true, message: '请选择投放时间', trigger: 'blur' }]">
          <div class="help-block" style="margin: 0 10px 0 0">自</div>
          <el-date-picker
            v-model="formData.PutInTime"
            align="right"
            type="date"
            placeholder="选择日期"
            format="yyyy-MM-dd"
            value-format="yyyy-MM-dd"
          >
          </el-date-picker>
          <div class="help-block" style="margin: 0 0 0 10px">开始</div>
        </el-form-item> -->
        <el-form-item label="投放方式：" class="wd-600" prop="MonthInterval" :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
          <div class="help-block" style="margin: 0 10px 0 0">每</div>
          <el-select v-model="formData.MonthInterval" placeholder="请选择">
            <el-option v-for="i in 12" :key="i" :label="i" :value="i"> </el-option>
          </el-select>
          <div class="help-block" style="margin: 0 0 0 10px">月领取1次</div>
        </el-form-item>
        <!-- 抢占配置结束 -->
        <el-form-item label="领取提示：" prop="ReceiveTip">
          <el-input v-model="formData.ReceiveTip" placeholder="未填写默认：该券每人每月限领1次，请在有效期内使用"></el-input>
        </el-form-item>
        <el-form-item label="是否展示：" prop="IsShow">
          <el-radio-group v-model="formData.IsShow">
            <el-radio :value="true" :label="true">展示</el-radio>
            <el-radio :value="false" :label="false">隐藏</el-radio>
          </el-radio-group>
          <div style="color: #b5b6b5">当非本卡等级的用户查看时，是否可见此权益</div>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="handleDialogClose">取消</el-button>
        <el-button type="primary" @click="saveRights">确定</el-button>
      </div>
    </el-dialog>

    <!-- 选择全民惠活动弹窗 -->
    <el-dialog title="选择全民惠活动" :visible.sync="activityDialogVisible" width="70%">
      <el-table :data="activityDialogTableData" v-loading="activityDialogData.listLoading">
        <el-table-column prop="Id" label="编号" width="50"></el-table-column>
        <el-table-column prop="Name" label="活动名称"></el-table-column>
        <el-table-column prop="CardTypeNames" label="适用卡等级"></el-table-column>
        <el-table-column prop="PaymentMethodName" label="支付方式" width="140"></el-table-column>
        <el-table-column prop="Bonus" label="所需积分" width="100"></el-table-column>
        <el-table-column prop="StockCount" label="总库存" width="100"></el-table-column>
        <el-table-column prop="UsableCount" label="可用库存" width="100"></el-table-column>
        <el-table-column label="操作" width="80" align="center">
          <template slot-scope="{ row }">
            <el-button type="text" size="small" @click="selectActivity(row)">选择</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination
          v-show="activityDialogData.total > 0"
          :total="activityDialogData.total"
          :page.sync="activityDialogData.pageIndex"
          :limit.sync="activityDialogData.pageSize"
          @pagination="activityDialogPaginationFunc"
        />
      </div>
    </el-dialog>

    <!-- 选择券弹窗 -->
    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="couponDialogVisible"
      append-to-body
    >
      <coupon
        :obj="couponObjConfig"
        :height="'600px'"
        @getSelectCoupon="selectCouponCallback"
      ></coupon>
    </el-dialog>

    <!--修改投放量-->
    <el-dialog
      :visible.sync="IsShowChangeStock"
      title="修改投放总量"
      width="800px"
      v-if="IsShowChangeStock"
    >
      <el-form ref="formDataRef" :model="changeStockFormData" label-width="100px">
        <el-form-item label="权益名称：" prop="Name">
          {{ changeStockFormData.Name }}
        </el-form-item>
        <el-form-item label="当前投放量：" prop="StockCount">
          {{ changeStockFormData.StockCount }}
        </el-form-item>
            <el-form-item label="剩余可用：" prop="UsableCount">
          {{ changeStockFormData.UsableCount }}
        </el-form-item>
        <el-form-item label="修改投放量：">
          <el-input-number
            v-model="changeStockFormData.Stock"
            :min="-changeStockFormData.UsableCount"
            style="width: 300px"
            placeholder="请输入投放量"
            :precision="0"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeStock = !IsShowChangeStock"
            >取消</el-button
          >
          <el-button type="primary" @click="doChangeStock()">确认</el-button>
        </span>
      </template>
    </el-dialog>

    <!--修改排序权重-->
    <el-dialog
      :visible.sync="IsShowChangeRank"
      title="修改排序权重"
      width="800px"
      v-if="IsShowChangeRank"
    >
      <el-form ref="formDataRef" :model="changeRankFormData" label-width="100px">
        <el-form-item label="权益名称：" prop="Name">
          {{ changeRankFormData.Name }}
        </el-form-item>
        <el-form-item label="调整权重：" prop="Rank">
          <el-input-number
            v-model="changeRankFormData.Rank"
            :min="0"
            style="width: 300px"
            :precision="0"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeRank = !IsShowChangeRank"
            >取消</el-button
          >
          <el-button type="primary" @click="doChangeRank()">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import coupon from "@/components/Coupon";
import customUpload from "@/components/customUpload/customCropper";
import QuillEditor from "@/components/QuillEditor";
import {
  getXingdongRightsPageList,
  getXingdongRightsCategory,
  updateXingdongRights,
  updateXingdongRightsStatus,
  updateXingdongRightsStockCount,
  updateXingdongRightsRank,
  getActivitySelectPageList,
  getXingdongRights
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import moment from "moment";
import _ from "lodash";

export default {
  components: { Pagination, coupon, customUpload, QuillEditor },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        Name: "",
        CouponId: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      categoryId: "",
      categoryName: "",
      categoryType: null,
      dialogVisible: false,
      formData: {
        name: "",
        description: "",
        icon: "",
        stock: 0,
        startTime: "",
        frequency: "monthly",
        display: "1",
        visibleToOtherLevels: "0",
        quanminhuiActivityId: "",
        quanminhuiActivityName: "",
        couponId: "",
        couponName: "",
        MonthlyLimit: 1,
        IsShow:false
      },
      // 选择活动弹窗数据
      activityDialogVisible: false,
      activityDialogData: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: false
      },
      activityDialogTableData: [],
      // 选择券弹窗数据
      couponDialogVisible: false,
      couponObjConfig: {},
      // 弹窗编辑状态
      IsShowChangeStock: false,
      IsShowChangeRank: false,
      changeStockFormData: null,
      changeRankFormData: null,
      // 编辑模式相关
      isEditMode: false,
      editId: null
    };
  },
  mounted() {
    this.categoryId = this.$route.query.categoryId;
    if (!this.categoryId) {
      this.showErrorAndGoBack();
      return;
    }

    getXingdongRightsCategory({ Id: this.categoryId })
      .then(response => {
        if (response.m === 1 && response.d && response.d.data) {
          this.categoryName = response.d.data.Name;
          this.categoryType = response.d.data.Type;
        } else {
          this.showErrorAndGoBack();
        }
      })
      .catch(() => {
        this.showErrorAndGoBack();
      });

    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    showErrorAndGoBack() {
      this.$alert("参数异常", "错误", {
        confirmButtonText: "知道了",
        callback: () => {
          this.$router.go(-1);
        }
      });
    },
    add() {
      this.isEditMode = false;
      this.editId = null;
      this.dialogVisible = true;
      // 重置表单数据
      this.formData = {
        name: "",
        description: "",
        stock: 0,
        startTime: "",
        frequency: "monthly",
        display: "1",
        quanminhuiActivityId: "",
        quanminhuiActivityName: "",
        CouponId: "",
        CouponNo:"",
        CouponName: ""
      };
      // 重置弹窗状态
      this.couponDialogVisible = false;
    },
    saveRights() {
      this.$refs.addForm.validate(valid => {
        if (valid) {
          console.log(this.formData);
          // 准备提交数据
          const params = { ...this.formData,CategoryId:this.categoryId };;
          if(params.PutInTime){
             params.PutInTime=params.PutInTime+" 00:00:00"
          }
         

          // 只有在 categoryType === 2 时才添加 stock 字段
          if (this.categoryType === 2) {
            params.StockCount = this.formData.StockCount;
          }

          // 如果是编辑模式，添加ID字段
          // if (this.isEditMode) {
          //   params.Id = this.editId;
          // }

          // 调用新增/更新权益API
          updateXingdongRights(params)
            .then(response => {
              if (response.m === 1) {
                this.$message.success(this.isEditMode ? "权益更新成功" : "权益添加成功");
                this.dialogVisible = false;
                this.getList();
                // 重置编辑模式
                this.isEditMode = false;
                this.editId = null;
              } else {
                this.$message.error(
                  response.e || (this.isEditMode ? "更新失败，请重试" : "添加失败，请重试")
                );
              }
            })
            .catch(error => {
              this.$message.error("网络错误，请稍后重试");
            });
        }
      });
    },
    handleDialogClose() {
      this.dialogVisible = false;
      this.isEditMode = false;
      this.editId = null;
    },
    selectQuanminhuiActivity() {
      // 打开全民惠活动选择弹窗
      this.activityDialogVisible = true;
      this.getActivityList();
    },
    // 获取活动列表
    getActivityList() {
      this.activityDialogData.listLoading = true;
      const params = {
        pageIndex: this.activityDialogData.pageIndex,
        pageSize: this.activityDialogData.pageSize
      };

      getActivitySelectPageList(params)
        .then(response => {
          if (response.m == 1) {
            this.activityDialogTableData = response.d.data.data;
            this.activityDialogData.total = response.d.data.totalCount;
          }
          this.activityDialogData.listLoading = false;
        })
        .catch(() => {
          this.activityDialogData.listLoading = false;
        });
    },
    // 选择活动
    selectActivity(row) {
      console.log(row)
      this.formData.CouponId = row.Id;
      this.formData.CouponName = row.Name;
      this.formData.CouponNo= row.ThirdId||""
      this.activityDialogVisible = false;
    },
    // 活动选择弹窗分页
    activityDialogPaginationFunc(e) {
      this.activityDialogData.pageIndex = e.page;
      this.activityDialogData.pageSize = e.limit;
      this.getActivityList();
    },
    selectCoupon() {
      // 打开券选择弹窗
      this.couponObjConfig = {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.mallId +
          '&platformsToShow="1,3"&orgurl='
      };
      this.couponDialogVisible = true;
    },
    // 选择券回调
    selectCouponCallback(data) {
      console.log("选择券信息：", data.returnItem);
      this.couponDialogVisible = false;
      var couponInfo = data.returnItem;

      // 将选中的券信息填入表单
      this.formData.CouponId = couponInfo.ID || "";
      this.formData.CouponName = couponInfo.Name || "";
      this.formData.CouponNo=couponInfo.RuleNo||""
      console.log("选中券名称：", this.formData.couponName);
    },
    edit(id) {
      this.isEditMode = true;
      this.editId = id;
      this.dialogVisible = true;

      // 获取权益详情
      getXingdongRights({ id: id })
        .then(response => {
          if (response.m === 1 && response.d && response.d.data) {
            const data = response.d.data;
            data.PutInTime=data.PutInTime?data.PutInTime.replace(' 00:00:00', ''):""
            this.formData = {...data}
          } else {
            this.$message.error("获取权益详情失败");
            this.dialogVisible = false;
            this.isEditMode = false;
            this.editId = null;
          }
        })
        .catch(error => {
          this.$message.error("获取权益详情失败");
          this.dialogVisible = false;
          this.isEditMode = false;
          this.editId = null;
        });
    },
    updateStatus(id, status) {
      var message = status === 2 ? "冻结" : "解冻";

      this.$confirm(`此操作将会${message}该权益, 是否确认${message}?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongRightsStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList();
            } else {
              this.$message({
                type: "error",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    changeStock(row) {
      this.changeStockFormData = _.cloneDeep(row);
      this.IsShowChangeStock = true;
    },
    changeRank(row) {
      this.changeRankFormData = _.cloneDeep(row);
      this.IsShowChangeRank = true;
    },
    doChangeStock() {
      this.$confirm("此操作将会改变该权益的投放总量，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongRightsStockCount({
            Id: this.changeStockFormData.Id,
            StockCount: this.changeStockFormData.Stock
          }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeStock = false;
            } else {
              this.$message({
                type: "error",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    doChangeRank() {
      this.$confirm("此操作将会改变该权益的排序权重，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongRightsRank({
            Id: this.changeRankFormData.Id,
            Rank: this.changeRankFormData.Rank
          }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeRank = false;
            } else {
              this.$message({
                type: "error",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    updateStock(row, change) {
      const newStock = row.Stock + change;
      if (newStock < 0) return;

      updateRightsStock({
        id: row.Id,
        stock: newStock
      }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          row.Stock = newStock;
          this.$message({
            type: "success",
            message: "库存更新成功!"
          });
        } else {
          this.$message({
            type: "error",
            message: response.e || response.d.msg
          });
        }
      });
    },
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
      }
      this.table.listLoading = true;
      this.searchData.CategoryId=this.categoryId
      getXingdongRightsPageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>

<style scoped>
.stock-control {
  display: flex;
  align-items: center;
  justify-content: center;
}

.stock-value {
  margin: 0 5px;
  min-width: 40px;
  text-align: center;
}

.status-normal {
  color: #409eff;
}

.status-frozen {
  color: #909399;
}

.help-text {
  color: #909399;
  font-size: 12px;
  margin-top: 5px;
  line-height: 1.4;
}
.help-block {
  display: inline-block;
}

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
</style>
