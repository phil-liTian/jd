<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.$route.meta.title }}
                </h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getLeaseItemList" :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="物品名称">
                                    <el-input placeholder="物品名称" v-model="searchData.title" clearable></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('HJLeaseItem')" @click="gotoEdit()"
                        type="primary">新增物品</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="id" width="60" label="ID"></el-table-column>
                    <el-table-column prop="title" width="150" label="物品名称"></el-table-column>
                    <el-table-column prop="deviceType" width="150" label="物品类型">
                        <template slot-scope="{ row }">
                            <el-tag effect="plain" :type="deviceTypeCssInit(row.deviceType)">{{
                        row.deviceTypeStr
                    }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="image" label="封面图片">
                        <template slot-scope="{ row }">
                            <el-image style="margin-bottom: 0px" width="60" height="60"
                                :src="formatImgUrl(row.image, 80, 80)"> </el-image>
                        </template>
                    </el-table-column>

                    <el-table-column prop="returnType" label="租借方式">
                        <template slot-scope="{ row }">
                            <el-tag :type="typeCssInit(row.returnType)">{{
                        returnTypeInit(row.returnType)
                    }}</el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column prop="serviceType" label="计费方式">
                        <template slot-scope="{ row }">
                            <el-tag :type="typeCssInit(row.serviceType)">{{
                        serviceTypeInit(row.serviceType)
                    }}</el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column prop="status" label="状态">
                        <template slot-scope="{ row }">
                            <el-tag :type="orderStatusCssInit(row.status)">{{
                        orderStatusInit(row.status)
                    }}</el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column prop="createTime" width="160" label="最新操作人">
                        <template slot-scope="{ row }">
                            <span>{{ row.updator }},<br />{{ row.updateTime }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" width="140" label="操作" fixed="right">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click=" gotoDetail(row.id)">查看
                            </el-button>
                            <el-button type="text" size="small" @click=" changeItemStatus(row.id, 1)"
                                v-if="row.status !== 1">上架
                            </el-button>
                            <el-button type="text" size="small" v-if="row.status !== 1" @click=" gotoEdit(row.id)">编辑
                            </el-button>
                            <el-button type="text" size="small" v-if="row.status !== 1"
                                @click=" changeItemStatus(row.id, -1)">删除
                            </el-button>
                            <el-button type="text" size="small" @click=" changeItemStatus(row.id, 2)"
                                v-if="row.status === 1">下架
                            </el-button>
                        </template>
                    </el-table-column>

                </template>

            </customTable>
        </div>


    </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
    GetLeaseItemList,
    ChangeLeaseItemStatus
} from "@/api/hj-lease-api";

export default {
    components: {
        customTable
    },

    data() {
        return {
            searchData: {
                title: ""
            },
            statusTypes: [
                {
                    value: 1,
                    label: "已上架"
                },
                {
                    value: 2,
                    label: "已下架"
                },
                {
                    value: 3,
                    label: "非下架"
                },
                {
                    value: 4,
                    label: "非上架"
                }
            ],
            deviceTypes: [
                {
                    value: 1,
                    label: "车"
                },
                {
                    value: 2,
                    label: "雨伞"
                },
                {
                    value: 3,
                    label: "轮椅"
                },
                {
                    value: 4,
                    label: "柜子"
                },
                {
                    value: 5,
                    label: "纸巾机"
                }
            ],
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getLeaseItemList: GetLeaseItemList,
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        deviceTypeCssInit(status) {
            switch (status) {
                case 1:
                    return "success";
                case 2:
                    return "info";
                case 3:
                    return "warning";
                case 4:
                    return "danger";
                case 5:
                    return "";
                default:
                    return "";
            }
        },
        typeCssInit(status) {
            switch (status) {
                case 1:
                    return "warning";
                default:
                    return "";
            }
        },
        returnTypeInit(status) {
            switch (status) {
                case 0:
                    return "无需归还";
                case 1:
                    return "需要归还";
                default:
                    return "-";
            }
        },
        serviceTypeInit(status) {
            switch (status) {
                case 0:
                    return "按次收费";
                case 1:
                    return "按时收费";
                default:
                    return "-";
            }
        },
        orderStatusInit(status) {
            if (status == 1) return "已上架";
            else return "已下架";
        },
        orderStatusCssInit(status) {
            if (status == 1) return "success";
            else return "info";
        },
        changeItemStatus(gid, type) {
            var self = this;
            self
                .$confirm(
                    "此操作将会" + (type == 1 ? "上架" : type == 2 ? "下架" : "删除") + "该物品, 是否确认?",
                    "提示",
                    {
                        confirmButtonText: "确定",
                        cancelButtonText: "取消",
                        type: "warning"
                    }
                )
                .then(() => {
                    debugger;
                    ChangeLeaseItemStatus({ id: gid, status: type }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "修改成功",
                                    type: "success",
                                    onClose: () => {
                                        // self.getStoredCardList();
                                        self.$refs.customTab.getList();
                                        // window.location.reload();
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
        },
        gotoEdit(id) {
            if (id) {
                window.open(
                    `${process.env.VUE_APP_LOCAL}a/custom/hj/leaseItemEdit?mallid=${this.mallId}&id=${id}`
                );
            } else {
                window.open(
                    `${process.env.VUE_APP_LOCAL}a/custom/hj/leaseItemEdit?mallid=${this.mallId}`
                );
            }
        },
        gotoDetail(id) {
            if (id) {
                window.open(
                    `${process.env.VUE_APP_LOCAL}a/custom/hj/leaseItemDetail?mallid=${this.mallId}&id=${id}`
                );
            }
        },
        resetFun() {
            this.searchData = {
                title: ""
            }
        },

    },

}
</script>

<style scoped></style>