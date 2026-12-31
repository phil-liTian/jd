const radius = 10;
const lineWidth = 3;
const strokeStyle = '#FFDB00';
function clearArcFun(x, y, r, cxt) {
    //(x,y)为要清除的圆的圆心，r为半径，cxt为context
    let stepClear = 1; //别忘记这一步
    clearArc(x, y, r);
    function clearArc(x, y, radius) {
        let calcWidth = radius - stepClear;
        let calcHeight = Math.sqrt(radius * radius - calcWidth * calcWidth);
        let posX = x - calcWidth;
        let posY = y - calcHeight;
        let widthX = 2 * calcWidth;
        let heightY = 2 * calcHeight;
        if (stepClear <= radius) {
            cxt.clearRect(posX, posY, widthX, heightY);
            stepClear += 1;
            clearArc(x, y, radius);
        }
    }
}
export default Behavior({
    methods: {
        clearRadiusRect(ctx, x, y, radius, width, height) {
            const [l, r, t, b, w, h] = [x + radius, x + width - radius, y + radius, y + height - radius, width - radius * 2, height - radius * 2];
            clearArcFun(l, t, radius, ctx);
            clearArcFun(r, t, radius, ctx);
            clearArcFun(r, b, radius, ctx);
            clearArcFun(l, b, radius, ctx);
            ctx.clearRect(l, t - radius, w, radius);
            ctx.clearRect(r, t, radius, h);
            ctx.clearRect(l, b, w, radius);
            ctx.clearRect(l - radius, t, radius, h);
            ctx.clearRect(l, t, w, h);
        },
        /* 搜索条 */
        searchBar({ width }, ctx) {
            return new Promise(resolve => {
                const dpr = this.data.dpr;
                this.data
                    .getElement('.hj-search-bar')
                    .boundingClientRect()
                    .exec(([res]) => {
                    if (!res) {
                        return;
                    }
                    ctx.save();
                    const { height, top } = res;
                    const r = height / 2;
                    const w = width / dpr;
                    const centerX1 = 10 + r;
                    const centerY1 = top + r;
                    const centerX2 = w - 10 - r;
                    clearArcFun(centerX1, centerY1, r + 5, ctx);
                    ctx.clearRect(centerX1, top - 5, w - 20 - r * 2, height + 10);
                    clearArcFun(centerX2, centerY1, r + 5, ctx);
                    ctx.translate(5, top - 5);
                    this.drawRadius(ctx, w - 10, (r + 5) * 2, r + 5);
                    ctx.lineWidth = lineWidth;
                    ctx.strokeStyle = strokeStyle;
                    ctx.closePath();
                    ctx.stroke();
                    ctx.restore();
                    resolve(res);
                });
            });
        },
        /* 超级搜索条 */
        superSearch(ctx) {
            return new Promise(resolve => {
                this.data
                    .getElement('.custom-hj-service .wrapper .content')
                    .boundingClientRect()
                    .exec(([res]) => {
                    const result = res || { height: 64, left: 20, top: 594, width: 104 };
                    const { height, top, width, left } = result;
                    const [w, h] = [width - 10, height - 10];
                    ctx.save();
                    this.clearRadiusRect(ctx, left - 5, top - 5, radius, width + 10, height + 10);
                    ctx.lineWidth = lineWidth;
                    ctx.strokeStyle = strokeStyle;
                    ctx.translate(left - 5, top - 5);
                    this.drawRadius(ctx, w + radius * 2, h + radius * 2, radius);
                    ctx.stroke();
                    ctx.restore();
                    resolve(result);
                });
            });
        },
        /* 查看更多 */
        viewMore(ctx) {
            const translate = 0;
            return new Promise(resolve => {
                this.data
                    .getElement('.custom-hj-service .more')
                    .boundingClientRect()
                    .exec(([res]) => {
                    if (!res) {
                        return;
                    }
                    const { top, width, left, height } = res;
                    const [w, h, t, l] = [width + 20, 40, top - translate - (40 - height) / 2, left - 10];
                    ctx.save();
                    this.clearRadiusRect(ctx, l, t, radius, w, h);
                    ctx.lineWidth = lineWidth;
                    ctx.strokeStyle = strokeStyle;
                    ctx.translate(l, t);
                    this.drawRadius(ctx, w, h, radius);
                    ctx.stroke();
                    ctx.restore();
                    ctx.save();
                    resolve(res);
                });
            });
        },
        otherSearch(ctx) {
            const translate = 0;
            return new Promise(resolve => {
                this.data
                    .getElement('.custom-hj-service .wrapper .content', 'selectAll')
                    .boundingClientRect()
                    .exec(([res]) => {
                    const res1 = res[1];
                    const res2 = res[2];
                    const res5 = res[5];
                    const l1 = res1.left + radius - 5;
                    const b1 = res1.bottom + 5 - translate;
                    const r2 = res2.right + 5 - radius;
                    const t2 = res2.top - translate - 5;
                    const t1 = res1.top - translate + 5;
                    const b5 = res5.bottom + 5 - translate;
                    const t5 = res5.top + 5 - translate;
                    const l5 = res5.left + radius - 5;
                    const clearRect = result => {
                        ctx.save();
                        const { height: h, width: w, left: l, top } = result;
                        this.clearRadiusRect(ctx, l - 5, top - translate - 5, radius, w + 10, h + 10);
                        ctx.restore();
                    };
                    clearRect(res1);
                    clearRect(res2);
                    clearRect(res5);
                    ctx.clearRect(res1.right - 5, t2, 20, res1.height + 10);
                    ctx.clearRect(res5.right - 15, t5 - 20, 20, 20);
                    ctx.beginPath(0);
                    ctx.arc(l1, t1, radius, -Math.PI, -Math.PI / 2);
                    ctx.lineTo(r2, t2);
                    ctx.arc(r2, t1, radius, -Math.PI / 2, 0);
                    ctx.lineTo(r2 + radius, b5 - radius);
                    ctx.arc(r2, b5 - radius, radius, 0, Math.PI / 2);
                    ctx.lineTo(l5, b5);
                    ctx.arc(l5, b5 - radius, radius, Math.PI / 2, Math.PI);
                    ctx.lineTo(l5 - radius, b1);
                    ctx.lineTo(l1, b1);
                    ctx.arc(l1, b1 - radius, radius, Math.PI / 2, Math.PI);
                    ctx.lineTo(l1 - radius, t1);
                    ctx.lineWidth = lineWidth;
                    ctx.strokeStyle = strokeStyle;
                    ctx.stroke();
                    ctx.closePath();
                    resolve(res);
                });
            });
        },
        drawDashLine(ctx, x1, y1, x2, y2) {
            ctx.lineWidth = 6;
            ctx.strokeStyle = '#fff';
            ctx.beginPath();
            ctx.setLineDash([10]);
            ctx.moveTo(x1, y1);
            ctx.lineTo(x2, y2);
            ctx.stroke();
        },
        drawArrow(canvas, ctx, x, y, width, height, deg = 0) {
            return new Promise(resolve => {
                const image = canvas.createImage();
                image.src = 'https://i1.mallcoo.cn/sp_mall/7638621f-c6c2-4f7b-af75-70f92b65d680.png';
                image.onload = function () {
                    ctx.save();
                    ctx.translate(x, y);
                    ctx.rotate((deg * Math.PI) / 180);
                    ctx.drawImage(image, 0, 0, width, height);
                    ctx.restore(); //恢复状态
                    resolve('success');
                };
            });
        },
        drawText(ctx, text, x, y, fontStyle, color) {
            const { weight, fontSize } = fontStyle;
            ctx.fillStyle = color || '#FFF';
            ctx.font = `normal ${weight || 600} ${fontSize || 18}px sans-serif`;
            ctx.fillText(text, x, y);
        },
        drawRadius(ctx, width, height, radius) {
            ctx.save();
            ctx.beginPath(0);
            //从右下角顺时针绘制，弧度从0到1/2PI
            ctx.arc(width - radius, height - radius, radius, 0, Math.PI / 2);
            //矩形下边线
            ctx.lineTo(radius, height);
            //左下角圆弧，弧度从1/2PI到PI
            ctx.arc(radius, height - radius, radius, Math.PI / 2, Math.PI);
            //矩形左边线
            ctx.lineTo(0, radius);
            //左上角圆弧，弧度从PI到3/2PI
            ctx.arc(radius, radius, radius, Math.PI, (Math.PI * 3) / 2);
            //上边线
            ctx.lineTo(width - radius, 0);
            //右上角圆弧
            ctx.arc(width - radius, radius, radius, (Math.PI * 3) / 2, Math.PI * 2);
            //右边线
            ctx.lineTo(width, height - radius);
            ctx.closePath();
            ctx.restore();
        },
        drawButton(ctx, x, y, width, height, text, radius = 4) {
            this.data.buttonPosition = {
                x1: x,
                y1: y,
                x2: x + width,
                y2: y + height,
            };
            ctx.fillStyle = '#FFDB00';
            ctx.translate(x, y);
            this.drawRadius(ctx, width, height, radius);
            ctx.fill();
            ctx.textAlign = 'center';
            this.drawText(ctx, text, width / 2, 26, { weight: 600, fontSize: 15 }, '#EF9617');
            ctx.restore();
        },
        drawPoint(ctx, x, y, r) {
            ctx.save();
            ctx.beginPath();
            ctx.fillStyle = '#fff';
            ctx.arc(x, y, r / 2, Math.PI * 2, 0, true);
            ctx.fill();
            ctx.closePath();
            ctx.beginPath();
            ctx.fillStyle = 'rgba(255,255,255, 0.3)';
            ctx.arc(x, y, r, Math.PI * 2, 0, true);
            ctx.fill();
            ctx.closePath();
            ctx.restore();
        },
        drawGradient(ctx, x1, y1, x2, y2, colors, lineWidth) {
            ctx.save();
            ctx.beginPath();
            ctx.lineWidth = lineWidth;
            ctx.moveTo(x1, y1); // 开始位置
            ctx.lineTo(x2, y2); // 画到此处
            const grd = ctx.createLinearGradient(x1, y1, x2, y2); //线性渐变的起止坐标
            colors.forEach((n, i) => {
                grd.addColorStop(i, n);
            });
            ctx.strokeStyle = grd;
            ctx.stroke();
            ctx.closePath();
            ctx.restore();
        },
        drawLine(ctx, x1, y1, x2, y2) {
            const yCenter1 = y1 + (y2 - y1) / 2;
            const yCenter2 = y1 + ((y2 - y1) / 4) * 3;
            this.drawGradient(ctx, x1, y1, x2, yCenter1, ['#fff', 'rgba(255,255,255, 0.7)'], 3);
            this.drawGradient(ctx, x1, yCenter1, x2, yCenter2, ['rgba(255,255,255, 0.7)', 'rgba(255,255,255, 0.2)'], 3);
            this.drawGradient(ctx, x1, yCenter2, x2, y2, ['rgba(255,255,255, 0.2)', 'rgba(255,255,255, 0)'], 3);
        },
    },
});
