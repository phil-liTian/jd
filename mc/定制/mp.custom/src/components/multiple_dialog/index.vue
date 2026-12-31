<template>
    <el-dialog :v-bind:value="value" :visible.sync="dialogVisible" width="80%" :title="title">
        <multiple_select ref="Content2" v-model="value" :source="source" :kv="kv" :group="group" @Close="btnClose"
            @OK="btnOk">
        </multiple_select>
    </el-dialog>
</template>
  
<script>
import multiple_select from "./multiple_select"
export default {
    name: "multiple-dialog",
    components: {
        multiple_select
    },
    data() {
        return {
            dialogVisible: false,
            selectData: []
        };
    },
    props: {
        value: {
            type: Array,
            required: true
        },
        source: {
            type: Array,
            required: true
        },
        kv: {
            type: Object,
            required: true
        },
        title: {
            type: String,
            default: () => { return "请选择"; }
        },
        group: {
            type: Boolean,
            default: () => { return false }
        }
    },
    methods: {
        open() {
            this.dialogVisible = true;
            // this.selectData = []
            // for (let x of this.value) {
            //     let index = this.source.findIndex(k => k[this.kv.key] == x[this.kv.key])
            //     if (index != -1) {
            //         this.selectData.push(this.source[index])
            //     }
            // }
            // this.selectDataChange(this.selectData)
            setTimeout(() => {
                // this.$refs.Content.updateVal()
                this.$refs.Content2.open()
            }, 10);
        },
        selectDataChange(v1) {
            this.$refs.Content2.selectDataChange(v1)
            // this.selectData = v1;
        },
        btnClose() {
            this.dialogVisible = false;
            this.$emit("Close");
        },
        btnOk(val) {
            console.info(val)
            // this.value = this.selectData
            this.$emit("OK", val);
            this.btnClose();
        }
    }
};
</script>
<style scoped>
.content {
    height: 600px;
    overflow-y: scroll;
}

.el-checkbox-button {
    margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    width: 100px;
    display: inline-block;
    border: 1px solid #dcdfe6;
}

.Searchkey {
    margin-left: 30%;
    width: 300px;
}

.shopContent {
    margin: 2.5%;
}


.header {
    margin-top: 30px;
}

.el-dialog__header {
    width: 100%;
}
</style>
  