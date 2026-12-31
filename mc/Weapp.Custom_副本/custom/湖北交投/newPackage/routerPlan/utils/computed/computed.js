function setComputed(vm, computed) {
  const keys = Object.keys(computed || {});
  const data = vm.data || {};
  const computedCache = vm._computedCache || (vm._computedCache = {});
  keys.forEach(key => {
    let value;
    try {
      value = computed[key].call(vm, data);
    } catch (e) {
      value = undefined;
    }
    computedCache[key] = value;
  });
  vm.setData(computedCache);
}

const computedBehavior = Behavior({
  definitionFilter(defFields) {
    const computed = defFields.computed;
    if (computed) {
      const oldReady = defFields.ready;
      defFields.ready = function () {
        setComputed(this, computed);
        if (typeof oldReady === 'function') {
          oldReady.call(this);
        }
      };
      const oldObservers = defFields.observers || {};
      Object.keys(computed).forEach(key => {
        const deps = getDeps(computed[key]);
        deps.forEach(dep => {
          const oldObserver = oldObservers[dep];
          oldObservers[dep] = function () {
            setComputed(this, computed);
            if (typeof oldObserver === 'function') {
              oldObserver.apply(this, arguments);
            }
          };
        });
      });
      defFields.observers = oldObservers;
    }
  }
});

function getDeps(fn) {
  const fnStr = fn.toString();
  const reg = /data\.([a-zA-Z0-9_]+)/g;
  const deps = [];
  let match;
  while ((match = reg.exec(fnStr))) {
    deps.push(match[1]);
  }
  return deps;
}

module.exports = {computedBehavior}