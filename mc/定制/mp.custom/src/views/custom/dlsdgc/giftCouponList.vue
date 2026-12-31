<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getGiftCouponList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="礼品名称">
                  <!-- <el-input
                    placeholder="活动ID"
                    v-model="searchData.id"
                    v-show="false"
                    clearable
                  ></el-input> -->
                  <el-input
                    placeholder="礼品名称"
                    v-model="searchData.giftName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="券名称">
                  <el-input placeholder="券名称" v-model="searchData.couponName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="showSelectCoupon = true" type="primary"
            >新增礼品</el-button
          >
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="礼品ID" width="80"></el-table-column>
          <el-table-column prop="putID" label="积分兑换区间">
            <template slot-scope="{ row }">
              <span>{{ getGiftIdentifierConfig( row.giftIdentifier ) }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ruleNo" label="券规则编号"></el-table-column>
          <el-table-column prop="couponName" label="券名称"></el-table-column>
          <el-table-column prop="storeCount" label="总库存" width="100"></el-table-column>
          <el-table-column prop="storeOverCount" label="总可用" width="100"></el-table-column>
          <el-table-column prop="putInCount" label="投放量" width="100">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                @click="
                  UpPutInCount = true;
                  updateRow = row;
                "
                >{{ row.putInCount }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="remainCount" label="剩余量" width="100"></el-table-column>
          <el-table-column prop="giftName" label="礼品名称"></el-table-column>
          <el-table-column prop="remarks" label="备注"></el-table-column>

          <!-- <el-table-column prop="bizStatus" width="150" label="状态"></el-table-column> -->
          <el-table-column prop="createTimeStr" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTimeStr }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTimeStr" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTimeStr }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button v-if="row.status !== 1" type="text" size="small" @click="gotoGiftEdit(row)"
                >编辑礼品
              </el-button>
              <el-button type="text" size="small" @click="deleteGiftCouponStatus(row.id, -1)"
                >删除
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="showSelectCoupon"
      append-to-body
    >
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>

    <el-dialog width="30%" title="修改投放量" :visible.sync="UpPutInCount" append-to-body>
      <el-input-number v-model="UpdatePutInCount"></el-input-number>
      <span slot="footer" class="dialog-footer">
        <el-button
          @click="
            UpPutInCount = false;
            UpdatePutInCount = 0;
          "
          >取 消</el-button
        >
        <el-button type="primary" @click="UpPutInCountClick">确 定</el-button>
      </span>
    </el-dialog>

    <el-dialog :visible.sync="dialogEditCouponInfoVisible" title="编辑礼品配置">
      <el-form
        :model="editCouponInfo"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editCouponInfo"
        :rules="editCouponRules"
      >
        <el-form-item label="券编码：" prop="ruleNo">
          <span>{{ editCouponInfo.ruleNo }}</span>
        </el-form-item>
        <el-form-item label="券名称：" prop="couponName">
          <span>{{ editCouponInfo.couponName }}</span>
        </el-form-item>
        <el-form-item label="总库存：" prop="storeCount">
          <span>{{ editCouponInfo.storeCount }}</span>
        </el-form-item>

        <el-form-item label="总可用：" prop="storeOverCount">
          <span>{{ editCouponInfo.storeOverCount }}</span>
        </el-form-item>
        <el-form-item label="投放量：" prop="putInCount" style="width: 85%">
          <el-input-number
            v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0"
            v-model="editCouponInfo.putInCount"
            controls-position="right"
            :step="1"
            :step-strictly="true"
            :controls="false"
            :min="1"
            @change="PutInCountChange()"
          ></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
          <span v-if="editCouponInfo.putID != '' && editCouponInfo.putID > 0">{{
            editCouponInfo.putInCount
          }}</span>
        </el-form-item>
        <el-form-item label="剩余量：" prop="remainCount">
          <span>{{ editCouponInfo.remainCount }}</span>
        </el-form-item>

        <el-form-item label="积分兑换区间：" prop="giftIdentifier" style="width: 85%">
          <el-select
            v-model="editCouponInfo.giftIdentifier"
            clearable
            placeholder="积分兑换区间"
            style="width: 100%"
            @change="changeGiftIdentifier"
          >
            <el-option
              v-for="item in giftIdentifierConfig"
              :key="item.identifier"
              :label="`${item.minBonus} - ${item.maxBonus}`"
              :value="item.identifier"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="礼品名称：" prop="giftName" style="width: 85%">
          <el-input v-model="editCouponInfo.giftName"></el-input>
        </el-form-item>
        <el-form-item label="礼品备注：" prop="remarks" style="width: 85%">
          <el-input v-model="editCouponInfo.remarks"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="saveEditCouponInfo()">保存</el-button>
          <el-button @click="dialogEditCouponInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import coupon from "@/components/Coupon";

import { mapGetters } from "vuex";
import {
  GetGiftCouponList,
  SaveGiftCouponInfo,
  GetGiftActivityDetail,
  DeleteGiftCouponStatus,
  UpdateGiftInfo,
  UpdateGiftCouponPutInNum
} from "@/api/dlsdgc-api";

export default {
  components: {
    customTable,
    customDateTime,
    coupon
  },
  data() {
    return {
      searchData: {
        id: "",
        couponName: "",
        giftName: ""
      },
      formData: {},
      confirmLoading: false,
      updateRow: null,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      showSelectCoupon: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      },
      editCouponRules: {
        putInCount: [{ required: true, message: "请输入券投放数据", trigger: "blur" }],
        giftIdentifier: [{ required: true, message: "请选择积分兑换区间", trigger: "blur" }],
        giftName: [{ required: true, message: "请输入礼品名称", trigger: "blur" }],
        remarks: [{ required: true, message: "请输入礼品备注", trigger: "blur" }]
      },
      dialogEditCouponInfoVisible: false,
      editCouponInfo: {
        activityID: "",
        ruleNo: "",
        ruleID: "",
        typeName: "",
        putID: "",
        couponName: "",
        subName: "",
        type: "",
        typeName: "",
        isPwdForVerify: false,
        couponYXQ: "",
        storeCount: "",
        storeOverCount: "",
        putInCount: "1",
        remainCount: "1",
        mallOrShopName: "",
        // isPwdForVerify: "",
        rewardCount: 0,
        giftName: "",
        remarks: "",
        giftIdentifier: ""
      },
      giftIdentifierConfig: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.id = this.$route.query.id || "0";
    this.getGiftActivityDetail();
  },
  methods: {
    getGiftCouponList: GetGiftCouponList,
    resetFun() {
      this.searchData.giftName = "";
      this.searchData.couponName = "";
    },
    getGiftIdentifierConfig(id) {
      // debugger;
      let temp = this.giftIdentifierConfig.filter(x => x.identifier == id);
      if (temp.length > 0) {
        return `${temp[0].minBonus} - ${temp[0].maxBonus}`;
      }
      return "";
    },
    getGiftActivityDetail() {
      var self = this;
      if (self.searchData.id > 0) {
        GetGiftActivityDetail({ activityId: self.searchData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data && response.d.data.bonusBandList) {
                self.giftIdentifierConfig = response.d.data.bonusBandList;
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    SelectCoupon(data) {
      console.log("选择券信息：", data.returnItem);
      debugger;
      this.showSelectCoupon = false;
      var couponInfo = data.returnItem;
      this.editCouponInfo = {
        activityID: this.searchData.id,
        ruleNo: couponInfo.RuleNo,
        putID: "",
        ruleID: couponInfo.ID, //券模板ID
        couponName: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        subName: couponInfo.Subtitle,
        typeName: couponInfo.TypeName,
        type: couponInfo.Type,
        couponYXQ: couponInfo.YXQ,
        isPwdForVerify: couponInfo.IsPwdForVerify,
        putInCount: "1",
        remainCount: "1",
        mallOrShopName: couponInfo.MallOrShopName,
        // isPwdForVerify: "",
        rewardCount: 0,
        giftName: "",
        remarks: "",
        giftIdentifier: ""
      };
      console.log("整理券信息：", this.editCouponInfo);
      this.dialogEditCouponInfoVisible = true;
    },
    saveEditCouponInfo() {
      console.log("编辑礼品券信息 = ", this.editCouponInfo);
      this.$refs.editCouponInfo.validate(valid => {
        if (valid) {
          this.editCouponInfo.mallID = this.mallId;
                      this.confirmLoading = true;

          if (this.editCouponInfo.putID == "") {
            this.editCouponInfo.storeOverCount =
              this.editCouponInfo.storeOverCount - this.editCouponInfo.putInCount; //更新总可用库存
            SaveGiftCouponInfo(this.editCouponInfo).then(res => {
              debugger
                          this.confirmLoading = false;

              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message({
                    message: "保存礼品券成功",
                    type: "success",
                    onClose: () => {
                      // this.getGiftCouponList();
                      window.location.reload();
                      //  this.$router.go(-1);
                    }
                  });
                } else {
                  debugger
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.e);
              }
            });
          } else {
            UpdateGiftInfo(this.editCouponInfo).then(res => {
                          this.confirmLoading = false;

              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message({
                    message: "更新礼品信息成功",
                    type: "success",
                    onClose: () => {
                      // this.getGiftCouponList();
                      window.location.reload();
                      //  this.$router.go(-1);
                    }
                  });
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.e);
              }
            });
          }
        } else {
          return false;
        }
      });
    },
    gotoGiftEdit(row) {
      debugger;
      this.editCouponInfo = row;
      this.dialogEditCouponInfoVisible = true;
    },
    PutInCountChange() {
      if (this.editCouponInfo.putInCount > this.editCouponInfo.storeOverCount) {
        this.$message.warning("投放量不能超过可用库存");
        this.editCouponInfo.putInCount = this.editCouponInfo.storeOverCount;
      }
      this.editCouponInfo.remainCount = this.editCouponInfo.putInCount;
    },
    UpPutInCountClick() {
      if (this.UpdatePutInCount > this.updateRow.storeOverCount) {
        this.$message.warning("变更投放量不能超过可用库存");
        return;
      }
      debugger;
      this.updateRow.putInCount += this.UpdatePutInCount;
      this.updateRow.updatePutInCount = this.UpdatePutInCount;
      this.updateRow.remainCount += this.UpdatePutInCount;
      this.updateRow.storeOverCount -= this.UpdatePutInCount;
      this.UpPutInCount = false;
      this.UpdatePutInCount = 0;
      UpdateGiftCouponPutInNum(this.updateRow).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "更新礼品券投放数量成功",
              type: "success",
              onClose: () => {
                // this.getGiftCouponList();
                // window.location.reload();
                //  this.$router.go(-1);
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    changeGiftIdentifier() {},
    deleteGiftCouponStatus(gid, status) {
      var self = this;
      self
        .$confirm(
          "此操作将会" +
            (status == 1 ? "上线" : status == 0 ? "下线" : "删除") +
            "该礼品, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          DeleteGiftCouponStatus({ id: gid, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    // self.getGiftActivityList();
                    window.location.reload();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => {});
    }
  }
};
</script>

<style lang="scss" scoped>
</style>
