import Vue from 'vue'
import { mcv } from '@/utils/index.js'
import $store from '@/store/index'
import $route from '@/router/index'
//埋点自定义指令

Vue.directive('point', {
    bind(el, binding) {
        el.requestPoint = function () {
            let obj = {
                $store
            }
            mcv.trackEvent({ name: binding.value, $self: obj, st_rid: $route.currentRoute.query.id, st_title: $store.state.details.Name })
        }
        el.addEventListener('click', el.requestPoint, false)
    },
    unbind(el) {
        el.removeEventListener('click', el.requestPoint, false)
    }
})

Vue.directive('drag', {
    bind(el, binding) {
        let block = el, oW, oH;
        // 绑定touchstart事件
        block.addEventListener("touchstart", function(e) {
            var touches = e.touches[0];
            oW = touches.clientX - block.offsetLeft;
            oH = touches.clientY - block.offsetTop;
            //阻止页面的滑动默认事件
            document.addEventListener("touchmove", defaultEvent, { passive: false });
        }, {passive: false})
        
        block.addEventListener("touchmove", function(e) {
            var touches = e.touches[0];
            var oLeft = touches.clientX - oW;
            var oTop = touches.clientY - oH;
            if(oLeft < 0) {
                oLeft = 0;
            }else if(oLeft > document.documentElement.clientWidth - block.offsetWidth) {
                oLeft = (document.documentElement.clientWidth - block.offsetWidth);
            }
            block.style.left = oLeft + "px";
            block.style.top = oTop + "px";
            console.log()
        },false);
            
        block.addEventListener("touchend",function() {
          if(binding.value == 'left') {
            block.style.left = 0
          }
            
            document.removeEventListener("touchmove", defaultEvent, { passive: false });
        },{ passive: false });
    },
})
function defaultEvent(e) {
    e.preventDefault();
}