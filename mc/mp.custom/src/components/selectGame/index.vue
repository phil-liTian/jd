<template>
    <el-dialog @close="confirmGameHandle" :title="'选择游戏机会'" append-to-body :visible.sync="dialogGameInfoVisible" width="800px;">
        <iframe title="" :src="iframeSrc" id="pageIframe" ref="pageIframe" @load="loadHandle"
            style="width: 100%; min-height: 500px; border: 0 none; overflow-y: scroll"></iframe>
        <div slot="footer" class="dialog-footer">
            <el-button @click="cancelGameHandle">取 消</el-button>
            <el-button type="primary" @click="confirmGameHandle">确 定</el-button>
        </div>
    </el-dialog>
</template>
<script>
import { mapGetters } from "vuex";
export default {
    name: "select-game",
    props: {
        dialogGameInfoVisible: {
            type: Boolean,
            require: true
        }
    },
    data() {
        return {
            iframeSrc: "",
            gameSelected: {}
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.iframeSrc =
            process.env.VUE_APP_IFRAME_GAME_SRC +
            "?mallID=" +
            this.mallId
        // this.getActivity()
        this.listenerGameComponent();
    },
    methods: {
        listenerGameComponent() {
            window.addEventListener("message", e => {
                let { type, fromSource, searchData } = e.data;
                if (type == "mp-gamemessage") {
                    this.gameSelected = {
                        gameTypeCode: searchData.LotteryType,
                        gameTypeName: fromSource.LotteryTypeName,
                        gameId: fromSource.LotteryID,
                        gameName: fromSource.LotteryName,
                        startTime: fromSource.StarTime,
                        endTime: fromSource.EndTime,
                        times: 1,
                        imageUrl: "",
                        gameUrl: fromSource.Url
                    };
                }
            });
        },
        cancelGameHandle() {
            this.gameSelected = {};
            this.$emit("gameCancel")
        },
        confirmGameHandle() {
            if (this.gameSelected) {
                this.$emit("gameSelected", this.gameSelected)
            }
        },
        loadHandle(e) {
            let LuckDrawType = 0;
            e.target.contentWindow.postMessage(
                {
                    type: "mp-pagemessage",
                    fromSource: { LuckDrawType }
                },
                "*"
            );
        },

    }
};
</script>