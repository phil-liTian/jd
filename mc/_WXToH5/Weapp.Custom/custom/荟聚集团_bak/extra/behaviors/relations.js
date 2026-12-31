export function useParent(name, type, onEffect) {
    const path = `${name}`;
    return {
        relations: {
            [path]: {
                type,
                // eslint-disable-next-line no-unused-vars
                linked() {
                    onEffect && onEffect.call(this);
                },
                // eslint-disable-next-line no-unused-vars
                linkChanged() {
                    onEffect && onEffect.call(this);
                },
                // eslint-disable-next-line no-unused-vars
                unlinked() {
                    onEffect && onEffect.call(this);
                },
            },
        },
        behavior: Behavior({
            created() {
                console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.getRelationNodes());
                Object.defineProperty(this, 'parent', {
                    get: () => this.getRelationNodes(path)[0],
                });
                Object.defineProperty(this, 'index', {
                    // @ts-ignore
                    get: () => { var _a, _b; return (_b = (_a = this.parent) === null || _a === void 0 ? void 0 : _a.children) === null || _b === void 0 ? void 0 : _b.indexOf(this); },
                });
            },
        }),
    };
}
export function useChildren(name, type, onEffect) {
    const path = `${name}`;
    return {
        relations: {
            [path]: {
                type,
                linked(target) {
                    onEffect && onEffect.call(this, target);
                },
                linkChanged(target) {
                    onEffect && onEffect.call(this, target);
                },
                unlinked(target) {
                    onEffect && onEffect.call(this, target);
                },
            },
        },
        behavior: Behavior({
            created() {
                console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.getRelationNodes());
                Object.defineProperty(this, 'children', {
                    get: () => this.getRelationNodes(path) || [],
                });
            },
        }),
    };
}
