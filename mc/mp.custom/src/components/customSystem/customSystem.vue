<template>
    <div>
        <el-tooltip class="item" v-if="value" effect="dark" :disabled="value.Url == null || value.Url == ''"
            :content="value.ResDesc" placement="top">
            <el-link @click="editLink()" type="primary">{{
            value.Url ? value.Url : "选择链接"
        }}
            </el-link>
        </el-tooltip>
        <el-link v-else @click="editLink()" type="primary">选择链接</el-link>

        <el-dialog title="选择链接" :visible.sync="showlinkConfig">
            <system ref="editSys" :sysRes="value" :isEdit="true" :mallID="mallId" :isSelect="false"></system>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showlinkConfig = false">取 消</el-button>
                <el-button type="primary" @click="linkConfigOk">确 定</el-button>
            </div>
        </el-dialog>
    </div>
</template>
<script>
import { GetSysfunctionUrlByObj } from "@/api/mall-api";
import System from "mp.sys";
import { mapGetters } from "vuex";
export default {
    components: {
        System
    },
    props: {
        value: {
            type: Object,
            require: true
        }
    },
    data() {
        return {
            showlinkConfig: false
        }
    },
    methods: {
        editLink() {
            this.showlinkConfig = true
        },
        linkConfigOk() {
            let config = this.$refs.editSys.getData();
            config.MallID = this.mallId;
            GetSysfunctionUrlByObj(config).then(res => {
                console.info(config)
                if (res.success) {
                    config.Url = res.data.Url;
                } else {
                    config.Url = "";
                }
                this.showlinkConfig = false;
                this.$emit("input", { ...config })
            })
        }
    },
    computed: {
        ...mapGetters(["mallId"]),
    }

}
</script>