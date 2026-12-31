// @ts-ignore
import common from '../../utils/common';
// @ts-ignore
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js';
module.exports = Behavior({
    methods: {
        //跳转链接
        gotoPage(e) {
            if (e.currentTarget.dataset.url) {
                common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo');
            }
        },
        tapProxy(e) {
            if (e.currentTarget.dataset) {
                //动作埋点
                if (e.currentTarget.dataset.eventarg) {
                    try {
                        common.saAddEventArg(e.currentTarget.dataset);
                    }
                    catch (ex) {
                        console.log(ex);
                    }
                }
                //消息订阅
                if (e.currentTarget.dataset.msgkey) {
                    try {
                        requestSubscribeMessage(e, this);
                    }
                    catch (ex) {
                        console.log(ex);
                    }
                }
                else {
                    var tap = e.currentTarget.dataset.tap || 'gotoPage';
                    // @ts-ignore
                    this[tap].call(this, e);
                }
            }
        },
    }
});
