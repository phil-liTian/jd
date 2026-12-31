<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="12">
                <el-form-item label="活动名称">
                  <el-input
                    v-model="searchData.LotteryName"
                    placeholder="请输入活动名称"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="活动类型">
                  <el-select
                    v-model="searchData.LotteryType"
                    style="width: 100%"
                    placeholder="请选择活动类型"
                  >
                    <el-option
                      :value="item.Code"
                      :label="item.Name"
                      v-for="item in typeList"
                      :key="item.Code"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle">
                搜索
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-link :href="aLink" target="_blank">
            <el-button plain size="small" type="primary">新增游戏活动</el-button></el-link
          >
        </div>

        <div class="mg-result-box">
          <el-table :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="" width="100">
              <template slot-scope="{ $index }">
                <el-radio
                  v-model="checked"
                  @change="selectItem($index)"
                  :label="tableData[$index].LotteryID"
                  :key="$index"
                ></el-radio>
              </template>
            </el-table-column>
            <el-table-column label="游戏类型" prop="LotteryTypeName" width="180"></el-table-column>
            <el-table-column label="游戏ID" prop="LotteryID"> </el-table-column>
            <el-table-column label="活动名称" prop="LotteryName"> </el-table-column>
            <el-table-column label="是否次日清零">
              <template slot-scope="scope">
                {{ scope.row.IsDailyCleared ? "是" : "否" }}
              </template>
            </el-table-column>
            <el-table-column label="游戏有效期" prop="LotteryTime"> </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="TotalCount > 0"
            :total="TotalCount"
            :page.sync="table.PageIndex"
            :limit.sync="table.PageSize"
            layout="total, prev, pager, next, jumper"
            @pagination="paginationFunc"
          >
          </el-pagination>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getTypeList, getInfoList } from "@/api/game";
import { param2Obj } from "@/utils";
import config from "@/utils/config";
export default {
  name: "SelectGameActivity",
  data() {
    return {
      searchData: {
        LotteryName: "",
        LotteryType: ""
      },
      checked: "",
      typeList: [],
      table: {
        PageIndex: 1,
        PageSize: 20
      },
      LuckDrawType: 0, // 不传或传0只返回新版抽奖， 传1返回所有抽奖
      selected: {},
      listLoading: true,
      TotalCount: 0,
      tableData: [],
      aLink: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created() {},
  async mounted() {
    this.aLink = `${config.game}?mallID=${this.mallId}&groupID=12`;

    await this.getMessage();
    this.getTypeList();
  },
  methods: {
    getMessage() {
      return new Promise(resolve => {
        window.addEventListener("message", e => {
          let { type, fromSource } = e.data;
          if (type == "mp-pagemessage") {
            let { searchData = { LotteryName: "", LotteryType: "" }, LuckDrawType } = fromSource;
            this.LuckDrawType = LuckDrawType || 0;
            this.searchData = searchData;
            resolve();
          } else {
            resolve();
          }
        });
      });
    },
    getTypeList() {
      const MallID = this.mallId;
      const LuckDrawType = this.LuckDrawType;

      getTypeList({ MallID, LuckDrawType }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.typeList = d;
          this.searchData.LotteryType = d[0].Code;
        }
        this.getInfoList();
      });
    },
    getInfoList() {
      let { mallId } = this;
      let { channelNo: ChannelNo } = param2Obj(location.href);
      let data = { ...this.searchData, ...this.table, mallId: String(mallId), ChannelNo };
      getInfoList(data).then(res => {
        let { m, d } = res,
          { TotalCount, DataList } = d || {};
        if (m == 1) {
          this.TotalCount = TotalCount;
          this.tableData = DataList ? [...DataList] : [];
          this.listLoading = false;
        }
      });
    },
    searchHandle() {
      this.table.PageIndex = 1;
      this.listLoading = true;
      this.getInfoList();
    },
    paginationFunc(e) {
      this.table.PageIndex = e.page;
      this.table.PageSize = e.limit;
      this.listLoading = true;
      this.getInfoList();
    },
    selectItem($index) {
      let selected = this.tableData.filter((item, index) => index == $index);
      let { searchData } = this;
      this.checked = selected[0].LotteryID;
      this.selected = selected[0];
      window.parent.postMessage(
        {
          type: "mp-gamemessage",
          fromSource: selected[0],
          searchData: selected[0].LotteryType? { ...searchData, LotteryType: selected[0].LotteryType }: searchData // 兼容老版本，修复切换时，选择后类型不一致问题，此字段后续业务可不再使用
        },
        "*"
      );
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-radio {
  .el-radio__label {
    visibility: hidden;
  }
}
</style>
