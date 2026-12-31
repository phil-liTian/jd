<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="IFCConsumeSendCouponRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.Mobile" clearable style="min-width: 400px">
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="券名称">
                  <el-input placeholder="券名称" v-model="searchData.CouponName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="分类">
                  <el-select style="width: 100%" v-model="searchData.RuleId" clearable placeholder="全部">
                    <el-option v-for="item in AllRules" :key="item.Id" :value="item.Id" :label="item.Name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="操作时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="Begin" endKey="End">
                  </custom-date-time>
                </el-form-item>
              </el-col> 
              <el-col :span="8">
                <el-form-item label="发券状态">
                  <el-select style="width: 100%" v-model="searchData.Status" clearable placeholder="全部">
                    <el-option v-for="item in SendCouponStatus" :key="item.val" :value="item.val" :label="item.txt"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="addconsume()" type="primary">添加消费</el-button>
          <el-button plain size="small" v-if="checkPermission('consumeExport')" @click="Export()" type="primary">导出
          </el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="OrderId" label="订单ID"></el-table-column>
          <el-table-column prop="Status" label="发券状态">
            <template slot-scope="{ row }">
              {{statusTxt(row.Status)}}
            </template>
          </el-table-column>
          <el-table-column prop="CouponName" label="券名称"></el-table-column>
          <el-table-column prop="CouponNum" label="券数量"></el-table-column>
          <el-table-column prop="SendTime" label="发券时间" :min-width="90"></el-table-column>
          <el-table-column prop="Mobile" label="会员手机号"></el-table-column>
          <el-table-column prop="RuleName" label="规则名称"></el-table-column>
          <el-table-column prop="TotalAmount" label="消费总金额"></el-table-column>
          <el-table-column prop="TotalBouns" label="获得消费积分"></el-table-column>
          <el-table-column prop="Creator" label="操作人"></el-table-column>
          <el-table-column prop="CreateTime" label="操作时间" :min-width="90"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="addconsume(row.ID)">查看详情</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customDateTime from "@/components/customDateTime";
import {
  IFCConsumeGetConfig,
  IFCConsumeSendCouponRecordList,
  IFCConsumeSendCouponRecordListExport
} from "@/api/ifc-api";

import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      AllRules: [],
      searchData: {
        Mobile: null,
        RuleId: null,
        CouponName: null,
        Begin: null,
        End: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      SendCouponStatus:[
        {txt:"未发券",val:0},
        {txt:"已发券",val:1},
        {txt:"发券失败",val:2},
      ]
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    addconsume(id) {
      if (id) {
        this.$router.push(`EditConsume?mallid=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`Consume?mallid=${this.mallId}`);
      }
    },
    IFCConsumeSendCouponRecordList: IFCConsumeSendCouponRecordList,
    Export() {
      let that = this;
      IFCConsumeSendCouponRecordListExport(this.searchData).then(res => {
        if (res.d) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {

              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${that.$route.query.mallid}&groupID=${that.$route.query.groupID}`;
              window.open(gourl);
            })
            .catch(() => { });
        }
      });
    },
    statusTxt(val) {
      let temp= this.SendCouponStatus.filter(x=>x.val==val)
      if(temp.length>0){
        return temp[0].txt
      }
      return "";
    }
  },
  mounted() {
    // console.info(this.checkPermission('IFCConsume111'))
    IFCConsumeGetConfig({}).then(res => {
      this.AllRules = res.d.Rules;
    });
  }
};
</script>
<style scoped>

</style>
