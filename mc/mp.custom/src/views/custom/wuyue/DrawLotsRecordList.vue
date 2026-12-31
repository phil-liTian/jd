<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="GetDrawLotsRecord">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="抽签商品名称：" prop="itemTitle">
                  <el-input v-model="searchData.itemTitle" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="手机号：" prop="mobile">
                  <el-input v-model="searchData.mobile" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="是否白名单：">
                  <el-select
                    v-model="searchData.hasWhiteList"
                    clearable
                    placeholder="是否白名单"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in whiteListConfig"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="申请时间：">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="applyTimeStart"
                    endKey="applyTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开奖时间：">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="drawTimeStart"
                    endKey="drawTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="gotoPage()" type="primary">中奖记录</el-button>
          <el-button plain size="small" @click="exportData()" type="primary">导出</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="recordNo" label="编号" width="100"></el-table-column>
          <el-table-column prop="userID" label="用户ID"></el-table-column>
          <el-table-column prop="userName" label="用户"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="cardTitle" label="会员等级"></el-table-column>
          <el-table-column prop="itemTitle" label="商品名称"></el-table-column>
          <el-table-column prop="specName" label="规格" width="200%"></el-table-column>
          <el-table-column prop="payBonus" label="积分"></el-table-column>
          <el-table-column prop="hasWhiteList" label="白名单">
            <template slot-scope="{ row }">
              <span>{{ row.hasWhiteList ? "是" : "否" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="applyTime" label="申请时间" width="180"></el-table-column>
          <el-table-column prop="applyUser" label="申请人"></el-table-column>
          <el-table-column prop="signNo" label="签号"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" v-if="row.hasWhiteList" size="small" @click="addWhiteList(row, 0)"
                >取消白名单</el-button
              >
              <el-button type="text" v-else size="small" @click="addWhiteList(row, 1)"
                >设为白名单</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :visible.sync="dialogEditBestTradingRankVisible" title="修改分类权重" width="30%">
      <el-form
        :model="editBestTradingRank"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editBestTradingRank"
      >
        <el-form-item label="标题：" prop="title">
          <span>{{ editBestTradingRank.title }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number
            v-model="editBestTradingRank.rank"
            controls-position="right"
            :step="1"
            :step-strictly="true"
            :controls="false"
            :min="1"
          ></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="updateBestTradingRank()">保存</el-button>
          <el-button @click="dialogEditBestTradingRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { GetDrawLotsRecord, AddDrawLotsWhiteList } from "@/api/wy-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        itemTitle: null,
        mobile: null,
        hasWhiteList: null,
        applyTimeStart: null,
        applyTimeEnd: null,
        drawTimeStart: null,
        drawTimeEnd: null
      },
      whiteListConfig: [
        {
          key: 0,
          value: "非白名单"
        },
        {
          key: 1,
          value: "白名单用户"
        }
      ],
      editBestTradingRank: {
        id: 0,
        title: "",
        rank: 0
      },
      dialogEditBestTradingRankVisible: false,
      confirmLoading: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    GetDrawLotsRecord: GetDrawLotsRecord,
    exportData() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + encodeURIComponent(item[1]);
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YuBei/ExportDrawLotsRecordList?${parm}`;
    },
    gotoPage() {
      //中奖列表
      this.$router.push({
        name: "DrawLotsOwnList",
        query: { mallid: this.mallId }
      });
    },
    addWhiteList(row, status) {

      AddDrawLotsWhiteList({
        recordID: row.id,
        itemID: row.itemID,
        userID: row.userID,
        hasWhiteList: status == 1 ? true : false
      }).then(res => {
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
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  },
  mounted() {}
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status1 {
  color: green;
}
.status0 {
  color: red;
}
</style>
