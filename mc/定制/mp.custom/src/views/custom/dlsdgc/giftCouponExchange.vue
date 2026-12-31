<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="200px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员手机号：">
                  <el-input placeholder="会员手机号" v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="会员卡号" v-model="searchData.CardNO" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员可用兑换积分：">
                  <span>{{ userData.usableBonus }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-form-item>
                <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询会员积分</el-button>
                <el-button size="small" round @click="reset">重 置</el-button>
              </el-form-item>
            </el-row>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <div class="mg-tit-bar">
            <h4>积分可兑换礼品</h4>
          </div>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="礼品ID" width="80"></el-table-column>
            <el-table-column prop="giftName" label="礼品名称"></el-table-column>
            <el-table-column prop="couponName" label="券名称"></el-table-column>
            <el-table-column prop="remarks" label="备注"></el-table-column>
            <el-table-column prop="putInCount" label="投放库存" width="100"></el-table-column>
            <el-table-column prop="remainCount" label="剩余库存" width="100"></el-table-column>
            <el-table-column prop="operation" label="操作">
              <template slot-scope="{ row }">
                <el-button v-if="row.remainCount > 0" type="text" size="small" @click="showExchangeGift(row)">立即兑换
                </el-button>
                <el-button v-if="row.remainCount <= 0" type="text" size="small" disabled>已售罄
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <!-- <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          /> -->
        </div>
      </div>
    </div>

    <el-dialog :visible.sync="dialogEditCouponInfoVisible" title="确认兑换">
      <el-form :model="editCouponInfo" label-position="right" label-width="180px" v-loading="table.confirmLoading"
        ref="editCouponInfo">
        <el-form-item label="会员卡号：" prop="cardNo">
          <span>{{ userData.cardNo }}</span>
        </el-form-item>
        <el-form-item label="用户名：" prop="cardNo">
          <span>{{ userData.nickName }}</span>
        </el-form-item>

        <el-form-item label="会员等级：" prop="cardNo">
          <span>{{ userData.level }}</span>
        </el-form-item>

        <el-form-item label="可兑换积分：" prop="cardNo">
          <span>{{ userData.usableBonus }}</span>
        </el-form-item>

        <el-form-item label="礼品名称：" prop="giftName">
          <span>{{ editCouponInfo.giftName }}</span>
        </el-form-item>
        <el-form-item label="券名称：" prop="couponName">
          <span>{{ editCouponInfo.couponName }}</span>
        </el-form-item>
        <el-form-item label="礼品备注：" prop="remarks">
          <span>{{ editCouponInfo.remarks }}</span>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="doExchangeGift()">兑换并核销</el-button>
          <el-button @click="dialogEditCouponInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";

import { mapGetters } from "vuex";
import { GetGiftCouponInfo, DoExchangeGift } from "@/api/dlsdgc-api";

export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        ID: "",
        Mobile: "",
        CardNO: ""
      },
      userData: {
        cardNo: "",
        nickName: "",
        level: "",
        usableBonus: ""
      },
      table: {
        pageIndex: 0,
        pageSize: 10,
        total: 0,
        listLoading: false,
        confirmLoading: false
      },
      tableData: [],

      dialogEditCouponInfoVisible: false,
      editCouponInfo: {
        couponName: "",
        giftName: "",
        remarks: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.ID = this.$route.query.id || "0";
  },
  methods: {
    getList() {
      if (
        (this.searchData.Mobile == null ||
          String.prototype.trim.call(this.searchData.Mobile) === "") &&
        (this.searchData.CardNO == null ||
          String.prototype.trim.call(this.searchData.CardNO) === "")
      ) {
        this.$message.error("请输入用户信息");
        return false;
      }


      this.table.listLoading = true;

      GetGiftCouponInfo(this.searchData).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data && response.d.data.giftCouponInfoList) {
            this.tableData = response.d.data.giftCouponInfoList;
            this.userData.cardNo = response.d.data.cardNo;
            this.userData.nickName = response.d.data.nickName;
            this.userData.level = response.d.data.level;
            this.userData.usableBonus = response.d.data.usableBonus;

            this.table.total = response.d.data.giftCouponInfoList.length;
          } else {
            this.$message.error(response.d.msg);
            this.tableData = [];
            this.userData = {
              cardNo: "",
              nickName: "",
              level: "",
              usableBonus: ""
            };
          }
        }
        this.table.listLoading = false;
      });
    },
    doExchangeGift() {
      var self = this;
      debugger;
      if (self.searchData.ID > 0 && (self.searchData.Mobile != "" || self.searchData.CardNO != "")) {
        self.table.confirmLoading = true;

        DoExchangeGift({
          ActivityID: self.searchData.ID,
          GiftID: self.editCouponInfo.id,
          Bonus: self.userData.usableBonus,
          CardNO: self.searchData.CardNO,
          Mobile: self.searchData.Mobile
        })
          .then(response => {
            self.table.confirmLoading = false;

            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message.success("兑换并核销成功");
                self.dialogEditCouponInfoVisible = false;
                // window.location.reload(); //页面强刷
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {
            // self.table.confirmLoading = false;
          });
      } else {
        self.$message.error("请先查询用户信息");
      }
    },
    showExchangeGift(row) {
      debugger;
      this.editCouponInfo = row;
      this.dialogEditCouponInfoVisible = true;
    },
    reset() {
      this.searchData.Mobile = "";
      this.searchData.CardNO = "";
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    }
  }
};
</script>

<style lang="scss" scoped></style>
