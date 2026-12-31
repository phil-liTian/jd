<template>
<div>
    <div class="content">
        <SimplerContent v-if="!group" ref="Content" @selectDataChange="selectDataChange" :CheckSelectData="selectData" :source="source" :kv="kv"></SimplerContent>
        <div v-else>
            <div class="selectDiv">
                <el-select @change="selectDataChange" value-key="id" filterable v-model="selectData" multiple collapse-tags style="margin-left: 20px;" placeholder="请选择">
                    <el-option v-for="item in source" :key="item.id" :label="item.name" :value="item">
                    </el-option>
                </el-select>
            </div>
            <GgroupContent ref="Content" @selectDataChange="selectDataChange" :CheckSelectData="selectData" :source="source" :kv="kv"></GgroupContent>
        </div>

    </div>
    <div class="el-dialog__footer">
        <span class="dialog-title">
            <el-button @click="btnClose">取 消</el-button>
            <el-button type="primary" @click="btnOk">确 定</el-button>
        </span>
    </div>
</div>
</template>

<script>
import SimplerContent from "./SimplerContent"
import GgroupContent from "./GgroupContent"
export default {
    name: "multiple-dialog",
    components: {
        SimplerContent,
        GgroupContent
    },
    data() {
        return {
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
            default: () => {
                return "请选择";
            }
        },
        group: {
            type: Boolean,
            default: () => {
                return false
            }
        }
    },
    methods: {
        open() {
            this.selectData = []
            for (let x of this.value) {
                let index = this.source.findIndex(k => k[this.kv.key] == x[this.kv.key])
                if (index != -1) {
                    this.selectData.push(this.source[index])
                }
            }
            this.selectDataChange(this.selectData)
        },
        selectDataChange(v1) {
            this.selectData = v1;
            setTimeout(() => {
                this.$refs.Content.updateVal()
            }, 10);
        },
        btnClose() {
            this.$refs.Content.clear()
            this.$emit("Close");
        },
        btnOk() {
            // this.value = this.selectData
            this.$emit("OK", this.selectData);
            this.btnClose();
        }
    },
    watch: {
        source: function () {
            this.open()
        },
        value() {
            this.open()
        }
    }
};
</script>

<style scoped>
.content {
    height: 800px;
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

.el-dialog__footer {
    padding: 10px 20px 20px;
    text-align: right;
    box-sizing: border-box;
}

.selectDiv {
    display: flex;
    justify-content: center;
}
</style>
