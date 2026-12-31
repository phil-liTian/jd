<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <customTable ref="customTab" @select-all="selectall" v-model="searchData" :SearchFun="getList"
                :ResetFun="resetFun" @selection-change="tableSelectionChange" rowkey="CouponRuleId">

                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="商户:">
                                    <el-button size="small" type="primary" plain @click="addShop()">选择商户</el-button>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="券规则:">
                                    <el-select v-model="searchData.couponRuleNo" clearable filterable placeholder="券规则">
                                        <el-option v-for="item in selectShowCVRs" :key="item.CouponRuleNo"
                                            :label="item.CouponRuleName + '【' + item.CouponRuleNo + '】'"
                                            :value="item.CouponRuleNo"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="核销时间:">
                                    <custom-date-time ref="useTime" v-model="searchData" beginKey="startUseTime"
                                        endKey="endUseTime"></custom-date-time>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" @click="e => { exportData('rule') }" type="primary">批量导出规则</el-button>
                    <el-button plain size="small" @click="e => { exportData('list') }" type="primary">批量导出明细</el-button>
                    <el-button plain size="small" @click="e => { exportData('report') }" type="primary">批量导出统计</el-button>

                </template>

                <template #TableContent>
                    <el-table-column type="selection" :reserve-selection="true"></el-table-column>
                    <el-table-column prop="CouponRuleNo" label="券规则编码"></el-table-column>
                    <el-table-column prop="CouponRuleName" label="券名称"></el-table-column>
                    <el-table-column prop="" label="最后修改">
                        <template slot-scope="scope">
                            <span v-if="scope.row.Id > 0">{{ scope.row.UpdateTime }},{{ scope.row.Updator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="Id" label="操作">
                        <template slot-scope="scope">
                            <slot v-if="scope.row.Subsidy">
                                <el-button plain size="small" @click="(e) => { editStoreRule(e, scope.row) }"
                                    type="primary">编辑</el-button>
                                <el-button plain size="small" @click="(e) => { exportStoreRuleTemplate(e, scope.row) }"
                                    type="primary">下载导入模板</el-button>
                                <el-upload class="rule-upload-button" :action="TouploadUrl"
                                    :data="{ 'MallId': searchData.MallID, 'Id': scope.row.Id, 'CouponRuleId': scope.row.CouponRuleId, 'CouponRuleNo': scope.row.CouponRuleNo }"
                                    :on-success="(res) => { return importStoreRuleSuccess(res, scope.row); }"
                                    :show-file-list="false"
                                    accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet">
                                    <el-button plain size="small" type="primary">导入补贴比例</el-button>
                                </el-upload>
                            </slot>
                            <slot v-else>
                                <span>无补贴金额</span>
                            </slot>
                        </template>
                    </el-table-column>

                </template>
            </customTable>
        </div>
        <select-shop @OK="selectShopOk" v-model="selectShops" v-if="showSelectShop" :filterValue="[]"
            @Close="selectShopClose"></select-shop>
    </div>
</template>
    
    
<script>
import customTable from "@/components/customTableV2";
import selectShop from "@/components/selectShopV2";
import customDateTime from "@/components/customDateTimeV2";

import {
    getVoucherStoreSubsidyCouponRuleList,
    exportVoucherStoreSubsidyUseList,
    exportVoucherStoreSubsidyStoreRuleTemplate,
    exportVoucherStoreSubsidyCouponRuleList,
    exportVoucherStoreSubsidyUseReport
} from "@/api/coupon-voucherstoresubsidy";
import { export2Excel } from "@/utils/excel";
import { mapGetters } from "vuex";


export default {
    components: {
        customTable,
        selectShop,
        customDateTime
    },
    data() {
        return {
            uploadUrl: '/Coupon/VoucherStoreSubsidyStoreRuleImport',
            isExport: false,
            isCanExport: false,
            selectShowCVRs: [],
            cvrs: [],
            selectShops: [],
            showSelectShop: false,
            //cvrs: [{ name: 'KQ001卡券A', value: 'KQ001' }, { name: 'KQ002卡券B', value: 'KQ002' }],
            filterData: {},
            searchData: {
                couponRuleIds: [],
                couponRuleNos: [],
                shopIds: [],
                couponRuleNo: null,
                startUseTime: null,
                endUseTime: null,
                pageInfo: {
                    pageIndex: 1,
                    pageSize: 10,
                }
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        TouploadUrl() {
            if (this.uploadUrl) {
                return process.env.VUE_APP_Custom + this.uploadUrl;
            } else {
                return null
            }
        }
    },
    mounted() {

    },
    methods: {
        resetFun() {
            this.searchData = {
                shopIds: [],
                couponRuleNo: '',
            };
        },
        async getList(formData) {
            let that = this;
            if (this.cvrs.length == 0 || formData.pageIndex == 1) {
                await getVoucherStoreSubsidyCouponRuleList(formData).then(res => {
                    if (res.m == 1 && res.d) {
                        this.cvrs = res.d;

                        if (res.d.length > 1 || this.selectShowCVRs.length < res.d.length) {
                            this.selectShowCVRs = res.d;
                        }
                    }
                });
            }
            let res = { m: 1, d: [], c: 0 };
            let datas = this.cvrs.filter(o => {
                for (let i = 0; i < formData.shopIds.length; i++) {
                    if (!o.ShopIds.includes(formData.shopIds[i])) {
                        return false;
                    }
                }
                return true;
            })
            let index = (formData.pageIndex - 1) * formData.pageSize;
            res.d = datas.slice(index, index + formData.pageSize);
            res.c = datas.length;
            return res;
        },
        gotoCancel() {
            //this.$router.push(`CancelCoupon?mallid=${this.mallId}`);
        },
        addShop() {
            //this.selectShops = [];
            this.showSelectShop = true;
        },
        selectShopClose() {
            this.showSelectShop = false;
        },
        selectShopOk(shops) {
            if (shops.length === 0) {
                this.$message.warning("未选择商户");
            }
            var shopIds = [];
            this.selectShops = shops;
            shops.forEach(x => {
                shopIds.push(x.id);
            });
            this.searchData.shopIds = shopIds;
            this.showSelectShop = false;
        },
        editStoreRule(e, row) {
            this.$router.push(`EditVoucherStoreSubsidyStoreRule?mallid=${this.mallId}&id=${row.Id}&cvrid=${row.CouponRuleId}&cvrNo=${row.CouponRuleNo}`);
        },
        tableSelectionChange(e) {
            if (e && e.length > 0) {
                this.searchData.ids = e.map(o => o.Id);
                this.searchData.couponRuleIds = e.map(o => o.CouponRuleId);
                this.searchData.couponRuleNos = e.map(o => o.CouponRuleNo);
                this.isCanExport = true;
            } else {
                this.isCanExport = false;
            }
        },
        async exportData(type) {
            if (!this.isCanExport) {
                this.$message.error("请选择券规则");
                return false;
            }
            if (this.isExport) {
                this.$message.warning("正在导出");
                return false;
            }
            this.isExport = true;
            this.$message.success("导出中");
            switch (type) {
                case 'rule':
                    await exportVoucherStoreSubsidyCouponRuleList(this.searchData).then(res => {
                        export2Excel(res, "【商户补贴比例】-" + this.$moment().format('YYYYMMDDHHmmss'));
                    });
                    //this.$message.success("rule");
                    break;
                case 'list':
                    await exportVoucherStoreSubsidyUseList(this.searchData).then(res => {
                        export2Excel(res, "【代金券核销对账-明细】- " + this.$moment().format('YYYYMMDDHHmmss'));
                    });
                    break;
                case 'report':
                    await exportVoucherStoreSubsidyUseReport(this.searchData).then(res => {
                        export2Excel(res, "【代金券核销对账-统计】-" + this.$moment().format('YYYYMMDDHHmmss'));
                    });
                    this.$message.success("report");
                    break;
            }
            this.isExport = false;
        },
        exportStoreRuleTemplate(e, row) {
            if (this.isExport) {
                this.$message.warning("正在导出");
                return false;
            }
            this.isExport = true;
            this.$message.success("导出中");
            exportVoucherStoreSubsidyStoreRuleTemplate({
                id: row.Id,
                couponRuleId: row.CouponRuleId,
                couponRuleNo: row.CouponRuleId,
            }).then(res => {
                export2Excel(res, `【代金券核销对账-店铺补贴模板-${row.CouponRuleName}-${row.CouponRuleNo}】`);
            });
            this.isExport = false;
        },
        importStoreRuleSuccess(res, row) {
            if (res.m == 1) {
                if (res.d) {
                    row.Id = res.d.Id;
                    row.UpdateTime = res.d.UpdateTime;
                    row.Updator = res.d.Updator;
                }
                this.$message.success("导入店铺规则成功");
            }
        },
        selectall(table, selectVal) {
            console.info(selectVal.length)
            if (selectVal.length > 0 && selectVal.length == this.searchData.pageSize) {
                this.cvrs.forEach(row => {
                    table.toggleRowSelection(row, true)
                })
            } else {
                this.cvrs.forEach(row => {
                    table.toggleRowSelection(row, false)
                })
            }
        }
    }
};
</script>
<style lang="scss" scoped>
.top20 {
    margin-top: 20px;
    margin-left: 60px;
    margin-bottom: 20px;
}

.rule-upload-button {
    display: inline-block;
    margin-left: 10px;
}
</style>