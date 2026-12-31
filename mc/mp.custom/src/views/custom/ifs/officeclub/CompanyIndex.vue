<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="IFSCompanyList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="7">
                <el-form-item label="公司名称">
                  <el-input placeholder="公司名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="地址信息">
                  <el-input placeholder="地址信息" v-model="searchData.Address" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="edit()" type="primary">新增公司</el-button>
          <el-upload
            style="display: inline-block; margin-left: 10px; margin-right: 10px"
            :action="uploadUrl"
            :on-success="excelSucc"
            :show-file-list="false"
          >
            <el-button plain size="small" type="primary">导入</el-button>
          </el-upload>

          <el-button plain size="small" @click="DownLoadTemplate" type="primary"
            >下载模板</el-button
          >
          <el-button plain size="small" @click="isEditCoupon = true" type="primary"
            >编辑券奖励</el-button
          >
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="CompanyName" label="公司名称"></el-table-column>
          <el-table-column prop="Address" label="公司地址"> </el-table-column>
          <el-table-column prop="CreateTime" width="250" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" width="250" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="edit(row)">编辑</el-button>
              <el-button type="text" size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog title="新增公司" :visible.sync="ShowaddCompany" width="500px">
      <el-form :model="addCompany" label-width="80px">
        <el-form-item label="公司名称">
          <el-input v-model="addCompany.CompanyName"></el-input>
        </el-form-item>
        <el-form-item label="公司地址">
          <el-select
            :style="{ width: '100%' }"
            v-model="addCompany.Address"
            allow-create
            default-first-option
            placeholder="请选择楼层"
          >
            <el-option v-for="(item, index) in Address" :key="index" :value="item"> </el-option>
          </el-select>

          <!-- <el-input v-model="addCompany.Address"></el-input> -->
        </el-form-item>
        <el-form-item label="楼层">
          <el-select
            :style="{ width: '100%' }"
            v-model="addCompany.Floor"
            multiple
            filterable
            allow-create
            default-first-option
            placeholder="请选择楼层"
          >
            <el-option v-for="(item, index) in FloorList" :key="index" :value="item"> </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button
          @click="
            ShowaddCompany = false;
            addCompany = { Floor: [] };
          "
          >取 消</el-button
        >
        <el-button type="primary" @click="SaveaddCompany">保 存</el-button>
      </div>
    </el-dialog>

    <el-dialog
      :title="'编辑券奖励'"
      @open="EditCoupon_open"
      :visible.sync="isEditCoupon"
      width="800px"
    >
      <el-button
        type="primary"
        size="small"
        plain
        icon="el-icon-plus"
        @click="showSelectCoupon = true"
        >选择</el-button
      >
      <el-table :data="CouponOfficeClub.putInCoupon" class="list-table" stripe>
        <el-table-column prop="MallOrShopName" label="发放方名称" min-width="160"></el-table-column>
        <el-table-column prop="RuleNo" label="券编号" width="180"></el-table-column>
        <el-table-column prop="Name" label="券名称" width="160"></el-table-column>
        <el-table-column prop="StoreCount" label="总库存" width="80"></el-table-column>
        <el-table-column prop="StoreOverCount" label="总可用" width="80"></el-table-column>
        <el-table-column prop="PutInCount" label="投放量" width="100">
          <template slot-scope="{ row }">
            <el-input-number
              v-if="!row.PutID"
              size="mini"
              v-model="row.PutInCount"
              controls-position="right"
              :step="1"
              :step-strictly="true"
              :controls="false"
              @change="PutInCountChange(row)"
              :min="1"
            ></el-input-number>
            <el-link
              v-else
              type="primary"
              @click="
                UpPutInCount = true;
                updaterow = row;
              "
              >{{ row.PutInCount }}</el-link
            >
          </template>
        </el-table-column>
        <el-table-column prop="RemainCount" label="剩余量" width="80"></el-table-column>
        <el-table-column prop="RewardCount" label="单次发放" width="100">
          <template slot-scope="{ row }">
            <el-input-number
              v-model="row.RewardCount"
              controls-position="right"
              size="mini"
              :step="1"
              :step-strictly="true"
              :controls="false"
              @change="RewardCountChange(row)"
              :min="1"
            ></el-input-number>
          </template>
        </el-table-column>
        <el-table-column prop="" label="操作" width="80" fixed="right">
          <template slot-scope="{ $index }">
            <el-button type="text" size="default" @click="removeHandle($index)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="SaveCoupon">提 交</el-button>
        <el-button type="primary" @click="isEditCoupon = false">取 消</el-button>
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
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import coupon from "@/components/Coupon";
import {
  IFSCompanyList,
  SaveIFSCompany,
  DelIFSCompany,
  SaveCouponOfficeClub,
  CouponConfig
} from "@/api/ifs-api";

import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    coupon
  },
  data() {
    return {
      TemplateUrl: process.env.VUE_APP_Custom + "/IFSOfficeClub/DownLoadTemplate",
      updaterow: null,
      UpdatePutInCount: 0,
      CouponOfficeClub: {
        putInCoupon: []
      },
      isEditCoupon: false,
      UpPutInCount: false,
      showSelectCoupon: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      },

      FloorList: ["B2", "B1", "1F", "2F", "3F", "4F", "5F", "6F", "7F", "8F", "9F", "10F"],
      Address:["T1","T2"],
      addCompany: {
        CompanyName: "",
        Address: "",
        Floor: []
      },
      ShowaddCompany: false,
      searchData: {
        Name: null,
        Address: null
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    uploadUrl() {
      return process.env.VUE_APP_Custom + "/IFSOfficeClub/ImportCompany?mallID=" + this.mallId;
    }
  },
  methods: {
    removeHandle(index) {
      this.CouponOfficeClub.putInCoupon.splice(index, 1);
    },
    DownLoadTemplate() {
      window.open(this.TemplateUrl);
    },
    excelSucc(res, file, fileList) {
      if (res.d) {
        this.$message.success("导入成功");
        this.$refs.customTab.getList();
      } else {
        this.$message.warning(res.e);
      }
    },
    EditCoupon_open() {
      CouponConfig({}).then(res => {
        if (res.d) {
          this.CouponOfficeClub = res.d;
        }
      });
    },
    PutInCountChange(row) {
      if (row.PutInCount > row.StoreOverCount) {
        this.$message.warning("投放量不能超过可用库存");
        row.PutInCount = row.StoreOverCount;
      }
      row.RemainCount = row.PutInCount;
    },
    UpPutInCountClick() {
      if (this.updaterow.PutInCount + this.UpdatePutInCount > this.updaterow.StoreOverCount) {
        this.$message.warning("投放量不能超过可用库存");
        return;
      }
      this.updaterow.PutInCount += this.UpdatePutInCount;
      this.updaterow.UpdatePutInCount = this.UpdatePutInCount;
      this.updaterow.RemainCount += this.UpdatePutInCount;
      this.UpPutInCount = false;
      this.UpdatePutInCount = 0;
    },
    SelectCoupon(data) {
      this.showSelectCoupon = false;
      this.CouponOfficeClub.putInCoupon.push(data.returnItem);
    },
    RewardCountChange(row) {
      if (row.RewardCount > row.PutInCount) {
        this.$message.warning("单次发放量不能超过投放量");
        row.RewardCount = row.PutInCount;
      }
    },
    SaveCoupon() {
      SaveCouponOfficeClub(this.CouponOfficeClub).then(res => {
        if (res.d) {
          this.$message.success("保存成功");
          this.isEditCoupon = false;
        }
      });
    },
    SaveaddCompany() {
      SaveIFSCompany(this.addCompany).then(res => {
        if (res.d) {
          this.$message.success("保存成功");
          this.ShowaddCompany = false;
          this.$refs.customTab.getList();
        }
      });
    },
    IFSCompanyList,
    edit(row) {
      this.ShowaddCompany = true;
      if (row) {
        this.addCompany = row;
      } else {
        this.addCompany = { Floor: [] };
      }
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该公司信息?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelIFSCompany({ ID: row.ID }).then(res => {
            if (res.d) {
              then.$refs.customTab.getList();
              then.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              then.$message.error(res.e);
            }
          });
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped>
.el-input-number--mini {
  width: 80px;
}
</style>