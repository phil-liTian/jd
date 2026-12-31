<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getGreenConventionShopList"
                :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="240px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="商户Id,商户Code,商户名称" prop="ShopCode">
                                    <el-input v-model="searchData.ShopCode" clearable></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                </template>

                <template #TableContent>
                    <el-table-column prop="ShopId" label="商户Id"></el-table-column>
                    <el-table-column prop="ShopCode" label="商户Code"></el-table-column>
                    <el-table-column prop="ShopName" label="商户名称"></el-table-column>
                    <el-table-column prop="StatusName" label="状态"></el-table-column>
                    <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
                    <el-table-column prop="UpdateTime" label="最后一次更新时间"></el-table-column>
                </template>
            </customTable>
        </div>
    </div>
</template>

<script>
  import customTable from "@/components/customTableV2";
  import customDateTime from "@/components/customDateTimeV2";
  import {getGreenConventionShopList } from "@/api/gh-api";
  import { getMallExtentionConfig,addMallExtentionConfig } from '@/api/common';
  import { getMemberCardConfig } from "@/api/common";
  
  import { mapGetters } from "vuex";
  import moment from "moment";
  
  export default {
    components: {
      customTable,
      customDateTime
    },
    data() {
      return {
        searchData: {
          ShopCode: "",
        },
      };
    },
    computed: {
      ...mapGetters(["mallId"]),
    },
    mounted() {
    },
    methods: {
      getGreenConventionShopList: getGreenConventionShopList,
      resetFun() {
        this.searchData.Mobile = "";
        this.$refs.customTab.getList();
      }
    }
  };
  </script>
<style scoped>
.el-tag+.el-tag {
    margin-left: 10px;
}

.button-new-tag {
    margin-left: 10px;
    height: 32px;
    line-height: 30px;
    padding-top: 0;
    padding-bottom: 0;
}

.input-new-tag {
    width: 90px;
    margin-left: 10px;
    vertical-align: bottom;
}
</style>