<template>
    <customLayout>

        <customTable ref="customTab" v-model="searchData"
            :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="会员手机号">
                                <el-input placeholder="会员手机号" v-model="searchData.mobile" clearable></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-upload class="upload-demo" :action="uploadUrl" :on-success="uploadFile" :show-file-list="false">
                    <el-button plain size="small" type="primary">导入</el-button>
                </el-upload>
            </template>

            <template #TableContent>
                <el-table-column prop="userId" label="用户ID"></el-table-column>
                <el-table-column prop="mobile" label="会员手机号"></el-table-column>
                <el-table-column prop="groupName" label="标签组"></el-table-column>
                <el-table-column prop="tagName" label="标签名"></el-table-column>
                <el-table-column prop="creatorId" label="操作人ID"></el-table-column>
                <el-table-column prop="creator" label="操作人"></el-table-column>
                <el-table-column prop="createTime" label="操作时间"></el-table-column>
            </template>
        </customTable>

    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import {
    GetUnsubscribeUserList
} from "@/api/hj-api";

import { mapGetters } from "vuex";

export default {
    components: {
        customTable,
        customLayout
    },
    mounted: function () { },

    data() {
        return {
            searchData: {
                mobile: null
            },
            formData: {
                mobile: null,
                userId: null,
                tagName: null,
                groupName: null,
                creatorId: null,
                creator: null,
                createTime: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        uploadUrl() {
            return process.env.VUE_APP_CustomV3 + "/HJ/importUnsubscribeUser?mallID=" + this.mallId;
        }
    },
    methods: {
        queryList: GetUnsubscribeUserList,
        uploadFile(res, file, fileList) {
            if (res.m==1&&res.d.bizCode==1) {
                this.$message.success("导入成功");
                this.$refs.customTab.getList();
            } else {
                this.$message.error(res.d.msg);
            }
        }
    }
};

</script>
<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>
