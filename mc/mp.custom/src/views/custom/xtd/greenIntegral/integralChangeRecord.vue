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
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input v-model="searchData.CardNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="积绿心类型">
                  <el-select v-model="searchData.Type" placeholder="请选择" clearable>
                    <el-option label="消费积绿心" :value="1"> </el-option>
                    <el-option label="iTiandi积分兑换" :value="2"> </el-option>
                    <el-option label="公益捐赠" :value="3"> </el-option>
                    <el-option label="任务奖励" :value="4"> </el-option>
                    <el-option label="礼品兑换" :value="5"> </el-option>
                    <el-option label="活动扣减" :value="6"> </el-option>
                    <el-option label="微信运动" :value="7"> </el-option>
                    <el-option label="光盘打卡" :value="8"> </el-option>
                    <el-option label="自带杯活动" :value="9"> </el-option>
                    <el-option label="新能源缴费" :value="10"> </el-option>
                    <el-option label="手动调整" :value="11"> </el-option>
                    <el-option label="低碳打卡" :value="12"> </el-option>
                    <el-option label="低碳答题" :value="13"> </el-option>
                    <el-option label="公益事件" :value="14"> </el-option>
                    <el-option label="其它" :value="99"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="积绿心时间">
                  <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="CreateTimeStart"
                    endKey="CreateTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                    <el-option label="绿心已回滚" :value="-2"> </el-option>
                    <el-option label="失败" :value="-1"> </el-option>
                    <el-option label="正常积绿心" :value="1"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" @click="modifyVipBonus" type="primary">调整绿心</el-button>
          <el-button plain size="small" @click="exportData" type="primary">下载绿心明细</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="会员卡号" prop="CardNo" width="160"></el-table-column>
            <el-table-column label="外部编号" prop="RefId" width="160"></el-table-column>
            <el-table-column label="手机号" prop="Mobile" width="120"></el-table-column>
            <el-table-column label="积绿心时间" prop="UpdateTime" width="150">
              <template slot-scope="{ row }">
                {{ `${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column label="积绿心类型" prop="Type">
              <template slot-scope="{ row }">
                {{ typeEnum[row.Type] }}
              </template>
            </el-table-column>
            <el-table-column label="增减绿心" prop="Integral" width="120"></el-table-column>
            <el-table-column label="创建时间" prop="CreateTime" width="150">
              <template slot-scope="{ row }">
                {{ `${$moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column label="备注" prop="Reason"></el-table-column>
            <el-table-column label="状态" fixed="right">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-dialog title="绿心变更" :visible.sync="modifyVipBonusVisible" v-if="modifyVipBonusVisible" width="800px">
      <el-form :model="formData" label-width="150px" ref="formData">
        <el-form-item label="会员卡号/手机号：" prop="KeyWord" :rules="[
          { required: true, message: '请填写会员卡号或者手机号', trigger: 'blur' }
        ]">
          <el-input v-model="formData.KeyWord" autocomplete="off" placeholder="会员卡号/手机号" @blur="keyWordBlur"
            @keyup.enter.native="keyWordBlur"></el-input>
        </el-form-item>
        <el-form-item v-if="formData.UserId > 0">
          <el-descriptions :column="2" v-if="formData.UserId > 0">
            <el-descriptions-item label="会员卡号">{{ formData.CardNo }}</el-descriptions-item>
            <el-descriptions-item label="手机号">{{ formData.Mobile }}</el-descriptions-item>
            <el-descriptions-item label="当前绿心">{{ formData.UsableIntegral }}</el-descriptions-item>
            <el-descriptions-item label="激活时间">
              {{ `${formData.CreateTime ? $moment(formData.CreateTime).format("YYYY-MM-DD HH:mm:ss") : ""}` }}
            </el-descriptions-item>
          </el-descriptions>
        </el-form-item>
        <el-form-item label="增减绿心：" :rules="[{ required: true, message: '请填写变更绿心', trigger: 'blur' }]" prop="Integral">
          <el-row>
            <el-col :span="8">
              <el-radio-group v-model="formData.ModifyType">
                <el-radio :label="1">增加</el-radio>
                <el-radio :label="2">减少</el-radio>
              </el-radio-group>
            </el-col>
            <el-col :span="8">
              <el-input v-model="formData.Integral" autocomplete="off" placeholder="变更绿心"></el-input>
            </el-col>
          </el-row>
        </el-form-item>
        <el-form-item label="备注：" prop="Reason">
          <el-input type="textarea" :rows="2" placeholder="备注" v-model="formData.Reason">
          </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="modifyVipBonusVisible = false">取 消</el-button>
        <el-button type="primary" @click="doModifyVipBonus">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import { getGreenIntegralChangeRecord, exportGreenIntegralChangeRecord, getGreenUser, modifyIntegral } from "@/api/xtd-api";
import { mapGetters } from "vuex";
import moment from "moment";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        CardNo: "",
        Mobile: "",
        ShopName: "",
        TradeSerialNo: "",
        Status: "",
        CreateTimeStart:moment(new Date()).subtract(1, 'month').format('YYYY-MM-DD 00:00:00'),
        CreateTimeEnd:moment(new Date()).add(1, 'day').format('YYYY-MM-DD 00:00:00'),
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        "-2": "绿心已回滚",
        "-1": "失败",
        0: "正在处理",
        1: "正常积绿心"
      },
      typeEnum: {
        1: "消费绿心",
        2: "iTiandi积分兑换",
        3: "公益捐赠",
        4: "任务奖励",
        5: "礼品兑换",
        6: "活动扣减",
        7: "微信运动",
        8: "光盘打卡",
        9: "自带杯活动",
        10: "新能源缴费",
        11:"手动调整",
        12:"低碳打卡",
        13:"低碳答题",
        14:"公益事件",
        99: "其它"
      },
      formData: {},
      modifyVipBonusVisible: false,
      GetGreenUserMessage: "",
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    validateCardInfo(rule, value, callback) {
      if (!value) {
        callback(new Error("请填写会员卡号或手机号"));
      } else {
        if (this.formData.UserId == 0) {

          callback(new Error());
        } else {
          callback();
        }
      }
    },
    keyWordBlur(value) {
      this.formData = {
        ...this.formData, ...{
          UserId: 0,
          Mobile: "",
          CardNo: "",
          UsableIntegral: "",
          CreateTime: ""
        }
      }
      if (value) {
        getGreenUser({ KeyWord: this.formData.KeyWord }).then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              var data = response.d.data
              this.formData = {
                ...this.formData, ...{
                  UserId: data.UserId,
                  Mobile: data.Mobile,
                  CardNo: data.CardNo,
                  UsableIntegral: data.UsableIntegral,
                  CreateTime: data.CreateTime
                }
              }
            } else {
              this.GetGreenUserMessage = "该会员卡号/手机号不存在";
            }
          } else {
            this.GetGreenUserMessage = "该会员卡号/手机号不存在";
          }
        }).catch(err => {
          this.GetGreenUserMessage = "该会员卡号/手机号不存在";
        })
      }
    },
    doModifyVipBonus() {
      this.$refs["formData"].validate(valid => {
        if (valid) {
          if(this.formData.UserId<=0){
              this.keyWordBlur(this.formData.KeyWord)
              return 
          }
          modifyIntegral({ ...this.formData,Integral:this.formData.ModifyType==1?this.formData.Integral:-this.formData.Integral }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.modifyVipBonusVisible = false;
                this.getList()
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          }).catch(err => {
            this.$message.error(err.e || "网络异常，请稍后重试");
          })
        }
      });
    },
    modifyVipBonus() {
      this.formData = _.cloneDeep({
        KeyWord: "",
        ModifyType: 1,
        Integral: "",
        Reason: "",
        UserId: 0,
        Mobile: "",
        CardNo: "",
        UsableIntegral: "",
        CreateTime: ""
      })
      this.modifyVipBonusVisible = true;
    },
    exportData() {
      exportGreenIntegralChangeRecord({ ...this.searchData }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.$confirm("导出成功是否到下载中心下载?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}&groupID=6`;
                this.isShowSelectFieldDialog = false;
                window.open(gourl);
              })
              .catch(() => { });
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getGreenIntegralChangeRecord(this.searchData).then(response => {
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

.demo-table-expand {
  font-size: 0;
}

.demo-table-expand /deep/ .el-form-item__label {
  width: 70px;
}

.demo-table-expand .el-form-item {
  margin-right: 0;
  margin-bottom: 0;
  width: 100%;
}
</style>
