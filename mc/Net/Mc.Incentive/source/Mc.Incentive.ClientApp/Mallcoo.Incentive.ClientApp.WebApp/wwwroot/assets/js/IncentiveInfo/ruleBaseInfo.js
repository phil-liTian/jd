
function span_extraChanceDescClick() {
    $(document).tapDelegate("span[name='span_extraChanceDesc']", function () {
        if (extraChanceInfo.ExtraChanceExplain) {
            extraChanceInfo.ExtraChanceExplain = extraChanceInfo.ExtraChanceExplain.replace("\n", "<br />");
        }
        ui_ctrl.mcAlert(extraChanceInfo.ExtraChanceExplain, "额外参与机会说明", null, "好的");
    });
}
app.onReady(function () {
    span_extraChanceDescClick();
});