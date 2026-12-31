<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getCouponMappingList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="券名称">
                  <el-input placeholder="券名称" v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="第三方券名称">
                  <el-input placeholder="第三方券名称" v-model="searchData.refName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="showSelectCoupon = true" type="primary">新增券配置</el-button>
          <el-button plain size="small" @click="gotoRecord" type="primary">券记录列表</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="配置ID" width="80"></el-table-column>
          <el-table-column prop="ruleID" label="券规则ID"></el-table-column>
          <el-table-column prop="ruleNo" label="券规则编号"></el-table-column>
          <el-table-column prop="name" label="券名称"></el-table-column>
          <el-table-column prop="refRuleID" label="第三方券ID"></el-table-column>
          <el-table-column prop="refName" label="第三方券名称"></el-table-column>

          <el-table-column label="配置状态" prop="status">
            <template slot-scope="scope">
              <el-tag :type="orderStatusCssInit(scope.row.status)">{{
                orderStatusInit(scope.row.status)
              }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="createTime" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <el-button v-if="row.status !== 1" type="text" size="small" @click="gotoGiftEdit(row)">编辑券配置
              </el-button>
              <el-button type="text" size="small" v-if="row.status !== 1" @click=" changeCouponStatus(row.id, 1)">上架
              </el-button>
              <el-button type="text" size="small" v-if="row.status === 1" @click=" changeCouponStatus(row.id, 2)">下架
              </el-button>
              <el-button type="text" size="small" v-if="row.status !== 1" @click="changeCouponStatus(row.id, -1)">删除
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>

    <el-dialog :visible.sync="dialogEditCouponInfoVisible" title="编辑券配置">
      <el-form :model="editCouponInfo" v-loading="confirmLoading" label-position="right" label-width="180px"
        ref="editCouponInfo" :rules="editCouponRules">
        <el-form-item label="券ID：" prop="ruleID">
          <span>{{ editCouponInfo.ruleID }}</span>
        </el-form-item>
        <el-form-item label="券编码：" prop="ruleNo">
          <span>{{ editCouponInfo.ruleNo }}</span>
        </el-form-item>
        <el-form-item label="券名称：" prop="name">
          <span>{{ editCouponInfo.name }}</span>
        </el-form-item>
        <el-form-item label="第三方券ID：" prop="refRuleID" style="width: 85%">
          <el-input v-model="editCouponInfo.refRuleID"></el-input>
        </el-form-item>
        <el-form-item label="第三方券名称：" prop="refName" style="width: 85%">
          <el-input v-model="editCouponInfo.refName"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="saveEditCouponInfo()">保存</el-button>
          <el-button @click="dialogEditCouponInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>


    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>

  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import coupon from "@/components/Coupon";

import { mapGetters } from "vuex";
import {
  GetCouponMappingList,
  GetCouponMappingInfo,
  SaveCouponMappingInfo,
  GetCouponMappingLogs,
  UpdateCouponMappingStatus
} from "@/api/jiatinghui-api";

export default {
  components: {
    customTable,
    coupon
  },
  data() {
    return {
      searchData: {
        name: "",
        refName: ""
      },
      formData: {},
      confirmLoading: false,
      showSelectCoupon: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&type=5&platformsToShow="1,3"&orgurl='
      },
      editCouponRules: {
        ruleID: [{ required: true, message: "请选择券", trigger: "blur" }],
        refRuleID: [{ required: true, message: "请输入第三方券信息", trigger: "blur" }]
      },
      dialogEditCouponInfoVisible: false,
      editCouponInfo: {
        id: 0,
        configNo: "",
        ruleID: "",
        ruleNo: "",
        name: "",
        refRuleID: "",
        refName: ""
      },
      dialoglogVisible: false,
      logsData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

  },
  methods: {
    getCouponMappingList: GetCouponMappingList,
    resetFun() {
      this.searchData.name = "";
      this.searchData.refName = "";
    },
    orderStatusInit(status) {
      if (status == 1) return "已上架";
      else if (status == 2) return "已下架";
      return "草稿";
    },
    orderStatusCssInit(status) {
      if (status == 0) return "info";
      else if (status == 3) return "success";
      else if (status == 2) return "danger";
      else if (status == 1) return "success";
      return "info";
    },
    showLogs(cid) {
      GetCouponMappingLogs({ id : cid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    getCouponMappingInfo(id) {
      var self = this;
      GetCouponMappingInfo({ Id: id })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              self.editCouponInfo = response.d.data;
            } else {
              self.$message.error(response.d.msg);
            }
          } else {
            self.$message.error(response.e);
          }
        })
        .catch(() => { });
    },
    SelectCoupon(data) {
      console.log("选择券信息：", data.returnItem);
      debugger;
      this.showSelectCoupon = false;
      var couponInfo = data.returnItem;
      this.editCouponInfo = {
        ruleNo: couponInfo.RuleNo,
        ruleID: couponInfo.ID, //券模板ID
        name: couponInfo.Name,
        refRuleID: "",
        refName: ""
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

          SaveCouponMappingInfo(this.editCouponInfo).then(res => {
            debugger
            this.confirmLoading = false;
            this.dialogEditCouponInfoVisible = false;
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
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
          return false;
        }
      });
    },
    gotoGiftEdit(row) {
      debugger;
      this.editCouponInfo = row;
      this.dialogEditCouponInfoVisible = true;
    },
    gotoRecord(){
      window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/jiatinghui/parkCouponRecordList?mallid=${this.mallId}`
        );
    },
    changeCouponStatus(gid, status) {
      var self = this;
      self
        .$confirm(
          "此操作将会" +
          (status == 1 ? "上线" : status == 2 ? "下线" : "删除") +
          "该配置, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          UpdateCouponMappingStatus({ id: gid, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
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
        .catch(() => { });
    }
  }
};
</script>

<style lang="scss" scoped></style>
