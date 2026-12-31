import { RouteTransitionName } from '../typing';
import { computed, onBeforeUnmount, Ref, ref, watch } from 'vue';
import emitter from '../comm/Emitter';

const changeTransitionNameEvt = Symbol();

export function changeRouteTransitionName(transitionName: RouteTransitionName) {
  emitter.emit(changeTransitionNameEvt, transitionName);
}

export function useRouteTransition(
  routeTransitionName: Ref<RouteTransitionName>,
) {
  const transitionName = ref<RouteTransitionName>('scale');
  const mode = computed(() => (transitionName.value === 'scale' ? 'out-in' : 'default'));

  watch(
    routeTransitionName,
    (newRouteTransitionName) => {
      transitionName.value = newRouteTransitionName;
    },
    { immediate: true },
  );

  function changeTransitionNameCall(_transitionName: RouteTransitionName) {
    transitionName.value = _transitionName;
  }
  function doChangeTransitionName(transitionName: unknown) {
    changeTransitionNameCall(transitionName as RouteTransitionName);
  }

  emitter.on(changeTransitionNameEvt, doChangeTransitionName);
  onBeforeUnmount(() => {
    emitter.off(changeTransitionNameEvt, doChangeTransitionName);
  });

  /*
    如果想在不启用tab时，动效类型使用slide，想在此时支持按路由层级来进行动效过渡，
    则只要在 onBeforeRouteUpdate 中，判断没启用且动效类型为slide，
    则to，from的路由层级比较结果，决定采用哪种slide方式
    */
  //   onBeforeRouteUpdate((to,from)=>{})

  return { transitionName, mode };
}
