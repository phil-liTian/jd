<template>
    <div>
        <el-tooltip class="item" v-if="resDesc" effect="dark" :disabled="resDesc == null || resDesc == ''"
            :content="resDesc" placement="top">
            <el-link @click="editLink()" type="primary">{{value.Name ? value.Name : detailName}}</el-link>
        </el-tooltip>
        <el-link v-else @click="editLink()" type="primary">{{ detailName }}</el-link>
        <el-dialog :title="detailName" :visible.sync="isShowDetailDialog" class="sys-detail-dialog" width="1100px"
            append-to-body>
            <component :is="SysComponent" @selectDetailHandle="selectDetailHandle" :iscross="false" :mallId="mallId"
                :detailType="detailType" :key="detailType"></component>
            <div slot="footer" class="dialog-footer">
                <el-button size="medium" @click="isShowDetailDialog = false">关闭</el-button>
                <!-- <el-button type="primary" size="medium" @click="editUserHandle">确 定</el-button> -->
            </div>
        </el-dialog>
    </div>

</template>
<script>
import { mapGetters } from "vuex";
export default {
    computed: {
        ...mapGetters(["mallId"])
    },
    data: () => {
        return {
            isShowDetailDialog: false
        }
    },
    props: {
        resDesc:{
            type:String
        },
        detailType: {
            type: Number,
        },
        detailName: {
            type: String,
            default: () => {
                return "请选择";
            }
        },
        SysComponent: {
            type: Object,
            require: true
        },
        value: {
            type: Object,
            require: true
        }
    },
    methods: {
        selectDetailHandle(value, type) {
            this.$emit("input", value)
            this.isShowDetailDialog = false
        },
        editLink() {
            this.isShowDetailDialog = true
        }
    }
}
</script>